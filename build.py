"""Create the player ZIP using the original Custom Records DLL and pinned NuGet packages."""
from pathlib import Path
import hashlib, os, shutil, subprocess, sys, tempfile, urllib.request, zipfile

ROOT = Path(__file__).resolve().parent
NAME = 'IronNest-Record-Mod-Reimagined-1.0.0'
BASE = 'IronNestFCS.CustomRecords.dll'
DOTNET = os.environ.get('DOTNET', 'dotnet')
CACHE = ROOT / '.cache'
PACKAGES = {
    'mono.cecil': ('0.11.6', 'd2a23832aaa948ba9a01acc42b5726e34c5f995958f1b30d45c0e7c70b3a72d5'),
    'microsoft.net.compilers.toolset': ('4.8.0', '37333f4f1e2ce55e621355d6da651dc23d4cb5f94a8f76b9478816e87f110ad9'),
    'microsoft.netcore.app.ref': ('6.0.36', 'f4b66056820517ca8dc94bbc91d26b6062eeb4c17f70bd8af361cddb2c30971f'),
    'cscore': ('1.2.1.2', '93b497e8812869684ef3bfa09d3dd4897c264e3fee466b8b22c09389c89fbb26'),
    'taglibsharp': ('2.3.0', '3c3f5b55988f69e0bc84dc760feb8351fef4d5c09a322d88462e683d334dfbfc'),
}

def digest(data):
    return hashlib.sha256(data).hexdigest()

def package(name):
    version, expected = PACKAGES[name]
    file = CACHE / f'{name}.{version}.nupkg'
    if not file.exists():
        url = f'https://api.nuget.org/v3-flatcontainer/{name}/{version}/{file.name}'
        with urllib.request.urlopen(url, timeout=120) as r:
            data = r.read()
        if digest(data) != expected:
            raise ValueError('Unexpected download: ' + name)
        file.write_bytes(data)
    if digest(file.read_bytes()) != expected:
        raise ValueError('Unexpected cached package: ' + str(file))
    return zipfile.ZipFile(file)

def build(work, original):
    out = work / 'package'
    for folder in ('Mods', 'UserLibs', 'UserData/CustomRecords'):
        (out / folder).mkdir(parents=True)
    shutil.copyfile(original, work / BASE)
    for name, prefix in [('microsoft.net.compilers.toolset','tasks/netcore/bincore/'),
                         ('microsoft.netcore.app.ref','ref/net6.0/')]:
        with package(name) as z:
            z.extractall(work, [x for x in z.namelist() if x.startswith(prefix)])
    for name, path, dest in [
        ('mono.cecil','lib/netstandard2.0/Mono.Cecil.dll',work),
        ('cscore','lib/net35-client/CSCore.dll',out/'UserLibs'),
        ('taglibsharp','lib/netstandard2.0/TagLibSharp.dll',out/'UserLibs')]:
        with package(name) as z:
            (dest/Path(path).name).write_bytes(z.read(path))
    refs = ['-r:'+str(x.relative_to(work)) for x in sorted((work/'ref/net6.0').glob('*.dll'))]
    def compile_cs(*args):
        subprocess.run([DOTNET,'tasks/netcore/bincore/csc.dll','-nologo','-deterministic',
                        '-optimize+','-nostdlib',*refs,*args],cwd=work,check=True)
    compile_cs('-target:library',ROOT/'src/Controls/Controls.cs','-out:package/UserLibs/NestRecords.Controls.dll')
    compile_cs('-r:Mono.Cecil.dll',ROOT/'src/Builder/Build.cs','-out:Build.dll')
    (work/'Build.runtimeconfig.json').write_text('{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"}}}')
    subprocess.run([DOTNET,'Build.dll'],cwd=work,check=True)
    shutil.copyfile(ROOT/'config/NestRecords.ini',out/'UserData/NestRecords.ini')
    docs = out/'Reimagined-Docs'
    shutil.copytree(ROOT/'licenses',docs/'licenses')
    for item in ['LICENSE','README.md','CHANGELOG.md','CREDITS.md']:
        shutil.copyfile(ROOT/item,docs/item)
    shutil.copyfile(ROOT/'INSTALL.txt',out/'INSTALL.txt')
    def files():
        return sorted(p for p in out.rglob('*') if p.is_file())
    (docs/'SHA256SUMS.txt').write_text(''.join(f'{digest(p.read_bytes())}  {p.relative_to(out).as_posix()}\n' for p in files()))
    target = ROOT/'dist'/(NAME+'.zip')
    target.parent.mkdir(exist_ok=True)
    with zipfile.ZipFile(target,'w',zipfile.ZIP_DEFLATED) as z:
        z.writestr('UserData/CustomRecords/',b'')
        for p in files():
            z.write(p,p.relative_to(out).as_posix())
    print(target)

if __name__ == '__main__':
    if len(sys.argv)!=2:
        sys.exit('Usage: python build.py <original 1.0.3 DLL>')
    original=Path(sys.argv[1]).resolve()
    if digest(original.read_bytes())!='ba592ae3015ee61d16e33b92f8923e7582a2209f7c220347537ebd951924e813':
        sys.exit('Expected original Custom Records v1.0.3. No files changed.')
    CACHE.mkdir(exist_ok=True)
    with tempfile.TemporaryDirectory() as d:
        build(Path(d),original)
