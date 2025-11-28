using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GameLangEngine.lang;

namespace GameLangEngine
{
    public class Engine : IDisposable
    {
        public Form Form { get; }
        private ProgramNode program;
        private Timer timer;
        private Bitmap buffer;
        private Graphics g;
        private List<RuntimeEntity> entities = new();
        private Dictionary<string, SpriteRuntime> sprites = new();
        private MapRuntime mapRuntime;
        private List<string> hudItems = new();

        public Engine(ProgramNode program)
        {
            this.program = program;
            Form = new Form { Text = "GameLang Engine", ClientSize = new Size(800,600) };
            var pic = new PictureBox { Dock = DockStyle.Fill, BackColor = Color.Black };
            Form.Controls.Add(pic);
            buffer = new Bitmap(Form.ClientSize.Width, Form.ClientSize.Height);
            g = Graphics.FromImage(buffer);
            pic.Image = buffer;

            // build runtime structures
            BuildRuntime();

            timer = new Timer { Interval = 16 };
            timer.Tick += (s,e)=> { Update(1.0/60.0); Render(); pic.Invalidate(); };
            timer.Start();
        }

        private void BuildRuntime()
        {
            foreach(var n in program.TopLevel)
            {
                switch (n)
                {
                    case SpriteNode sn:
                        sprites[sn.Name] = new SpriteRuntime { Char = sn.Value };
                        break;
                    case MapNode mn:
                        mapRuntime = new MapRuntime { Rows = mn.Rows, TileProps = mn.TileProps, Tile=32 };
                        break;
                    case ObjectNode on:
                        // objects used for spawn templates; store in entities props
                        break;
                    case SpawnNode sp:
                        entities.Add(new RuntimeEntity{ Name=sp.Name, X=sp.X*32, Y=sp.Y*32, W=32, H=32, Props = new Dictionary<string,string>() });
                        break;
                    case NpcNode npc:
                        entities.Add(new RuntimeEntity{ Name=npc.Name, X=npc.X*32, Y=npc.Y*32, W=32, H=32, Props = new Dictionary<string,string>{{"health", npc.Health.ToString()},{"attack", npc.Attack.ToString()}}});
                        break;
                    case TriggerNode tn:
                        // add trigger as entity with special Props
                        entities.Add(new RuntimeEntity{ Name="__trigger__", X=tn.X*32, Y=tn.Y*32, W=32, H=32, Props = new Dictionary<string,string>{{"once", tn.Once.ToString()} ,{"lines", string.Join("||", tn.Lines)}}});
                        break;
                    case HudNode hd:
                        hudItems = hd.Items;
                        break;
                }
            }
        }

        private double accum=0;
        private void Update(double dt)
        {
            accum += dt;
            // simple AI: move NPCs slowly
            var rnd = new Random();
            foreach(var e in entities.Where(x=> x.Name != "Player" && !x.Name.StartsWith("__trigger__")))
            {
                if (rnd.NextDouble() < 0.01) e.Vx = (rnd.Next(3)-1)*20;
                e.X += e.Vx * dt;
            }
            // check triggers: if player overlaps
            var player = entities.FirstOrDefault(x=> x.Name=="Player");
            if (player != null)
            {
                foreach(var tr in entities.Where(x=> x.Name=="__trigger__").ToList())
                {
                    if (RectIntersect(player, tr))
                    {
                        var once = tr.Props.GetValueOrDefault("once","False");
                        if (once=="True") tr.Props["used"] = "True";
                        var lines = tr.Props.GetValueOrDefault("lines","").Split(new string[]{"||"}, StringSplitOptions.None);
                        foreach(var l in lines)
                        {
                            if (l.StartsWith("say "))
                            {
                                var text = l.Substring(4).Trim().Trim('"');
                                MessageBox.Show(text);
                            }
                            if (l.StartsWith("combat "))
                            {
                                MessageBox.Show("Combat triggered (simple demo)");
                            }
                        }
                    }
                }
            }
        }

        private bool RectIntersect(RuntimeEntity a, RuntimeEntity b)
        {
            return !(a.X + a.W <= b.X || b.X + b.W <= a.X || a.Y + a.H <= b.Y || b.Y + b.H <= a.Y);
        }

        private void Render()
        {
            g.Clear(Color.FromArgb(18,18,20));
            // map
            if (mapRuntime != null)
            {
                for (int ry=0; ry<mapRuntime.Rows.Count; ry++)
                {
                    var row = mapRuntime.Rows[ry];
                    for (int rx=0; rx<row.Length; rx++)
                    {
                        char ch = row[rx];
                        var rect = new Rectangle(rx*mapRuntime.Tile, ry*mapRuntime.Tile, mapRuntime.Tile, mapRuntime.Tile);
                        if (mapRuntime.TileProps.TryGetValue(ch, out string p) && p=="block") g.FillRectangle(Brushes.DarkSlateGray, rect);
                        else g.FillRectangle(Brushes.DarkOliveGreen, rect);
                    }
                }
            }
            // entities
            foreach(var e in entities)
            {
                var rect = new Rectangle((int)e.X, (int)e.Y, (int)e.W, (int)e.H);
                if (e.Name=="Player") g.FillRectangle(Brushes.DodgerBlue, rect);
                else if (e.Name=="__trigger__") g.FillRectangle(Brushes.Gold, rect);
                else g.FillRectangle(Brushes.IndianRed, rect);
                g.DrawString(e.Name.Length>0?e.Name[0].ToString():"#", SystemFonts.DefaultFont, Brushes.White, e.X+6, e.Y+6);
            }
            // HUD
            int yy = 8;
            foreach(var it in hudItems)
            {
                g.DrawString(it, SystemFonts.DefaultFont, Brushes.White, 8, yy);
                yy += 16;
            }
        }

        public void Dispose()
        {
            timer?.Stop();
            g?.Dispose();
            buffer?.Dispose();
        }
    }

    class SpriteRuntime { public string Char = "?"; }
    class MapRuntime { public List<string> Rows = new(); public Dictionary<char,string> TileProps = new(); public int Tile = 32; }
    class RuntimeEntity { public string Name=""; public double X, Y, Vx, Vy; public double W=32, H=32; public Dictionary<string,string> Props = new(); }
}
