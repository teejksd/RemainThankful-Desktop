using System;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;

partial class Desktop {
    public static string[] Custom;
    static readonly string[][] presets={
        "#10191F #18262F #EBF5FD #71E3BD #12232D #132029 #29404F #AEC4CE".Split(' '),
        "#000000 #111111 #FAFAFA #B4F35E #090909 #050505 #262626 #BDBDBD".Split(' '),
        "#1F152B #312041 #F7ECFF #F6A9D5 #291837 #25192F #503465 #CEBADD".Split(' '),
        "#FAF4EA #FFFDF8 #332920 #945224 #463628 #FFF8EF #EADBC6 #675343".Split(' '),
        "#121B35 #1D2A4D #F1F6FF #74C3FF #102042 #15213E #334D78 #B6C6EF".Split(' ')
    };
    static bool ValidColors(string[] a){return a!=null && a.Length==8 && a.All(x=>Regex.IsMatch(x??"",@"^#[0-9A-Fa-f]{6}$"));}
    public static Color Readable(Color bg){return bg.R*299+bg.G*587+bg.B*114>144000?Color.FromArgb(18,20,26):Color.White;}
    void ApplyChrome(){
        Custom=options.Theme==3 && ValidColors(options.Colors)?options.Colors:null;
        Accent=Custom==null?palette[options.Tint]:ColorTranslator.FromHtml(Custom[3]);
        Color top=Custom==null?Color.FromArgb(26,37,47):ColorTranslator.FromHtml(Custom[4]);
        header.BackColor=top;
        foreach(Control c in header.Controls){
            c.BackColor=c is PictureBox && Readable(top)!=Color.White?Color.FromArgb(28,41,54):top;
            c.ForeColor=Readable(top);
        }
        strip.BackColor=BackColor=Custom==null?Color.FromArgb(45,51,56):ColorTranslator.FromHtml(Custom[1]);
        foreach(Control c in strip.Controls){c.BackColor=strip.BackColor;c.Invalidate();}
    }
    void ThemeEditor(TabPage page, ComboBox theme,ComboBox tint){
        var colors=(string[])options.Colors.Clone();
        var preset=Pick(page,"Load palette",13,0,"Your colors","Harbor","OLED black","Orchid","Parchment","Cobalt");
        string[] labels={"Page","Panels","Text","Accent","Title bar","Chat","Buttons","Secondary text"};
        var hex=new TextBox[8];var chips=new Button[8];
        bool loading=true;
        var note=new Label{Left=16,Top=278,Width=438,Height=40,Text="Select a swatch or enter #RRGGBB. Save to keep your theme."};
        var layout=Pick(page,"Layout theme",278,Math.Max(0,Math.Min(3,options.Layout)),"Original layout","Lounge · top rooms","Console · left chat","Journal · stacked");
        Action preview=delegate{
            if(loading)return;
            bool valid=true;
            for(int i=0;i<8;i++){
                string value=hex[i].Text.Trim().ToUpperInvariant();
                bool ok=Regex.IsMatch(value,@"^#[0-9A-F]{6}$");
                hex[i].BackColor=ok?Color.White:Color.MistyRose;
                if(!ok){valid=false;continue;}
                colors[i]=value;chips[i].BackColor=ColorTranslator.FromHtml(value);
            }
            var owner=page.FindForm();var save=owner==null?null:owner.AcceptButton as Button;if(save!=null)save.Enabled=valid;
            if(!valid){note.Text="Finish each color with # and six hex digits.";return;}
            note.Text="Previewing on the site and toolbar. Save to keep or Cancel to undo.";
            options.Colors=(string[])colors.Clone();options.Theme=3;
            theme.SelectedIndex=3;ApplyOptions();
        };
        for(int i=0;i<8;i++){
            int x=16+(i%2)*224,y=54+(i/2)*54;
            page.Controls.Add(new Label{Left=x,Top=y,AutoSize=true,Text=labels[i]});
            var chip=chips[i]=new Button{Left=x,Top=y+20,Height=26,Width=48,FlatStyle=FlatStyle.Flat,AccessibleName="Pick "+labels[i],UseVisualStyleBackColor=false,BackColor=ColorTranslator.FromHtml(colors[i])};
            chip.FlatAppearance.BorderColor=Color.Silver;
            var box=hex[i]=new TextBox{Left=x+54,Top=y+20,Width=143,Text=colors[i],MaxLength=7,AccessibleName=labels[i]+" hex",CharacterCasing=CharacterCasing.Upper};
            chip.Click+=delegate{using(var pick=new ColorDialog{Color=chip.BackColor,FullOpen=true})if(pick.ShowDialog(page.FindForm())==DialogResult.OK)box.Text="#"+(pick.Color.ToArgb()&0xffffff).ToString("X6");};
            box.TextChanged+=delegate{if(!loading){preset.SelectedIndex=0;preview();}};
            page.Controls.Add(chip);page.Controls.Add(box);
        }
        loading=false;
        preset.SelectedIndexChanged+=delegate{
            if(preset.SelectedIndex<1)return;
            loading=true;for(int i=0;i<8;i++)hex[i].Text=presets[preset.SelectedIndex-1][i];
            loading=false;preview();
        };
        layout.SelectedIndexChanged+=delegate{options.Layout=layout.SelectedIndex;int[] map={0,1,2,4};if(options.Layout>0)preset.SelectedIndex=map[options.Layout];preview();};
        tint.Enabled=theme.SelectedIndex!=3;
        theme.SelectedIndexChanged+=delegate{
            tint.Enabled=theme.SelectedIndex!=3;
            options.Theme=theme.SelectedIndex;ApplyOptions();
        };
    }
    bool compact;
    Button listen;
    Rectangle priorBounds;
    FormWindowState priorState;
    Size priorMinimum;
    bool priorTop;
    void Deck(bool on){
        if(compact==on)return;
        compact=on;
        if(on){
            priorState=WindowState;WindowState=FormWindowState.Normal;
            priorBounds=Bounds;priorMinimum=MinimumSize;priorTop=TopMost;
            MinimumSize=new Size(410,212);TopMost=true;
            var area=Screen.FromControl(this).WorkingArea;
            Bounds=new Rectangle(area.Right-508,area.Bottom-244,488,224);
        }else{
            MinimumSize=priorMinimum;Bounds=priorBounds;WindowState=priorState;TopMost=priorTop;
        }
        strip.Visible=!on;SizeCasino();maximize.Enabled=!on;view.Focus();
    }
    async Task CheckAppearance(CoreWebView2 c){
        options.Theme=3;options.Colors=(string[])presets[2].Clone();options.Colors[5]="#30204F";
        options=serializer.Deserialize<Options>(serializer.Serialize(options));ApplyOptions();
        await Task.Delay(350);
        foreach(int n in new[]{1,2,3,0}){options.Layout=n;ApplyOptions();await Task.Delay(200);Log("Layout "+n+" "+await c.ExecuteScriptAsync("JSON.stringify([getComputedStyle(document.querySelector('#room')).gridTemplateAreas,...['#rooms','.talkslot','.stage'].map(q=>document.querySelector(q).offsetWidth),document.documentElement.scrollWidth,innerWidth])"));}
        Log("CUSTOM "+await c.ExecuteScriptAsync("JSON.stringify(['body','#bar','#talk .chat','.roombox','#player .controls'].map(q=>document.querySelector(q)?getComputedStyle(document.querySelector(q)).backgroundColor:null))"));

        await c.ExecuteScriptAsync("window.rtCompact(true)");await Task.Delay(600);
        Log("COMPACT "+compact+" "+await c.ExecuteScriptAsync("JSON.stringify([innerWidth,innerHeight,document.getElementById('rtDeck').offsetWidth,localStorage.quality])"));
        using(var file=System.IO.File.Create("deck.png"))await c.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,file);
        Log("volume "+await c.ExecuteScriptAsync("(()=>{let v=document.querySelector('#rtDeck').shadowRoot.querySelector('input');v.value=.35;v.dispatchEvent(new Event('input'));return document.querySelector('#vol').value})()"));
        await c.ExecuteScriptAsync("window.rtCompact(false)");await Task.Delay(400);
        Log("RETURN "+!compact+" "+await c.ExecuteScriptAsync("localStorage.quality"));
        options.Theme=0;ApplyOptions();await Task.Delay(200);
        Log("theme cleared "+await c.ExecuteScriptAsync("getComputedStyle(document.body).backgroundColor"));
    }
}

