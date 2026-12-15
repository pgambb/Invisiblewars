using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace InvisibleWars
{
    // A playable route study before the campaign scene and its saves adopt the new map.
    public sealed class GenesisRoutePreview : MonoBehaviour
    {
        private sealed class Stop
        {
            internal readonly string Name;
            internal readonly Vector2 Point;
            internal readonly Dictionary<Stop, int> Roads = new();
            internal Stop(string name, Vector2 point) { Name = name; Point = point; }
        }

        private readonly List<Stop> stops = new();
        private readonly HashSet<Stop> visited = new();
        private Stop hero, previous, inn, spring, end;
        private readonly List<Stop> mainSites = new();
        private readonly List<Stop> spurSites = new();
        private readonly Dictionary<Stop, int> prizes = new();
        private Stop trapped;
        private BibleQuestion trapQuestion;
        private BibleQuestion[] questions;
        private AnswerChoice[] trapChoices;
        private void SetTrapQuestion(BibleQuestion question)
        {
            trapQuestion = question;
            if (question == null) { trapChoices = null; return; }
            int seed = 17;
            foreach (char letter in question.Id) seed = unchecked(seed*31+letter);
            var random = new System.Random(seed);
            trapChoices = question.Choices.OrderBy(choice => random.Next()).ToArray();
        }
        private int hp;
        private const string SaveKey = "GenesisRouteStudy.Chests.v1";

        [Serializable]
        private class Snapshot
        {
            public int hero, previous, remaining, minutes, silver, hp, trapped;
            public int[] seen, sites, amounts;
            public bool choosing, offer;
            public string question, message;
        }
        private int Index(Stop s) => stops.IndexOf(s);
        private Stop At(int i) => i >= 0 && i < stops.Count ? stops[i] : null;

        private void Save()
        {
            var sites = prizes.Keys.ToArray();
            var save = new Snapshot { hero = Index(hero), previous = Index(previous), remaining = remaining,
                minutes = minutes, silver = silver, hp = hp, trapped = Index(trapped),
                seen = visited.Select(Index).ToArray(), sites = sites.Select(Index).ToArray(),
                amounts = sites.Select(site => prizes[site]).ToArray(), choosing = choosing, offer = offer,
                question = trapQuestion?.Id, message = message };
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(save));
            PlayerPrefs.Save();
        }

        private bool Resume()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) return false;
            var data = JsonUtility.FromJson<Snapshot>(PlayerPrefs.GetString(SaveKey));
            if (data == null || At(data.hero) == null || data.seen == null || data.sites == null ||
                data.amounts == null || data.sites.Length != data.amounts.Length ||
                data.sites.Concat(data.seen).Any(i => At(i) == null)) return false;
            hero = At(data.hero); previous = At(data.previous); remaining = data.remaining;
            silver = data.silver; hp = data.hp; minutes = data.minutes; trapped = At(data.trapped);
            choosing = data.choosing; offer = data.offer; message = data.message;
            for (int i = 0; i < data.sites.Length; i++) prizes[At(data.sites[i])] = data.amounts[i];
            foreach (int i in data.seen) visited.Add(At(i));
            SetTrapQuestion(questions.FirstOrDefault(q => q.Id == data.question));
            cameraPoint = hero.Point;
            return true;
        }

        private void Discover()
        {
            int hour = minutes / 60 % 24;
            float sight = hour < 6 || hour >= 20 ? 3.5f : 5.5f;
            int count = visited.Count;
            foreach (var stop in stops)
                if (Vector2.Distance(hero.Point, stop.Point) < sight) visited.Add(stop);
            if (visited.Count != count) RefreshFog();
        }

        private void SearchChest()
        {
            if (!offer || !prizes.ContainsKey(hero)) return;
            if (hero == trapped && trapQuestion == null)
            {
                SetTrapQuestion(questions[UnityEngine.Random.Range(0, questions.Length)]);
                message = "Disarm the trap";
                Save();
                return;
            }
            if (trapQuestion == null) CollectChest(false);
        }

        private void CollectChest(bool missed)
        {
            if (!prizes.TryGetValue(hero, out int reward)) return;
            if (missed) hp--;
            silver += reward;
            prizes.Remove(hero);
            if (hero == trapped) trapped = null;
            trapQuestion = null; offer = false;
            message = (missed ? "The wire snapped. Lost 1 HP. " : "") + $"Found {reward} silver.";
            Save();
        }
        private int remaining, minutes, silver;
        private bool choosing, offer, confirmRestart;
        private Texture2D landscape, fog;
        // Bounds include the spring in the south and the ridge in the north.
        private const int West = -10, South = -20, WorldWidth = 60, WorldHeight = 36;
        private void PaintLandscape()
        {
            const int density = 12;
            int width = WorldWidth*density, height = WorldHeight*density;
            landscape = new Texture2D(width,height,TextureFormat.RGB24,false);
            var pixels = new Color32[width*height];
            Color meadow = new Color(.53f,.53f,.30f), pine = new Color(.16f,.32f,.20f);
            Color ridge = new Color(.61f,.49f,.32f), water = new Color(.23f,.47f,.51f);
            for (int y=0; y<height; y++)
                for (int x=0; x<width; x++)
                {
                    float east = West+x/(float)density, north = South+y/(float)density;
                    float hill = Mathf.PerlinNoise(east*.14f+14,north*.19f+15);
                    float leaves = Mathf.PerlinNoise(east*2.1f+65,north*2.1f+18);
                    Color color = Color.Lerp(meadow, ridge, Mathf.SmoothStep(0,1,(north+1)/7));
                    float trees = Mathf.Clamp01((-north+hill*5)/5);
                    color = Color.Lerp(color, pine, trees*(.35f+.65f*leaves));
                    float bank = Mathf.Abs(east-(30+2*Mathf.Sin(north*.34f)));
                    color = Color.Lerp(water, color, Mathf.SmoothStep(0,1,(bank-.35f)/.4f));
                    pixels[y*width+x]=color*(.75f+.25f*hill+.12f*leaves);
                }
            landscape.SetPixels32(pixels); landscape.Apply(false,true);
            fog = new Texture2D(WorldWidth*3,WorldHeight*3,TextureFormat.RGBA32,false);
            fog.wrapMode=TextureWrapMode.Clamp;
        }
        private void RefreshFog()
        {
            var pixels=new Color32[fog.width*fog.height];
            for(int y=0;y<fog.height;y++)
                for(int x=0;x<fog.width;x++)
                {
                    var point=new Vector2(West+x/3f,South+y/3f);
                    float distance=1000;
                    foreach(var stop in visited) distance=Mathf.Min(distance,(stop.Point-point).sqrMagnitude);
                    byte alpha=(byte)(245*Mathf.SmoothStep(0,1,(Mathf.Sqrt(distance)-1.3f)/2.0f));
                    pixels[y*fog.width+x]=new Color32(17,24,28,alpha);
                }
            fog.SetPixels32(pixels); fog.Apply();
        }
        private void OnDestroy()
        {
            if(landscape!=null) Destroy(landscape);
            if(fog!=null) Destroy(fog);
        }
        private float nextStep;
        private string message;
        private Vector2 cameraPoint;
        private Stop Add(string name, float x, float y)
        {
            var stop = new Stop(name, new Vector2(x,y));
            stops.Add(stop);
            return stop;
        }

        private void Road(Stop from, Stop to, int steps, int cost, float bend)
        {
            var previousStop = from;
            var offset = Vector2.Perpendicular((to.Point - from.Point).normalized);
            for (int i = 1; i <= steps; i++)
            {
                float f = (float)i / steps;
                var point = Vector2.Lerp(from.Point, to.Point, f) + offset * (Mathf.Sin(Mathf.PI*f)*bend);
                var stop = i == steps ? to : Add("", point.x, point.y);
                previousStop.Roads.Add(stop, cost);
                stop.Roads.Add(previousStop, cost);
                previousStop = stop;
            }
        }

        private void Awake()
        {
            var start = Add("Eden foothills",0,0);
            var fork = Add("Two Pines",8,0);
            inn = Add("Ridge Inn",19,5);
            var woods = Add("Woodland fork",16,-5);
            var oak = Add("Hollow oak",23,-6);
            spring = Add("Spring clearing",15,-12);
            var join = Add("Creek bridge",30,0);
            end = Add("Angel's ridge",40,2);
            int first = stops.Count;
            Road(start,fork,5,15,1);
            mainSites.AddRange(stops.Skip(first));
            Road(fork,inn,5,30,1);
            Road(inn,join,5,15,2);
            Road(fork,woods,6,30,-1);
            Road(woods,oak,4,30,-1);
            Road(oak,join,5,30,-2);
            first = stops.Count;
            Road(woods,spring,4,45,-1);
            spurSites.AddRange(stops.Skip(first));
            first = stops.Count;
            Road(join,end,6,30,1);
            mainSites.AddRange(stops.Skip(first));
            questions = Resources.Load<BibleQuestionBank>(BibleQuestionBank.PrototypeResourceName)
                .GetReviewedQuestions().Where(q => q.Format == QuestionFormat.MultipleChoice &&
                    q.Difficulty == QuestionDifficulty.Easy && q.Choices.Count == 4).ToArray();
            PaintLandscape();
            if (!Resume()) Begin(); else RefreshFog();
        }

        private void Begin()
        {
            hero = stops[0]; previous = null; remaining = 0; minutes = 13*60; silver = 8;
            choosing = offer = false;
            hp = 12; trapQuestion = null; prizes.Clear();
            var main = mainSites[UnityEngine.Random.Range(0, mainSites.Count)];
            var spur = spurSites[UnityEngine.Random.Range(0, spurSites.Count)];
            prizes[main] = UnityEngine.Random.Range(2, 5);
            prizes[spur] = UnityEngine.Random.Range(3, 7);
            trapped = UnityEngine.Random.value < .25f ? (UnityEngine.Random.value < .5f ? main : spur) : null;
            visited.Clear(); visited.Add(hero); cameraPoint = hero.Point;
            message = "Follow the road to the angel's ridge.";
            Discover(); Save();
        }

        private void Update()
        {
            cameraPoint = Vector2.Lerp(cameraPoint,hero.Point,1-Mathf.Exp(-8*Time.unscaledDeltaTime));
            if (confirmRestart || hero == end || remaining == 0 || choosing || offer || Time.unscaledTime < nextStep) return;
            var exits = hero.Roads.Keys.Where(s=>s != previous).ToArray();
            if (exits.Length == 1) Move(exits[0]);
            else if (exits.Length == 0) Move(previous);
            else { choosing = true; Save(); }
        }

        private void Move(Stop next)
        {
            minutes += hero.Roads[next]; previous = hero; hero = next; visited.Add(hero);
            remaining--; choosing = false; nextStep = Time.unscaledTime + .35f;
            offer = hero == inn || prizes.ContainsKey(hero) || hero == spring;
            if (prizes.ContainsKey(hero)) message = hero == trapped ? "A thin wire runs under the chest latch." : "A chest rests beside the road.";
            if (hero == end) { remaining = 0; message = "You reached the angel's ridge."; }
            Discover(); Save();
        }

        private string RoadName(Stop next)
        {
            Vector2 d = next.Point - hero.Point;
            string[] bearings = { "East","Northeast","North","Northwest","West","Southwest","South","Southeast" };
            int octant = Mathf.RoundToInt(Mathf.Atan2(d.y,d.x) * 4 / Mathf.PI);
            string bearing = bearings[(octant+8)%8];
            return bearing + (next == previous ? " (backtrack)" : "") + "  " + hero.Roads[next]+" min";
        }

        private static string Clock(int time) => $"{time/60%24:00}:{time%60:00}";
        private static void RectFill(Rect rect, Color color)
        {
            GUI.color=color; GUI.DrawTexture(rect,Texture2D.whiteTexture); GUI.color=Color.white;
        }

        private void OnGUI()
        {
            float scale = Mathf.Min(Screen.width/1100f,Screen.height/650f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1100*scale)/2,(Screen.height-650*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            int hour=minutes/60%24;
            bool night=hour<6 || hour>=20;
            string light=night?"Night":hour>=18?"Dusk":hour<8?"Dawn":"Day";
            RectFill(new Rect(0,0,1100,650),night?new Color(.06f,.09f,.15f):hour>=18?new Color(.24f,.18f,.16f):new Color(.16f,.23f,.18f));
            Vector2 Project(Stop s) => new Vector2(550,284)+Vector2.Scale(s.Point-cameraPoint,new Vector2(75,-52));
            Vector2 corner = new Vector2(550+(West-cameraPoint.x)*75,284-(South+WorldHeight-cameraPoint.y)*52);
            var worldRect = new Rect(corner.x,corner.y,WorldWidth*75,WorldHeight*52);
            GUI.color = night ? new Color(.42f,.49f,.66f) : hour>=18 ? new Color(1f,.71f,.52f) : Color.white;
            GUI.DrawTexture(worldRect,landscape); GUI.color=Color.white; GUI.DrawTexture(worldRect,fog);
            bool Visible(Stop s) => visited.Contains(s);
            foreach(var s in stops.Where(Visible))
            {
                var pos=Project(s);
                foreach(var n in s.Roads.Keys.Where(Visible))
                {
                    if(stops.IndexOf(n)<=stops.IndexOf(s))continue;
                    var dst=Project(n); var matrix=GUI.matrix;
                    GUIUtility.RotateAroundPivot(Vector2.SignedAngle(Vector2.right,dst-pos),pos);
                    RectFill(new Rect(pos.x,pos.y-2,(dst-pos).magnitude,4),new Color(.63f,.52f,.34f)); GUI.matrix=matrix;
                }
            }
            foreach(var s in stops.Where(Visible))
            {
                var pos=Project(s);
                RectFill(new Rect(pos.x-5,pos.y-5,10,10),s==hero?Color.yellow:visited.Contains(s)?Color.white:Color.gray);
                if(prizes.ContainsKey(s))
                {
                    RectFill(new Rect(pos.x-12,pos.y-23,24,16),new Color(.46f,.25f,.09f));
                    RectFill(new Rect(pos.x-12,pos.y-18,24,3),new Color(.93f,.69f,.27f));
                    RectFill(new Rect(pos.x-2,pos.y-19,4,7),Color.yellow);
                }
                if(s.Name.Length>0) GUI.Label(new Rect(pos.x+8,pos.y-22,160,28),s.Name);
            }
            GUILayout.BeginArea(new Rect(18,12,1064,38),GUI.skin.box);
            GUILayout.Label($"Genesis route study     Day {minutes/1440+1}   {Clock(minutes)}   {light}       Silver {silver}       HP {hp}/12       Steps left {remaining}");
            GUILayout.EndArea();
            if (GUI.Button(new Rect(937,15,136,28),"New route")) confirmRestart=true;
            if (confirmRestart)
            {
                GUILayout.BeginArea(new Rect(350,240,400,130),GUI.skin.box);
                GUILayout.Label("Start a new route and replace this preview journey?");
                if (GUILayout.Button("Start new route")) {confirmRestart=false; Begin();}
                if (GUILayout.Button("Resume journey")) confirmRestart=false;
                GUILayout.EndArea();
                return;
            }
            if (trapQuestion != null)
            {
                GUILayout.BeginArea(new Rect(180,360,740,270),GUI.skin.box);
                GUILayout.Label("Disarm the trap");
                GUILayout.Label(trapQuestion.Prompt);
                foreach (var choice in trapChoices)
                    if (GUILayout.Button(choice.Text)) { CollectChest(choice.Id != trapQuestion.CorrectAnswerId); break; }
                GUILayout.EndArea();
                return;
            }
            GUILayout.BeginArea(new Rect(18,530,1064,110),GUI.skin.box);
            GUILayout.Label(message);
            GUILayout.BeginHorizontal();
            if(hero==end)
            {
                if(GUILayout.Button("Travel again")) Begin();
            }
            else if(offer)
            {
                if(hero==inn || hero==spring)
                {
                    bool paid=hero==inn;
                    GUI.enabled=!paid || silver>=4;
                    if(GUILayout.Button((paid?"Stay at the inn (4 silver)":"Camp at the spring")+"  ·  Wake "+Clock(minutes+480)))
                    {if(paid)silver-=4;minutes+=480;remaining=0;offer=false;message="You wake rested."; Discover(); Save();}
                    GUI.enabled=true;
                }
                else if(GUILayout.Button("Search chest"))
                {SearchChest();}
                if(GUILayout.Button("Keep walking")){offer=false;message="You continue along the road."; Save();}
            }
            else if(remaining==0)
            {
                if(GUILayout.Button("Roll d6"))
                {remaining=UnityEngine.Random.Range(1,7);choosing=hero.Roads.Count>1;nextStep=Time.unscaledTime+.35f;message="Rolled "+remaining+"."; Save();}
                if(GUILayout.Button("Rest 4 hours  ·  Wake "+Clock(minutes+240))){minutes+=240;message="Four hours pass."; Discover(); Save();}
            }
            else if(choosing)
            {
                foreach(var n in hero.Roads.Keys)
                    if(GUILayout.Button(RoadName(n))){Move(n);break;}
            }
            GUILayout.EndHorizontal(); GUILayout.EndArea();
        }
    }
}
