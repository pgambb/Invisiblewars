"""Read-only summary of tactical choices from local CampaignCombat TSV files."""
import argparse
import csv
import re
from collections import Counter, defaultdict
from pathlib import Path

def summarize(paths, since="", hero="", board="", bosses=False):
    totals = defaultdict(Counter)
    fights = []
    for path in sorted(paths):
        fight = None
        formation = False
        phase = ""
        last_phase = "unknown"
        start_count = 0
        boss = False
        version = "legacy"
        with path.open(encoding="utf-8-sig", newline="") as stream:
            for r in csv.DictReader(stream, delimiter="\t"):
                event = r["event"]
                if fight and event in ("boss-defeated", "post-victory"):
                    fight["outcome"] = "won"
                if event in ("encounter-start", "boss-contact", "board-start", "post-victory",
                             "boss-defeated", "board-defeat", "logging-off"):
                    formation = False
                    fight = None
                    boss = event == "boss-contact"
                    phase = ""
                if event == "formation":
                    formation = True
                    start_count = 0
                if not formation or (bosses and not boss):
                    continue
                fields = (r.get("detail") or "").split(" | ")
                if event == "question" and len(fields) >= 5 and version == "legacy":
                    phase = fields[1]
                if event == "skill-choice" and len(fields) >= 5:
                    version = fields[0]
                    phase = fields[1]
                    if not start_count and len(fields) >= 9 and fields[8].isdigit():
                        start_count = int(fields[8])
                if r["utc"] < since or (hero and r["class"] != hero) or (board and r["board"] != board):
                    continue
                if event == "formation":
                    fight = dict(hero=r["class"], board=r["board"], enemy=r["enemy"],
                                 attack=0, defense=0, total=0, first_down="-", outcome="incomplete")
                    fights.append(fight)
                def bucket(stage, action):
                    return totals[version, r["class"], r["board"], stage, action]
                if event == "skill-choice" and len(fields) >= 5:
                    _, stage, selected, faith, choices = fields[:5]
                    for pair in choices.split(","):
                        skill, _, cost = pair.partition(":")
                        if not cost.isdigit() or not faith.isdigit():
                            continue
                        stats = bucket(stage, skill)
                        stats["offered"] += 1
                        if int(cost) <= int(faith):
                            stats["affordable"] += 1
                            stats["picked"] += int(skill == selected)
                elif event == "skill-impact" and len(fields) >= 5 and fields[1].isdigit() and fields[2].lstrip("-").isdigit():
                    stats = bucket(last_phase, fields[0])
                    stats["paid"] += int(fields[1])
                    stats["net"] += int(fields[2])
                    if fight and fields[3].isdigit():
                        if int(fields[3]) < start_count and fight["first_down"] == "-":
                            fight["first_down"] = fight["total"]
                        if fields[3] == "0" and fight["outcome"] != "lost":
                            fight["outcome"] = "won"
                elif event == "skill-activation":
                    bucket("utility", fields[0])["uses"] += 1
                elif event == "answer" and len(fields) >= 6:
                    last_phase = phase or "unknown"
                    stats = bucket(last_phase, fields[1])
                    if fight:
                        fight["total"] += 1
                        if phase in ("attack", "defense"):
                            fight[phase] += 1
                        if r["heroHP"] == "0":
                            fight["outcome"] = "lost"
                        # Legacy text identifies numbered enemies. Exclude Hero and companion losses.
                        if fight["first_down"] == "-" and re.search(r"(?:^|    ·    )[1-4] \w+ (?:(?!    ·    ).)*−\d+ · Fallen", fields[5]):
                            fight["first_down"] = fight["total"]
                    stats["uses"] += 1
                    stats["correct"] += int(fields[4].lower().startswith("correct"))
                    phase = ""
    return totals, fights

def report(rows):
    print("build\tclass\tboard\tphase\tskill\tuses\tcorrect\tlegal\taffordable\tpicked_when_affordable\tpaid\tnet_foe_hp_lost")
    for key, c in sorted(rows.items()):
        rate = f"{c['picked'] / c['affordable']:.1%}" if c["affordable"] else "-"
        print(*key, c["uses"], c.get("correct", "-"), c.get("offered", "-"),
              c["affordable"] if c["offered"] else "-", rate, c.get("paid", "-"), c.get("net", "-"), sep="\t")

if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("path", type=Path, help="PlaytestLogs directory or one CampaignCombat TSV")
    parser.add_argument("--since", default="", help="UTC date or ISO timestamp")
    parser.add_argument("--hero", default="")
    parser.add_argument("--board", default="")
    parser.add_argument("--bosses", action="store_true")
    parser.add_argument("--pace", action="store_true", help="Show resolved questions per formation and first enemy down")
    args = parser.parse_args()
    files = args.path.glob("CampaignCombat-*.tsv") if args.path.is_dir() else [args.path]
    rows, fights = summarize(files, args.since, args.hero, args.board, args.bosses)
    if args.pace:
        if fights:
            print(*fights[0], sep="\t")
        for fight in fights:
            print(*fight.values(), sep="\t")
    else:
        report(rows)
