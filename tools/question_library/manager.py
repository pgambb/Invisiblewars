"""Desktop editor. Proposed edits remain in Reviews until explicitly approved."""
import json
import uuid
import tkinter as tk
from tkinter import ttk, messagebox, simpledialog
from copy import deepcopy

import library as lib


def catalog(cur):
    data = lib.read(cur,approved=False)
    cards = {q["id"]:dict(q,banks=[],ticket=0) for q in data["cards"]}
    for bank in data["banks"]:
        for key in bank["ids"]:
            cards[key]["banks"].append(bank["name"])
    for key,ticket,approved,payload in cur.execute("""SELECT r.QuestionId,r.ReviewId,r.Approved,r.CardJson
        FROM Trivia.Reviews r JOIN (SELECT QuestionId,MAX(ReviewId) AS Id FROM Trivia.Reviews
        GROUP BY QuestionId) last ON r.ReviewId=last.Id"""):
        if not approved:
            cards[key].update(json.loads(payload))
        cards[key]["ticket"]=ticket
    return cards,[b["name"] for b in data["banks"]]


def save(cur, proposal, approve):
    q = deepcopy(proposal)
    key = q["id"]
    ticket = q.pop("ticket")
    banks = q.pop("banks")
    lib.check(banks,"Choose at least one bank.")
    current = cur.execute("""SELECT QuestionId FROM Trivia.Questions WITH (UPDLOCK,HOLDLOCK)
                            WHERE QuestionId=?""",key).fetchone()
    actual = cur.execute("SELECT MAX(ReviewId) FROM Trivia.Reviews WHERE QuestionId=?",key).fetchval()
    lib.check((actual or 0)==ticket,"A newer edit exists. Reload the library.")
    q["review"]=1
    lib.validate(dict(cards=[q],banks=[dict(name="preview",ids=[key])],groups=[]))
    if not approve:
        q["review"]=0
        if current:
            cur.execute("""INSERT Trivia.Reviews(QuestionId,Approved,Notes,CardJson)
                VALUES (?,0,'Pending revision',?)""",key,lib.dump(dict(q,banks=banks)))
            return
    else:
        lib.check(current and ticket and not proposal["review"],"Save the draft before approving.")
        pending = cur.execute("SELECT CardJson FROM Trivia.Reviews WHERE ReviewId=? AND Approved=0",ticket).fetchval()
        lib.check(pending,"No pending review.")
        previous=json.loads(pending)
        previous.setdefault("banks",banks)
        lib.check(previous==dict(q,review=0,banks=banks),"Save your edits as a draft before approval.")
    lib.write_card(cur,q,not current,"Approved revision" if approve else "New draft")
    old={r[0] for r in cur.execute("SELECT BankName FROM Trivia.QuestionBanks WHERE QuestionId=?",key)}
    for name in old-set(banks):
        cur.execute("DELETE Trivia.QuestionBanks WHERE BankName=? AND QuestionId=?",name,key)
    for name in set(banks)-old:
        cur.execute("""INSERT Trivia.QuestionBanks(BankName,QuestionId,Position)
            SELECT ?,?,COALESCE(MAX(Position),0)+1 FROM Trivia.QuestionBanks WITH (UPDLOCK,HOLDLOCK)
            WHERE BankName=?""",name,key,name)
    if approve:
        lib.validate(lib.read(cur))


