"""Summarize real campaign trivia coverage; does not modify saves or game data."""
import argparse
import csv
from collections import Counter
from pathlib import Path

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("logs", type=Path, help="PlaytestLogs folder")
parser.add_argument("--output", type=Path, default=Path("TriviaCoverageReport.md"))
args = parser.parse_args()
files = sorted(args.logs.glob("TriviaCoverage-*.tsv"))
counts, outcomes, shortages = Counter(), Counter(), Counter()
records = []
repeats = []
diagnostics = Counter()
seen = {}
for path in files:
    with path.open(encoding="utf-8-sig", newline="") as stream:
        for row in csv.DictReader(stream, delimiter="\t"):
            records.append(row)
            key = (row["board"], row["tier"], row["format"], row["context"])
            if row["event"] == "shown":
                counts[key + (row["source"],)] += 1
            elif row["event"] == "resolved":
                outcomes[row["detail"].split(" | ")[0]] += 1
            elif row["event"] in ("pool-exhausted", "draw-unavailable"):
                shortages[key + (row["event"], row["detail"])] += 1
# Reconcile across files and process sessions, preserving previous-board history on restart.
# Older logs have no content key or restart events; their repeated IDs are review candidates.
for row in sorted(records, key=lambda r: r.get("utc", "")):
    campaign = (row.get("save", ""), row.get("class", ""))
    if not campaign[0]:
        continue
    history = seen.setdefault(campaign, {})
    if row["event"] == "board-restart":
        seen[campaign] = {key: previous for key, previous in history.items() if previous["board"] != row["board"]}
    elif row["event"] == "shown":
        keys = ["id:" + row["id"]]
        if row.get("contentKey"):
            keys.append(row["contentKey"])
        previous = next((history[key] for key in keys if key in history), None)
        if previous:
            repeats.append((row, previous))
        for key in keys:
            history[key] = row
    elif row["event"] in ("repeat-detected", "history-save-failed"):
        diagnostics[row["event"]] += 1
lines = ["# Trivia coverage report", "", f"Source log files: {len(files)}. Presented questions: {sum(counts.values())}.", "",
    "Counts reflect actual presentations, not unique authored questions. Replays and board restarts are separate demand. Intentional inn, healing, Veil, and crossing exceptions are separated by context; they are not automatically subject-bank gaps.", "",
    "| Board | Tier | Format | Context | Current board | Earlier backlog | Bible-wide fallback | Outside topic |",
    "|---|---|---|---|---:|---:|---:|---:|"]
for key in sorted({k[:4] for k in counts}):
    lines.append("| " + " | ".join(key + tuple(str(counts[key + (source,)]) for source in ("current-board", "earlier-board", "bible-wide-fallback", "outside-topic"))) + " |")
lines += ["", "## Resolution outcomes", ""]
lines += [f"- {key}: {value}" for key, value in sorted(outcomes.items())]
lines += ["", "## Pool availability", "", "Empty-pool checks can happen while building menus, even without a player attempting that format. Draw-unavailable records mean an actual draw failed. Neither count is an exact number of new questions required. Duplicate-blocked events are snapshots and must not be summed as demand.", "",
    "| Board | Tier | Format | Context | Event | Detail | Records |", "|---|---|---|---|---|---|---:|"]
for key, value in sorted(shortages.items()):
    lines.append("| " + " | ".join(str(v).replace("|", "/") for v in key + (value,)) + " |")
lines += ["", "## Repeated presentations", "", f"Repeat candidates: {len(repeats)}. Runtime repeat alerts: {diagnostics['repeat-detected']}. History write failures: {diagnostics['history-save-failed']}.", "",
    "Matched by save + class + question ID/content identity across reloads. Explicit board-restart events clear only that board. Older logs without reset events cannot distinguish an allowed restart from an unintended repeat.", "",
    "| Save | Class | Board | Question | Previously on | Prompt |", "|---|---|---|---|---|---|"]
for row, previous in repeats:
    cells = (row["save"], row["class"], row["board"], row["id"], previous["board"], row.get("prompt", ""))
    lines.append("| " + " | ".join(cell.replace("|", "/") for cell in cells) + " |")
lines += ["", "Prioritize new authoring where ordinary enemy questions require earlier backlog, draw attempts fail, or unexplained outside-topic questions appear. Use several runs and the longest realistic route before setting a target; these logs cannot measure unmet demand after a player abandons an exhausted pool.", ""]
args.output.write_text("\n".join(lines), encoding="utf-8")
print(args.output)
