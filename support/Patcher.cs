using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using Mono.Cecil;
using Mono.Cecil.Cil;

public static class LoriaPatcher {
 public const string Supported="B8411409BFC5FC63716C838872D3734101A39C5C55D9D9D210D1EF224C00D702";
 static string Hash(string file){using(var sha=SHA256.Create())using(var s=File.OpenRead(file))return BitConverter.ToString(sha.ComputeHash(s)).Replace("-","");}
 static IEnumerable<TypeDefinition> All(IEnumerable<TypeDefinition> ts){foreach(var t in ts){yield return t;foreach(var n in All(t.NestedTypes))yield return n;}}
 public static string Build(string original,string runtime,string output) {
  if(Hash(original)!=Supported)throw new InvalidDataException("Unsupported Loria build. No game files were changed.");
  var resolver=new DefaultAssemblyResolver();resolver.AddSearchDirectory(Path.GetDirectoryName(original));resolver.AddSearchDirectory(Path.GetDirectoryName(runtime));
  using(var a=AssemblyDefinition.ReadAssembly(original,new ReaderParameters{AssemblyResolver=resolver}))
  using(var r=AssemblyDefinition.ReadAssembly(runtime)) {
   var rt=r.MainModule.Types.Single(t=>t.FullName=="LoriaCmdPause.Runtime");
   Func<string,MethodReference> hook=name=>a.MainModule.ImportReference(rt.Methods.Single(m=>m.Name==name));
   int input=0,guards=0,timing=0;
   foreach(var t in All(a.MainModule.Types))foreach(var m in t.Methods.Where(x=>x.HasBody)) {
    foreach(var i in m.Body.Instructions) {
     var call=i.Operand as MethodReference;if(call==null)continue;
     if(call.DeclaringType.FullName=="UnityEngine.Input" && call.Parameters.Count==1 && ((call.Parameters[0].ParameterType.FullName=="UnityEngine.KeyCode" && new[]{"GetKey","GetKeyDown","GetKeyUp"}.Contains(call.Name)) || call.Name=="GetAxis")){i.Operand=hook(call.Name);input++;}
     if(call.DeclaringType.FullName=="UnityEngine.Time"&&call.Name=="set_timeScale"){i.Operand=hook("SetTimeScale");timing++;}
    }
    bool simulation=t.Namespace.StartsWith("AI.")||t.Namespace.StartsWith("Entities.")||t.Namespace.StartsWith("Effects")||t.Namespace.StartsWith("EventManagement.");
    if(simulation && new[]{"Update","LateUpdate","FixedUpdate"}.Contains(m.Name)&&m.ReturnType.FullName=="System.Void"&&m.Parameters.Count==0) {
     var il=m.Body.GetILProcessor();
     if(t.FullName=="Entities.Components.Production" && m.Name=="Update") {
      // Keep queue activation, population reservation and UI notifications alive.
      // Stop before either task progress or completion; incoming branches hit the guard.
      var boundary=m.Body.Instructions.Single(i=>i.Offset==0x157);
      if(boundary.OpCode!=OpCodes.Ldarg_0)throw new InvalidDataException("Unexpected production boundary.");
      var resume=il.Create(OpCodes.Ldarg_0);
      boundary.OpCode=OpCodes.Call;boundary.Operand=hook("IsPaused");
      var branch=il.Create(OpCodes.Brfalse,resume);var stop=il.Create(OpCodes.Ret);
      il.InsertAfter(boundary,branch);il.InsertAfter(branch,stop);il.InsertAfter(stop,resume);
     } else {
      var first=m.Body.Instructions[0];il.InsertBefore(first,il.Create(OpCodes.Call,hook("IsPaused")));il.InsertBefore(first,il.Create(OpCodes.Brfalse,first));il.InsertBefore(first,il.Create(OpCodes.Ret));
     }
     guards++;
    }
   }
   var cursor=a.MainModule.Types.Single(t=>t.FullName=="CursorControl");
   var cursorTick=cursor.Methods.Single(m=>m.Name=="FixedUpdate");
   foreach(var instruction in cursorTick.Body.Instructions) {
    var call=instruction.Operand as MethodReference;
    if(call!=null && call.DeclaringType.FullName=="UnityEngine.Time" && call.Name=="get_time")
     instruction.Operand=new MethodReference("get_unscaledTime",call.ReturnType,call.DeclaringType){HasThis=false};
   }
   if(cursor.Methods.Any(m=>m.Name=="LateUpdate"))throw new InvalidDataException("Unexpected cursor LateUpdate handler.");
   var cursorFrame=new MethodDefinition("LateUpdate",MethodAttributes.Private|MethodAttributes.HideBySig,a.MainModule.TypeSystem.Void);
   cursor.Methods.Add(cursorFrame);
   var cursorIL=cursorFrame.Body.GetILProcessor();var cursorEnd=cursorIL.Create(OpCodes.Ret);
   cursorIL.Append(cursorIL.Create(OpCodes.Call,hook("IsPaused")));
   cursorIL.Append(cursorIL.Create(OpCodes.Brfalse,cursorEnd));
   cursorIL.Append(cursorIL.Create(OpCodes.Ldarg_0));
   cursorIL.Append(cursorIL.Create(OpCodes.Call,cursorTick));
   cursorIL.Append(cursorEnd);
   var camera=a.MainModule.Types.Single(t=>t.FullName=="MainCamera");
   foreach(var pair in new[]{new[]{"Update","Tick"},new[]{"OnDestroy","Reset"}}){var method=camera.Methods.Single(m=>m.Name==pair[0]);method.Body.GetILProcessor().InsertBefore(method.Body.Instructions[0],Instruction.Create(OpCodes.Call,hook(pair[1])));}
   if(camera.Methods.Any(m=>m.Name=="OnGUI"))throw new InvalidDataException("Unexpected OnGUI handler.");
   var gui=new MethodDefinition("OnGUI",MethodAttributes.Private|MethodAttributes.HideBySig,a.MainModule.TypeSystem.Void);camera.Methods.Add(gui);gui.Body.Instructions.Add(Instruction.Create(OpCodes.Call,hook("Draw")));gui.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
   if(input<10||guards<10||timing==0)throw new InvalidDataException("Expected patch points were not found.");
   a.Write(output);return input+" input calls, "+guards+" simulation guards, "+timing+" time setters patched.";
  }
 }
 public static string Install(string dir,string support) {
  string managed=Path.Combine(dir,"Loria_Data/Managed"), target=Path.Combine(managed,"Assembly-CSharp.dll"), backup=target+".cmdpause-original", stamp=target+".cmdpause-sha256", runtime=Path.Combine(managed,"Loria.CmdPause.Runtime.dll");
  if(System.Diagnostics.Process.GetProcessesByName("Loria").Length!=0)throw new IOException("Close Loria before installing or updating the mod. Save your game first.");
  bool installed=File.Exists(stamp)&&File.Exists(backup)&&Hash(target)==File.ReadAllText(stamp).Trim();
  if(!installed&&Hash(target)!=Supported)throw new InvalidDataException("Unrecognized or modified game build. No files changed.");
  if(File.Exists(backup)&&Hash(backup)!=Supported)throw new InvalidDataException("Existing backup does not match this build.");
  string temp=target+".cmdpause-new";string result=Build(installed?backup:target,Path.Combine(support,"Loria.CmdPause.Runtime.dll"),temp);
  if(!File.Exists(backup))File.Copy(target,backup);
  try{File.Copy(Path.Combine(support,"Loria.CmdPause.Runtime.dll"),runtime,true);File.WriteAllText(stamp,Hash(temp));File.Replace(temp,target,null);}
  catch{if(File.Exists(stamp))File.Delete(stamp);throw;}
  return result;
 }
 public static void Uninstall(string dir) {
  if(System.Diagnostics.Process.GetProcessesByName("Loria").Length!=0)throw new IOException("Close Loria before uninstalling.");
  string target=Path.Combine(dir,"Loria_Data/Managed/Assembly-CSharp.dll"),backup=target+".cmdpause-original",stamp=target+".cmdpause-sha256";
  if(!File.Exists(backup)||Hash(backup)!=Supported)throw new InvalidDataException("A verified original backup was not found.");
  if(Hash(target)!=Supported&&(!File.Exists(stamp)||Hash(target)!=File.ReadAllText(stamp).Trim()))throw new InvalidDataException("The game changed after installation. Restore through your game store to avoid overwriting an update.");
  string temp=target+".restore";File.Copy(backup,temp,true);File.Replace(temp,target,null);
  if(File.Exists(stamp))File.Delete(stamp);
  string runtime=Path.Combine(Path.GetDirectoryName(target),"Loria.CmdPause.Runtime.dll");if(File.Exists(runtime))File.Delete(runtime);
 }
}
