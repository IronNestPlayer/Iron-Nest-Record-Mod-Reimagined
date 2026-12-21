using System;
using System.IO;
using System.Collections.Generic;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Threading;

[assembly:System.Reflection.AssemblyVersion("1.0.0.0")]
[assembly:System.Reflection.AssemblyInformationalVersion("1.0.0")]
namespace NestRecords {
public static class Controls {
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
    static readonly Stopwatch clock=Stopwatch.StartNew();
    static double Now=>clock.Elapsed.TotalSeconds;
    static double start, next, lockUntil;
    static float delay=-1, first=.36f, step=.045f, lift=.06f, rise=.008f;
    static bool armed,held8,held9,reported,failed;
    static string path,scene="initial";
    static Action<string> logger=Console.WriteLine;
    static void Log(string s){try{logger("[NestRecords] "+s);}catch{Console.WriteLine(s);}}
    static void Config(){
        delay=-1; first=.36f; step=.045f; lift=.06f; rise=.008f;
        try{
            if(!File.Exists(path))return;
            foreach(var line in File.ReadLines(path)){
                var pair=line.Split('=');
                if(pair.Length!=2 || !float.TryParse(pair[1],NumberStyles.Float,CultureInfo.InvariantCulture,out var v)||!float.IsFinite(v))continue;
                switch(pair[0].Trim()){
                    case "DelaySeconds":delay=v<0?-1:Math.Min(300,v);break;
                    case "FirstOffset":first=Math.Clamp(v,-2,2);break;
                    case "Spacing":step=Math.Clamp(v,.01f,.5f);break;
                    case "Lift":lift=Math.Clamp(v,0,.5f);break;
                    case "Rise":rise=Math.Clamp(v,0,.05f);break;
                }
            }
        }catch(Exception e){Log(e.Message);}
    }
    // One entry per successful import in this scene. Failed tracks remain eligible.
    static readonly HashSet<string> loaded=new(StringComparer.OrdinalIgnoreCase);
    static int offset;
    public static void Reset(){loaded.Clear();offset=0;}
    public static bool Filter(List<string> files){
        offset=loaded.Count;
        int skipped=files.RemoveAll(loaded.Contains);
        Log($"Scan: {files.Count} candidates, {skipped} already loaded, {offset} retained.");
        return files.Count>0;
    }
    public static int Slot(int i)=>offset+i;
    public static void Success(string file)=>loaded.Add(file);
    public static bool IsCustom(IList disks,object candidate)=>disks.Contains(candidate);
    public static void Scene(string folder,string name,Action<string> write){
        Reset();lockUntil=0;logger=write;scene=name??"?";path=Path.Combine(folder,"NestRecords.ini");Config();
        start=Now;armed=delay>=0;reported=false;
        Log("Scene "+scene+" | "+(armed?"Auto delay "+delay+"s":"Manual mode")+" | Reimagined 1.0.0 | F8 add, Shift+F8 rebuild, F9 report");
    }
    public static float Distance(int i)=>first+step*i;
    public static float Height(int i)=>lift+rise*i;
    static object Get(object o,string p)=>o.GetType().GetProperty(p).GetValue(o);
    public static void Report(IList disks,bool done){
        Log($"Scene={scene} done={done} armed={armed} tracked={disks.Count}");
        for(int i=0;i<disks.Count;i++){
            try{
                object d=disks[i],t=Get(d,"transform"),pos=Get(t,"position"),par=Get(t,"parent");
                Log($"#{i+1} {Get(d,"name")} self={Get(d,"activeSelf")} active={Get(d,"activeInHierarchy")} position={pos} parent={(par==null?"none":Get(par,"name"))}");
            }catch(Exception e){Log($"#{i+1} unavailable: {e.GetBaseException().Message}");}
        }
    }
    // 0 waits, 1 allows original update, 2 rebuilds, 3 scans without cleanup.
    public static int Step(IList disks,bool done,bool f8,bool f9,double time,bool shift=false){
        bool reload=f8&&!held8, report=f9&&!held9;held8=f8;held9=f9;
        if(done&&!reported){reported=true;lockUntil=time+1;Log("Import attempt finished. F9 reports tracked objects.");}
        if(report)Report(disks,done);
        if(reload){
            if(time<lockUntil){Log("Wait one second and tap F8 again.");return 0;}
            Config();armed=true;reported=false;start=time;lockUntil=time+2;
            Log(shift?"Shift+F8 full rebuild requested.":"F8 scanning for new records.");
            return shift?2:3;
        }
        return !done && armed && time-start>=Math.Max(0,delay)?1:0;
    }
    public static void Arm(){armed=true;reported=false;start=Now-Math.Max(0,delay);}
    public static int Poll(IList disks,bool done){
        try{
            var time=Now;
            if(time<next)return 0;
            next=time+.04;
            GetWindowThreadProcessId(GetForegroundWindow(),out var pid);
            bool focused=pid==(uint)Environment.ProcessId;
            return Step(disks,done,focused&&GetAsyncKeyState(0x77)<0,focused&&GetAsyncKeyState(0x78)<0,time,focused&&GetAsyncKeyState(0x10)<0);
        }catch(Exception e){if(!failed)Log("Control error: "+e.Message);failed=true;return 1;}
    }
}
}
