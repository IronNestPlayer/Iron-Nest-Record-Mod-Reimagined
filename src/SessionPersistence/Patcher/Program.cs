using Mono.Cecil;
using Mono.Cecil.Cil;
using System.Security.Cryptography;
using static Mono.Cecil.Cil.OpCodes;

// Offline patch of the exact installed Incremental Records Test2 build, not game assemblies.
if (args.Length != 3) throw new ArgumentException("Usage: Patcher <Test2 mod DLL> <new Controls DLL> <output mod DLL>");
const string Expected = "A67FBFD7D8148618CB5CB8098C0B1FEE8A47E154B8FC38D97AE9A8121BDF8D59";
if (Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(args[0]))) != Expected) throw new InvalidOperationException("The input is not the inspected Incremental Test2 DLL. Refusing to patch.");
using var m = ModuleDefinition.ReadModule(args[0]);
using var h = ModuleDefinition.ReadModule(args[1]);
var t = m.Types.Single(x => x.Name == "CustomRecordsMod");
var control = h.Types.Single(x => x.FullName == "NestRecords.Controls");
MethodDefinition M(string name) => t.Methods.Single(x => x.Name == name);
MethodReference H(string name) => m.ImportReference(control.Methods.Single(x => x.Name == name));
FieldDefinition F(string name) => t.Fields.Single(x => x.Name == name);
Instruction At(MethodDefinition method, int off) => method.Body.Instructions.Single(i => i.Offset == off);
void Insert(MethodDefinition method, Instruction point, params Instruction[] list) { var il = method.Body.GetILProcessor(); foreach (var i in list) il.InsertBefore(point, i); }
Instruction I(OpCode op) => Instruction.Create(op);
Instruction IMethod(OpCode op, MethodReference p) => Instruction.Create(op, p);
Instruction IField(OpCode op, FieldReference p) => Instruction.Create(op, p);
Instruction IVar(OpCode op, VariableDefinition p) => Instruction.Create(op, p);
Instruction ITarget(OpCode op, Instruction p) => Instruction.Create(op, p);
MethodReference DelegateCtor(TypeReference type)
{
    var c = new MethodReference(".ctor", m.TypeSystem.Void, type) { HasThis = true };
    c.Parameters.Add(new ParameterDefinition(m.TypeSystem.Object));
    c.Parameters.Add(new ParameterDefinition(m.TypeSystem.IntPtr));
    return c;
}
void AddDelegate(MethodDefinition method, Instruction point, MethodReference original, TypeReference delegateType)
    => Insert(method, point, I(Ldnull), IMethod(Ldftn, original), IMethod(Newobj, DelegateCtor(delegateType)));
void ReplaceCall(MethodDefinition method, Instruction point, MethodReference replacement)
{
    if (point.OpCode != Call && point.OpCode != Callvirt) throw new InvalidOperationException("Expected call at " + point);
    point.OpCode = Call; point.Operand = replacement;
}

// A real scene name means a genuine load. Null is the deliberate Shift+F8 cleanup call.
var scene = M("OnSceneWasLoaded");
var oldSceneStart = scene.Body.Instructions.First();
Insert(scene, oldSceneStart, I(Ldarg_2), ITarget(Brfalse, oldSceneStart), ITarget(Br, At(scene, 0x54)));
var deinit = M("OnDeinitializeMelon");
Insert(deinit, deinit.Body.Instructions.Last(), IMethod(Call, H("Reset")));

// Pass playback list into the new control loop to prune old or failed playback objects.
var update = M("OnUpdate");
Insert(update, At(update, 0x06), I(Ldarg_0), IField(Ldfld, F("playbacks")));
ReplaceCall(update, At(update, 0x0c), H("Poll"));

var batch = M("CreateCustomRecordss");
// Remember cover bytes for future restore; no MP3/tag I/O on a cached restore.
Insert(batch, At(batch, 0xc1), IVar(Ldloc, batch.Body.Variables[7]), IVar(Ldloc, batch.Body.Variables[8]), IMethod(Call, H("CacheCover")));
Insert(batch, At(batch, 0xec), IVar(Ldloc, batch.Body.Variables[7]));
ReplaceCall(batch, At(batch, 0xec), H("SlotFor"));
var side = M("ReadSidecarCover");
var origSide = side.Body.Instructions.First();
var pop = I(Pop);
Insert(side, origSide, I(Ldarg_0), IMethod(Call, H("GetCachedCover")), I(Dup), ITarget(Brfalse, pop), I(Ret), pop);

