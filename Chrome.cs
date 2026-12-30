using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

partial class Desktop {
    readonly Panel header=new Panel();
    readonly Label caption=new Label();
    Button maximize,thanks;
    bool customFrame,fullscreen;
    [DllImport("user32.dll")] static extern bool ReleaseCapture();
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hwnd,int msg,IntPtr w,IntPtr l);

    void BuildHeader(){
        header.BackColor=Color.FromArgb(26,37,47);
        header.Dock=DockStyle.Top;header.Height=46;
        var logo=new PictureBox{Width=78,Dock=DockStyle.Left,SizeMode=PictureBoxSizeMode.Zoom,Padding=new Padding(10,4,6,4)};
        using(var stream=typeof(Desktop).Assembly.GetManifestResourceStream("logo-bar.png"))
        using(var art=Image.FromStream(stream))logo.Image=new Bitmap(art);
        caption.Dock=DockStyle.Fill;caption.AutoEllipsis=true;caption.TextAlign=ContentAlignment.MiddleLeft;
        caption.Font=new Font("Segoe UI",9,FontStyle.Bold);caption.ForeColor=Color.White;caption.UseMnemonic=false;
        caption.Padding=new Padding(8,0,0,0);caption.Text=Text;
        TextChanged+=delegate{caption.Text=Text;};
        header.Controls.Add(caption);header.Controls.Add(logo);
        foreach(Control b in new Control[]{caption,logo,header}){
            b.MouseDown+=(s,e)=>{
                if(e.Button!=MouseButtons.Left)return;
                if(e.Clicks>1){ZoomFrame();return;}
                ReleaseCapture();SendMessage(Handle,0xA1,new IntPtr(2),IntPtr.Zero);
            };
        }
        HeaderButton("−","Minimize",delegate{WindowState=FormWindowState.Minimized;});
        maximize=HeaderButton("□","Maximize or restore",delegate{ZoomFrame();});
        HeaderButton("×","Close",delegate{Close();}).FlatAppearance.MouseOverBackColor=Color.Firebrick;
        Controls.Add(header);
        customFrame=true;
        Resize+=delegate{FrameSizing();};
        FrameSizing();
        thanks=Add("♥ Thanks",94,DockStyle.Left,delegate{view.Focus();Script("window.rtThanks?.()");});
        thanks.Enabled=false;strip.Controls.SetChildIndex(thanks,strip.Controls.GetChildIndex(reload));
    }
    Button HeaderButton(string label,string name,EventHandler handler){
        var b=new Button{Text=label,AccessibleName=name,Dock=DockStyle.Right,FlatStyle=FlatStyle.Flat,
            BackColor=header.BackColor,ForeColor=Color.White,Font=new Font("Segoe UI",14),Width=44};
        b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=Color.FromArgb(60,75,90);
        b.Click+=handler;header.Controls.Add(b);return b;
    }
    void FrameSizing(){
        if(maximize==null)return;
        bool zoomed=WindowState==FormWindowState.Maximized;
        maximize.Text=zoomed?"❐":"□";
        Padding=fullscreen?Padding.Empty:new Padding(zoomed?SystemInformation.FrameBorderSize.Width+4:5);
    }
    void ZoomFrame(){
        if(!fullscreen && !compact)WindowState=WindowState==FormWindowState.Maximized?FormWindowState.Normal:FormWindowState.Maximized;
    }
    bool FrameMessage(ref Message m){
        if(!customFrame||fullscreen)return false;
        if(m.Msg==0x83 && m.WParam!=IntPtr.Zero){m.Result=IntPtr.Zero;return true;}
        if(m.Msg==0x84 && WindowState==FormWindowState.Normal){
            var p=PointToClient(new Point(unchecked((int)m.LParam.ToInt64())));
            bool l=p.X<5,r=p.X>=ClientSize.Width-5,t=p.Y<5,b=p.Y>=ClientSize.Height-5;
            int hit=t?(l?13:r?14:12):b?(l?16:r?17:15):l?10:r?11:0;
            if(hit!=0){m.Result=new IntPtr(hit);return true;}
        }
        if(m.Msg==0x319 && available && ContainsFocus){
            int key=((int)m.LParam.ToInt64()>>16)&0xfff;
            if(key==14 || key==46 || key==47){
                Script("window.rtMedia?.("+key+")");m.Result=new IntPtr(1);return true;
            }
        }
        return false;
    }
}
