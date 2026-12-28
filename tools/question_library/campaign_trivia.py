"""Read-only inventory and guarded authoring-only campaign draft batches."""

import argparse
import csv
from collections import Counter, defaultdict
from contextlib import closing
import difflib
import hashlib
import json
import math
from pathlib import Path
import re

import kjv_audit
import library as lib


PLAN = lib.ROOT / "planning/CampaignTrivia"
WORK = lib.ROOT / "work/CampaignTrivia"
SOURCE = lib.WORK / "KJV-f627b3c2.json"
SOURCE_HASH = "f627b3c24a617013a4514ab24b6dd1bb305b09af237994c018f74cb9c7e71f41"
FALLBACK = "Bible-wide Fallback Questions"
PROFILES = {
    "new": (0.75, 0.20, 0.04, 0.01),
    "developing": (0.50, 0.39, 0.09, 0.02),
    "experienced": (0.10, 0.43, 0.40, 0.07),
    "advanced": (0.04, 0.12, 0.53, 0.31),
    "struggling": (0.55, 0.30, 0.12, 0.03),
    "efficient hero": (0.10, 0.43, 0.40, 0.07),
    "question-intensive hero": (0.10, 0.43, 0.40, 0.07),
    **{f"specialist {tier}": tuple(float(j == i) for j in range(4))
       for i, tier in enumerate(lib.TIERS)},
}
VOLUME_SCALE = {"struggling": 1.25, "efficient hero": 0.80, "question-intensive hero": 1.25}
GAPS = {
    "Tower of Babel": "Genesis 10–11",
    "Calling of Abraham": "Genesis 11:27–12:9",
    "Abraham and Isaac": "Genesis 22",
    "Balaam and Balak": "Numbers 22–24",
}
SUBJECT_SIGNALS = {
    "prophecy and promise": r"\b(visio[n]|prophe\w+|promis\w+|covenant|the day of the lord)\b",
    "teaching and obedience": r"\b(parable|command\w*|law|taught|teach|obedien\w+|parable|sin)\b",
    "people and relationships": r"\b(who|whose|mother|father|brother|sister|wife|son|daughter)\b",
    "places and travel": r"\b(where|city|mount|river|land|journe\w+|place|town|valley)\b",
    "worship and prayer": r"\b(pray\w*|worship\w*|altar|offering|sacrifice|temple)\b",
    "events and actions": r"\b(when|did|happened|said|built|became|came|took|went)\b",
}


def connect():
    driver = next(name for name in ("ODBC Driver 18 for SQL Server", "ODBC Driver 17 for SQL Server")
                  if name in lib.pyodbc.drivers())
    return lib.pyodbc.connect(f"DRIVER={{{driver}}};SERVER=localhost;DATABASE=InvisibleWars;"
                              "Trusted_Connection=yes;Encrypt=yes;TrustServerCertificate=yes", timeout=8)


def csv_write(name, header, rows):
    with (WORK / name).open("w", encoding="utf-8-sig", newline="") as output:
        writer = csv.writer(output)
        writer.writerow(header)
        for row in rows:
            writer.writerow(["'" + value if isinstance(value, str) and value[:1] in ("=", "+", "-", "@")
                             else value for value in row])


def json_write(name, data):
    path = WORK / name
    temp = path.with_suffix(".tmp")
    temp.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")
    temp.replace(path)


def database_state(cur):
    data = lib.read(cur, approved=False)
    topics = defaultdict(list)
    for key, topic in cur.execute("SELECT QuestionId,Topic FROM Trivia.QuestionTopics ORDER BY Topic"):
        topics[key].append(topic)
    groups = dict(cur.execute("SELECT QuestionId,ConceptId FROM Trivia.Equivalencies"))
    published = json.loads(cur.execute(
        "SELECT TOP (1) Snapshot FROM Trivia.Releases ORDER BY ReleaseId DESC").fetchval())
    return data, topics, groups, published