class Manager:
    def __init__(self,root,db):
        self.root,self.db=root,db
        root.title("Invisible Wars   /   Question Library")
        root.geometry("1190x790")
        root.minsize(960,700)
        style=ttk.Style()
        style.configure("Treeview",rowheight=26)
        top=ttk.Frame(root,padding=12)
        top.pack(fill="x")
        ttk.Label(top,text="Question library",font=("Segoe UI",16,"bold")).pack(side="left")
        for label,command in [("New draft",self.new),("Reload",self.reload),("Check and export",self.export)]:
            ttk.Button(top,text=label,command=command).pack(side="right",padx=4)
        split=ttk.Panedwindow(root,orient="horizontal")
        split.pack(fill="both",expand=True,padx=12)
        left,right=ttk.Frame(split),ttk.Frame(split,padding=(14,0,0,0))
        split.add(left,weight=5)
        split.add(right,weight=6)
        self.search=tk.StringVar()
        ttk.Label(left,text="Search prompts, answers, IDs or Scripture").pack(anchor="w")
        ttk.Entry(left,textvariable=self.search).pack(fill="x",pady=5)
        filters=ttk.Frame(left)
        filters.pack(fill="x")
        self.filters=[]
        for values,width in [(("All banks",),24),(("All tiers",)+lib.TIERS,11),(("All states","Draft","Approved"),11)]:
            box=ttk.Combobox(filters,values=values,state="readonly",width=width)
            box.current(0)
            box.pack(side="left",padx=(0,4),expand=True,fill="x")
            box.bind("<<ComboboxSelected>>",self.filter)
            self.filters.append(box)
        self.search.trace_add("write",self.filter)
        self.count=ttk.Label(left)
        self.count.pack(anchor="w",pady=6)
        self.tree=ttk.Treeview(left,show="headings",columns=("tier","prompt"),selectmode="browse")
        for column,title,width in (("tier","Tier",80),("prompt","Question",375)):
            self.tree.heading(column,text=title)
            self.tree.column(column,width=width,stretch=column=="prompt")
        scroll=ttk.Scrollbar(left,command=self.tree.yview)
        scroll.pack(side="right",fill="y")
        self.tree.configure(yscrollcommand=scroll.set)
        self.tree.pack(fill="both",expand=True)
        self.tree.tag_configure("draft",foreground="#985000")
        self.tree.bind("<<TreeviewSelect>>",self.select)
        self.ident=ttk.Label(right,font=("Segoe UI",10,"bold"))
        self.ident.pack(anchor="w")
        row=ttk.Frame(right)
        row.pack(fill="x",pady=6)
        self.tier=ttk.Combobox(row,state="readonly",values=lib.TIERS,width=11)
        self.kind=ttk.Combobox(row,state="readonly",values=lib.FORMATS,width=18)
        self.reference=ttk.Entry(row,width=17)
        self.translation=ttk.Entry(row,width=7)
        for w in [self.tier,self.kind,self.reference,self.translation]:
            w.pack(side="left",padx=(0,5),fill="x",expand=True)
        def field(name,height):
            ttk.Label(right,text=name).pack(anchor="w")
            w=tk.Text(right,height=height,width=48,wrap="word",font=("Segoe UI",10),undo=True)
            w.pack(fill="both",expand=True,pady=(2,6))
            return w
        self.prompt=field("Prompt",3)
        self.explanation=field("Explanation",3)
        ttk.Label(right,text="Choices     •     Mark the correct answer or enter verse order at right").pack(anchor="w")
        self.correct=tk.IntVar()
        self.choices=[]
        for i in range(7):
            row=ttk.Frame(right)
            row.pack(fill="x",pady=1)
            ttk.Radiobutton(row,text=str(i+1),value=i,variable=self.correct).pack(side="left")
            order=ttk.Entry(row,width=4)
            order.pack(side="right",padx=(5,0))
            answer=ttk.Entry(row)
            answer.pack(fill="x",expand=True)
            self.choices.append((answer,order))
        ttk.Label(right,text="Banks     •     Click to select one or more").pack(anchor="w",pady=(6,0))
        bankpane=ttk.Frame(right)
        bankpane.pack(fill="both",expand=True)
        self.banks=tk.Listbox(bankpane,selectmode="multiple",exportselection=False,height=5)
        bankscroll=ttk.Scrollbar(bankpane,command=self.banks.yview)
        self.banks.config(yscrollcommand=bankscroll.set)
        bankscroll.pack(side="right",fill="y")
        self.banks.pack(fill="both",expand=True)
        actions=ttk.Frame(right)
        actions.pack(fill="x",pady=8)
        ttk.Button(actions,text="Save draft",command=lambda:self.submit(False)).pack(side="left")
        self.approve=ttk.Button(actions,text="Approve saved draft",command=lambda:self.submit(True))
        self.approve.pack(side="right")
        ttk.Label(root,text="Draft revisions leave the last approved text in the game. Use Publish after review to update Unity.",padding=10).pack(anchor="w")
        self.reload()
        if self.tree.selection():
            self.show(self.cards[self.tree.selection()[0]])

    def reload(self,focus=None):
        with self.db:
            self.cards,self.names=catalog(self.db.cursor())
        self.filters[0]["values"]=["All banks"]+self.names
        self.banks.delete(0,"end")
        for name in self.names:
            self.banks.insert("end",name)
        self.filter()
        if focus and self.tree.exists(focus):
            self.tree.selection_set(focus)
            self.tree.see(focus)
        elif self.tree.get_children():
            self.tree.selection_set(self.tree.get_children()[0])

    def filter(self,*args):
        self.tree.delete(*self.tree.get_children())
        bank,tier,state=[b.current() for b in self.filters]
        text=self.search.get().casefold().strip()
        for key,q in self.cards.items():
            if (bank and self.names[bank-1] not in q["banks"] or tier and tier!=1+q["difficulty"]
                    or state and state!=1+q["review"] or text and text not in lib.dump(q).casefold()):
                continue
            self.tree.insert("","end",iid=key,values=(lib.TIERS[q["difficulty"]],q["prompt"]),
                             tags=("approved" if q["review"] else "draft",))
        self.count.config(text=f"{len(self.tree.get_children())} of {len(self.cards)} questions")

    def new(self):
        self.tree.selection_remove(*self.tree.selection())
        self.show(dict(id="iw."+uuid.uuid4().hex,prompt="",scriptureReference="",translation="KJV",
                       explanation="",difficulty=0,format=0,choices=[],wordOrder=[],review=0,
                       banks=[],ticket=0,correctAnswerId=""))

    def select(self,event):
        selected=self.tree.selection()
        if selected:
            self.show(self.cards[selected[0]])

    def show(self,q):
        self.current=q
        self.ident.config(text=("Approved" if q["review"] else "Draft")+"    "+q["id"])
        self.approve.config(state="normal" if not q["review"] and q["ticket"] else "disabled")
        self.tier.current(q["difficulty"])
        self.kind.current(q["format"])
        for entry,value in [(self.reference,q["scriptureReference"]),(self.translation,q["translation"])]:
            entry.delete(0,"end")
            entry.insert(0,value)
        for box,key in [(self.prompt,"prompt"),(self.explanation,"explanation")]:
            box.delete("1.0","end")
            box.insert("1.0",q[key])
            box.edit_reset()
        self.correct.set(-1)
        for i,(answer,order) in enumerate(self.choices):
            answer.delete(0,"end")
            order.delete(0,"end")
            if i<len(q["choices"]):
                a=q["choices"][i]
                answer.insert(0,a["text"])
                if a["id"]==q["correctAnswerId"]:
                    self.correct.set(i)
                if a["id"] in q["wordOrder"]:
                    order.insert(0,str(q["wordOrder"].index(a["id"])+1))
        self.banks.selection_clear(0,"end")
        for name in q["banks"]:
            self.banks.selection_set(self.names.index(name))
        if q["banks"]:
            self.banks.see(self.names.index(q["banks"][0]))

    def collect(self):
        q=dict(self.current,difficulty=self.tier.current(),format=self.kind.current(),
               prompt=self.prompt.get("1.0","end-1c"),explanation=self.explanation.get("1.0","end-1c"),
               scriptureReference=self.reference.get(),translation=self.translation.get(),
               banks=[self.names[i] for i in self.banks.curselection()],choices=[],correctAnswerId="")
        words={}
        for i,(answer,order) in enumerate(self.choices):
            if not answer.get().strip():
                continue
            old=self.current["choices"]
            aid=old[i]["id"] if i<len(old) else "choice-"+str(i+1)
            q["choices"].append(dict(id=aid,text=answer.get()))
            if q["format"] in (2,3) and order.get():
                n=int(order.get())
                lib.check(n not in words,"Each slot needs a distinct position.")
                words[n]=aid
            if q["format"] not in (2,3) and self.correct.get()==i:
                q["correctAnswerId"]=aid
        lib.check(sorted(words)==list(range(1,len(words)+1)),"Ordering positions must start at 1 and be consecutive.")
        q["wordOrder"]=[words[i] for i in sorted(words)]
        return q

    def submit(self,approve):
        try:
            q=self.collect()
            with self.db:
                save(self.db.cursor(),q,approve)
            for box in self.filters:
                box.current(0)
            self.search.set("")
            self.reload(q["id"])
            self.show(self.cards[q["id"]])
        except Exception as e:
            messagebox.showerror("Unable to save",str(e))

    def export(self):
        try:
            with self.db:
                data=lib.read(self.db.cursor())
            lib.validate(data)
            lib.comparisons(data)
            with self.db:
                lib.stage(self.db.cursor(),data)
            messagebox.showinfo("Export complete",f"{len(data['cards'])} approved cards\n{lib.WORK}\nUnity menu: Invisible Wars > Question library > Apply approved SQL export")
        except Exception as e:
            messagebox.showerror("Export blocked",str(e))


def start():
    root=tk.Tk()
    root.withdraw()
    pwd=simpledialog.askstring("Invisible Wars","Local SQL password for iwars",show="*",parent=root)
    if not pwd:
        root.destroy()
        return
    try:
        with lib.closing(lib.connect(pwd)) as db:
            Manager(root,db)
            root.deiconify()
            root.mainloop()
    except Exception as e:
        messagebox.showerror("Question library",str(e))
        root.destroy()

