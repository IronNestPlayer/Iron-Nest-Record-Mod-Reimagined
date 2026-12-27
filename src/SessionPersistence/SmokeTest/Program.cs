using System.Reflection;
using System.Runtime.Loader;
using NestRecords;
string game = args[0];
AssemblyLoadContext.Default.Resolving += (ctx,name) => {
 foreach (string sub in new[]{"MelonLoader/net6","MelonLoader/Il2CppAssemblies"}) {
   string p=Path.Combine(game,sub,name.Name+".dll");
   if(File.Exists(p)) return ctx.LoadFromAssemblyPath(p);
 }
 return null;
};
Run();
static void Run() {
 int count=0;
 float[] Decode(string path,out int channels,out int rate) {
   count++; channels=2; rate=44100; return new float[]{.1f,.2f,.3f,.4f};
 }
 var a=Controls.DecodeCached("synthetic.wav",out int channelsA,out int rateA,Decode);
 var b=Controls.DecodeCached("synthetic.wav",out int channelsB,out int rateB,Decode);
 if(count!=1 || !ReferenceEquals(a,b) || channelsA!=2||channelsB!=2||rateA!=44100||rateB!=44100) throw new Exception("PCM cache failure");
 Console.WriteLine("PASS: one decode, same PCM array, same channel count and sample rate.");
}