def card_answer(card):
    if card["wordOrder"]:
        choices = {a["id"]: a["text"] for a in card["choices"]}
        return " ".join(choices[key] for key in card["wordOrder"])
    return next((a["text"] for a in card["choices"] if a["id"] == card["correctAnswerId"]), "")


def prompt_key(card):
    if card["format"] == 3:
        return "books:" + "|".join(sorted(a["text"] for a in card["choices"]))
    return lib.norm(card["prompt"])


def chapters(source, text, selectors=False):
    """Expand chapter labels across semicolon-separated KJV references."""
    refs = set()
    for item in text.split(";"):
        match = re.fullmatch(r"(.+?) (\d.*)", item.strip())
        if not match:
            raise ValueError(f"Unrecognized source label: {item}")
        book, spans = match.groups()
        book = "Psalms" if book == "Psalm" else book
        inherited = None
        for span in spans.split(","):
            start, _, end = span.strip().replace("–", "-").partition("-")
            if selectors:
                first = int(start.split(":")[0])
                last = int(end.split(":")[0]) if end and (":" not in start or ":" in end) else first
            else:
                first = int(start.split(":")[0]) if ":" in start else inherited
                last = int(end.split(":")[0]) if ":" in end else first
                inherited = last
            if first is None or not 1 <= first <= last <= len(source.books[book]):
                raise ValueError(f"Invalid chapters: {item}")
            refs.update((book, ch) for ch in range(first, last + 1))
    return refs


def matches(card, candidates, card_chapters, chapter_by_id):
    """Find review candidates by exact prompts, similar wording or shared passage and key."""
    prompt = prompt_key(card)
    answer = lib.norm(card_answer(card))
    if card["format"] == 3:
        return [(1.0, other) for other in candidates if prompt_key(other) == prompt]
    tokens = set(prompt.split())
    result = []
    for other in candidates:
        if other["format"] == 3:
            continue
        old_prompt = prompt_key(other)
        if prompt == old_prompt:
            result.append((1.0, other))
            continue
        shared = card_chapters & chapter_by_id.get(other["id"], set())
        same_answer = answer not in ("", "true", "false") and answer == lib.norm(card_answer(other))
        shared_tokens = len(tokens.intersection(old_prompt.split()))
        if not (shared and same_answer or shared_tokens >= 4):
            continue
        matcher = difflib.SequenceMatcher(None, prompt, old_prompt)
        if shared and same_answer:
            result.append((max(0.60, matcher.ratio()), other))
        elif matcher.quick_ratio() >= 0.78 and matcher.ratio() >= 0.78:
            result.append((matcher.ratio(), other))
    return sorted(result, key=lambda item: (-item[0], item[1]["id"]))


def syllabus():
    with (PLAN / "Adventure_Syllabus.psv").open(encoding="utf-8", newline="") as file:
        return list(csv.DictReader(file, delimiter="|"))


def references(source, cards):
    by_id, problems = {}, []
    for card in cards:
        key = card["id"]
        try:
            source.check(card)
            by_id[key] = (set() if card["format"] == 3 else
                          chapters(source, card["scriptureReference"]))
        except (ValueError, KeyError, IndexError, TypeError) as exc:
            problems.append((key, card["scriptureReference"], str(exc)))
    return by_id, problems


def exposures(cursor):
    rollup = list(cursor.execute("SELECT COUNT(*),COALESCE(SUM(Shown),0) FROM Trivia.PlaytestTotals"))
    return tuple(rollup[0])


