// SPDX-License-Identifier: MPL-2.0
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;

[assembly: AssemblyTitle("NYX Sensor Engine")]
[assembly: AssemblyProduct("NYX Sensor Engine")]
[assembly: AssemblyVersion("0.1.0.0")]
[assembly: AssemblyFileVersion("0.1.0.0")]
[assembly: AssemblyInformationalVersion("0.1.0")]
class NyxSensors {
    static bool standalone;
    const int Size=524288;
    static List<object> rows=new List<object>();
    static int device,seq;
    static MemoryMappedViewAccessor view;
    static Stopwatch since=Stopwatch.StartNew();
    static int beat;
    static bool Running() {
        if(standalone)return true;
        int b=view.ReadInt32(4);
        if(b!=beat){ beat=b; since.Restart(); }
        return view.ReadInt32(0)==0 && since.ElapsedMilliseconds<15000;
    }
    static void Send(object packet) {
        byte[] bytes=Encoding.UTF8.GetBytes(new JavaScriptSerializer().Serialize(packet));
        if(bytes.Length>Size) throw new InvalidDataException();
        if(standalone){Console.WriteLine(Encoding.UTF8.GetString(bytes));return;}
        view.Write(8,++seq); Thread.MemoryBarrier();
        view.Write(12,bytes.Length);
        view.WriteArray<byte>(16,bytes,0,bytes.Length);
        Thread.MemoryBarrier(); if(standalone){Console.WriteLine(Encoding.UTF8.GetString(bytes));return;}
        view.Write(8,++seq);
    }
    static Type hw, sensor;
    static object Get(Type t,object o,string name) {
        return t.GetProperty(name).GetValue(o,null);
    }
    static void Visit(object h,string parent) {
        if(!Running() || rows.Count>=512)return;
        string group=parent;
        switch(Get(hw,h,"HardwareType").ToString()){
            case "Cpu":group="CPU";break;
            case "GpuIntel":case "GpuAmd":case "GpuNvidia":group="GPU";break;
            case "Motherboard":case "SuperIO":group="Deska";break;
            case "Storage":group="Disk";break;
            case "Memory":group="RAM";break;
        }
        string id="d"+(++device);
        hw.GetMethod("Update").Invoke(h,null);
        int i=0;
        foreach(object s in (IEnumerable)Get(hw,h,"Sensors")){
            if(rows.Count>=512)break;
            string kind=Get(sensor,s,"SensorType").ToString();
            if(group==null || !Regex.IsMatch(kind,"^(Temperature|Clock|Power|Voltage|Fan|Load)$"))continue;
            object v=Get(sensor,s,"Value");
            if(v!=null && (Double.IsNaN(Convert.ToDouble(v))||Double.IsInfinity(Convert.ToDouble(v))))v=null;
            rows.Add(new {group=group,device=id,model=Get(hw,h,"Name"),ordinal=i++,name=Get(sensor,s,"Name"),type=kind,value=v});
        }
        foreach(object sub in (IEnumerable)Get(hw,h,"SubHardware"))Visit(sub,group);
    }
    static void Collect(){
        Assembly a=Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"LibreHardwareMonitorLib.dll"));
        string ns="LibreHardwareMonitor.Hardware.";
        hw=a.GetType(ns+"IHardware",true); sensor=a.GetType(ns+"ISensor",true);
        Type t=a.GetType(ns+"Computer",true);
        object pc=Activator.CreateInstance(t);
        foreach(string key in new[]{"Cpu","Gpu","Motherboard","Storage","Memory"})
            t.GetProperty("Is"+key+"Enabled").SetValue(pc,true,null);
        try{
            t.GetMethod("Open",Type.EmptyTypes).Invoke(pc,null);
            while(Running()){
                rows.Clear();device=0;
                foreach(object h in (IEnumerable)Get(t,pc,"Hardware"))Visit(h,null);
                if(!Running())break;
                Send(new {schema=1,timestamp=DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),rows=rows});
                if(standalone)break;
                for(int i=0;i<20 && Running();i++)Thread.Sleep(100);
            }
        }finally{t.GetMethod("Close",Type.EmptyTypes).Invoke(pc,null);}
    }
    static int Main(string[] args){
        if(args.Length==1 && args[0]=="--help"){
            Console.WriteLine("NYX Sensor Engine 0.1.0   --json | --help | SESSION_TOKEN");return 0;
        }
        if(args.Length==1 && args[0]=="--json"){
            standalone=true;
            Console.OutputEncoding=new UTF8Encoding(false);
            try{Collect();return 0;}
            catch(Exception e){Console.Error.WriteLine(e.GetBaseException().GetType().Name);return 3;}
        }
        if(args.Length!=1 || !Regex.IsMatch(args[0],"^[a-f0-9]{32}$"))return 2;
        try{
            using(var map=MemoryMappedFile.OpenExisting(@"Local\NYX03_"+args[0],MemoryMappedFileRights.ReadWrite))
            using(view=map.CreateViewAccessor(0,Size+16)){
                try{if(Running())Collect();}
                catch(Exception e){Send(new {error=e.GetBaseException().GetType().Name});return 3;}
            }
        }catch{return 4;}
        return 0;
    }
}
