"""Local Invisible Wars question library. No database credentials in Unity."""
import argparse
import csv
import difflib
import getpass
import itertools
import json
import os
from pathlib import Path
import re
import subprocess
from collections import Counter, defaultdict
from contextlib import closing

import pyodbc

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
PROJECT = ROOT / "Invisible Wars"
WORK = ROOT / "work/question-library"
WORK.mkdir(parents=True, exist_ok=True)
TIERS = ("Easy", "Medium", "Hard", "Very Hard")
FORMATS = ("Multiple choice", "True or false", "Complete verse", "Book order")


def connect(password=None):
    pwd = password or os.getenv("IWARS_SQL_PASSWORD") or getpass.getpass("SQL password: ")
    driver = next(d for d in ("ODBC Driver 18 for SQL Server", "ODBC Driver 17 for SQL Server")
                  if d in pyodbc.drivers())
    return pyodbc.connect("DRIVER={" + driver + "};SERVER=localhost;DATABASE=InvisibleWars;"
                          "UID=iwars;Encrypt=yes;TrustServerCertificate=yes;PWD={" +
                          pwd.replace("}", "}}") + "}", timeout=8)


def check(ok, message):
    if not ok:
        raise ValueError(message)


def dump(data):
    return json.dumps(data, ensure_ascii=False, separators=(",", ":"))


def load(path):
    return path.read_text(encoding="utf-8-sig")


def store(name, data):
    path = WORK / name
    tmp = path.with_suffix(".tmp")
    tmp.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")
    tmp.replace(path)


def unity(method):
    version = load(PROJECT / "ProjectSettings/ProjectVersion.txt").splitlines()[0].split()[-1]
    editor = os.getenv("UNITY_EDITOR_PATH", f"C:/Program Files/Unity/Hub/Editor/{version}/Editor/Unity.exe")
    log = WORK / (method + ".log")
    result = subprocess.run([editor, "-batchmode", "-nographics", "-quit", "-projectPath", str(PROJECT),
                             "-executeMethod", "InvisibleWars.Editor.QuestionLibrary." + method,
                             "-logFile", str(log)], timeout=600, env={k:v for k,v in os.environ.items() if k.upper()!="IWARS_SQL_PASSWORD"})
    check(result.returncode == 0, f"Unity {method} failed. See {log}")


def norm(text):
    return " ".join(re.findall(r"[^\W_]+", text.lower()))


def validate(data):
    ids = set()
    groups = {}
    for group in data["groups"]:
        check(group["identity"].strip() and len(group["questionIds"]) >= 2, "Incomplete repeat group")
        for key in group["questionIds"]:
            check(key not in groups, f"Repeated group member {key}")
            groups[key] = group["identity"]
    prompts = {}
    for q in data["cards"]:
        key = q["id"]
        check(key and key == key.strip() and key not in ids, f"Invalid or duplicate ID {key}")
        ids.add(key)
        check(q["review"] == 1 and q["difficulty"] in range(4) and q["format"] in range(4), key)
        check(all(q[field].strip() for field in ("prompt", "scriptureReference", "translation", "explanation")),
              f"Incomplete approved card {key}")
        pk = ("book-order:"+"|".join(sorted(a["text"] for a in q["choices"]))) if q["format"]==3 else norm(q["prompt"])
        old = prompts.setdefault(pk, key)
        check(pk and (old == key or key in groups and groups[key] == groups.get(old)),
              f"Unlinked duplicate prompts: {old}, {key}")
        answers = q["choices"]
        keys = {a["id"] for a in answers}
        check(len(keys) == len(answers) == len({a["text"].strip().casefold() for a in answers})
              and all(a["id"].strip() and a["text"].strip() for a in answers), f"Duplicate/empty choices {key}")
        words = q["wordOrder"]
        if q["format"] == 3:
            books=json.loads(load(HERE/"kjv_book_order.json"))
            check(len(words)==len(answers)==5 and len(set(words))==5 and set(words)==keys, f"Five distinct books required: {key}")
            names={a["id"]:a["text"] for a in answers}
            check(all(a["text"] in books for a in answers), f"Unknown KJV book: {key}")
            check([names[w] for w in words]==sorted(names.values(),key=books.index), f"Incorrect KJV book order: {key}")
            check(q["scriptureReference"]=="KJV book order" and q["translation"]=="KJV", f"Book-order source: {key}")
        elif q["format"] == 2:
            check(2 <= len(words) <= 4 and len(words) < len(answers) <= len(words)+3
                  and set(words) <= keys and len(set(words)) == len(words)
                  and sorted(re.findall(r"\[(\d+)\]", q["prompt"])) == [str(i+1) for i in range(len(words))],
                  f"Invalid verse {key}")
        else:
            check(not words and q["correctAnswerId"] in keys and
                  len(answers) in ((2,) if q["format"] else (4, 6)), f"Invalid answer {key}")
    linked = set()
    for bank in data["banks"]:
        check(bank["ids"] and len(bank["ids"]) == len(set(bank["ids"])), f"Empty or duplicate bank {bank['name']}")
        linked.update(bank["ids"])
    check(ids == linked and groups.keys() <= ids, "Missing bank or group member: " +
          str((ids ^ linked) | (groups.keys()-ids)))