def audit(cur, source):
    data, tags, groups, published = database_state(cur)
    cards = {card["id"]: card for card in data["cards"]}
    approved = lib.read(cur)
    lib.validate(approved)
    live_ids = {q["id"] for q in approved["cards"]}
    published_ids = {q["id"] for q in published["cards"]}
    by_id, problems = references(source, cards.values())
    identity = {k: groups.get(k) or prompt_key(c) for k, c in cards.items()}
    banks = {b["name"]: set(b["ids"]) for b in data["banks"]}
    membership = defaultdict(list)
    for bank, ids in banks.items():
        for key in ids:
            membership[key].append(bank)
    regular = {k for k in live_ids if cards[k]["format"] != 1}
    ordinary = set().union(*(ids for name, ids in banks.items()
                             if name not in ("Bible-wide Item Questions", "Crossing Reserve Questions"))) & regular

    def counts(ids):
        return [len({identity[k] for k in ids if cards[k]["difficulty"] == tier}) for tier in range(4)]

    def unique(ids):
        return len({identity[k] for k in ids})

    all_positions = [(book, chapter) for book, text in source.books.items()
                     for chapter in range(1, len(text) + 1)]
    by_chapter = defaultdict(set)
    for k, refs in by_id.items():
        for ref in refs:
            by_chapter[ref].add(k)
    testament = {book: "Old Testament" if index < 39 else "New Testament"
                 for index, book in enumerate(source.books)}
    csv_write("chapter-coverage.csv",
              ("testament", "book", "chapter", "approved cards", "draft cards", "approved groups",
               "future groups", *lib.TIERS),
              ((testament[book], book, chapter, len(ids & live_ids), len(ids - live_ids),
                unique(ids & live_ids), unique(ids - live_ids), *counts(ids & live_ids))
               for book, chapter in all_positions for ids in (by_chapter[book, chapter],)))
    book_rows = []
    for book, text in source.books.items():
        ids = set().union(*(by_chapter[book, ch] for ch in range(1, len(text) + 1)))
        old_ch = [ch for ch in range(1, len(text) + 1) if by_chapter[book, ch] & live_ids]
        new_ch = [ch for ch in range(1, len(text) + 1) if by_chapter[book, ch] - live_ids]
        missing = [ch for ch in range(1, len(text) + 1) if not by_chapter[book, ch]]
        book_rows.append((testament[book], book, len(ids & live_ids), len(ids - live_ids),
                          unique(ids & live_ids), unique(ids - live_ids), str(old_ch), str(new_ch), str(missing)))
    csv_write("book-coverage.csv", ("testament", "book", "approved cards", "draft cards", "approved groups",
                                  "draft groups", "approved chapters", "draft chapters", "uncovered chapters"), book_rows)
    csv_write("testament-coverage.csv", ("testament", "approved cards", "draft cards", "approved groups",
                                       "draft groups", *lib.TIERS),
              ((name, len(ids & live_ids), len(ids - live_ids), unique(ids & live_ids),
                unique(ids - live_ids), *counts(ids & live_ids)) for name in sorted(set(testament.values()))
               for ids in ({key for key, refs in by_id.items() if any(testament[book] == name for book, _ in refs)},)))
    csv_write("difficulty.csv", ("tier", "before approved cards", "after approved cards", "SQL draft cards",
                                 "approved groups all formats", "ordinary combat groups", "draft groups"),
              ((label, sum(cards[k]["difficulty"] == i for k in published_ids),
                sum(cards[k]["difficulty"] == i for k in live_ids),
                sum(cards[k]["difficulty"] == i for k in cards.keys() - live_ids),
                counts(live_ids)[i], counts(ordinary)[i], counts(cards.keys() - live_ids)[i])
               for i, label in enumerate(lib.TIERS)))
    csv_write("reference-review.csv", ("id", "reference", "issue"), problems)
    csv_write("banks-by-tier.csv", ("bank", *lib.TIERS, "assigned cards", "assigned groups",
                                   "ordinary groups", "special formats (true/false)"),
              ((name, *counts(ids & live_ids), len(ids & live_ids), unique(ids & live_ids),
                unique(ids & ordinary), sum(cards[k]["format"] == 1 for k in ids & live_ids))
               for name, ids in sorted(banks.items())))
    subject = defaultdict(set)
    for k, c in cards.items():
        if tagged := [tag.split(":", 1)[1] for tag in tags[k] if tag.startswith("subject:")]:
            for label in tagged:
                subject["editorial draft tag", label].add(k)
        elif c["format"] == 3:
            subject["format", "canonical book order"].add(k)
        else:
            text = f"{c['prompt']} {c['explanation']}".lower()
            labels = [label for label, expression in SUBJECT_SIGNALS.items() if re.search(expression, text)]
            for label in labels or ["unspecified"]:
                subject["legacy keyword proxy", label].add(k)
    csv_write("subject-coverage.csv", ("basis", "subject", "approved cards", "draft cards",
                                     "approved groups", "draft groups"),
              ((basis, label, len(ids & live_ids), len(ids - live_ids), unique(ids & live_ids),
                unique(ids - live_ids)) for (basis, label), ids in sorted(subject.items())))
    csv_write("gap-adventures.csv", ("candidate", "primary", "approved groups", "draft groups",
                                    "approved Hard", "approved Very Hard"),
              ((name, labels, unique(ids & live_ids), unique(ids - live_ids),
                *counts(ids & live_ids)[2:]) for name, labels in GAPS.items()
               for refs in (chapters(source, labels, selectors=True),)
               for ids in ({key for key, cited in by_id.items() if cited & refs},)))

    prior, modeled_prior, introduced = set(), set(), set()
    rows, profiles, local_pools, runtime_pools = [], [], [], []
    for index, board in enumerate(syllabus(), 1):
        slug = board["slug"]
        base = chapters(source, board["primary"], selectors=True)
        supporting = chapters(source, board["support"], selectors=True)
        primary = {k for k in live_ids if base & by_id.get(k, set())}
        supplemental = {k for k in live_ids - primary if supporting & by_id.get(k, set())}
        assigned = banks.get(board["live_bank"], set()) & live_ids
        future = {k for k, terms in tags.items() if f"adventure:{slug}" in terms and k not in live_ids}
        shared = set().union(banks.get(FALLBACK, set()), banks.get("Bible-wide Item Questions", set()),
                             banks.get("Crossing Reserve Questions", set()))
        planned_local = assigned | ((primary | future) - (shared - assigned))
        local_pools.append(planned_local & (regular | future))
        runtime_pools.append((index, assigned & regular, prior & regular, banks.get(FALLBACK, set()) & regular))
        new_books = sorted({book for book, _ in base} - introduced)
        reinforced = sorted({book for book, _ in base} & introduced)
        introduced.update(book for book, _ in base)
        demand = int(board["questions"])
        # Three levels of capacity: observed-like mixed, concentrated tier, retry exposure.
        target = [round(demand * load + 0.499) for load in (.75, .60, .86, .60)]
        latest = counts(planned_local)
        experienced_local_ceiling = min(math.floor(stock / share) for stock, share
                                        in zip(latest, PROFILES["experienced"]) if share)
        advanced_local_ceiling = min(math.floor(stock / share) for stock, share
                                     in zip(latest, PROFILES["advanced"]) if share)
        educated = len({t for k in future for t in tags[k] if t.startswith("subject:")})
        gap = [max(0, required - available) for required, available in zip(target, latest)]
        rows.append((index, slug, board["adventure"], board["primary"], board["support"], board["people"],
                     board["setting"], board["topics"], ", ".join(new_books), ", ".join(reinforced),
                     unique(primary), unique(supplemental), unique(assigned), unique(future),
                     *counts(assigned & regular), *latest, *target, *gap, unique(prior & regular),
                     unique(modeled_prior), demand, experienced_local_ceiling, advanced_local_ceiling,
                     educated, board["feasibility"]))
        prior |= assigned
        modeled_prior |= planned_local
    for name, mix in PROFILES.items():
        used = set()
        for index, current, earlier, fallback in runtime_pools:
            if not current:
                continue  # Future boards have no active chapter pool or runtime eligibility.
            base_demand = int(syllabus()[index - 1]["questions"])
            volume = round(base_demand * VOLUME_SCALE.get(name, 1))
            used_before = used.copy()
            for tier, share in enumerate(mix):
                needed = round(volume * share)
                allocations = []
                for pool in (current, earlier, fallback):
                    fresh = sorted({identity[k] for k in pool if cards[k]["difficulty"] == tier} - used)
                    consumed = fresh[:needed]
                    used.update(consumed)
                    needed -= len(consumed)
                    allocations.append(len(consumed))
                profiles.append((index, name, lib.TIERS[tier], round(volume * share), *allocations,
                                 needed, len(used_before)))
    csv_write("adventure-coverage.csv",
              ("position", "slug", "title", "primary", "supplementary", "people", "setting", "topics",
               "first primary exposure", "reinforced primary books", "primary approved groups",
               "other supplementary approved groups", "live assigned groups", "future assigned groups",
               *[f"live regular {x}" for x in lib.TIERS], *[f"planned eligible {x}" for x in lib.TIERS],
               *[f"local target {x}" for x in lib.TIERS], *[f"gap {x}" for x in lib.TIERS],
               "earlier live ceiling", "earlier modeled relevance ceiling", "question budget",
               "experienced local-only budget", "advanced local-only budget", "editorial draft topics", "feasibility"), rows)
    csv_write("live-demand-scenarios.csv",
              ("position", "profile", "tier", "attempted demand", "local", "earlier", "fallback", "shortfall",
               "previously consumed groups"), profiles)
    future_rows = []
    for name, mix in PROFILES.items():
        seen = set()
        old = set()
        for index, (board, local) in enumerate(zip(syllabus(), local_pools), 1):
            volume = round(int(board["questions"]) * VOLUME_SCALE.get(name, 1))
            for tier, share in enumerate(mix):
                requested = round(volume * share)
                local_keys = sorted({identity[k] for k in local if cards[k]["difficulty"] == tier} - seen)
                draw = local_keys[:requested]
                seen.update(draw)
                earlier_keys = sorted({identity[k] for k in old if cards[k]["difficulty"] == tier} - seen)
                reinforce = earlier_keys[:requested - len(draw)]
                seen.update(reinforce)
                future_rows.append((index, name, lib.TIERS[tier], requested, len(draw), len(reinforce),
                                    requested - len(draw) - len(reinforce)))
            old |= local
    csv_write("planned-demand-scenarios.csv", ("position", "profile", "tier", "attempted demand", "local",
                                               "earlier", "shortfall"), future_rows)
    csv_write("inventory.csv", ("id", "tier", "format", "reference", "approved", "last published", "identity",
                               "banks", "topic tags", "prompt", "answer"),
              ((k, lib.TIERS[c["difficulty"]], lib.FORMATS[c["format"]], c["scriptureReference"], c["review"],
                int(k in published_ids), identity[k], "; ".join(sorted(membership[k])),
                "; ".join(tags[k]), c["prompt"], card_answer(c)) for k, c in cards.items()))
    exact = defaultdict(list)
    for c in cards.values():
        exact[prompt_key(c)].append(c["id"])
    csv_write("exact-prompt-groups.csv", ("normalized prompt", "ids", "covered by repeat identity"),
              ((prompt, "; ".join(keys), unique(set(keys)) == 1) for prompt, keys in exact.items() if len(keys) > 1))
    candidate_rows = []
    previous = []
    for c in cards.values():
        for score, old in matches(c, previous, by_id.get(c["id"], set()), by_id):
            if identity[c["id"]] != identity[old["id"]]:
                candidate_rows.append((round(score, 3), old["id"], c["id"], old["prompt"], c["prompt"],
                                       old["scriptureReference"], c["scriptureReference"]))
        previous.append(c)
    csv_write("similarity-review.csv", ("score", "first id", "second id", "first prompt", "second prompt",
                                       "first reference", "second reference"), sorted(candidate_rows, reverse=True))
    checks = {"cards": len(cards), "approved": len(live_ids), "drafts": len(cards) - len(live_ids),
              "all_groups": unique(set(cards)), "approved_groups": unique(live_ids),
              "ordinary_groups": unique(ordinary), "ordinary_tiers": counts(ordinary),
              "banks": len(banks), "repeat_groups": len(set(groups.values())),
              "bad_refs": len(problems), "similarity_candidates": len(candidate_rows),
              "playtest_totals_rows_and_presentations": exposures(cur),
              "approved_equals_release": approved == lib.canonical(published),
              "approved_sha256": hashlib.sha256(lib.dump(approved).encode()).hexdigest(),
              "kjv_sha256": source.sha256, "book_rows": len(book_rows), "chapter_rows": len(all_positions)}
    json_write("inventory-summary.json", checks)
    print(json.dumps(checks, indent=2))


