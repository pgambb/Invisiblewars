"""Export the pinned, previously reviewed KJV cache for offline reading. No question edits."""
import argparse
import hashlib
import json
import re
from pathlib import Path

SOURCE_HASH = "f627b3c24a617013a4514ab24b6dd1bb305b09af237994c018f74cb9c7e71f41"
ROOT = Path(__file__).resolve().parents[1]


def export(source):
    raw = source.read_bytes()
    if hashlib.sha256(raw).hexdigest() != SOURCE_HASH:
        raise ValueError("KJV source differs from the reviewed edition")
    books = json.loads(raw.decode("utf-8-sig"))
    if len(books) != 66:
        raise ValueError("Expected 66 books")
    lines = []
    for book in books:
        for chapter, verses in enumerate(book["chapters"], 1):
            for verse, text in enumerate(verses, 1):
                text = re.sub(r"\{[^}]*\}", "", text).strip()
                if "\t" in text or "\n" in text:
                    raise ValueError("Unexpected verse separator")
                lines.append(f"{book['name']}\t{chapter}\t{verse}\t{text}")
    if len(lines) != 31102:
        raise ValueError("Expected 31,102 verses")
    return ("\n".join(lines) + "\n").encode("utf-8")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", type=Path, default=ROOT / "work/question-library/KJV-f627b3c2.json")
    parser.add_argument("--output", type=Path, default=ROOT / "Invisible Wars/Assets/Resources/KJV.txt")
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    data = export(args.source)
    if args.check:
        if args.output.read_bytes() != data:
            raise ValueError("Packaged reading differs from pinned KJV source")
    else:
        args.output.write_bytes(data)
    print("Verified 66 books / 31,102 verses; KJV source SHA256", SOURCE_HASH)
