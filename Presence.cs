using System;
using System.IO;
using System.IO.Pipes;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Collections.Generic;

class Presence : IDisposable {
    const string Logo="https://raw.githubusercontent.com/teejksd/RemainThankful-Desktop/a2885de07f291ec14e584251fd2ad0619b219626/icon.png";
    volatile bool stopped;
    volatile NamedPipeClientStream client;
    public class Activity {
        public string State, Url, Details, Photo;
        public long Start;
        public Activity(string state,string url,string details,long start,string photo){Photo=photo;State=state;Url=url;Details=details;Start=start;}
    }
    public volatile Activity Current;
    public void Set(string state,string url,string details,long start,string photo=""){
        var old=Current;
        if(old==null || old.State!=state || old.Url!=url || old.Details!=details || old.Start!=start || old.Photo!=photo)
           Current=new Activity(state,url,details,start,photo);
    }
    public volatile string Status = "Connecting";
    readonly string id;
    readonly JavaScriptSerializer json = new JavaScriptSerializer();
    public Presence(string appId) { id=appId; Task.Run((Action)Run); }
    public void Dispose() { stopped=true; var c=client; if(c!=null)c.Dispose(); }
    void Send(BinaryWriter w,int op,object obj) {
        byte[] bytes=Encoding.UTF8.GetBytes(json.Serialize(obj));
        w.Write(op); w.Write(bytes.Length); w.Write(bytes); w.Flush();
    }
    void Run() {
        while(!stopped) {
            Status="Waiting for Discord";
            for(int i=0;i<10 && !stopped;i++) {
                bool connected=false;
                try {
                    using(var pipe=new NamedPipeClientStream(".","discord-ipc-"+i,PipeDirection.InOut,PipeOptions.Asynchronous,System.Security.Principal.TokenImpersonationLevel.Identification)) {
                        client=pipe;
                        if(stopped)return;
                        pipe.Connect(150);
                        connected=true;
                        Status="Connecting";
                        Session(pipe);
                    }
                } catch(Exception) { if(connected && Status!="Check ID")Status="Reconnecting"; }
                if(connected)break;
            }
            Thread.Sleep(9000);
        }
    }
    Dictionary<string,object> Receive(BinaryReader r) {
        int op=r.ReadInt32(),n=r.ReadInt32();
        if(n<0 || n>1048576)throw new IOException();
        var obj=json.Deserialize<Dictionary<string,object>>(Encoding.UTF8.GetString(r.ReadBytes(n)));
        obj["_op"]=op; return obj;
    }
    void Session(Stream pipe) {
        var w=new BinaryWriter(pipe); var r=new BinaryReader(pipe);
        Send(w,0,new {v=1,client_id=id});
        bool ready=false;
        Activity last=null;
        var next=DateTime.UtcNow;
        var deadline=next.AddSeconds(15);
        var pending=Task.Run(()=>Receive(r));
        while(!stopped) {
            if(pending.Wait(250)) {
                var data=pending.Result;
                int op=(int)data["_op"]; data.Remove("_op");
                object evt,cmd; data.TryGetValue("evt",out evt); data.TryGetValue("cmd",out cmd);
                if(op==2 || (string)evt=="ERROR") {Status="Check ID";return;}
                if(op==3)Send(w,4,data);
                if((string)evt=="READY")ready=true;
                if((string)cmd=="SET_ACTIVITY"){Status="Connected";deadline=DateTime.MaxValue;}
                pending=Task.Run(()=>Receive(r));
            }
            if(DateTime.UtcNow>deadline)throw new IOException();
            if(ready && last!=Current && DateTime.UtcNow>=next) {
                last=Current;
                Send(w,1,new {cmd="SET_ACTIVITY",args=new {pid=Process.GetCurrentProcess().Id,
                    activity=new {type=3,details=last.Details,state=last.State,buttons=new[]{new {label="Watch Now",url=last.Url}},assets=last.Photo!=""?(object)new {large_image=last.Photo,large_text=last.Details,small_image=Logo,small_text="Remain Thankful"}:new {large_image=Logo,large_text="Remain Thankful"},timestamps=new {start=last.Start}}},nonce=Guid.NewGuid().ToString()});
                next=DateTime.UtcNow.AddSeconds(5);
                deadline=next.AddSeconds(10);
            }
        }
    }
}
