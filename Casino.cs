using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;

// Play-chip side games. Nothing here touches real money or the website account.
partial class Desktop {
    const int StartChips=1000, MaxChips=1000000000;
    readonly string chipsFile=Path.Combine(Folder,"casino-chips.txt");
    Button casinoButton;
    WebView2 casino;
    bool casinoOpen;
    int chips=StartChips;
    static bool ParseChips(string s,out int n){
        return Int32.TryParse(s,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out n) && n<=MaxChips;
    }
    void LoadChips(){
        if(testing)return;
        try{int n;if(File.Exists(chipsFile) && ParseChips(File.ReadAllText(chipsFile).Trim(),out n))chips=n;}
        catch(IOException){}
        catch(UnauthorizedAccessException){}
    }
    void SaveChips(int n){
        chips=n;if(testing)return;
        try{File.WriteAllText(chipsFile,n.ToString(System.Globalization.CultureInfo.InvariantCulture));}
        catch(IOException){}
        catch(UnauthorizedAccessException){}
    }
    void SizeCasino(){
        if(casino==null)return;
        casino.Visible=casinoOpen&&!fullscreen&&!mini&&!compact;
        casinoButton.ForeColor=casinoOpen?Accent:Color.White;
    }
    void CasinoTheme(){
        if(casino==null||casino.CoreWebView2==null)return;
        var p=Custom??presets[options.Theme==1?3:0];
        string contrast=ColorTranslator.ToHtml(Readable(ColorTranslator.FromHtml(p[3])));
        string on=ColorTranslator.ToHtml(Readable(ColorTranslator.FromHtml(p[6])));
        casino.ExecuteScriptAsync("window.theme?.("+serializer.Serialize(p)+","+options.Layout+","+serializer.Serialize(contrast)+","+serializer.Serialize(on)+")");
        SizeCasino();
    }
    async void ToggleCasino(){
        if(view.CoreWebView2==null)return;
        casinoOpen=!casinoOpen;
        if(casino!=null){SizeCasino();return;}
        try{
            LoadChips();
            casino=new WebView2{Width=310,Dock=DockStyle.Right,DefaultBackgroundColor=BackColor};
            Controls.Add(casino);Controls.SetChildIndex(casino,1);SizeCasino();
            await casino.EnsureCoreWebView2Async(view.CoreWebView2.Environment);
            var core=casino.CoreWebView2;
            core.IsMuted=true;core.Settings.AreHostObjectsAllowed=false;core.Settings.AreDefaultContextMenusEnabled=false;
            core.Settings.AreBrowserAcceleratorKeysEnabled=false;
            core.NewWindowRequested+=(s,e)=>e.Handled=true;
            core.WebMessageReceived+=(s,e)=>{
                string msg;int n;
                try{msg=e.TryGetWebMessageAsString();}catch(ArgumentException){return;}
                if(ParseChips(msg,out n))SaveChips(n);
            };
            core.NavigationCompleted+=delegate{CasinoTheme();casino.ExecuteScriptAsync("window.setChips?.("+chips+")");};
            using(var r=new StreamReader(typeof(Desktop).Assembly.GetManifestResourceStream("Casino.html")))core.NavigateToString(r.ReadToEnd());
        }catch(Exception ex){
            casinoOpen=false;if(casino!=null)casino.Dispose();casino=null;casinoButton.ForeColor=Color.White;
            if(testing)Log(ex.Message);else if(!IsDisposed)MessageBox.Show(this,"Could not open the casino. "+ex.Message);
        }
    }
    async Task CheckCasino(){
        int full=view.Width;
        casinoButton.PerformClick();
        for(int i=0;i<40 && (casino==null||casino.CoreWebView2==null);i++)await Task.Delay(250);
        await Task.Delay(1200);
        if(casino==null||casino.CoreWebView2==null){Log("casino did not open");return;}
        var core=casino.CoreWebView2;
        Log("casino panel "+(casino.Visible && casino.Width==310 && view.Width==full-310));
        foreach(string game in new[]{"","Slots","Blackjack","Roulette"}){
            await core.ExecuteScriptAsync("openGame('"+game+"')");await Task.Delay(300);
            using(var file=File.Create("casino"+game+".png"))await core.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,file);
        }
        await core.ExecuteScriptAsync("setChips(1000);openGame('Slots');el('actions').firstChild.click()");
        await Task.Delay(300);Log("casino bet saved "+(chips==990));
        await Task.Delay(3500);
        Log("casino settled "+(chips.ToString()==await core.ExecuteScriptAsync("busy?-1:chips")));
        casinoButton.PerformClick();await Task.Delay(300);
        Log("casino closed "+(!casino.Visible && view.Width==full));
    }
}
