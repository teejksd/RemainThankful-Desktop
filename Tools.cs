using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.Core;

partial class Desktop {
    public class Options {
        public bool Dim, Resume, Tray, Updates, Hotkeys, Private, Artist, Photo, Download;
        // The original Updates and Download fields retain the portable preferences.
        public bool Intro=true;public int Layout;
        public string[] Colors=(string[])presets[0].Clone();
        public bool InstalledUpdates=true, InstalledDownload=true, InstallOnExit=true;
        public int Width=28, Height=45, FontSize=13, Theme, Tint;
        public string Last="/", Favorites="", Color="#1F7FBF";
    }
    public class EventData {
        public string kind {get;set;}
        public string portrait {get;set;}
        public bool active {get;set;}
        public string channel {get;set;}
        public string performer {get;set;}
        public string path {get;set;}
        public string[] names {get;set;}
        public int ratio {get;set;}
        public int height {get;set;}
        public bool wide {get;set;}
        public bool live {get;set;}
        public bool available {get;set;}
        public bool audio {get;set;}
    }
    Options options=new Options();
    readonly string settingsFile=Path.Combine(Folder,"desktop.json");
    readonly JavaScriptSerializer serializer=new JavaScriptSerializer();
    string portrait="",path="",performer="",currentRoom="";
    long since=Now();
    static long Now(){return (long)(DateTime.UtcNow-new DateTime(1970,1,1)).TotalSeconds;}
    const string Releases="https://github.com/teejksd/RemainThankful-Desktop/releases";
    static bool Valid(string s){return s!=null && Regex.IsMatch(s,@"\A/(show/[A-Za-z0-9_-]{1,100})?\z");}
    static string Clean(string s){
        s=Regex.Replace(s??"",@"[\p{Cc}\p{Cf}]","").Trim();
        return s.Length<=80?s:s.Substring(0,char.IsHighSurrogate(s[78])?78:79)+"…";
    }
    Button brand,reload,miniButton,audioButton,settingsButton;
    NotifyIcon tray=new NotifyIcon();
    bool mini,available,registered,checking;
    Rectangle original;
    Size min;
    FormWindowState originalState;
    readonly Color[] palette={Color.FromArgb(31,127,191),Color.FromArgb(11,125,106),Color.FromArgb(111,76,174),Color.FromArgb(171,68,48)};
    HashSet<string> seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    Dictionary<string,DateTime> notified=new Dictionary<string,DateTime>(StringComparer.OrdinalIgnoreCase);
    void Save(){
        if(testing)return;
        try{Directory.CreateDirectory(Folder);File.WriteAllText(settingsFile,serializer.Serialize(options));}
        catch(IOException){Text="Remain Thankful · Could not save settings";}
        catch(UnauthorizedAccessException){Text="Remain Thankful · Settings folder is read-only";}
    }
    void Script(string code){if(view.CoreWebView2!=null && !view.IsDisposed)view.ExecuteScriptAsync(code);}
    void ApplyOptions(){
        ApplyChrome();CasinoTheme();options.Color=ColorTranslator.ToHtml(Accent);
        if(theatre!=null)theatre.ForeColor=wide?Accent:Color.White;
        Script("window.rtOptions?.("+serializer.Serialize(new {options.Width,options.Height,options.Dim,options.Theme,Colors=Custom,options.Layout,options.FontSize,options.Color,Photo=options.Photo && options.Artist && !options.Private && (rpc!=null || testing),Favorites=!String.IsNullOrWhiteSpace(options.Favorites)})+")");
        UpdateActivity();
    }
    bool installed;
    bool AutoCheck {get{return installed?options.InstalledUpdates:options.Updates;}}
    bool AutoDownload {get{return AutoCheck && (installed?options.InstalledDownload:options.Download);}}
    static bool SameDirectory(string a,string b){
        if(String.IsNullOrWhiteSpace(a)||String.IsNullOrWhiteSpace(b))return false;
        return String.Equals(a.TrimEnd((char)92),b.TrimEnd((char)92),StringComparison.OrdinalIgnoreCase);
    }
    static bool InstalledHere(){
        try{
            string folder=Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\RemainThankfulDesktop","InstallPath",null) as string;
            return SameDirectory(folder,Application.StartupPath);
        }catch(System.Security.SecurityException){return false;}
        catch(UnauthorizedAccessException){return false;}
    }
    void SaveUpdates(bool check,bool download){
        if(installed){options.InstalledUpdates=check;options.InstalledDownload=download;}
        else{options.Updates=check;options.Download=download;}
    }
    void SetupTools(){
        installed=InstalledHere();
        if(!testing && File.Exists(settingsFile)){
            try{options=serializer.Deserialize<Options>(File.ReadAllText(settingsFile))??new Options();}
            catch(Exception){options=new Options();}
        }
        options.Tint=Math.Max(0,Math.Min(3,options.Tint));options.Theme=Math.Max(0,Math.Min(3,options.Theme));
        if(!ValidColors(options.Colors))options.Colors=(string[])presets[0].Clone();
        options.FontSize=Math.Max(11,Math.Min(24,options.FontSize));
        settingsButton=Add("Settings",83,DockStyle.Right,delegate{Preferences();});
        miniButton=Add("Mini",64,DockStyle.Right,delegate{Mini(!mini);});
        audioButton=Add("Audio only",94,DockStyle.Right,delegate{Script("window.rtAudio?.()");view.Focus();});
        listen=Add("♫ Player",82,DockStyle.Right,delegate{view.Focus();Script("window.rtCompact?.(true)");});
        listen.Enabled=miniButton.Enabled=audioButton.Enabled=false;
        var menu=new ContextMenuStrip();
        menu.Items.Add("Show player",null,delegate{Restore();});
        menu.Items.Add("Mute / unmute",null,delegate{Mute();});
        menu.Items.Add("Settings",null,delegate{Restore();Preferences();});
        menu.Items.Add("Exit",null,delegate{Close();});
        tray.Text="Remain Thankful · Preview 14";tray.Icon=Icon;tray.ContextMenuStrip=menu;
        tray.DoubleClick+=delegate{Restore();};tray.BalloonTipClicked+=delegate{Restore();};
        Shown+=delegate{tray.Visible=!testing;KeysOn();};
        Resize+=delegate{if(options.Tray && WindowState==FormWindowState.Minimized && tray.Visible)Hide();};
    }
    void Restore(){Show();if(WindowState==FormWindowState.Minimized)WindowState=FormWindowState.Normal;Activate();}
    void Cleanup(){KeysOff();tray.Visible=false;tray.Dispose();}
    void SetAvailable(bool on){
        available=on;listen.Enabled=on;thanks.Enabled=on;if(!on)thanks.ForeColor=Color.White;
        if(!on && mini)Mini(false);
        theatre.Enabled=audioButton.Enabled=miniButton.Enabled=on;
    }
    void Mini(bool on){
        if(compact)return;
        if(mini==on || (on && (!available || !strip.Visible)))return;
        mini=on;casinoButton.Visible=!on;SizeCasino();
        if(on){
            originalState=WindowState;WindowState=FormWindowState.Normal;
            original=Bounds;min=MinimumSize;MinimumSize=new Size(380,290);
            var area=Screen.FromControl(this).WorkingArea;
            Bounds=new Rectangle(area.Right-506,area.Bottom-380,490,364);
        }
        TopMost=on;
        foreach(var b in new[]{brand,back,reload,discord,theatre,thanks,listen})b.Visible=!on;
        miniButton.Text=on?"Return":"Mini";
        if(!on){MinimumSize=min;Bounds=original;WindowState=originalState;}
        Script("window.rtMini?.("+(on?"true":"false")+")");
        view.Focus();
    }
    void Mute(){if(available)Script("document.querySelector('#mute')?.click()");}
    void Receive(string msg){
        if(String.IsNullOrEmpty(msg)||msg.Length>20000)return;
        EventData d;
        try{d=serializer.Deserialize<EventData>(msg);}catch(Exception){return;}
        if(d==null)return;
        if(d.kind=="preview"){PreviewRoom(d.path);return;}if(d.kind=="compact"){Deck(d.active);return;}
        if(d.kind=="thanks"){thanks.ForeColor=d.active?Accent:Color.White;return;}
        if(d.kind=="split"){options.Width=Math.Max(20,Math.Min(52,d.ratio));options.Height=Math.Max(25,Math.Min(68,d.height));Save();return;}
        if(d.kind=="exit"){Mini(false);return;}
        if(d.kind=="mini"){Mini(!mini);return;}
        if(d.kind=="dim"){options.Dim=!options.Dim;Save();ApplyOptions();return;}
        if(d.kind!="room")return;
        SetAvailable(d.available);
        wide=d.wide;live=d.live;
        path=d.available&&Valid(d.path)?d.path:"";
        channel=path!=""?Clean(d.channel):"";
        performer=live && channel!=""?Clean(d.performer):"";
        portrait=performer!="" && Regex.IsMatch(d.portrait??"",@"\A/(media|av|avatar|avatars)/[a-zA-Z0-9_./-]{1,175}\z") && !d.portrait.Contains("..")?Home+d.portrait.Substring(1):"";
        if(path!="" && options.Resume && path!=options.Last){options.Last=path;Save();}
        theatre.Text=wide?"Exit theatre":"Theatre";theatre.ForeColor=wide?Accent:Color.White;
        audioButton.Text=d.audio?"Video":"Audio only";audioButton.ForeColor=d.audio?Accent:Color.White;
        UpdateActivity();
        if(d.names!=null && !String.IsNullOrWhiteSpace(options.Favorites)){
            var now=new HashSet<string>(d.names.Select(x=>Clean(x).TrimStart('@')),StringComparer.OrdinalIgnoreCase);
            foreach(string raw in options.Favorites.Split(',')){
                string name=raw.Trim().TrimStart('@');DateTime when;
                if(name!="" && now.Contains(name) && !seen.Contains(name) &&
                   (!notified.TryGetValue(name,out when)||DateTime.UtcNow-when>TimeSpan.FromMinutes(10))){
                    notified[name]=DateTime.UtcNow;
                    if(!testing)tray.ShowBalloonTip(5000,"Live on Remain Thankful",name+" is live",ToolTipIcon.Info);
                }
            }
            seen=now;
        }
    }
    void UpdateActivity(){
        string key=options.Private?"private":path;
        if(key!=currentRoom){since=Now();currentRoom=key;}
        string state=options.Private?"Listening to music":channel.Length>0?"Watching "+channel:live?"Watching live music":wide?"Theatre mode":"Browsing";
        string detail=!options.Private && options.Artist && performer!=""?"Live · "+performer:"Remain Thankful";
        string url=options.Private || !Valid(path)?Home:new Uri(new Uri(Home),path).AbsoluteUri;
        Text=(mini?"Mini  ·  ":"")+(!options.Private && channel!=""?channel+"  —  ":"")+"Remain Thankful  ·  Preview 14";
        if(testing)Log(state+" "+detail+" "+url);
        string image=options.Artist && options.Photo && !options.Private?portrait:"";
        if(rpc!=null)rpc.Set(state,url,detail,since,image);
    }
    [DllImport("user32.dll")]static extern bool RegisterHotKey(IntPtr h,int id,uint modifiers,uint vk);
    [DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr h,int id);
    void KeysOff(){if(!registered)return;for(int i=1;i<=3;i++)UnregisterHotKey(Handle,820+i);registered=false;}
    void KeysOn(){
        KeysOff();if(!options.Hotkeys||testing)return;
        registered=true;int id=820;
        foreach(var key in new[]{Keys.M,Keys.P,Keys.R}){
            if(!RegisterHotKey(Handle,++id,0x4003,(uint)key)){
                KeysOff();options.Hotkeys=false;Save();MessageBox.Show(this,"One of these global shortcuts is already in use. Global shortcuts are off.");return;
            }
        }
    }
    protected override void WndProc(ref Message m){
        if(FrameMessage(ref m))return;
        if(m.Msg==0x312 && registered){
            switch(m.WParam.ToInt32()){case 821:Mute();break;case 822:Restore();Mini(!mini);break;case 823:Restore();break;}
        }
        base.WndProc(ref m);
    }
    string StartupFile {get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"RemainThankfulDesktop.lnk");}}
    static void Shortcut(string file){
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic link=shell.CreateShortcut(file);link.TargetPath=Application.ExecutablePath;
        link.WorkingDirectory=Application.StartupPath;link.Save();
    }
    CheckBox Check(Control page,string label,int y,bool value){
        var b=new CheckBox{Text=label,Checked=value,Location=new Point(18,y),AutoSize=true};
        page.Controls.Add(b);return b;
    }
    ComboBox Pick(Control page,string name,int y,int index,params string[] items){
        page.Controls.Add(new Label{Text=name,Left=18,Top=y+4,AutoSize=true});
        var combo=new ComboBox{Left=175,Top=y,Width=264,DropDownStyle=ComboBoxStyle.DropDownList};
        combo.Items.AddRange(items);combo.SelectedIndex=index;page.Controls.Add(combo);return combo;
    }
    void Preferences(){
        using(var dialog=new Form{Text="Settings  ·  Preview 14",Icon=Icon,ClientSize=new Size(500,425),StartPosition=FormStartPosition.CenterParent,Font=new Font("Segoe UI",10),FormBorderStyle=FormBorderStyle.FixedDialog,MinimizeBox=false,MaximizeBox=false,AutoScaleMode=AutoScaleMode.Font}){
            var tabs=new TabControl{Left=12,Top=12,Width=476,Height=350};
            dialog.Controls.Add(tabs);
            var watch=new TabPage("Player");var social=new TabPage("Discord & alerts");var system=new TabPage("Windows");
            var custom=new TabPage("Themes");int priorLayout=options.Layout;int prev=options.Theme;string[] prevColors=options.Colors;
            tabs.TabPages.AddRange(new[]{watch,social,system,custom});
            foreach(TabPage p in tabs.TabPages)p.BackColor=Color.White;
            var theme=Pick(watch,"Website theme",18,options.Theme,"Follow website","Light","Dark","Custom · see Themes");
            var tint=Pick(watch,"Accent",60,options.Tint,"Ocean blue","Pine green","Violet","Rust");
            ThemeEditor(custom,theme,tint);
            var font=Pick(watch,"Chat text",102,options.FontSize-11,Enumerable.Range(11,14).Select(x=>x+" px").ToArray());
            var dim=Check(watch,"Dim chat in theatre until I hover or type",148,options.Dim);
            var resume=Check(watch,"Reopen my last channel on launch",181,options.Resume);
            var intro=Check(watch,"Animate the logo on startup",211,options.Intro);
            watch.Controls.Add(new Label{Left=18,Top=246,Width=425,Height=69,ForeColor=Color.DimGray,Text="Ctrl+T   Theatre      Ctrl+P   Mini player      Ctrl+M   Mute\nCtrl+D   Dim chat      Ctrl+Shift+P   Audio player\nEsc   Return to the main window"});
            var priv=Check(social,"Hide channel and performer on Discord",16,options.Private);
            var artist=Check(social,"Include the current performer when available",49,options.Artist);
            var photo=Check(social,"Show their profile picture when available",78,options.Photo);
            artist.Enabled=!priv.Checked;photo.Enabled=artist.Enabled && artist.Checked;
            priv.CheckedChanged+=delegate{artist.Enabled=!priv.Checked;photo.Enabled=artist.Enabled && artist.Checked;};
            artist.CheckedChanged+=delegate{photo.Enabled=artist.Enabled && artist.Checked;};
            social.Controls.Add(new Label{Left=18,Top=111,Width=425,Height=66,Text="Privacy mode hides names and pictures, and links to the homepage. Otherwise Watch Now opens the current room."});
            social.Controls.Add(new Label{Left=18,Top=178,Width=425,Height=30,Text="Live alerts for performers (comma-separated names)"});
            var names=new TextBox{Left=18,Top=210,Width=422,Text=options.Favorites,MaxLength=400};social.Controls.Add(names);
            social.Controls.Add(new Label{Left=18,Top=250,Width=425,Height=60,ForeColor=Color.DimGray,Text="Alerts use the live room list while the app is open. Leave blank to turn off. Windows notification settings apply."});
            var background=Check(system,"Minimize to the system tray",16,options.Tray);
            var startup=Check(system,"Open this copy when I sign in to Windows",49,File.Exists(StartupFile));
            var updates=Check(system,"Check GitHub for newer previews on launch",82,AutoCheck);
            var download=Check(system,"Download verified installers when available",113,installed?options.InstalledDownload:options.Download);
            download.Enabled=updates.Checked;updates.CheckedChanged+=delegate{download.Enabled=updates.Checked;};
            var auto=Check(system,"Install verified updates when I exit",143,options.InstallOnExit && installed);
            auto.Visible=installed;auto.Enabled=updates.Checked && download.Checked;
            updates.CheckedChanged+=delegate{auto.Enabled=updates.Checked && download.Checked;};
            download.CheckedChanged+=delegate{auto.Enabled=updates.Checked && download.Checked;};
            var hotkeys=Check(system,"Enable global shortcuts",173,options.Hotkeys);
            system.Controls.Add(new Label{Left=18,Top=201,Width=425,Height=43,Text="Ctrl+Alt+M   Mute     Ctrl+Alt+P   Mini player\nCtrl+Alt+R   Restore window",ForeColor=Color.DimGray});
            var update=new Button{Left=18,Top=244,Width=186,Height=36,Text="Check for updates"};
            update.Click+=delegate{CheckUpdates(true);};system.Controls.Add(update);
            var shortcut=new Button{Left=215,Top=244,Width=225,Height=36,Text="Create desktop shortcut"};
            shortcut.Click+=delegate{try{Shortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Remain Thankful.lnk"));shortcut.Text="Shortcut created";}catch(Exception e){MessageBox.Show(dialog,e.Message);}};system.Controls.Add(shortcut);
            system.Controls.Add(new Label{Left=18,Top=284,Width=430,Height=34,ForeColor=Color.DimGray,Text=updateStatus!=""?updateStatus:installed?"Minimizing to the tray keeps the app running.":"Portable copy · Updates require manual installation."});
            var save=new Button{Text="Save",Left=380,Top=374,Width=108,Height=35,DialogResult=DialogResult.OK};
            var cancel=new Button{Text="Cancel",Left=266,Top=374,Width=104,Height=35,DialogResult=DialogResult.Cancel};
            dialog.Controls.AddRange(new Control[]{save,cancel});dialog.AcceptButton=save;dialog.CancelButton=cancel;
            if(testing)dialog.Shown+=delegate{
                foreach(TabPage page in tabs.TabPages){
                    tabs.SelectedTab=page;dialog.Refresh();
                    using(var bitmap=new Bitmap(dialog.Width,dialog.Height)){
                        dialog.DrawToBitmap(bitmap,new Rectangle(Point.Empty,dialog.Size));
                        bitmap.Save("settings"+tabs.SelectedIndex+".png");
                    }
                }
                var editor=custom.Controls.OfType<ComboBox>().OrderBy(x=>x.Top).First();editor.SelectedIndex=3;
                var chat=custom.Controls.OfType<TextBox>().First(v=>v.AccessibleName=="Chat hex");chat.Text="#30204F";
                Log("Editor preview "+(options.Theme==3 && options.Colors[5]=="#30204F"));
                dialog.DialogResult=DialogResult.Cancel;dialog.Close();
            };
            if(dialog.ShowDialog(this)!=DialogResult.OK){options.Layout=priorLayout;options.Theme=prev;options.Colors=prevColors;ApplyOptions();return;}
            options.Intro=intro.Checked;
            options.Theme=theme.SelectedIndex;options.Tint=tint.SelectedIndex;options.FontSize=11+font.SelectedIndex;
            options.Dim=dim.Checked;options.Resume=resume.Checked;options.Last=options.Resume && Valid(path)?path:"/";
            options.Private=priv.Checked;options.Artist=artist.Checked;options.Photo=photo.Checked;options.Favorites=names.Text.Trim();
            options.Tray=background.Checked;SaveUpdates(updates.Checked,download.Checked);if(installed)options.InstallOnExit=auto.Checked;options.Hotkeys=hotkeys.Checked;
            try{if(startup.Checked)Shortcut(StartupFile);else if(File.Exists(StartupFile))File.Delete(StartupFile);}
            catch(Exception e){MessageBox.Show(this,e.Message);}
            Save();ApplyOptions();KeysOn();view.Focus();
        }
    }
    public class Asset {public string name {get;set;} public string digest {get;set;} public long size {get;set;}}
    public class Release {public string tag_name {get;set;} public Asset[] assets {get;set;}}
    async void CheckUpdates(bool manual){
        if(checking)return;checking=true;
        try{
            ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
            using(var web=new WebClient()){
                web.Headers["User-Agent"]="RemainThankfulDesktop/0.14.0";
                string result=await web.DownloadStringTaskAsync(new Uri("https://api.github.com/repos/teejksd/RemainThankful-Desktop/releases?per_page=15"));
                if(IsDisposed || (!manual && !AutoCheck))return;
                var releases=serializer.Deserialize<Release[]>(result);
                var tags=releases.Select(t=>t.tag_name).Where(t=>t!=null && Regex.IsMatch(t,@"^v\d{1,5}\.\d{1,5}\.\d{1,5}(-preview)?$")).OrderByDescending(t=>new Version(t.Substring(1).Split('-')[0]));
                string tag=tags.FirstOrDefault();
                if(tag==null)throw new InvalidDataException();
                if(new Version(tag.Substring(1).Split('-')[0])>new Version(0,14,0)){
                    var assets=releases.First(t=>t.tag_name==tag).assets;
                    var setup=assets==null?null:assets.FirstOrDefault(a=>a.name=="RemainThankful-Setup-x64.exe");
                    if(!assets.Any(a=>a.name=="RemainThankful-Setup-x64.exe.sig" && a.size==384) || setup==null || setup.digest==null || setup.size<1 || setup.size>50000000){
                        if(MessageBox.Show(this,"Version "+tag+" is available. Open GitHub?","Remain Thankful",MessageBoxButtons.YesNo)==DialogResult.Yes)Process.Start(Releases+"/tag/"+tag);
                        return;
                    }
                    if(!AutoDownload && MessageBox.Show(this,"Download "+tag+" from GitHub? You can install it after verification.","Remain Thankful",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
                    var sig=await web.DownloadDataTaskAsync(new Uri(Releases+"/download/"+tag+"/"+setup.name+".sig"));
                    var bytes=await web.DownloadDataTaskAsync(new Uri(Releases+"/download/"+tag+"/"+setup.name));
                    if(IsDisposed || (!manual && !AutoCheck))return;
                    if(bytes.LongLength!=setup.size || !Verified(tag,setup.digest,sig,bytes))throw new InvalidDataException("Update verification failed. No installer was saved.");
                    string dest=Path.Combine(Folder,"RemainThankful-Setup-"+tag+".exe");
                    File.WriteAllBytes(dest,bytes);
                    if(IsDisposed)return;
                    if(AutoInstall){
                        pendingFile=dest;pendingSignature=sig;pendingDigest=setup.digest;pendingVersion=tag;
                        updateStatus=tag+" will install when you exit.";
                        if(manual)MessageBox.Show(this,updateStatus,"Update ready");
                        else tray.ShowBalloonTip(5000,"Update ready",updateStatus,ToolTipIcon.Info);
                        return;
                    }
                    if(MessageBox.Show(this,"The update signature is valid. Close the player and run the "+tag+" installer now? Choose No to show it in Explorer.","Update ready",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes){
                        Process.Start(new ProcessStartInfo(dest){UseShellExecute=true});BeginInvoke(new Action(Close));
                    }else Process.Start("explorer.exe","/select,\""+dest+"\"");
                }else{updateStatus="You have the latest preview.";if(manual)MessageBox.Show(this,updateStatus,"Remain Thankful");}
            }
        }catch(Exception ex){updateStatus=Explain(ex);if(manual && !IsDisposed)MessageBox.Show(this,updateStatus,"Update check");}
        finally{checking=false;}
    }
    async System.Threading.Tasks.Task RunChecks(CoreWebView2 c){
        if(!available){Log("No player");return;}
        var originalOptions=options;bool originalInstall=installed;
        options=serializer.Deserialize<Options>("{\"Updates\":false,\"Download\":false}");
        installed=true;bool pass=AutoCheck && AutoDownload && AutoInstall;
        Preferences();
        Log("Editor cancel "+(options.Theme==0 && options.Colors[5]!="#30204F"));
        SaveUpdates(false,false);options=serializer.Deserialize<Options>(serializer.Serialize(options));
        pass=pass && !AutoCheck && !AutoDownload;
        SaveUpdates(true,false);pass=pass && AutoCheck && !AutoDownload;
        installed=false;pass=pass && !AutoInstall && !AutoCheck && !AutoDownload;
        SaveUpdates(true,true);pass=pass && AutoCheck && AutoDownload && !AutoInstall;
        installed=true;pass=pass && AutoCheck && !AutoDownload;
        pass=pass && SameDirectory(@"D:\My Player\",@"d:\my player") && !SameDirectory(@"D:\My Player",@"D:\My Player (2)") && !SameDirectory(null,Application.StartupPath);
        Log("Update preference tests "+pass);
        installed=originalInstall;options=originalOptions;await CheckAppearance(c);await CheckCasino();

        ZoomFrame();await System.Threading.Tasks.Task.Delay(200);Log("maximized "+WindowState);
        ZoomFrame();await System.Threading.Tasks.Task.Delay(200);Log("restored "+WindowState);
        var frameBefore=Bounds;Full(true);await System.Threading.Tasks.Task.Delay(200);Log("fullscreen "+fullscreen+" "+header.Visible);
        Full(false);await System.Threading.Tasks.Task.Delay(200);Log("bounds restored "+(frameBefore==Bounds));
        using(var shot=new Bitmap(strip.Width,header.Height+strip.Height)){
            header.DrawToBitmap(shot,new Rectangle(0,0,header.Width,header.Height));strip.DrawToBitmap(shot,new Rectangle(0,header.Height,strip.Width,strip.Height));shot.Save("toolbar.png");
        }
        thanks.PerformClick();await System.Threading.Tasks.Task.Delay(200);
        Log("thanks "+await c.ExecuteScriptAsync("document.body.classList.contains('rtHelping')"));
        Log("local thank check "+await c.ExecuteScriptAsync(@"(()=>{const fixture=document.createElement('div');fixture.innerHTML='<button class=likebtn aria-pressed=true aria-label=""Thank Example"">Thanked</button><span class=name>Example</span>';document.querySelector('#talk').append(fixture);window.rtSyncThanks();const marked=fixture.lastChild.classList.contains('rtNoted');fixture.remove();return marked})()"));
        thanks.PerformClick();
        options.Dim=true;options.FontSize=18;options.Width=36;ApplyOptions();
        theatre.PerformClick();await System.Threading.Tasks.Task.Delay(300);
        Log(await c.ExecuteScriptAsync("JSON.stringify([document.body.className,player.offsetWidth,getComputedStyle(document.querySelector('.chat .log')).fontSize,rtDivider.offsetWidth])"));
        theatre.PerformClick();await System.Threading.Tasks.Task.Delay(250);
        Mini(true);await System.Threading.Tasks.Task.Delay(400);
        Log("mini "+TopMost+" "+await c.ExecuteScriptAsync("JSON.stringify([innerWidth,player.offsetWidth,document.querySelector('.talkslot').offsetWidth])"));
        Mini(false);await System.Threading.Tasks.Task.Delay(350);
        options.Width=28;options.Dim=false;ApplyOptions();
        Log("audio "+await c.ExecuteScriptAsync("rtAudio();localStorage.getItem('quality')"));
        Log("restore "+await c.ExecuteScriptAsync("rtAudio();localStorage.getItem('quality')"));
        options.Theme=2;ApplyOptions();await System.Threading.Tasks.Task.Delay(250);
        Log("dark "+await c.ExecuteScriptAsync("document.documentElement.classList.contains('dark')"));
        options.Theme=1;ApplyOptions();await System.Threading.Tasks.Task.Delay(250);
        Log("light "+await c.ExecuteScriptAsync("!document.documentElement.classList.contains('dark')"));
        options.Artist=true;options.Favorites="TestArtist";
        Receive(serializer.Serialize(new {kind="room",available=true,live=true,path="/show/test",channel="Sample",performer="@TestArtist",names=new[]{"@TestArtist"}}));
        Log("alert "+notified.ContainsKey("TestArtist"));
        options.Private=true;UpdateActivity();options.Private=false;UpdateActivity();options.Artist=false;options.Favorites="";
    }
}