def canonical(data):
    return dict(cards=sorted(data["cards"], key=lambda x:x["id"]),
                banks=sorted(data["banks"], key=lambda x:x["name"]),
                groups=sorted(data["groups"], key=lambda x:x["identity"]))


def write_card(cur, q, new, notes):
    key = q["id"]
    fields = (q["prompt"], q["scriptureReference"], q["translation"], q["explanation"],
              q["difficulty"], q["format"], q["review"], q["correctAnswerId"], key)
    if new:
        cur.execute("""INSERT Trivia.Questions(Prompt,ScriptureReference,Translation,Explanation,
            Difficulty,QuestionFormat,Approved,CorrectAnswerId,QuestionId) VALUES (?,?,?,?,?,?,?,?,?)""", fields)
    else:
        cur.execute("""UPDATE Trivia.Questions SET Prompt=?,ScriptureReference=?,Translation=?,Explanation=?,
            Difficulty=?,QuestionFormat=?,Approved=?,CorrectAnswerId=? WHERE QuestionId=?""", fields)
        cur.execute("DELETE Trivia.Answers WHERE QuestionId=?", key)
    for i,a in enumerate(q["choices"],1):
        words = q["wordOrder"]
        cur.execute("""INSERT Trivia.Answers(QuestionId,AnswerId,AnswerText,Position,VersePosition)
            VALUES(?,?,?,?,?)""", key,a["id"],a["text"],i,words.index(a["id"])+1 if a["id"] in words else None)
    cur.execute("INSERT Trivia.Reviews(QuestionId,Approved,Notes,CardJson) VALUES (?,?,?,?)",
                key,q["review"],notes,dump(q))


def read(cur, approved=True):
    cards = {r[0]:dict(id=r[0],prompt=r[1],scriptureReference=r[2],translation=r[3],explanation=r[4],
             difficulty=r[5],format=r[6],review=int(r[7]),correctAnswerId=r[8],choices=[],wordOrder=[])
             for r in cur.execute("""SELECT QuestionId,Prompt,ScriptureReference,Translation,Explanation,
               Difficulty,QuestionFormat,Approved,CorrectAnswerId FROM Trivia.Questions ORDER BY QuestionId""")
             if r[7] or not approved}
    words = defaultdict(dict)
    for key,aid,label,order in cur.execute("SELECT QuestionId,AnswerId,AnswerText,VersePosition FROM Trivia.Answers ORDER BY Position"):
        if key in cards:
            cards[key]["choices"].append(dict(id=aid,text=label))
            if order is not None:
                words[key][order] = aid
    for key,order in words.items():
        cards[key]["wordOrder"] = [order[i+1] for i in range(len(order))]
    banks = {r[0]:[] for r in cur.execute("SELECT BankName FROM Trivia.Banks")}
    for name,key in cur.execute("SELECT BankName,QuestionId FROM Trivia.QuestionBanks ORDER BY Position"):
        if key in cards:
            banks[name].append(key)
    groups = defaultdict(list)
    for name,key in cur.execute("SELECT ConceptId,QuestionId FROM Trivia.Equivalencies ORDER BY Position"):
        if key in cards:
            groups[name].append(key)
    return canonical(dict(cards=list(cards.values()),banks=[dict(name=k,ids=v) for k,v in banks.items()],
                     groups=[dict(identity=k,questionIds=v) for k,v in groups.items() if len(v)>1]))


