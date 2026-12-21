using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;

namespace InvisibleWars.Editor
{
    public static partial class CombatVisualReview
    {
        const string InventoryKey="InvisibleWars.InventoryReview";
        public static void Inventory()
        {
            SessionState.SetBool(InventoryKey,true);
            Run();
        }

        static void ReviewInventory(BoardPrototypeController c)
        {
            if(!prepared)
            {
                Hide(Get(c,"occupationBackdrop"));
                Call(c,"RestoreBoardRenderers");
                ((GameObject)Get(c,"boardPanel")).SetActive(true);
                prepared=true;
                ready=EditorApplication.timeSinceStartup+1;
                return;
            }
            if(EditorApplication.timeSinceStartup<ready)return;
            SessionState.EraseBool(InventoryKey);
            void Check(bool ok,string what){if(!ok)throw new Exception("Inventory: "+what);}
            Button Btn(string name)=>(Button)Get(c,name);
            Button Slot(int i)=>(Button)Get(Call(c,"Cell",i),"button");
            object Gear()=>Get(c,"gear");
            object Storage()=>Get(Gear(),"Storage");
            int Wear()=>(int)Get(Storage(),"armorWear");
            var data=new PointerEventData(EventSystem.current);
            Vector2 Center(RectTransform r)=>RectTransformUtility.WorldToScreenPoint(null,r.TransformPoint(r.rect.center));
            void Shots(string key)
            {
                foreach(int w in new[]{1280,1920})
                {
                    Capture(c,key,w,w*9/16);
                    foreach(var t in ((GameObject)Get(c,"characterWindow")).GetComponentsInChildren<TMPro.TMP_Text>())
                        if(t.isTextOverflowing)throw new Exception("Overflow: "+t.text);
                }
            }
            void Drag(int i,RectTransform target,bool capture=false)
            {
                Canvas.ForceUpdateCanvases();
                data.position=Center((RectTransform)Slot(i).transform);
                Slot(i).GetComponent<IBeginDragHandler>().OnBeginDrag(data);
                data.position=target ? Center(target) : -Vector2.one*200;
                Slot(i).GetComponent<IDragHandler>().OnDrag(data);
                if(capture)Shots("equipment-drag");
                Slot(i).GetComponent<IEndDragHandler>().OnEndDrag(data);
            }
            void Drop(int i,int dest)=>Drag(i,(RectTransform)Slot(dest).transform);
            var tabs=(Button[])Get(c,"characterTabs");
            foreach(var hero in new[]{HeroOccupation.ProdigalSon,HeroOccupation.Archaeologist,HeroOccupation.FutureWarrior,HeroOccupation.Minister,HeroOccupation.BibleScholar})
            {
                Set(c,"occupation",hero);
                Set(c,"warriorHealth",Get(c,"HeroMaxHealth"));
                Set(c,"warriorFaith",Get(c,"BoardMaxFaith"));
                Set(c,"gear",JsonUtility.FromJson("{}",Gear().GetType()));
                Set(c,"gear",Call(Gear(),"WithStorage",JsonUtility.FromJson(
                    "{\"armorWear\":4,\"carrying\":true,\"parcel\":{\"weapon\":true,\"rank\":1},\"extra\":[{\"occupied\":true,\"piece\":{\"rank\":2,\"wear\":3,\"resistance\":1}}]}",Storage().GetType())));
                Call(c,"ShowPouch");
                Btn("statsTab").onClick.Invoke();
                Check(!((RectTransform)Get(c,"pouchWindow")).gameObject.activeSelf,"Pouch hidden");
                if(hero==HeroOccupation.ProdigalSon)Capture(c,"inventory-character",1280,720);
                tabs[2].onClick.Invoke();
                tabs[1].onClick.Invoke();
                Check(!((GameObject)Get(c,"characterWindow")).activeSelf,"Sheet hidden");
                if(hero==HeroOccupation.ProdigalSon)Capture(c,"inventory-pouch",1280,720);
                Btn("equipmentTab").onClick.Invoke();
                Slot(0).onClick.Invoke();
                bool first=hero==HeroOccupation.ProdigalSon;
                if(first)Shots("equipment");
                else Shots("equipment-"+hero);
                var actor=((RawImage)Get(Get(c,"gearPreview"),"Actor"));
                var initial=actor.texture;
                var preview=Get(c,"gearPreview");
                Call(Get(preview,"loop"),"Tick",actor,initial,.3f,false);
                Call(Get(preview,"loop"),"Tick",actor,initial,.1f,false);
                Check(initial!=actor.texture,"animated preview");
                Check(((RawImage)Get(Get(c,"gearPreview"),"Actor")).texture,"guard");
                Slot(1).onClick.Invoke();
                if(first)Shots("equipment-armor");
                Drop(1,-1); Drag(1,null);
                Check(Wear()==4,"invalid / cancelled");
                Drop(1,-2);
                Check(Wear()==3 && (int)Get(Gear(),"Armor")==2,"armor drop");
                Drop(1,-2);
                Check(Wear()==4,"swapped armor");
                Drag(0,(RectTransform)Get(c,"heroDrop"),first);
                Check((int)Get(Gear(),"Weapon")==1,"hero equip");
                Drop(-1,7);
                Check((int)Get(Gear(),"Weapon")==0,"unequip");
                Drop(7,5);
                Slot(5).onClick.Invoke();
                Btn("gearAction").onClick.Invoke();
                Check((int)Get(Gear(),"Weapon")==1 && Call(Storage(),"At",5)==null,"button equip");
                Slot(1).onClick.Invoke(); Btn("gearAction").onClick.Invoke();
                Check(Wear()==3,"button armor");
                var battle=new TriviaBattle(false,10,10,1,hero,1,FearSpecial.None);
                Set(c,"battle",battle);
                Call(c,"ApplyBattleGear");
                Check((int)Get(battle,"WeaponUpgrade")==1 && (int)Get(battle,"ArmorUpgrade")==2 &&
                    Get(battle,"Resistance").ToString()=="Burn" && (int)Get(battle,"ParryWeaponDamage")==3,"combat stats");
                Call(c,"RefreshCharacter");
                Check(!Btn("gearAction").interactable,"battle lock");
                Drop(1,-2);
                Check(Wear()==3,"battle drag lock");
                Set(c,"battle",null);
                Call(c,"RefreshCharacter");
                if(first)
                {
                    Shots("equipment-worn");
                    string id=Guid.NewGuid().ToString("N");
                    Set(c,"saveId",id);Set(c,"saveName","Inventory review");
                    var store=Get(c,"SaveStore");
                    Check(Path.GetFullPath((string)Get(store,"directory")).StartsWith(Folder),"isolated folder");
                    Call(c,"WriteBoardCheckpoint",false);
                    var saves=(System.Collections.IList)Call(store,"List",false);
                    bool found=false;
                    foreach(var save in saves)
                    {
                        if((string)Get(save,"id")!=id)continue;
                        Check((int)Get(save,"weaponUpgrade")==1 && (int)Get(save,"armorUpgrade")==2 &&
                            JsonUtility.ToJson(Get(save,"gearStorage"))==JsonUtility.ToJson(Storage()),"saved gear");
                        found=true;
                    }
                    Check(found,"checkpoint reload");
                    Call(store,"Delete",id);
                    Set(c,"saveId",null);
                }
                Btn("gearAction").onClick.Invoke();
                Check((int)Get(Gear(),"Armor")==0,"button remove");
                var full=Storage();
                for(int i=0;i<8;i++) Call(full,"Put",i,Call(Gear(),"Worn",false));
                Set(c,"gear",Call(Gear(),"WithStorage",full));
                Call(c,"RefreshCharacter");
                Slot(-1).onClick.Invoke();
                Check(!Btn("gearAction").interactable,"full inventory");
                Drop(-1,2);
                Check((int)Get(Gear(),"Weapon")==1,"full drop blocked");
                Btn("characterBack").onClick.Invoke();
                Check(!((GameObject)Get(c,"pouchPanel")).activeSelf,"closed");
                if(first)
                {
                    Call(c,"OpenExitMenu");
                    Btn("characterButton").onClick.Invoke();
                    tabs[2].onClick.Invoke();
                    Check(((RectTransform)Get(c,"gearPage")).gameObject.activeInHierarchy,"main menu entry");
                    tabs[1].onClick.Invoke();
                    Check(((RectTransform)Get(c,"pouchWindow")).gameObject.activeInHierarchy &&
                        !((GameObject)Get(c,"exitMenu")).activeSelf,"main menu to Pouch");
                    Btn("pouchBackButton").onClick.Invoke();
                }
                Debug.Log("PASS equipment "+hero);
            }
            SessionState.EraseBool(Key);
            EditorApplication.Exit(0);
        }
    }
}
