using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;

[assembly: System.Reflection.AssemblyVersion("0.12.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("0.12.0.0")]
[assembly: System.Reflection.AssemblyProduct("Remain Thankful Desktop")]
class SiteButton : Button {
    protected override void OnPaint(PaintEventArgs e){
        bool active=ForeColor==Desktop.Accent && ForeColor!=Color.White;
        bool hover=ClientRectangle.Contains(PointToClient(Cursor.Position));
        var rect=new Rectangle(2,1,Width-5,Height-3);
        if(Desktop.Custom!=null){
            var bg=active?Desktop.Accent:ColorTranslator.FromHtml(Desktop.Custom[6]);
            if(hover)bg=ControlPaint.Light(bg,.15f);
            e.Graphics.Clear(BackColor);using(var brush=new SolidBrush(bg))e.Graphics.FillRectangle(brush,rect);
            TextRenderer.DrawText(e.Graphics,Text,Font,rect,Enabled?Desktop.Readable(bg):Color.Gray,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);
            if(Focused)ControlPaint.DrawFocusRectangle(e.Graphics,Rectangle.Inflate(rect,-2,-2));return;
        }
        var top=active?ControlPaint.Light(Desktop.Accent,.2f):hover?Color.White:Color.FromArgb(253,253,254);
        var end=active?ControlPaint.Dark(Desktop.Accent,.12f):hover?Color.FromArgb(198,224,243):Color.FromArgb(217,223,228);
        using(var path=new System.Drawing.Drawing2D.GraphicsPath()){
            int d=8;
            path.AddArc(rect.Left,rect.Top,d,d,180,90);path.AddArc(rect.Right-d,rect.Top,d,d,270,90);
            path.AddArc(rect.Right-d,rect.Bottom-d,d,d,0,90);path.AddArc(rect.Left,rect.Bottom-d,d,d,90,90);path.CloseFigure();
            e.Graphics.Clear(BackColor);e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using(var fill=new System.Drawing.Drawing2D.LinearGradientBrush(rect,top,end,90f)){
                fill.InterpolationColors=new System.Drawing.Drawing2D.ColorBlend{Colors=new[]{top,active?Desktop.Accent:Color.FromArgb(233,237,240),end,active?Desktop.Accent:Color.FromArgb(230,234,238)},Positions=new[]{0f,.5f,.51f,1f}};
                e.Graphics.FillPath(fill,path);
            }
            e.Graphics.DrawPath(Pens.Black,path);
        }
        TextRenderer.DrawText(e.Graphics,Text,Font,rect,!Enabled?Color.Gray:active?Color.White:Color.FromArgb(42,49,56),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);
        if(Focused)ControlPaint.DrawFocusRectangle(e.Graphics,Rectangle.Inflate(rect,-3,-3));
    }
}
partial class Desktop : Form {
    const string Home="https://remainthankful.com/";
    const string AppId="1587709385906458757";
    static readonly string Folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"RemainThankfulDesktop");
    string pref=Path.Combine(Folder,"watch-presence.enabled");
    WebView2 view=new WebView2();
    Panel strip=new Panel();
    Button theatre,discord,back;
    Presence rpc;
    bool wide,live,testing;
    string channel="";
    FormWindowState previous;
    public static Color Accent=Color.FromArgb(31,127,191);
    Button Add(string text,int width,DockStyle dock,EventHandler action) {
        var b=new SiteButton{Text=text,Width=width,Dock=dock,FlatStyle=FlatStyle.Flat,ForeColor=Color.White,BackColor=strip.BackColor,Cursor=Cursors.Hand};
        b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=Color.FromArgb(48,54,66);
        b.Click+=action;strip.Controls.Add(b);return b;
    }
    Desktop(bool test) {
        testing=test; AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        Text="Remain Thankful   ·   Preview 12";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Font=new Font("Tahoma",9);BackColor=Color.FromArgb(45,51,56);
        ClientSize=new Size(1280,800);MinimumSize=new Size(930,530);
        StartPosition=FormStartPosition.CenterScreen;
        if(test){Opacity=0;ShowInTaskbar=false;}
        strip.Dock=DockStyle.Top;strip.Height=38;strip.Padding=new Padding(8,4,8,4);strip.BackColor=BackColor;
        view.Dock=DockStyle.Fill;view.DefaultBackgroundColor=BackColor;
        Controls.Add(view);Controls.Add(strip);
        reload=Add("Reload",64,DockStyle.Left,delegate{if(view.CoreWebView2!=null)view.Reload();});
        back=Add("‹  Back",62,DockStyle.Left,delegate{if(view.CanGoBack)view.GoBack();});
        brand=Add("⌂  Home",71,DockStyle.Left,delegate{if(view.CoreWebView2!=null)view.CoreWebView2.Navigate(Home+"rooms");});
        brand.Font=new Font(Font,FontStyle.Bold);
        SetupTools();BuildHeader();gamesButton=Add("Games",70,DockStyle.Left,delegate{ToggleGames();});
        theatre=Add("Theatre",77,DockStyle.Right,delegate{view.Focus();view.ExecuteScriptAsync("window.rtToggle?.()");});
        theatre.Enabled=false;
        discord=Add("Discord  ·  Off",127,DockStyle.Right,ToggleDiscord);
        var timer=new Timer{Interval=500};
        timer.Tick+=delegate{discord.Text="Discord  ·  "+(rpc==null?"Off":rpc.Status);discord.ForeColor=rpc==null?Color.LightGray:Accent;};
        timer.Start();
        FormClosed+=(s,e)=>{regularExit=e.CloseReason==CloseReason.UserClosing;Cleanup();timer.Stop();if(rpc!=null)rpc.Dispose();};
        Shown+=delegate{StartWriting();};Shown+=Init;
    }
    void ToggleDiscord(object sender,EventArgs e){
        if(rpc!=null){rpc.Dispose();rpc=null;File.Delete(pref);ApplyOptions();return;}
        string shared=options.Private?"a general listening status and homepage link":"your channel, time in this room, a Watch Now link"+(options.Artist?(options.Photo?" and performer name and image":" and the performer"):"");
        if(MessageBox.Show(this,"Show Remain Thankful with "+shared+" on your Discord profile?\n\nClick Discord again to turn sharing off.","Enable Rich Presence?",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes){
            File.WriteAllText(pref,"on");rpc=new Presence(AppId);ApplyOptions();
        }
    }
    static bool Local(string s){Uri u;return Uri.TryCreate(s,UriKind.Absolute,out u)&&u.Scheme=="https"&&u.Host=="remainthankful.com"&&u.IsDefaultPort;}
    void External(string s){
        Uri u;
        if(Uri.TryCreate(s,UriKind.Absolute,out u)&&u.Scheme=="https"&&MessageBox.Show(this,"Open "+u.Host+" in your browser?","External link",MessageBoxButtons.YesNo)==DialogResult.Yes)
            Process.Start(new ProcessStartInfo(u.AbsoluteUri){UseShellExecute=true});
    }
    Rectangle beforeFull;
    void Full(bool on){
        if(on==fullscreen)return;
        fullscreen=on;header.Visible=!on;
        if(on){previous=WindowState;WindowState=FormWindowState.Normal;beforeFull=Bounds;FormBorderStyle=FormBorderStyle.None;WindowState=FormWindowState.Maximized;}
        else{WindowState=FormWindowState.Normal;FormBorderStyle=FormBorderStyle.Sizable;Bounds=beforeFull;WindowState=previous;}
        strip.Visible=!on;SizeGames();FrameSizing();
    }
    async void Init(object sender,EventArgs e){
        try{
            Directory.CreateDirectory(Folder);
            var env=await CoreWebView2Environment.CreateAsync(null,testing?Path.Combine(Path.GetTempPath(),"RTTest"+Guid.NewGuid()):Path.Combine(Folder,"Web"));
            await view.EnsureCoreWebView2Async(env);
            var c=view.CoreWebView2;
            if(testing)c.IsMuted=true;
            c.Settings.AreHostObjectsAllowed=false; c.Settings.AreBrowserAcceleratorKeysEnabled=false;
            FormClosed+=delegate{StopPeek();};c.NavigationStarting+=(s,a)=>{StopPeek();if(!Local(a.Uri)){a.Cancel=true;External(a.Uri);return;}if(compact)Deck(false);SetAvailable(false);wide=live=false;channel=performer=path=portrait="";UpdateActivity();};
            c.NewWindowRequested+=(s,a)=>{a.Handled=true;External(a.Uri);};
            c.HistoryChanged+=delegate{back.Enabled=c.CanGoBack;};
            c.ContainsFullScreenElementChanged+=delegate{Full(c.ContainsFullScreenElement);};
            c.WebMessageReceived+=(s,a)=>{
                if(!Local(a.Source))return;
                string msg;try{msg=a.TryGetWebMessageAsString();}catch{return;}
                Receive(msg);
            };
            string js;
            using(var r=new StreamReader(typeof(Desktop).Assembly.GetManifestResourceStream("Theatre.js")))js=r.ReadToEnd();
            using(var r=new StreamReader(typeof(Desktop).Assembly.GetManifestResourceStream("Player.js")))js=js.Replace("/*PLAYER*/",r.ReadToEnd());
            bool reloaded=false;
            c.NavigationCompleted+=async(s,a)=>{
                if(!a.IsSuccess){Text="Remain Thankful — "+a.WebErrorStatus+" · Click Reload";if(testing)Log(Text);return;}
                Text="Remain Thankful   ·   Preview 12";
                await c.ExecuteScriptAsync(js);ApplyOptions();
                if(testing){
                    await System.Threading.Tasks.Task.Delay(3500);
                    if(reloaded){Log("Reload colors "+await c.ExecuteScriptAsync("JSON.stringify([getComputedStyle(document.body).backgroundColor,getComputedStyle(document.querySelector('.chat .log')).backgroundColor])"));Close();return;}
                    await RunChecks(c);
                    string probe="JSON.stringify([document.querySelector('#talk .chat')?.offsetWidth,document.querySelector('#talk .chat')?.offsetHeight,document.querySelector('#talk .chat')?.getBoundingClientRect().left,location.host,innerWidth,innerHeight,document.querySelector('#room').hidden,player.offsetWidth,player.offsetHeight,document.querySelector('.controls').offsetHeight,document.querySelector('#ageGate').hidden])";
                    Log(await c.ExecuteScriptAsync(probe));
                    theatre.PerformClick();await System.Threading.Tasks.Task.Delay(250);Log(channel+" "+theatre.Text+" "+await c.ExecuteScriptAsync(probe));
                    theatre.PerformClick();await System.Threading.Tasks.Task.Delay(250);Log(channel+" "+theatre.Text+" "+await c.ExecuteScriptAsync(probe));
                    ClientSize=new Size(830,560); await System.Threading.Tasks.Task.Delay(450);
                    theatre.PerformClick();await System.Threading.Tasks.Task.Delay(250);Log(channel+" "+theatre.Text+" "+await c.ExecuteScriptAsync(probe));
                    options.Theme=3;options.Colors=(string[])presets[2].Clone();options.Colors[5]="#30204F";
                    options=serializer.Deserialize<Options>(serializer.Serialize(options));reloaded=true;c.Reload();
                }
            };
            if(!testing&&File.Exists(pref)){rpc=new Presence(AppId);UpdateActivity();}
            c.Navigate(options.Resume && Valid(options.Last)?new Uri(new Uri(Home),options.Last).AbsoluteUri:(testing?Home:Home+"rooms"));
            if(!testing && AutoCheck)CheckUpdates(false);
        }catch(Exception ex){if(testing)Log(ex.ToString());else MessageBox.Show("Could not start the player. Check Microsoft Edge WebView2 Runtime.\n"+ex.Message);Close();}
    }
    void Log(string msg){File.AppendAllText("test.log",msg+Environment.NewLine);}
    [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetProcessDPIAware();
    [STAThread]static void Main(string[] args){SetProcessDPIAware();Application.EnableVisualStyles();var app=new Desktop(args.Length==1&&args[0]=="--test");Application.Run(app);app.InstallPending();}
}
partial class Desktop {
    WebView2 peek;
    void StopPeek(){
        var p=peek;peek=null;
        if(p!=null)p.Dispose();
    }
    async void PreviewRoom(string target){
        StopPeek();
        if(!Valid(target)||view.Source.AbsolutePath!="/rooms")return;
        var p=peek=new WebView2{Size=new Size(640,420),Location=new Point(-900,0),TabStop=false};
        try{
            Controls.Add(p);
            var env=view.CoreWebView2.Environment;
            var settings=env.CreateCoreWebView2ControllerOptions();
            settings.ProfileName="Preview";settings.IsInPrivateModeEnabled=true;
            await p.EnsureCoreWebView2Async(env,settings);
            if(peek!=p)return;
            var core=p.CoreWebView2;core.IsMuted=true;
            core.Settings.IsWebMessageEnabled=false;core.Settings.AreHostObjectsAllowed=false;
            core.PermissionRequested+=(s,e)=>e.State=CoreWebView2PermissionState.Deny;
            core.NewWindowRequested+=(s,e)=>e.Handled=true;
            string url=new Uri(new Uri(Home),target).AbsoluteUri;
            core.NavigationStarting+=(s,e)=>e.Cancel=e.Uri!=url;
            core.Navigate(url);
            string arg=serializer.Serialize(target);
            for(int i=0;i<105 && peek==p;i++){
                await System.Threading.Tasks.Task.Delay(250);
                if(peek!=p)return;
                if(view.Source.AbsolutePath!="/rooms")break;
                string data=await core.ExecuteScriptAsync(@"(()=>{
                    const q=s=>document.querySelector(s),v=q('#video');
                    if(q('#ageGate:not([hidden]),#nowName.hasexplicit,#barName.hasexplicit,.roomlink[aria-current=page] .hasexplicit'))return false;
                    if(!v||!q('#ageGate[hidden]')||!q('#room:not([hidden])')||!q('#nowRow:not([hidden])'))return;
                    v.muted=true;
                    if(v.paused && v.readyState>=1)v.play().catch(()=>{});
                    if(v.readyState<2||!v.videoWidth||!v.getClientRects().length)return;
                    const c=document.createElement('canvas');c.width=384;c.height=Math.round(384*v.videoHeight/v.videoWidth);
                    if(c.height>900)return false;
                    c.getContext('2d').drawImage(v,0,0,c.width,c.height);
                    return c.toDataURL('image/jpeg',.7)
                })()");
                if(peek!=p)return;
                if(data=="false")break;
                if(data.StartsWith("\"data:image/jpeg;base64,"))Script("window.rtFrame?.("+arg+","+data+")");
                else if(i>42)break;
            }
        }catch(Exception ex){if(testing)Log(ex.Message);}
        if(peek==p){StopPeek();if(!IsDisposed)Script("window.rtFrame?.("+serializer.Serialize(target)+",null)");}
    }
}
partial class Desktop {
    Button gamesButton;
    WebView2 games;
    bool gamesOpen;
    void SizeGames(){
        if(games==null)return;
        games.Visible=gamesOpen&&!fullscreen&&!mini&&!compact;
        gamesButton.ForeColor=gamesOpen?Accent:Color.White;
    }
    void GameTheme(){
        if(games==null||games.CoreWebView2==null)return;
        var p=Custom??presets[options.Theme==1?3:0];
        var ink=Readable(ColorTranslator.FromHtml(p[3]));
        games.ExecuteScriptAsync("window.theme?.("+serializer.Serialize(p)+","+options.Layout+",'"+ColorTranslator.ToHtml(ink)+"')");
    }
    async void ToggleGames(){
        if(view.CoreWebView2==null)return;
        gamesOpen=!gamesOpen;
        if(games!=null){SizeGames();return;}
        try{
            games=new WebView2{Width=310,Dock=DockStyle.Right,DefaultBackgroundColor=BackColor};
            Controls.Add(games);Controls.SetChildIndex(games,1);SizeGames();
            await games.EnsureCoreWebView2Async(view.CoreWebView2.Environment);
            var core=games.CoreWebView2;
            core.IsMuted=true;core.Settings.AreHostObjectsAllowed=false;core.Settings.IsWebMessageEnabled=false;
            core.Settings.AreDefaultContextMenusEnabled=false;
            core.NewWindowRequested+=(s,e)=>e.Handled=true;
            core.NavigationCompleted+=delegate{GameTheme();};
            using(var r=new StreamReader(typeof(Desktop).Assembly.GetManifestResourceStream("Games.html")))core.NavigateToString(r.ReadToEnd());
        }catch(Exception ex){
            gamesOpen=false;if(games!=null)games.Dispose();games=null;
            if(testing)Log(ex.Message);else if(!IsDisposed)MessageBox.Show("Could not open games. "+ex.Message);
        }
    }
}