def release(cur,data):
    cur.execute("INSERT Trivia.Releases(CardCount,Snapshot) VALUES (?,?)",len(data["cards"]),dump(data))


def seed(cur):
    source = canonical(json.loads(load(WORK/"unity.json")))
    validate(source)
    check(not cur.execute("SELECT schema_id FROM sys.schemas WHERE name='Trivia'").fetchone(),
          "Trivia already exists. Use check or publish. Nothing was replaced.")
    for sql in re.split(r"(?m)^GO\s*$",load(HERE/"schema.sql")):
        if sql.strip():
            cur.execute(sql)
    for q in source["cards"]:
        write_card(cur,q,True,"Imported existing Unity approval")
    for b in source["banks"]:
        cur.execute("INSERT Trivia.Banks VALUES (?)",b["name"])
        cur.executemany("INSERT Trivia.QuestionBanks VALUES (?,?,?)",[(b["name"],k,i)
                        for i,k in enumerate(b["ids"],1)])
    for g in source["groups"]:
        cur.executemany("INSERT Trivia.Equivalencies VALUES (?,?,?)",[(k,g["identity"],i)
                        for i,k in enumerate(g["questionIds"],1)])
    actual = read(cur)
    check(source == actual, "SQL round trip differed from Unity. Rolling back.")
    release(cur,actual)
    print("Verified initial import and full round trip",len(actual["cards"]))



def comparisons(data):
    """Surface similar wording for review. Never infer equivalence by score."""
    report = WORK/"compare.csv"
    groups = {k:g["identity"] for g in data["groups"] for k in g["questionIds"]}
    def answer(q):
        choices={a["id"]:a["text"] for a in q["choices"]}
        return norm(" ".join(choices[k] for k in q["wordOrder"]) if q["wordOrder"]
                    else choices[q["correctAnswerId"]])
    rows = []
    cards = [(q,norm(q["prompt"]),answer(q)) for q in data["cards"]]
    for (a,x,ax),(b,y,bx) in itertools.combinations(cards,2):
        if a["id"] in groups and groups[a["id"]]==groups.get(b["id"]):
            continue
        if a["format"]==3 or b["format"]==3:
            if a["format"]==b["format"]==3:
                overlap=len({c["text"] for c in a["choices"]} & {c["text"] for c in b["choices"]})
                if overlap>=4:
                    rows.append([overlap/5,a["id"],b["id"],a["prompt"],b["prompt"],a["scriptureReference"],b["scriptureReference"],ax,bx])
            continue
        reference = a["scriptureReference"]==b["scriptureReference"]
        same = ax==bx and ax not in ("true","false")
        if not (reference or same or len(set(x.split()) & set(y.split())) >= 4):
            continue
        matcher=difflib.SequenceMatcher(None,x,y)
        if not (same and reference) and matcher.quick_ratio()<.65:
            continue
        ratio=matcher.ratio()
        if ratio>=.78 or same and (ratio>=.53 or reference):
            rows.append([round(ratio,3),a["id"],b["id"],a["prompt"],b["prompt"],
                         a["scriptureReference"],b["scriptureReference"],ax,bx])
    with report.open("w",encoding="utf-8-sig",newline="") as out:
        writer=csv.writer(out)
        writer.writerow(["similarity","first","second","prompt A","prompt B","reference A","reference B","answer A","answer B"])
        for row in sorted(rows,reverse=True):
            writer.writerow(["'"+x if isinstance(x,str) and x.startswith(("=","+","-","@")) else x for x in row])
    print(f"{len(rows)} candidate pairs for human review in {report}")


