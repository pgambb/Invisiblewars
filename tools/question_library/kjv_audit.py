"""Offline KJV source and coverage checks. Read planning/KJV_Trivia_Standard.md first."""
import argparse
import hashlib
import json
import re
from collections import Counter
from pathlib import Path

import library as lib


def normalize(text):
    return re.sub("[^a-z0-9]", "", text.lower())


class KJV:
    def __init__(self, path):
        raw = Path(path).read_bytes()
        self.sha256 = hashlib.sha256(raw).hexdigest()
        self.books = {b["name"]: b["chapters"] for b in json.loads(raw.decode("utf-8-sig"))}
        lib.check(len(self.books) == 66, "Expected a 66-book KJV text")

    def passage(self, reference):
        verses = []
        for item in reference.split(";"):
            match = re.fullmatch(r"(.+) (\d+):([\d,:-]+)", item.strip())
            lib.check(match, f"Invalid reference {item}")
            book, chapter, ranges = match.groups()
            chapters = self.books["Psalms" if book == "Psalm" else book]
            start_ch = int(chapter)
            for span in ranges.split(","):
                first, _, last = span.partition("-")
                end_ch, end = (map(int, last.split(":")) if ":" in last
                               else (start_ch, int(last or first)))
                lib.check(start_ch > 0 and int(first) > 0 and end > 0
                          and (start_ch, int(first)) <= (end_ch, end), item)
                for ch in range(start_ch, end_ch + 1):
                    lines = chapters[ch - 1]
                    start = int(first) if ch == start_ch else 1
                    stop = end if ch == end_ch else len(lines)
                    lib.check(1 <= start <= stop <= len(lines), item)
                    for verse in lines[start-1:stop]:
                        # Remove source annotations, retaining words and original spellings.
                        verses.append(re.sub(r"\{[^}]*\}", "", verse).strip())
        return " ".join(verses)

    def check(self, card):
        lib.check(card["translation"] == "KJV", card["id"])
        if card["format"]==3:
            lib.validate(dict(cards=[dict(card,review=1)],banks=[dict(name="preview",ids=[card["id"]])],groups=[]))
            return "KJV book order: "+"; ".join(self.books)
        passage = self.passage(card["scriptureReference"])
        lib.check(normalize(passage), card["id"])
        if card["format"] == 2:
            choices = {x["id"]: x["text"] for x in card["choices"]}
            words = [choices[k] for k in card["wordOrder"]]
            restored = re.sub(r"\[(\d+)\]", lambda m: words[int(m[1])-1], card["prompt"])
            text = normalize(restored)
            lib.check(text and text in normalize(passage), "Check verse wording " + card["id"])
        return passage


def coverage(data):
    cards = {q["id"]: q for q in data["cards"]}
    for bank in data["banks"]:
        counts = Counter((cards[k]["format"], cards[k]["difficulty"]) for k in bank["ids"])
        for fmt, label in enumerate(lib.FORMATS):
            yield bank["name"], label, [counts[fmt, i] for i in range(4)]


def audit(data, source):
    lib.validate(data)
    passages = {}
    for q in data["cards"]:
        try:
            passages[q["id"]] = source.check(q)
        except (KeyError, ValueError, IndexError, RuntimeError) as exc:
            raise ValueError(f"{q['id']} {q['scriptureReference']} {exc}") from exc
    return passages


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("kjv", type=Path, help="Local en_kjv.json with name and chapters arrays")
    parser.add_argument("snapshot", type=Path, nargs="?", default=lib.WORK / "approved.json")
    args = parser.parse_args()
    source = KJV(args.kjv)
    data = json.loads(args.snapshot.read_text(encoding="utf-8-sig"))
    passages = audit(data, source)
    print("KJV SHA256", source.sha256)
    print(len(passages), "references checked,", sum(q["format"] == 2 for q in data["cards"]),
          "verse completions checked ignoring case, spaces and punctuation.")
    print("Review meaning, answer keys, distractors and editorial quality separately.")
    for bank, fmt, counts in coverage(data):
        if sum(counts):
            print(bank, fmt, counts)
