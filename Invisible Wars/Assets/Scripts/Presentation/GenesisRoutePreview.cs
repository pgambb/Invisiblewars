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
        private Stop hero, previous, inn, chest, spring, end;
        private int remaining, minutes, silver;
        private bool choosing, offer, chestOpened;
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
            chest = Add("Hollow oak",23,-6);
            spring = Add("Spring clearing",15,-12);
            var join = Add("Creek bridge",30,0);
            end = Add("Angel's ridge",40,2);
            Road(start,fork,5,15,1);
            Road(fork,inn,5,30,1);
            Road(inn,join,5,15,2);
            Road(fork,woods,6,30,-1);
            Road(woods,chest,4,30,-1);
            Road(chest,join,5,30,-2);
            Road(woods,spring,4,45,-1);
            Road(join,end,6,30,1);
            Begin();
        }

        private void Begin()
        {
            hero = stops[0]; previous = null; remaining = 0; minutes = 13*60; silver = 8;
            choosing = offer = chestOpened = false;
            visited.Clear(); visited.Add(hero); cameraPoint = hero.Point;
            message = "Follow the road to the angel's ridge.";
        }

        private void Update()
        {
            cameraPoint = Vector2.Lerp(cameraPoint,hero.Point,1-Mathf.Exp(-8*Time.unscaledDeltaTime));
            if (hero == end || remaining == 0 || choosing || offer || Time.unscaledTime < nextStep) return;
            var exits = hero.Roads.Keys.Where(s=>s != previous).ToArray();
            if (exits.Length == 1) Move(exits[0]);
            else if (exits.Length == 0) Move(previous);
            else choosing = true;
        }

        private void Move(Stop next)
        {
            minutes += hero.Roads[next]; previous = hero; hero = next; visited.Add(hero);
            remaining--; choosing = false; nextStep = Time.unscaledTime + .35f;
            offer = hero == inn || (hero == chest && !chestOpened) || hero == spring;
            if (hero == end) { remaining = 0; message = "You reached the angel's ridge."; }
        }

        private string RoadName(Stop next)
        {
            Vector2 d = next.Point - hero.Point;
            string bearing = Mathf.Abs(d.x)>Mathf.Abs(d.y) ? (d.x>0?"East":"West") : (d.y>0?"North":"South");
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
            bool Visible(Stop s) => visited.Contains(s) || Vector2.Distance(hero.Point,s.Point)<(night?3.5f:5.5f);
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
                if(s.Name.Length>0) GUI.Label(new Rect(pos.x+8,pos.y-22,160,28),s.Name);
            }
            GUILayout.BeginArea(new Rect(18,12,1064,38),GUI.skin.box);
            GUILayout.Label($"Genesis route study     Day {minutes/1440+1}   {Clock(minutes)}   {light}       Silver {silver}       Steps left {remaining}");
            GUILayout.EndArea();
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
                    {if(paid)silver-=4;minutes+=480;remaining=0;offer=false;message="You wake rested.";}
                    GUI.enabled=true;
                }
                else if(GUILayout.Button("Search chest"))
                {chestOpened=true;offer=false;message="You searched the hollow oak."; }
                if(GUILayout.Button("Keep walking")){offer=false;message="You continue along the road.";}
            }
            else if(remaining==0)
            {
                if(GUILayout.Button("Roll d6"))
                {remaining=UnityEngine.Random.Range(1,7);choosing=hero.Roads.Count>1;nextStep=Time.unscaledTime+.35f;message="Rolled "+remaining+".";}
                if(GUILayout.Button("Rest 4 hours  ·  Wake "+Clock(minutes+240))){minutes+=240;message="Four hours pass.";}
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
