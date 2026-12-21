using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Mono.Cecil;
using Mono.Cecil.Cil;
using static Mono.Cecil.Cil.OpCodes;
// Build-time only. Run from the directory containing the unmodified v1.0.3 DLL.
class Build {
 static void Main(){
 const string file="IronNestFCS.CustomRecords.dll";
 if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file)))!="BA592AE3015EE61D16E33B92F8923E7582A2209F7C220347537EBD951924E813")throw new Exception("Unexpected input version");
 using var m=ModuleDefinition.ReadModule(file);
 using var h=ModuleDefinition.ReadModule("package/UserLibs/NestRecords.Controls.dll");
 var t=m.Types.Single(x=>x.Name=="CustomRecordsMod");
 MethodDefinition M(string n)=>t.Methods.Single(x=>x.Name==n);
 MethodReference H(string n)=>m.ImportReference(h.Types.Single(x=>x.Name=="Controls").Methods.Single(x=>x.Name==n));
 FieldDefinition F(string n)=>t.Fields.Single(x=>x.Name==n);
 var msg=m.GetMemberReferences().OfType<MethodReference>().First(x=>x.Name=="Msg"&&x.Parameters.Count==1&&x.Parameters[0].ParameterType.Name=="String");
 var dir=m.GetMemberReferences().OfType<MethodReference>().First(x=>x.Name=="get_UserDataDirectory");
 var action=H("Scene").Parameters[2].ParameterType;
 var ctor=new MethodReference(".ctor",m.TypeSystem.Void,action){HasThis=true};
 ctor.Parameters.Add(new ParameterDefinition(m.TypeSystem.Object));ctor.Parameters.Add(new ParameterDefinition(m.TypeSystem.IntPtr));
 var scene=M("OnSceneWasLoaded");
 var il=scene.Body.GetILProcessor();
 var end=scene.Body.Instructions.Last();
 void Add(Instruction i)=>il.InsertBefore(end,i);
 Add(il.Create(Ldarg_2));Add(il.Create(Brfalse,end));Add(il.Create(Call,dir));Add(il.Create(Ldarg_2));Add(il.Create(Ldnull));Add(il.Create(Ldftn,msg));
 Add(il.Create(Newobj,ctor));Add(il.Create(Call,H("Scene")));
 var update=M("OnUpdate");
 il=update.Body.GetILProcessor();end=update.Body.Instructions.First();
 var clean=il.Create(Ldarg_0);var scan=il.Create(Ldarg_0);
 Add(il.Create(Ldarg_0));Add(il.Create(Ldfld,F("diskClones")));Add(il.Create(Ldarg_0));Add(il.Create(Ldfld,F("done")));
 Add(il.Create(Call,H("Poll")));Add(il.Create(Switch,new[]{il.Create(Ret),end,clean,scan}));
 var stop=((Instruction[])end.Previous.Operand)[0];Add(stop);
 Add(clean);Add(il.Create(Ldc_I4_M1));Add(il.Create(Ldnull));Add(il.Create(Call,scene));Add(il.Create(Call,H("Reset")));
 Add(scan);Add(il.Create(Ldc_I4_0));Add(il.Create(Stfld,F("done")));
 foreach(var field in new[]{"reportedMissing","candidatesLogged"}){
   Add(il.Create(Ldarg_0));Add(il.Create(Ldc_I4_0));Add(il.Create(Stfld,F(field)));
 }
 Add(il.Create(Ldarg_0));Add(il.Create(Call,(MethodReference)scene.Body.Instructions.Single(x=>x.Offset==106).Operand));
 Add(il.Create(Stfld,F("sceneLoadedAt")));Add(il.Create(Call,H("Arm")));Add(il.Create(Ret));
 // Exclude live custom discs even after they're moved onto the drag surface.
 var find=M("FindRecordDiskTemplate");
 il=find.Body.GetILProcessor();end=find.Body.Instructions.Single(x=>x.Offset==0x196);
 Add(il.Create(Ldarg_0));Add(il.Create(Ldfld,F("diskClones")));
 Add(il.Create(Ldloc,find.Body.Variables[12]));Add(il.Create(Call,H("IsCustom")));
 Add(il.Create(Brtrue,find.Body.Instructions.Single(x=>x.Offset==0x22f)));
 var batch=M("CreateCustomRecordss");
 Instruction At(int offset)=>batch.Body.Instructions.Single(x=>x.Offset==offset && offset!=0);
 il=batch.Body.GetILProcessor();end=At(0x71);
 // Filter before artwork or audio is read. No candidates means no work.
 Add(il.Create(Ldloc_1));Add(il.Create(Call,H("Filter")));Add(il.Create(Brfalse,At(0x89)));
 end=At(0xde);Add(il.Create(Call,H("Slot")));
 end=At(0xe5);Add(il.Create(Ldloc,batch.Body.Variables[7]));Add(il.Create(Call,H("Success")));
 foreach(var i in batch.Body.Instructions){
    if(i.OpCode==Leave_S)i.OpCode=Leave;
 }

 var disk=M("CreateOneDisk");
 var instructions=disk.Body.Instructions;
 var start=instructions.Single(x=>x.Offset==0x11b);
 var height=instructions.Single(x=>x.Offset==0x143);
 var index=disk.Parameters.Single(x=>x.Name=="index");
 foreach(var x in instructions.Where(x=>x.Offset>0x11b&&x.Offset<0x12e).ToArray())instructions.Remove(x);
 il=disk.Body.GetILProcessor();
 start.OpCode=Ldarg;start.Operand=index;il.InsertAfter(start,il.Create(Call,H("Distance")));
 height.OpCode=Ldarg;height.Operand=index;il.InsertAfter(height,il.Create(Call,H("Height")));
 // Keep the original assembly identity for interoperability and upgrades.
 const string title="Iron Nest Record Mod - Reimagined";
 foreach(var a in m.Assembly.CustomAttributes){
   void Set(int index,string value)=>a.ConstructorArguments[index]=new CustomAttributeArgument(m.TypeSystem.String,value);
   switch(a.AttributeType.Name){
     case "MelonInfoAttribute":
       Set(1,title);Set(2,"1.0.0");Set(3,"Reimagined contributors (original by svr2kos2)");break;
     case "AssemblyTitleAttribute":case "AssemblyProductAttribute":Set(0,title);break;
     case "AssemblyInformationalVersionAttribute":Set(0,"1.0.0");break;
   }
 }
 m.Write("package/Mods/"+file);
 }
}
