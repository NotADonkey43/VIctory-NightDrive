using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Collections.Generic;
internal static class RuntimeStore {
    // Only the play payload contributes to driver cache identity; offline tools and UI do not.
    static readonly string[] Manifest={
        "7F8D110FFF4AABA15BA50135DAF0584FAA098942DC24F5853ABFC66BD617E19D dstorage.dll",
        "7A5D3C9B5DEE9AC9AC10AF6761F5BB46B498F57C45B87BFA50AAF95210490CD8 dstoragecore.dll",
        "70CD803768353D29F9171501E0F50B45D91A9BA3787519F9EA04EE5EDA762C08 victory-dstorage-bridge.dll",
        "A09CD241955FEED795951558CD58F7A65BC13C63EA995585685FE8FCBA2DA85D bindings.ini",
        "8EFDA0374A4B4DF975FEEEFBEA3D86CAFDD36802A0144C3D261295BD268071C7 concrt140.dll",
        "8A23D826B25B4329522FF451CB52B7F2B34D7F2913CFEB878371CE8BD765FE2D D3D12/D3D12Core.dll",
        "5239850894610071566F7ECEE0B751FDE43C862032D92B99D7D0F596B3433EBD D3D12/microsoft-d3d12-license.txt",
        "495033935C058FC6D318AC257AFDFA910795BF41B7E5BA905A0E7191DC8BD4FA dxcompiler.dll",
        "DB108FFEF7BCECB984BDCCF2B4725719D65B2CE7F1EBC40019DBE6C5A7016E09 dxil.dll",
        "3972DC9744F6499F0F9B2DBF76696F2AE7AD8AF9B23DDE66D6AF86C9DFB36986 LICENSE-Victory.txt",
        "59D325227321D52B9A523EA401CE6787A5D59F78229A0FF3A6F124E5D3445685 msvcp140.dll",
        "1C6522F4D005539109AA040F063659704BFDA94A224142F50942573CFBCF7EC9 msvcp140_1.dll",
        "56318C983ACC3914F8523BE61F6B1F1C91E6C1AE4B6C531169882AA59BAAEC6B msvcp140_2.dll",
        "8B10C6BD4C3C427CE7C8BE96EF0FEF0F8187BC236962BE62A03CAEF834B37DCD msvcp140_atomic_wait.dll",
        "695DBB4921CC1536429D238488CBEE73581357A2FA05BB5C87B0F6AE48EFCACA msvcp140_codecvt_ids.dll",
        "7B6F23E7D6F3AD6292F9308D2B42CDC3D82AE4E9B2ABB55F230279D83BEDD43D streamline/license.txt",
        "F80ECFBCE8A84A5B4C1C59DC5A9F0EE9CF5A989C9FBA3A9486EE874F7595A454 streamline/nis.license.txt",
        "D00B5B0AB29C3CA101B70C3A5ECB3A01B7EF33766A3383A28A18623083E6123E streamline/nvngx_dlss.dll",
        "3027F23CA5A46DD9CB8183FBD522983A86F64D7DAAC5982912BF9F214671F294 streamline/nvngx_dlss.license.txt",
        "8D59D49B36410DD6B62FEF2503A5871D347415BD85D943FA0848563A95DD50C7 streamline/nvngx_dlssg.dll",
        "EBF83C07FB3B2939908C3795D887AFDE3161C89A28BA391724EFC784CE1BDABE streamline/reflex.license.txt",
        "38EEA3B4209AFC455636EA372B5933D65FCC13BECEC6C84D101DCFC4D8648F75 streamline/sl.common.dll",
        "18871EEA87C90345DA97D8109FAA81EA7D5840E8D99B51B55B0E46CFA177F84E streamline/sl.dlss.dll",
        "3ED9538DF724993BEA8A050195A6A78B9C8C8A566D5B05ADE477AAB3C390E90F streamline/sl.dlss_g.dll",
        "B1D7395AEBD7B9722841D64DCF7433680020B6A8E421F851C16D5BA0C2182EDF streamline/sl.interposer.dll",
        "5698C38E722318681F215C9FE68E45B9BEDD51378ACC699D8EEE26E961E57770 streamline/sl.pcl.dll",
        "443577E869352436FF7EC8F4D9C90418D3E95368436CE219261E0F4F07A38122 streamline/sl.reflex.dll",
        "D247B63CF9B93A5769B5AC205E10FE29029C8DDCE1B800159DC6061A36A1C149 vccorlib140.dll",
        "EB1EE979BF02324712346E5BDBFC59C785388BC50D18CC2688AAE4B0734915A0 vcruntime140.dll",
        "A14B4A42A2C6DF04D6D53A8340816023D953406F7F3D94996C7CAB30C414FF63 vcruntime140_1.dll",
        "44A0A0B925242699F2B31BF40A43B54AB3513584DFE7869521D1983E40EA1F06 vcruntime140_threads.dll",
        Engine.Pin + " victory.exe"
    };
    static string Id { get { using(var h=SHA256.Create()) return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(string.Join("\n",Manifest)))).Replace("-",""); } }
    internal static bool Matches(string dir){return Directory.Exists(dir)&&Manifest.All(row=>{string f=Path.Combine(dir,row.Substring(65));return File.Exists(f)&&Engine.Hash(f)==row.Substring(0,64);});}
    internal static string Resolve(string home,string payload,string previous){
        string root=Directory.CreateDirectory(Path.Combine(home,"runtimes")).FullName, id=Id;
        string record=Path.Combine(root,id+".path"), installed=Path.Combine(root,id);
        using(var mutex=new System.Threading.Mutex(false,@"Local\VictoryRuntimeInstall"+id)){
            try{mutex.WaitOne();}catch(System.Threading.AbandonedMutexException){}
            try{
                if(File.Exists(record)) {string pinned=File.ReadAllText(record);if(Path.IsPathRooted(pinned)&&Matches(pinned))return pinned;}
                string selected=installed;
                if(Matches(installed)){} else if(previous!=null&&Matches(previous))selected=Path.GetFullPath(previous);
                else {
                    if(Directory.Exists(installed))throw new IOException("Installed runtime failed integrity check: "+installed);
                    string stage=Directory.CreateDirectory(installed+".tmp-"+Guid.NewGuid().ToString("N")).FullName;
                    try{foreach(string row in Manifest){string name=row.Substring(65),dst=Path.Combine(stage,name);Directory.CreateDirectory(Path.GetDirectoryName(dst));File.Copy(Path.Combine(payload,name),dst);}if(!Matches(stage))throw new IOException("Bundled runtime failed verification.");Directory.Move(stage,installed);}finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
                }
                string tmp=record+".new";File.WriteAllText(tmp,selected);if(File.Exists(record))File.Replace(tmp,record,null);else File.Move(tmp,record);
                return selected;
            }finally{mutex.ReleaseMutex();}
        }
    }
    internal static string Locate(){string home=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Victory Launcher");var parent=Directory.GetParent(Engine.Root.TrimEnd(Path.DirectorySeparatorChar));string previous=parent==null?null:Path.Combine(parent.FullName,"VictoryLauncher-8a4ab52c-ui5","runtime");return Resolve(home,Path.Combine(Engine.Root,"runtime"),previous);}
}
