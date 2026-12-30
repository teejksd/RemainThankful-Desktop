using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;

class SiteButton : Button {
    protected override void OnPaint(PaintEventArgs e){
        bool active=ForeColor==Color.FromArgb(31,127,191);
        bool hover=ClientRectangle.Contains(PointToClient(Cursor.Position));
        var rect=new Rectangle(2,1,Width-5,Height-3);
        var top=active?Color.FromArgb(49,136,195):hover?Color.White:Color.FromArgb(253,253,254);
        var end=active?Color.FromArgb(26,97,148):hover?Color.FromArgb(198,224,243):Color.FromArgb(217,223,228);
        using(var path=new System.Drawing.Drawing2D.GraphicsPath()){
            int d=8;
            path.AddArc(rect.Left,rect.Top,d,d,180,90);path.AddArc(rect.Right-d,rect.Top,d,d,270,90);
            path.AddArc(rect.Right-d,rect.Bottom-d,d,d,0,90);path.AddArc(rect.Left,rect.Bottom-d,d,d,90,90);path.CloseFigure();
            e.Graphics.Clear(BackColor);e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using(var fill=new System.Drawing.Drawing2D.LinearGradientBrush(rect,top,end,90f)){
                fill.InterpolationColors=new System.Drawing.Drawing2D.ColorBlend{Colors=new[]{top,active?Color.FromArgb(36,109,162):Color.FromArgb(233,237,240),end,active?Color.FromArgb(32,105,157):Color.FromArgb(230,234,238)},Positions=new[]{0f,.5f,.51f,1f}};
                e.Graphics.FillPath(fill,path);
            }
            e.Graphics.DrawPath(Pens.Black,path);
        }
        TextRenderer.DrawText(e.Graphics,Text,Font,rect,!Enabled?Color.Gray:active?Color.White:Color.FromArgb(42,49,56),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);
        if(Focused)ControlPaint.DrawFocusRectangle(e.Graphics,Rectangle.Inflate(rect,-3,-3));
    }
}
class Desktop : Form {
    const string Home="https://remainthankful.com/";
    const string AppId="1587709385906458757";
    static readonly string Folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"RemainThankfulDesktop");
    string pref=Path.Combine(Folder,"channel-presence.enabled");
    WebView2 view=new WebView2();
    Panel strip=new Panel();
    Button theatre,discord,back;
    Presence rpc;
    bool wide,live,testing;
    string channel="";
    FormWindowState previous;
    Color mint=Color.FromArgb(31,127,191);
    Button Add(string text,int width,DockStyle dock,EventHandler action) {
        var b=new SiteButton{Text=text,Width=width,Dock=dock,FlatStyle=FlatStyle.Flat,ForeColor=Color.White,BackColor=strip.BackColor,Cursor=Cursors.Hand};
        b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=Color.FromArgb(48,54,66);
        b.Click+=action;strip.Controls.Add(b);return b;
    }
    Desktop(bool test) {
        testing=test; AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        Text="Remain Thankful";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Font=new Font("Tahoma",9);BackColor=Color.FromArgb(45,51,56);
        ClientSize=new Size(1280,800);MinimumSize=new Size(820,530);
        StartPosition=FormStartPosition.CenterScreen;
        if(test){Opacity=0;ShowInTaskbar=false;}
        strip.Dock=DockStyle.Top;strip.Height=38;strip.Padding=new Padding(8,4,8,4);strip.BackColor=BackColor;
        view.Dock=DockStyle.Fill;view.DefaultBackgroundColor=BackColor;
        Controls.Add(view);Controls.Add(strip);
        Add("Reload",76,DockStyle.Left,delegate{if(view.CoreWebView2!=null)view.Reload();});
        back=Add("‹  Back",72,DockStyle.Left,delegate{if(view.CanGoBack)view.GoBack();});
        var brand=Add("⌂  Home",83,DockStyle.Left,delegate{view.Source=new Uri(Home);});
        brand.Font=new Font(Font,FontStyle.Bold);
        theatre=Add("Theatre   Ctrl+T",145,DockStyle.Right,delegate{view.Focus();view.ExecuteScriptAsync("window.rtToggle?.()");});
        theatre.Enabled=false;
        discord=Add("Discord  ·  Off",184,DockStyle.Right,ToggleDiscord);
        var timer=new Timer{Interval=500};
        timer.Tick+=delegate{discord.Text="Discord  ·  "+(rpc==null?"Off":rpc.Status);discord.ForeColor=rpc==null?Color.LightGray:mint;};
        timer.Start();
        FormClosed+=delegate{timer.Stop();if(rpc!=null)rpc.Dispose();};
        Shown+=Init;
    }
    void UpdateActivity(){string activity=channel.Length>0?"Watching "+channel:live?(wide?"Watching live in theatre mode":"Watching live music"):(wide?"Theatre mode":"Browsing");if(testing)Log(activity);if(rpc!=null)rpc.State=activity;}
    void ToggleDiscord(object sender,EventArgs e){
        if(rpc!=null){rpc.Dispose();rpc=null;File.Delete(pref);return;}
        if(MessageBox.Show(this,"Show Remain Thankful, the name of the channel you are viewing and elapsed time on your Discord profile while this app is open?\n\nClick Discord again to turn sharing off.","Enable Rich Presence?",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes){
            File.WriteAllText(pref,"on");rpc=new Presence(AppId);UpdateActivity();
        }
    }
    static bool Local(string s){Uri u;return Uri.TryCreate(s,UriKind.Absolute,out u)&&u.Scheme=="https"&&u.Host=="remainthankful.com"&&u.IsDefaultPort;}
    void External(string s){
        Uri u;
        if(Uri.TryCreate(s,UriKind.Absolute,out u)&&u.Scheme=="https"&&MessageBox.Show(this,"Open "+u.Host+" in your browser?","External link",MessageBoxButtons.YesNo)==DialogResult.Yes)
            Process.Start(new ProcessStartInfo(u.AbsoluteUri){UseShellExecute=true});
    }
    void Full(bool on){
        if(on==!strip.Visible)return;
        if(on){previous=WindowState;WindowState=FormWindowState.Normal;FormBorderStyle=FormBorderStyle.None;WindowState=FormWindowState.Maximized;}
        else{FormBorderStyle=FormBorderStyle.Sizable;WindowState=previous;}
        strip.Visible=!on;
    }
    async void Init(object sender,EventArgs e){
        try{
            Directory.CreateDirectory(Folder);
            var env=await CoreWebView2Environment.CreateAsync(null,testing?Path.Combine(Path.GetTempPath(),"RTTest"+Guid.NewGuid()):Path.Combine(Folder,"Web"));
            await view.EnsureCoreWebView2Async(env);
            var c=view.CoreWebView2;
            if(testing)c.IsMuted=true;
            c.Settings.AreHostObjectsAllowed=false; c.Settings.AreBrowserAcceleratorKeysEnabled=false;
            c.NavigationStarting+=(s,a)=>{if(!Local(a.Uri)){a.Cancel=true;External(a.Uri);return;}theatre.Enabled=false;wide=live=false;channel="";UpdateActivity();};
            c.NewWindowRequested+=(s,a)=>{a.Handled=true;External(a.Uri);};
            c.HistoryChanged+=delegate{back.Enabled=c.CanGoBack;};
            c.ContainsFullScreenElementChanged+=delegate{Full(c.ContainsFullScreenElement);};
            c.WebMessageReceived+=(s,a)=>{
                if(!Local(a.Source))return;
                string msg;try{msg=a.TryGetWebMessageAsString();}catch{return;}
                if(msg==null||msg.Length<3 || msg.Length>512)return;
                channel=System.Text.RegularExpressions.Regex.Replace(msg.Substring(3),@"[\p{Cc}\p{Cf}]","").Trim();
                if(channel.Length>90)channel=channel.Substring(0,char.IsHighSurrogate(channel[88])?88:89).TrimEnd()+"…";
                theatre.Enabled=msg[0]=='1';wide=msg[1]=='1';live=msg[2]=='1';
                theatre.Text=wide?"Exit theatre    Esc":"Theatre   Ctrl+T";
                theatre.ForeColor=wide?mint:Color.White;UpdateActivity();
            };
            string js;
            using(var r=new StreamReader(typeof(Desktop).Assembly.GetManifestResourceStream("Theatre.js")))js=r.ReadToEnd();
            c.NavigationCompleted+=async(s,a)=>{
                if(!a.IsSuccess){Text="Remain Thankful — "+a.WebErrorStatus+" · Click Reload";if(testing)Log(Text);return;}
                Text="Remain Thankful";
                await c.ExecuteScriptAsync(js);
                if(testing){
                    await System.Threading.Tasks.Task.Delay(3500);
                    string probe="JSON.stringify([document.querySelector('#talk .chat')?.offsetWidth,document.querySelector('#talk .chat')?.offsetHeight,document.querySelector('#talk .chat')?.getBoundingClientRect().left,location.host,innerWidth,innerHeight,document.querySelector('#room').hidden,player.offsetWidth,player.offsetHeight,document.querySelector('.controls').offsetHeight,document.querySelector('#ageGate').hidden])";
                    Log(await c.ExecuteScriptAsync(probe));
                    theatre.PerformClick();await System.Threading.Tasks.Task.Delay(250);Log(channel+" "+theatre.Text+" "+await c.ExecuteScriptAsync(probe));
                    theatre.PerformClick();await System.Threading.Tasks.Task.Delay(250);Log(channel+" "+theatre.Text+" "+await c.ExecuteScriptAsync(probe));
                    ClientSize=new Size(830,560); await System.Threading.Tasks.Task.Delay(450);
                    theatre.PerformClick();await System.Threading.Tasks.Task.Delay(250);Log(channel+" "+theatre.Text+" "+await c.ExecuteScriptAsync(probe));
                    Close();
                }
            };
            if(!testing&&File.Exists(pref))rpc=new Presence(AppId);
            c.Navigate(Home);
        }catch(Exception ex){if(testing)Log(ex.ToString());else MessageBox.Show("Could not start the player. Check Microsoft Edge WebView2 Runtime.\n"+ex.Message);Close();}
    }
    void Log(string msg){File.AppendAllText("test.log",msg+Environment.NewLine);}
    [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetProcessDPIAware();
    [STAThread]static void Main(string[] args){SetProcessDPIAware();Application.EnableVisualStyles();Application.Run(new Desktop(args.Length==1&&args[0]=="--test"));}
}


