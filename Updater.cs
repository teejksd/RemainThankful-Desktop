using System;
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

partial class Desktop {
    string pendingFile, pendingVersion, pendingDigest, updateStatus="";
    byte[] pendingSignature;
    bool regularExit;
    bool AutoInstall {get{return installed && AutoDownload && options.InstallOnExit;}}
    const string Silent="/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /NOCLOSEAPPLICATIONS /NORESTARTAPPLICATIONS";

    static bool Verified(string tag,string digest,byte[] signature,byte[] data){
        if(signature==null || signature.Length!=384 || data.Length>50000000)return false;
        using(var sha=SHA256.Create()){
            var actual="sha256:"+BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant();
            if(actual!=digest)return false;
        }
        using(var key=new RSACryptoServiceProvider(new CspParameters(24){Flags=CspProviderFlags.CreateEphemeralKey}))
        using(var file=new StreamReader(typeof(Desktop).Assembly.GetManifestResourceStream("UpdateKey.xml"))){
            key.FromXmlString(file.ReadToEnd());
            var message=Encoding.UTF8.GetBytes("RemainThankfulDesktop/"+tag+"/"+digest.Substring(7));
            return key.VerifyData(message,CryptoConfig.MapNameToOID("SHA256"),signature);
        }
    }
    static string Explain(Exception ex){
        var w=ex as WebException;
        if(w==null)return ex is InvalidDataException?ex.Message:"Update failed ("+ex.GetType().Name+").";
        var response=w.Response as HttpWebResponse;
        if(response==null)return "GitHub request failed ("+w.Status+").";
        if((int)response.StatusCode==429 || response.Headers["X-RateLimit-Remaining"]=="0")return "GitHub rate limit reached. Try again later.";
        return "GitHub returned HTTP "+(int)response.StatusCode+".";
    }
    void InstallPending(){
        if(testing||!regularExit||!AutoInstall||pendingFile==null||!InstalledHere())return;
        try{
            using(var locked=new FileStream(pendingFile,FileMode.Open,FileAccess.Read,FileShare.Read)){
                if(locked.Length>50000000 || !Verified(pendingVersion,pendingDigest,pendingSignature,File.ReadAllBytes(pendingFile)))
                    throw new InvalidDataException("The downloaded file changed. Update cancelled.");
                Process.Start(new ProcessStartInfo(pendingFile,Silent+" /DIR=\""+Application.StartupPath+"\""){UseShellExecute=false});
            }
        }catch(Exception ex){MessageBox.Show(Explain(ex),"Update not installed");}
    }
}
