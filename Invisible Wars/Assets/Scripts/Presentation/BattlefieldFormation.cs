using System;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public static class BattlefieldFormation
    {
        public const int Capacity = 4;
        // Ground point and relative height, back to front. Mirror across the centre line.
        private static readonly Vector3[][] Rows = {
            new[]{new Vector3(.77f,.502f,1)},
            new[]{new Vector3(.83f,.61f,.84f),new Vector3(.675f,.447f,1)},
            new[]{new Vector3(.734f,.651f,.8f),new Vector3(.60f,.456f,1),new Vector3(.862f,.456f,1)},
            new[]{new Vector3(.69f,.654f,.8f),new Vector3(.884f,.60f,.84f),
                  new Vector3(.594f,.496f,.96f),new Vector3(.798f,.479f,1)}
        };
        public static Vector3 Slot(bool allies,int count,int index)
        {
            if(count<1 || count>Capacity || index<0 || index>=count) throw new ArgumentOutOfRangeException();
            var point=Rows[count-1][index];
            if(allies) point.x=1-point.x;
            return point;
        }
        public static float Scale(float y) => Mathf.Lerp(1,.8f,Mathf.InverseLerp(.445f,.65f,y));
    }

    public sealed partial class BattleStage
    {
        private readonly RawImage[] planes=new RawImage[4];
        private Texture2D contactShade;
        private RawImage playerShade, foeShade, supportShade;
        private float breeze, fieldIdolStrength, fieldIdolDrift;
        internal void SetIdolAtmosphere(float strength,float drift)
        {
            fieldIdolStrength=Mathf.Clamp01(strength);fieldIdolDrift=drift;
            foreach(var layer in planes)if(layer){
                layer.material.SetFloat("_IdolStrength",fieldIdolStrength);
                layer.material.SetFloat("_IdolDrift",fieldIdolDrift);
            }
        }

        private bool depthField;
        internal bool HasDepth => depthField;

        private static RawImage Illustration(Transform parent,string title,Texture art)
        {
            var img=new GameObject(title,typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            img.transform.SetParent(parent,false);
            img.raycastTarget=false;
            img.texture=art;
            RpgUi.Place(img.rectTransform,0,0,1,1);
            return img;
        }
        private void MakeField()
        {
            var shader=Resources.Load<Shader>("FieldDepth");
            string[] layers={"Sky and mountains","Tree line","Ground","Foreground"};
            for(int i=0;i<4;i++)
            {
                var layer=planes[i]=Illustration(i==3?cards.transform:backing.transform,layers[i],null);
                layer.material=new Material(shader);
                layer.material.SetFloat("_Band",i);
            }
            contactShade=new Texture2D(96,32,TextureFormat.RGBA32,false);
            for(int y=0;y<32;y++) for(int x=0;x<96;x++)
            {
                float r=new Vector2((x-47.5f)/47.5f,(y-15.5f)/15.5f).magnitude;
                contactShade.SetPixel(x,y,new Color(.09f,.055f,.08f,1-Mathf.SmoothStep(0,1,r)));
            }
            contactShade.Apply(false,true);
            playerShade=Shadow("Hero shadow");foeShade=Shadow("Enemy shadow");supportShade=Shadow("Ally shadow");
        }
        internal RawImage AngelShadow()=>Shadow("Angel shadow");
        private RawImage Shadow(string title)
        {
            var shade=Illustration(cards.transform,title,contactShade);
            shade.transform.SetAsFirstSibling();
            return shade;
        }
        internal void SetField(BoardChapter chapter,bool night)
        {
            var plate=Resources.Load<Texture2D>("Battlefields/"+chapter);
            if(!plate) return;
            if(!planes[0]) MakeField();
            depthField=true;

            // Sun positions in the source artwork (bottom-origin UV); radius is in image-height units.
            // Other backdrops have no exposed sun disc, or already contain a painted moon.
            Vector4 moon=chapter switch {
                BoardChapter.Abraham=>new(.596f,.862f,.047f,(float)plate.width/plate.height),
                BoardChapter.Moses=>new(.593f,.851f,.019f,(float)plate.width/plate.height),
                BoardChapter.Wilderness=>new(.298f,.917f,.033f,(float)plate.width/plate.height),
                _=>Vector4.zero
            };
            background.enabled=false;
            foreach(var layer in planes)
            {
                layer.enabled=true;
                layer.texture=plate;
                layer.material.SetFloat("_Night",night?1:0);
                layer.material.SetVector("_Moon",moon);
                layer.material.SetFloat("_Rain",chapter==BoardChapter.Noah?1:0);
            }

            SetIdolAtmosphere(fieldIdolStrength,fieldIdolDrift);
            PlaceFighter(heroCardArt.rectTransform,true);
            PlaceFighter(enemyCardArt.rectTransform,false);
            RefreshField();
        }
        internal void SetWatchPressure(Vector2 origin,float distance,float strength,float impulse)
        {
            var wave=new Vector4(origin.x,origin.y,distance,strength);
            foreach(var layer in planes)
            {
                if(!layer)continue;
                layer.material.SetVector("_WatchPressure",wave);
                layer.material.SetFloat("_WatchImpulse",impulse);
            }
        }
        internal void SetBurdenPressure(Vector2 origin,float distance,float strength)
        {
            var wave=new Vector4(origin.x,origin.y,distance,strength);
            foreach(var layer in planes)if(layer)layer.material.SetVector("_BurdenPressure",wave);
        }
        private void PlaceFighter(RectTransform card,bool player)
        {
            Vector3 point=BattlefieldFormation.Slot(player,1,0);
            float center=point.y+(player?.099f:celestialIdle!=null?.167f:.104f);
            RpgUi.Place(card,point.x-.169f,center-.312f,point.x+.169f,center+.214f);
        }
        private GameObject ranks;
        internal bool Previewing => ranks && ranks.activeSelf;
        private void PreviewRanks(int count)
        {
            if(count<1 || count>BattlefieldFormation.Capacity)throw new ArgumentOutOfRangeException(nameof(count));
            ranks=new GameObject("Formation preview",typeof(RectTransform));
            ranks.transform.SetParent(cards.transform,false);
            RpgUi.Place((RectTransform)ranks.transform,0,0,1,1);
            heroCardArt.gameObject.SetActive(false);
            enemyCardArt.gameObject.SetActive(false);
            string[] friends={"LeatherBibleGuard_00","OakStaffGuard_00","KnightBladeGuard_00","LinenWrapGuard_00"};
            string[] foes={"BoardProphet","BoardBowman","BoardWarrior","BoardThug"};
            for(int i=0;i<count;i++) for(int side=0;side<2;side++)
            {
                bool left=side==0;
                var point=BattlefieldFormation.Slot(left,count,i);
                var shade=Illustration(ranks.transform,"Ground contact",contactShade);
                RpgUi.Place(shade.rectTransform,point.x-.073f,point.y-.021f,point.x+.073f,point.y+.024f);
                var texture=PrototypeArt.ReadTexture(left?friends[i]:foes[i]);
                if(!texture) throw new InvalidOperationException("Missing formation art "+i);
                float r=.159f*point.z;
                var sprite=CreateImage("Slot "+(i+1),ranks.transform,new Vector2(point.x-r,point.y-.4f*r),
                    new Vector2(point.x+r,point.y+1.6f*r),AspectRatioFitter.AspectMode.FitInParent);
                SetTexture(sprite,texture);
                if(left)sprite.uvRect=new Rect(1,0,-1,1);
            }
        }

        private void ClearField()
        {
            if(!depthField)return;
            if(ranks)
            {
                ranks.SetActive(false);
                Destroy(ranks);
                // Tactical formations hide these objects, while Ground only toggles the renderer.
                foreach(var shade in new[]{playerShade,foeShade,supportShade})
                    if(shade)shade.gameObject.SetActive(true);
                heroCardArt.gameObject.SetActive(true);
                enemyCardArt.gameObject.SetActive(true);
            }

            depthField=false;
            enemy.material=null;
            if(blessing && hero.material==blessing)hero.material=null;
            foreach(var img in planes)img.enabled=false;
            playerShade.enabled=foeShade.enabled=supportShade.enabled=false;
            background.enabled=true;
            RpgUi.Place(heroCardArt.rectTransform,HeroCardMin.x,HeroCardMin.y,HeroCardMax.x,HeroCardMax.y);
            RpgUi.Place(enemyCardArt.rectTransform,EnemyCardMin.x,EnemyCardMin.y,EnemyCardMax.x,EnemyCardMax.y);
        }
        private void Ground(RawImage actor,RawImage shade,float sole,float hover)
        {
            shade.enabled=actor.isActiveAndEnabled && actor.color.a>.02f;
            if(!shade.enabled) return;
            var field=(RectTransform)cards.transform;
            if(field.rect.height<1)return;
            Vector3 pos=field.InverseTransformPoint(actor.rectTransform.TransformPoint(
                new Vector3(0,-sole*actor.rectTransform.rect.height,0)));
            float h=field.rect.height;
            float w=h*(.276f+.11f*hover);
            shade.rectTransform.sizeDelta=new Vector2(w,h*.063f);
            shade.rectTransform.anchorMin=shade.rectTransform.anchorMax=Vector2.one*.5f;
            shade.rectTransform.localPosition=new Vector3(pos.x, pos.y-h*hover,0);
            shade.color=new Color(1,1,1,actor.color.a*(actor==ally||actor==enemy&&enemyIdentity==AngelicSpirit.Kind.Holy?.085f:Mathf.Clamp(.76f-hover*4,.23f,.76f)));
        }
        private void RefreshField()
        {
            if(!depthField || !cards.activeInHierarchy)return;
            if(!reducedElements && menuIsOpen?.Invoke()!=true) breeze+=Time.deltaTime;
            float lift=celestialIdle!=null?.040f:0;
            if(lift>0 && !striking && !warningActive && !charging)
            {
                float drift=reducedElements?0:.009f*Mathf.Sin(breeze*2);
                enemyFrame.anchoredPosition=new Vector2(enemyFrame.anchoredPosition.x,drift*((RectTransform)cards.transform).rect.height);
                lift+=drift;
            }
            PulseEquipment();
            Ground(hero,playerShade,heroOccupation==HeroOccupation.ProdigalSon?.33f:.286f,0);
            Ground(enemy,foeShade,celestialIdle!=null?.30f:.287f,lift);
            Ground(ally,supportShade,.27f,0);
            for(int i=0;i<4;i++)
            {
                planes[i].material.SetFloat("_Breeze",breeze);
                planes[i].material.SetFloat("_Offset",Mathf.Clamp(heroFrame.anchoredPosition.x+enemyFrame.anchoredPosition.x,-400,400)/400);
            }
        }
        private void DisposeField()
        {
            if(blessing)Destroy(blessing);
            if(corruption)Destroy(corruption);
            if(contactShade)Destroy(contactShade);
            foreach(var img in planes) if(img)Destroy(img.material);
        }
    }
}
