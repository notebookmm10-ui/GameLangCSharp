using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace GameLangEngine.lang
{
    // Very small parser built for readability and extensibility.
    public class GSParser
    {
        private readonly string[] lines;
        private int idx = 0;
        private readonly string basePath;

        public GSParser(string source, string path)
        {
            lines = Regex.Split(source.Replace("\r\n","\n"), "\n");
            basePath = System.IO.Path.GetDirectoryName(path) ?? Directory.GetCurrentDirectory();
        }

        private string Peek() => idx < lines.Length ? lines[idx].Trim() : null;
        private string Next() => idx < lines.Length ? lines[idx++].Trim() : null;

        public ProgramNode Parse()
        {
            var nodes = new List<Node>();
            string ln;
            while ((ln = Next()) != null)
            {
                if (ln==string.Empty) continue;
                if (ln.StartsWith("#")) continue;
                if (ln.StartsWith("sprite "))
                {
                    var m = Regex.Match(ln, "^sprite\\s+([A-Za-z0-9_]+)\\s*=\\s*\"(.*)\"$", RegexOptions.None);
                    if (m.Success) nodes.Add(new SpriteNode(m.Groups[1].Value, m.Groups[2].Value));
                }
                else if (ln.StartsWith("map "))
                {
                    var name = ln.Split(' ',2)[1].Trim();
                    var rows = new List<string>();
                    var tileprops = new Dictionary<char,string>();
                    while (true)
                    {
                        var l = Next(); if (l==null) break;
                        if (l.Trim().ToLower()=="end") break;
                        var rm = Regex.Match(l, "^row\\s+\"(.*)\"$");
                        if (rm.Success) rows.Add(rm.Groups[1].Value);
                        var tm = Regex.Match(l, "^tile\\s+\"(.+)\"\\s+(\\w+)$");
                        if (tm.Success) tileprops[tm.Groups[1].Value[0]] = tm.Groups[2].Value;
                    }
                    nodes.Add(new MapNode(name, rows, tileprops));
                }
                else if (ln.StartsWith("object "))
                {
                    var name = ln.Split(' ',2)[1].Trim();
                    var props = new Dictionary<string,string>();
                    while (true)
                    {
                        var l = Next(); if (l==null) break;
                        if (l.Trim().ToLower()=="end") break;
                        var mm = Regex.Match(l, "^([A-Za-z0-9_]+)\\s*=\\s*(.+)$");
                        if (mm.Success) props[mm.Groups[1].Value] = mm.Groups[2].Value.Trim().Trim('"');
                    }
                    nodes.Add(new ObjectNode(name, props));
                }
                else if (ln.StartsWith("spawn "))
                {
                    var m = Regex.Match(ln, "^spawn\\s+([A-Za-z0-9_]+)\\s+at\\s*\\(\\s*([0-9]+)\\s*,\\s*([0-9]+)\\s*\\)$");
                    if (m.Success) nodes.Add(new SpawnNode(m.Groups[1].Value, int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value)));
                }
                else if (ln.StartsWith("npc "))
                {
                    var name = ln.Split(' ',2)[1].Trim();
                    int x=0,y=0,h=10,a=1;
                    while (true)
                    {
                        var l = Next(); if (l==null) break;
                        if (l.Trim().ToLower()=="end") break;
                        var pm = Regex.Match(l, "^spawn\\s+at\\s*\\(\\s*([0-9]+)\\s*,\\s*([0-9]+)\\s*\\)$");
                        if (pm.Success) { x=int.Parse(pm.Groups[1].Value); y=int.Parse(pm.Groups[2].Value); }
                        var hm = Regex.Match(l, "^health\\s*=\\s*([0-9]+)$"); if (hm.Success) h=int.Parse(hm.Groups[1].Value);
                        var am = Regex.Match(l, "^attack\\s*=\\s*([0-9]+)$"); if (am.Success) a=int.Parse(am.Groups[1].Value);
                    }
                    nodes.Add(new NpcNode(name,x,y,h,a));
                }
                else if (ln.StartsWith("trigger "))
                {
                    var m = Regex.Match(ln, "^trigger\\s*\\(\\s*([0-9]+)\\s*,\\s*([0-9]+)\\s*\\)\\s*(once)?$");
                    if (m.Success)
                    {
                        int tx=int.Parse(m.Groups[1].Value), ty=int.Parse(m.Groups[2].Value);
                        bool once = m.Groups[3].Success;
                        var lines = new List<string>();
                        while (true) { var l = Next(); if (l==null) break; if (l.Trim().ToLower()=="end") break; lines.Add(l); }
                        nodes.Add(new TriggerNode(tx,ty,once,lines));
                    }
                }
                else if (ln.StartsWith("hud"))
                {
                    var items = new List<string>();
                    while (true) { var l = Next(); if (l==null) break; if (l.Trim().ToLower()=="end") break; items.Add(l); }
                    nodes.Add(new HudNode(items));
                }
            }
            return new ProgramNode(nodes);
        }
    }
}
