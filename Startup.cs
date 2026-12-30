using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;

sealed class Startup : Panel {
    // Pen paths in the original 252 x 114 logo coordinate system.
    static readonly int[][] strokes={
        new[]{33,47,33,9,38,5,51,4,55,8,53,21,46,25,35,25,46,28,58,40,73,47},
        new[]{77,30,104,31,101,27,93,22,85,24,81,32,77,41,83,48,94,50,107,46},
        new[]{114,46,112,20,120,19,126,23,129,35,129,20,135,16,141,22,145,47},
        new[]{164,22,156,17,151,20,151,36,157,44,164,41,164,22,168,49},
        new[]{178,19,181,46},new[]{173,7,176,9},
        new[]{194,46,197,29,207,15,217,23,219,45},
        new[]{2,55,20,59,38,62,55,64},new[]{31,62,29,83,27,112},
        new[]{66,62,64,84,64,109,65,93,77,82,85,83,92,90,95,107},
        new[]{125,80,118,76,110,82,102,94,104,98,114,96,125,84,129,97,130,108},
        new[]{139,104,138,87,151,75,157,79,161,88,162,103},
        new[]{167,66,170,101},new[]{182,75,171,87,190,103},
        new[]{210,67,201,59,195,64,191,75,194,105},new[]{181,82,204,83},
        new[]{211,82,217,95,225,98,232,94,233,79},new[]{241,64,246,86,245,105}
    };
    readonly Bitmap logo;
    readonly List<PointF> trace=new List<PointF>();
    readonly Stopwatch watch=new Stopwatch();
    readonly Timer clock=new Timer{Interval=16};
    public Startup(){
        DoubleBuffered=true;Dock=DockStyle.Fill;BackColor=Color.FromArgb(14,21,29);
        using(var stream=typeof(Startup).Assembly.GetManifestResourceStream("logo-bar.png"))
        using(var im=Image.FromStream(stream))logo=new Bitmap(im);
        foreach(var p in strokes){
            for(int i=2;i<p.Length;i+=2){
                double dx=p[i]-p[i-2],dy=p[i+1]-p[i-1];
                int count=(int)Math.Ceiling(Math.Sqrt(dx*dx+dy*dy));
                for(int j=0;j<=count;j++)trace.Add(new PointF((float)(p[i-2]+dx*j/count),(float)(p[i-1]+dy*j/count)));
            }
        }
        clock.Tick+=delegate{if(watch.ElapsedMilliseconds>2380)Finish();else Invalidate();};
        Click+=delegate{Finish();};
    }
    public void Play(){watch.Start();clock.Start();}
    void Finish(){clock.Stop();Visible=false;Dispose();}
    protected override void Dispose(bool disposing){if(disposing){clock.Dispose();logo.Dispose();}base.Dispose(disposing);}
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);
        PaintFrame(e.Graphics,ClientRectangle,watch.ElapsedMilliseconds/1950f);
    }
    public void PaintFrame(Graphics g,Rectangle area,float t){
        g.Clear(BackColor);
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        float cx=area.Width/2f,cy=area.Height/2f-12;
        using(var circle=new GraphicsPath()){
            circle.AddEllipse(cx-410,cy-260,820,520);
            using(var gradient=new PathGradientBrush(circle)){
                gradient.CenterColor=Color.FromArgb(34,57,71);
                gradient.SurroundColors=new[]{BackColor};g.FillPath(gradient,circle);
            }
        }
        var state=g.Save();
        g.TranslateTransform(cx-157.5f,cy-71.25f);g.ScaleTransform(1.25f,1.25f);
        int n=Math.Max(0,Math.Min(trace.Count-1,(int)(trace.Count*t)));
        if(t<1){
            using(var path=new GraphicsPath(FillMode.Winding)){
                for(int i=0;i<=n;i+=3)path.AddEllipse(trace[i].X-6.5f,trace[i].Y-6.5f,13,13);
                g.SetClip(path);
            }
        }
        g.DrawImage(logo,0,0,252,114);g.ResetClip();
        if(t<1)using(var tip=new SolidBrush(Color.FromArgb(145,244,205)))g.FillEllipse(tip,trace[n].X-2,trace[n].Y-2,4,4);
        g.Restore(state);
        using(var brush=new SolidBrush(Color.FromArgb(130,222,201))){
            for(int i=-4;i<=4;i++){
                float h=4+12*(float)Math.Pow(Math.Sin(9*t+i*.76),2);
                g.FillRectangle(brush,cx+i*7-1.5f,cy+108-h/2,3,h);
            }
        }
    }
}
partial class Desktop {
    [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SystemParametersInfo(uint action,uint param,out int value,uint flags);
    void StartWriting(){
        int enabled;
        if(!options.Intro || (!testing && SystemParametersInfo(0x1042,0,out enabled,0) && enabled==0))return;
        var screen=new Startup();
        Controls.Add(screen);screen.BringToFront();
        strip.Visible=false;view.Visible=false;
        screen.Disposed+=delegate{if(!Disposing && !IsDisposed){strip.Visible=true;view.Visible=true;view.Focus();}};
        if(testing)foreach(float pos in new[]{.3f,.78f,1f}){
            using(var bmp=new Bitmap(560,320))using(var g=Graphics.FromImage(bmp)){
                screen.PaintFrame(g,new Rectangle(0,0,560,320),pos);
                bmp.Save("intro"+(int)(100*pos)+".png");
            }
        }
        screen.Play();
    }
}