def load_batch(path, source):
    known_adventures = {board["slug"] for board in syllabus()}
    with path.open(encoding="utf-8", newline="") as file:
        for row in csv.DictReader(file, delimiter="|"):
            slug, concept = row["adventure"], row["concept"]
            lib.check(slug in known_adventures and re.fullmatch(r"[a-z0-9-]+", concept), row["prompt"])
            key = f"future-kjv.{slug}.{concept}"
            tier = int(row["tier"])
            options = (row["answer"], row["wrong1"], row["wrong2"], row["wrong3"])
            # Stable display order without tying the first position to the correct key.
            shift = int(hashlib.sha256(key.encode()).hexdigest()[:8], 16) % 4
            ordered = options[shift:] + options[:shift]
            choices = [{"id": f"c{i}", "text": answer} for i, answer in enumerate(ordered)]
            card = dict(id=key, prompt=row["prompt"], scriptureReference=row["reference"],
                        translation="KJV", explanation=row["explanation"], difficulty=tier,
                        format=0, review=1, correctAnswerId=f"c{ordered.index(row['answer'])}",
                        choices=choices, wordOrder=[])
            text = source.check(card)
            lib.check(len(card["prompt"].split()) <= 22 and card["prompt"].endswith("?"), key)
            tags = {f"adventure:{slug}", "release:future-draft", f"batch:{path.stem}",
                    f"subject:{row['topic']}"}
            for other in filter(None, (row.get("also") or "").split(",")):
                lib.check(other in known_adventures, f"Unknown secondary adventure {other}")
                tags.add(f"adventure:{other}")
            tags.update(f"chapter:{book} {ch}" for book, ch in chapters(source, row["reference"]))
            yield card, sorted(tags), text