def stats(cur):
    folder = Path(os.environ["USERPROFILE"])/"AppData/LocalLow/DefaultCompany/Invisible Wars/PlaytestLogs"
    keys = {r[0] for r in cur.execute("SELECT QuestionId FROM Trivia.Questions")}
    imported=0
    for file in sorted(folder.glob("TriviaCoverage-*.tsv")):
        totals=defaultdict(Counter)
        with file.open(encoding="utf-8-sig",newline="") as stream:
            for row in csv.DictReader(stream,delimiter="\t"):
                key=row.get("id","")
                if key not in keys or row.get("event") not in ("shown","resolved"):
                    continue
                outcome="shown" if row["event"]=="shown" else row["detail"].split(" | ")[0]
                totals[key][outcome]+=1
        if totals:
            cur.execute("DELETE Trivia.PlaytestTotals WHERE SourceRun=?",file.stem)
            cur.executemany("INSERT Trivia.PlaytestTotals VALUES (?,?,?,?,?,?)",
                [(file.stem,k,v["shown"],v["correct"],v["wrong"],v["timeout"]) for k,v in totals.items()])
            imported+=1
    print(f"Aggregated {imported} local runs")


def stage(cur, data):
    last=json.loads(cur.execute("SELECT TOP 1 Snapshot FROM Trivia.Releases ORDER BY ReleaseId DESC").fetchval())
    receipt=WORK/"applied.json"
    if receipt.exists():
        applied=json.loads(load(receipt))
        if applied["baseline"]==last and applied["approved"]!=last:
            validate(applied["approved"])
            release(cur,applied["approved"])
            last=applied["approved"]
    store("approved.json",data)
    store("staged.json",dict(baseline=last,approved=data))
    return last


def publish(cur, data):
    last=stage(cur,data)
    if (PROJECT/"Temp/UnityLockfile").exists():
        print("Unity is open. Export staged. Use Invisible Wars > Question library > Apply approved SQL export.")
        return
    check(set(b["name"] for b in last["banks"])==set(b["name"] for b in data["banks"]),
          "Changing the list of Unity banks requires an editor migration.")
    cur.connection.commit()  # No SQL locks while Unity imports or recompiles.
    unity("Snapshot")
    source=canonical(json.loads(load(WORK/"unity.json")))
    check(source==last or source==data,"Unpublished local Unity changes detected. Compare unity.json with the last release before publishing.")
    store("before.json", source)
    store("approved.json", data)
    unity("Publish")
    check(canonical(json.loads(load(WORK/"unity.json")))==data, "Unity content differs from SQL after import")
    unity("Verify")
    check(canonical(json.loads(load(WORK/"unity.json")))==data, "Unity reload differs from SQL")
    if data!=last:
        release(cur,data)
    if read(cur)!=data:
        print("New approvals arrived during publication. Run Publish again to include them.")
    print("Unity reloaded and verified",len(data["cards"]),"approved cards")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action",choices=("seed","check","export","publish","stats","manage"))
    args = parser.parse_args()
    if args.action == "manage":
        import manager
        return manager.start()
    with closing(connect()) as db:
        with db:
            cur = db.cursor()
            cur.execute("SET XACT_ABORT ON; SET TRANSACTION ISOLATION LEVEL SERIALIZABLE")
            if args.action == "seed":
                seed(cur)
            elif args.action == "stats":
                stats(cur)
            else:
                data=read(cur)
                validate(data)
                print(len(data["cards"]),"approved cards in",len(data["banks"]),"banks")
                if args.action=="publish":
                    publish(cur,data)
                else:
                    comparisons(data)
                    if args.action=="export":
                        stage(cur,data)


if __name__ == "__main__":
    try:
        main()
    except (ValueError, pyodbc.Error, OSError, subprocess.SubprocessError) as exc:
        raise SystemExit("Question library: " + str(exc)) from None

