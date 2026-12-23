"""Exercise the live schema and hidden editor in a transaction that never commits."""
import library as lib
import manager
import tkinter as tk
from copy import deepcopy


def verify():
    with lib.closing(lib.connect()) as db:
        cur=db.cursor()
        cur.execute("SET XACT_ABORT ON; SET TRANSACTION ISOLATION LEVEL SERIALIZABLE")
        baseline=lib.read(cur)
        lib.validate(baseline)
        lib.comparisons(baseline)
        print("Current totals:",list(cur.execute("""SELECT (SELECT COUNT(*) FROM Trivia.Questions),
              (SELECT COUNT(*) FROM Trivia.Answers),(SELECT COUNT(*) FROM Trivia.QuestionBanks),
              (SELECT COUNT(*) FROM Trivia.Reviews),(SELECT COUNT(*) FROM Trivia.Releases)""")))
        root=tk.Tk()
        root.withdraw()
        try:
            ui=manager.Manager(root,db)
            root.update()
            for card in baseline["cards"]:
                q=ui.cards[card["id"]]
                if not q["review"]:
                    continue
                ui.show(q)
                assert ui.collect()==q,q["id"]
            ui.search.set("Genesis")
            assert ui.tree.get_children()
            print("PASS hidden editor round trip and search")
            ui.new()
            cur=db.cursor()
            cur.execute("SET TRANSACTION ISOLATION LEVEL SERIALIZABLE")
            cards,names=manager.catalog(cur)
            q=deepcopy(next(x for x in cards.values() if x["review"] and x["format"]==0))
            q["prompt"]+=" [rollback test]"
            manager.save(cur,q,False)
            assert lib.read(cur)==baseline
            pending=manager.catalog(cur)[0][q["id"]]
            assert not pending["review"] and pending["prompt"]==q["prompt"]
            manager.save(cur,pending,True)
            assert next(x for x in lib.read(cur)["cards"] if x["id"]==q["id"])["prompt"]==q["prompt"]
            q.update(id="qa."+manager.uuid.uuid4().hex,ticket=0,review=0,banks=names[:2])
            q["prompt"]="Which temporary sample is being reviewed?"
            manager.save(cur,q,False)
            assert q["id"] not in {x["id"] for x in lib.read(cur)["cards"]}
            pending=manager.catalog(cur)[0][q["id"]]
            manager.save(cur,pending,True)
            data=lib.read(cur)
            assert sum(q["id"] in b["ids"] for b in data["banks"])==2
            q=manager.catalog(cur)[0][q["id"]]
            q["prompt"]=baseline["cards"][1]["prompt"].upper()+" !!"
            manager.save(cur,q,False)
            try:
                manager.save(cur,manager.catalog(cur)[0][q["id"]],True)
            except ValueError as e:
                assert "duplicate prompts" in str(e),str(e)
            else:
                raise AssertionError("Duplicate approval not blocked")
            print("PASS draft isolation, revised and new approvals, two banks, duplicate rejection")
        finally:
            db.rollback()
            root.destroy()
        assert lib.read(db.cursor())==baseline
        print("PASS rollback")


if __name__=="__main__":
    verify()