def batch(cur, source, path, insert):
    if insert:
        cur.execute("SET XACT_ABORT ON; SET TRANSACTION ISOLATION LEVEL SERIALIZABLE")
    before = lib.read(cur)
    current, tags, _, _ = database_state(cur)
    existing = {c["id"]: c for c in current["cards"]}
    candidates = list(load_batch(path, source))
    proposal = [card for card, _, _ in candidates]
    lib.validate(dict(cards=proposal, banks=[dict(name="preview", ids=[c["id"] for c in proposal])], groups=[]))
    by_id, _ = references(source, [*existing.values(), *proposal])
    checked = []
    earlier = list(existing.values())
    for card, tag, passage in candidates:
        key = card["id"]
        similar = matches(card, (c for c in earlier if c["id"] != key), by_id[key], by_id)
        checked.append(dict(id=key, prompt=card["prompt"], correct=card_answer(card),
                            distractors=[a["text"] for a in card["choices"] if a["id"] != card["correctAnswerId"]],
                            reference=card["scriptureReference"], passage=passage,
                            explanation=card["explanation"], tags=tag,
                            candidates=[dict(score=round(score, 3), id=other["id"], prompt=other["prompt"],
                                             key=card_answer(other), reference=other["scriptureReference"])
                                        for score, other in similar]))
        if key not in existing:
            earlier.append(card)
    json_write(f"{path.stem}-review.json", checked)
    if not insert:
        print(f"{path.stem}: {len(proposal)} structurally validated candidates. Read the source excerpts and similarity report.")
        return

    marker = WORK / "verified-backup-path.txt"
    backup = Path(lib.load(marker).strip()).resolve()
    lib.check(backup.parent == WORK.resolve() and backup.is_file(), "Verified backup file is missing")
    reviewed = {}
    decisions_file = path.with_suffix(".review.json")
    decisions = json.loads(lib.load(decisions_file))
    batch_hashes = {hashlib.sha256(value).hexdigest()
                    for value in (path.read_bytes(), lib.load(path).encode("utf-8"))}
    lib.check(decisions["kjv_sha256"] == source.sha256 and decisions["batch_sha256"] in batch_hashes,
              "Editorial review manifest belongs to different inputs")
    for key, decision in decisions["cards"].items():
        reviewed[key] = decision
    inserted, skipped, held = [], [], []
    for (card, tag, _), check in zip(candidates, checked):
        key = card["id"]
        decision = reviewed.get(key)
        if not decision or decision["state"] != "validated":
            held.append(key)
            continue
        lib.check(decision["reason"].strip(), f"Review reasoning is required: {key}")
        lib.check(not any(c["score"] == 1 for c in check["candidates"]), f"Duplicate prompt: {key}")
        actual = {c["id"] for c in check["candidates"]}
        lib.check(actual <= set(decision["distinct_from"]), f"Unreviewed possible paraphrase: {key}")
        draft = dict(card, review=0)
        if key in existing:
            lib.check(existing[key] == draft and tags[key] == tag, f"Existing draft was edited: {key}")
            skipped.append(key)
            continue
        notes = f"Future draft; {path.stem}; KJV SHA-256 {source.sha256}; {decision['reason']}"
        lib.write_card(cur, draft, True, notes)
        cur.executemany("INSERT Trivia.QuestionTopics(QuestionId,Topic) VALUES (?,?)",
                        [(key, term) for term in tag])
        inserted.append(key)
    after, after_tags, _, _ = database_state(cur)
    after_cards = {c["id"]: c for c in after["cards"]}
    lib.check(lib.read(cur) == before, "Approved export changed; rolling back")
    lib.check(after["banks"] == current["banks"], "Bank associations changed; rolling back")
    lib.check(all(after_cards[k] == existing[k] for k in existing), "A previous question changed; rolling back")
    lib.check(all(after_cards[k]["review"] == 0 and after_tags[k] for k in inserted),
              "An inserted card escaped future draft staging")
    lib.check(len(after_cards) == len(existing) + len(inserted), "Unexpected SQL row count")
    cur.connection.commit()
    audit_name = f"{path.stem}-insertion.json"
    audit_path = WORK / audit_name
    previous_insertions = json.loads(lib.load(audit_path))["inserted"] if audit_path.exists() else []
    json_write(audit_name, dict(inserted=sorted(set(previous_insertions + inserted)), reused=skipped,
               held=held, total=len(after_cards), approved=len(before["cards"]), backup=backup.name))
    print(f"{path.stem}: inserted {len(inserted)}, already stored {len(skipped)}, held {len(held)}.")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=("audit", "review", "insert"))
    parser.add_argument("batch", nargs="?", type=Path)
    args = parser.parse_args()
    WORK.mkdir(parents=True, exist_ok=True)
    source = kjv_audit.KJV(SOURCE)
    lib.check(source.sha256 == SOURCE_HASH, "Unexpected KJV source hash")
    with closing(connect()) as db:
        cur = db.cursor()
        if args.action == "audit":
            audit(cur, source)
        else:
            lib.check(args.batch is not None, "Specify a candidate batch")
            batch(cur, source, args.batch, args.action == "insert")


if __name__ == "__main__":
    main()