var disk = M("CreateOneDisk");
var decode = At(disk, 0x05);
var originalDecode = (MethodReference)decode.Operand;
var cacheDecode = H("DecodeCached");
AddDelegate(disk, decode, originalDecode, cacheDecode.Parameters[3].ParameterType);
ReplaceCall(disk, decode, cacheDecode);
var cover = At(disk, 0x7f);
var originalCover = (MethodReference)cover.Operand;
var cacheCover = H("BuildCoverCached");
Insert(disk, cover, I(Ldarg_2));
AddDelegate(disk, cover, originalCover, cacheCover.Parameters[2].ParameterType);
ReplaceCall(disk, cover, cacheCover);
// Preserve the native Drag Surface hierarchy: instantiate as a sibling, not a world-space root.
// The original importer immediately detached the new disc; neutralize just that instruction block.
ReplaceCall(disk, At(disk, 0xa6), H("CreateAttachedClone"));
foreach (var off in new[] { 0xba, 0xbc, 0xc1, 0xc2, 0xc3 })
{
    var ins = At(disk, off);
    ins.OpCode = Nop; ins.Operand = null;
}
// Native scene ownership follows the original record, without making detached DDOL objects.
Insert(disk, At(disk, 0xc8), IVar(Ldloc, disk.Body.Variables[4]), I(Ldarg_1), IMethod(Call, H("PlaceInTemplateScene")));
// If the cached native clip survives, skip constructing a new TrackPlayback/callback/AudioClip.
var newPlayback = At(disk, 0x172);
Insert(disk, newPlayback, I(Ldarg_2), IVar(Ldloc, disk.Body.Variables[7]), IMethod(Call, H("AssignCachedClip")), ITarget(Brtrue, At(disk, 0x192)));
var title = At(disk, 0x495);
var originalTitle = (MethodReference)title.Operand;
var cacheTitle = H("ReadTitleCached");
AddDelegate(disk, title, originalTitle, cacheTitle.Parameters[1].ParameterType);
ReplaceCall(disk, title, cacheTitle);
// Register the exact successfully created record and its generated assets before returning true.
Insert(disk, At(disk, 0x55d), I(Ldarg_2), IVar(Ldloc, disk.Body.Variables[4]), IVar(Ldloc, disk.Body.Variables[7]), IVar(Ldloc, disk.Body.Variables[3]), IVar(Ldloc, disk.Body.Variables[8]), IMethod(Call, H("RegisterDisc")));

// Expand short branch encodings after injection so their target distances are always legal.
var longs = new Dictionary<Code, OpCode> { [Code.Br_S]=Br, [Code.Brfalse_S]=Brfalse, [Code.Brtrue_S]=Brtrue, [Code.Beq_S]=Beq, [Code.Bge_S]=Bge, [Code.Bge_Un_S]=Bge_Un, [Code.Bgt_S]=Bgt, [Code.Bgt_Un_S]=Bgt_Un, [Code.Ble_S]=Ble, [Code.Ble_Un_S]=Ble_Un, [Code.Blt_S]=Blt, [Code.Blt_Un_S]=Blt_Un, [Code.Bne_Un_S]=Bne_Un, [Code.Leave_S]=Leave };
foreach (var method in new[]{scene,deinit,update,batch,side,disk})
{
    foreach (var ins in method.Body.Instructions) if (longs.TryGetValue(ins.OpCode.Code, out var wide)) ins.OpCode = wide;
    if (method.Body.MaxStackSize < 16) method.Body.MaxStackSize = 16;
}
var info=m.Assembly.CustomAttributes.Single(x=>x.AttributeType.FullName=="MelonLoader.MelonInfoAttribute");
info.ConstructorArguments[2]=new CustomAttributeArgument(m.TypeSystem.String,"1.2.2");
Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(args[2]))!);
m.Write(args[2]);
Console.WriteLine("Patched Test2 -> Reimagined Records 1.2.2 (session persistence).");



