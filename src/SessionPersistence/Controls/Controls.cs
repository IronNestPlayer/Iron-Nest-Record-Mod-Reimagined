using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using UnityEngine.SceneManagement;
using UObj = UnityEngine.Object;

namespace NestRecords;

public delegate float[] DecodeAudio(string path, out int channels, out int sampleRate);

public static class Controls
{
    // Retain the proven foreground-only hotkey implementation from Incremental Test2.
    [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint pid);
    private static readonly Stopwatch Clock = Stopwatch.StartNew();
    private static double Now => Clock.Elapsed.TotalSeconds;
    private static double start, next, lockUntil, nextSweep, sceneReadyAt;
    private static float delay = -1, first = .36f, step = .045f, lift = .06f, rise = .008f;
    private static bool armed, held8, held9, reported = true, failed, initialAutoDone;
    private static string path, scene = "initial";
    private static Action<string> logger = Console.WriteLine;
    private enum ImportMode { None, Scan, Restore }
    private static ImportMode mode;
    private static int decodeCount, audioCacheHits, restoredCount;

    // Each file has one reference to its decoded PCM; TrackPlayback uses that same array.
    // Native AudioClip and Texture2D references stay alive through ordinary scene unloads.
    private sealed class Entry
    {
        public string Path;
        public int Slot = -1;
        public bool Imported, Attempted;
        public GameObject Disk;
        public float[] Samples;
        public int Channels, Rate;
        public byte[] Cover;
        public string Title;
        public Texture2D Texture;
        public AudioClip Clip;
        public object Playback;
    }
    private static readonly Dictionary<string, Entry> Entries = new(StringComparer.OrdinalIgnoreCase);

    private static void Log(string s)
    {
        try { logger("[NestRecords] " + s); }
        catch { Console.WriteLine(s); }
    }

    private static void Config()
    {
        delay = -1; first = .36f; step = .045f; lift = .06f; rise = .008f;
        try
        {
            if (!File.Exists(path)) return;
            foreach (var line in File.ReadLines(path))
            {
                var pair = line.Split('=');
                if (pair.Length != 2 || !float.TryParse(pair[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var v) || !float.IsFinite(v)) continue;
                switch (pair[0].Trim())
                {
                    case "DelaySeconds": delay = v < 0 ? -1 : Math.Min(300, v); break;
                    case "FirstOffset": first = Math.Clamp(v, -2, 2); break;
                    case "Spacing": step = Math.Clamp(v, .01f, .5f); break;
                    case "Lift": lift = Math.Clamp(v, 0, .5f); break;
                    case "Rise": rise = Math.Clamp(v, 0, .05f); break;
                }
            }
        }
        catch (Exception e) { Log("Config: " + e.Message); }
    }

    private static Entry For(string file)
    {
        if (!Entries.TryGetValue(file, out var e)) Entries.Add(file, e = new Entry { Path = file });
        return e;
    }
    private static bool Live(GameObject disk)
    {
        try { return disk != null && disk.scene.IsValid() && disk.scene.isLoaded; }
        catch { return false; }
    }
    private static bool Valid(UObj obj) { try { return obj != null; } catch { return false; } }
    private static bool Missing(Entry e) => e.Imported && !Live(e.Disk);
    private static int ImportedCount => Entries.Values.Count(e => e.Imported);
    private static int LiveCount => Entries.Values.Count(e => e.Imported && Live(e.Disk));
    private static bool NeedsRestore() => Entries.Values.Any(e => Missing(e) && !e.Attempted);
    private static bool ActiveMission()
    {
        try { var manager = MissionManager.Instance; return manager != null && manager.CurrentPhase == MissionManager.GamePhase.MissionActive; }
        catch { return false; }
    }

    public static void Scene(string folder, string name, Action<string> write)
    {
        // Real scene loads never clear the registry or cached assets. The old mod did.
        logger = write ?? Console.WriteLine;
        scene = name ?? "?";
        path = Path.Combine(folder, "NestRecords.ini");
        Config();
        foreach (var e in Entries.Values) e.Attempted = false;
        lockUntil = 0; start = Now; sceneReadyAt = Now + 1; nextSweep = 0;
        mode = NeedsRestore() ? ImportMode.Restore : delay >= 0 && !initialAutoDone && ImportedCount == 0 ? ImportMode.Scan : ImportMode.None;
        armed = mode != ImportMode.None;
        reported = !armed;
        Log($"Scene {scene} | session cache: {ImportedCount} imported, {LiveCount} surviving | {(armed ? mode.ToString() : "retained / waiting for F8")} | F8 add, Shift+F8 clear/rebuild, F9 report");
    }

    public static bool Filter(List<string> files)
    {
        var count = files.Count;
        if (mode == ImportMode.Restore)
        {
            // Only previously successful imports are eligible for automatic restoration.
            files.Clear();
            files.AddRange(Entries.Values.Where(e => Missing(e) && !e.Attempted).OrderBy(e => e.Slot).Select(e => e.Path));
        }
        else
        {
            files.RemoveAll(f => Entries.TryGetValue(f, out var e) && e.Imported && Live(e.Disk));
            // Loaded tracks remain session-local even if their original source file is moved.
            foreach (var e in Entries.Values.Where(Missing).OrderBy(e => e.Slot))
                if (!files.Contains(e.Path, StringComparer.OrdinalIgnoreCase)) files.Add(e.Path);
        }
        foreach (var f in files) if (Entries.TryGetValue(f, out var e) && e.Imported) e.Attempted = true;
        Log($"{mode}: {files.Count} candidate(s), {LiveCount} live retained, {ImportedCount} cached (directory scan {count}).");
        return files.Count > 0;
    }

    public static int SlotFor(int index, string file)
    {
        var e = For(file);
        if (e.Slot >= 0) return e.Slot;
        var used = new HashSet<int>(Entries.Values.Where(x => x.Slot >= 0).Select(x => x.Slot));
        int slot = 0;
        while (used.Contains(slot)) slot++;
        return e.Slot = slot;
    }
    // Keep original Test2 signatures for binary compatibility; the patched importer uses SlotFor.
    public static int Slot(int i) => LiveCount + i;
    public static void Success(string file) { if (Entries.TryGetValue(file, out var e) && Live(e.Disk)) e.Imported = true; }
    public static bool IsCustom(IList disks, object candidate) => disks.Contains(candidate);
    public static float Distance(int i) => first + step * i;
    public static float Height(int i) => lift + rise * i;

    public static byte[] GetCachedCover(string file) => Entries.TryGetValue(file, out var e) ? e.Cover : null;
    public static void CacheCover(string file, byte[] cover) { if (cover != null && cover.Length > 0) For(file).Cover = cover; }
    public static string ReadTitleCached(string file, Func<string, string> read)
    {
        var e = For(file);
        if (e.Title != null) return e.Title;
        return e.Title = read(file);
    }
    public static float[] DecodeCached(string file, out int channels, out int sampleRate, DecodeAudio decode)
    {
        var e = For(file);
        if (e.Samples != null)
        {
            channels = e.Channels; sampleRate = e.Rate;
            audioCacheHits++;
            Log("Reuse decoded PCM: " + Path.GetFileName(file));
            return e.Samples;
        }
        var samples = decode(file, out channels, out sampleRate);
        if (samples != null && samples.Length > 0 && channels > 0 && sampleRate > 0)
        {
            e.Samples = samples; e.Channels = channels; e.Rate = sampleRate;
            decodeCount++;
        }
        return samples;
    }
    public static Texture2D BuildCoverCached(byte[] cover, string file, Func<byte[], Texture2D> build)
    {
        var e = For(file);
        if (Valid(e.Texture)) return e.Texture;
        e.Texture = build(cover);
        if (Valid(e.Texture)) e.Texture.hideFlags |= HideFlags.DontUnloadUnusedAsset;
        return e.Texture;
    }

    // Instantiate under the original record's moving Drag Surface before native Awake/OnEnable.
    // The prior root-level clone survived scene loads but did not follow the turret.
    public static GameObject CreateAttachedClone(GameObject template)
    {
        if (template == null) throw new ArgumentNullException(nameof(template));
        var parent = template.transform.parent;
        if (parent != null && parent.GetComponent<DragSurface>() != null)
        {
            var clone = UObj.Instantiate(template, parent, true);
            Log("Created record under native Drag Surface: " + parent.name);
            return clone;
        }
        Log("WARNING: record template has no direct Drag Surface parent; using original root placement.");
        return UObj.Instantiate(template);
    }

    public static void PlaceInTemplateScene(GameObject clone, GameObject template)
    {
        try
        {
            // Root objects only. Do not detach existing records or create global DDOL objects.
            if (clone == null || template == null) return;
            var destination = template.scene;
            var parent = template.transform.parent;
            if (parent != null && parent.GetComponent<DragSurface>() != null && clone.transform.parent != parent)
                clone.transform.SetParent(parent, true);
            if (destination.IsValid() && destination.isLoaded && clone.scene.handle != destination.handle && clone.transform.parent == null)
                SceneManager.MoveGameObjectToScene(clone, destination);
        }
        catch (Exception ex) { Log("Using original spawn scene: " + ex.Message); }
    }

    public static bool AssignCachedClip(string file, RecordItem record)
    {
        if (record == null || !Entries.TryGetValue(file, out var e) || !Valid(e.Clip) || e.Playback == null) return false;
        try
        {
            record.tracks = new Il2CppReferenceArray<AudioClip>(new AudioClip[] { e.Clip });
            record.loop = true;
            return true;
        }
        catch (Exception ex) { Log("Cached clip unavailable; recreating from retained PCM: " + ex.Message); return false; }
    }

    public static void RegisterDisc(string file, GameObject disk, RecordItem record, Texture2D texture, object playback)
    {
        if (!Live(disk) || record == null) throw new InvalidOperationException("Custom record was not placed in a loaded game scene.");
        var e = For(file);
        var tracks = record.tracks;
        if (tracks == null || tracks.Length == 0 || !Valid(tracks[0])) throw new InvalidOperationException("Custom record has no valid audio clip.");
        bool restored = e.Imported;
        if (Valid(e.Clip) && e.Clip != tracks[0]) UObj.Destroy(e.Clip);
        e.Clip = tracks[0]; e.Clip.hideFlags |= HideFlags.DontUnloadUnusedAsset;
        if (playback != null) e.Playback = playback;
        e.Texture = texture;
        if (Valid(e.Texture)) e.Texture.hideFlags |= HideFlags.DontUnloadUnusedAsset;
        e.Disk = disk; e.Imported = true; e.Attempted = false;
        if (restored) restoredCount++;
        Log($"{(restored ? "Restored" : "Registered")} {Path.GetFileName(file)} in scene '{disk.scene.name}', slot {e.Slot}; {Placement(disk)}.");
    }

    private static void DestroyOwned(UObj obj) { try { if (Valid(obj)) UObj.Destroy(obj); } catch (Exception ex) { Log("Asset cleanup: " + ex.Message); } }

    private static void Prune(IList disks, IList playbacks, bool removeFailed)
    {
        foreach (var e in Entries.Values) if (!Live(e.Disk)) e.Disk = null;
        var liveIds = new HashSet<int>(Entries.Values.Where(e => Live(e.Disk)).Select(e => e.Disk.GetInstanceID()));
        for (int i = disks.Count - 1; i >= 0; --i)
        {
            var disk = disks[i] as GameObject;
            if (!Live(disk)) { disks.RemoveAt(i); continue; }
            // A failed partial creation should not remain as a ghost record.
            if (removeFailed && !liveIds.Contains(disk.GetInstanceID())) { DestroyOwned(disk); disks.RemoveAt(i); }
        }
        if (removeFailed)
        {
            foreach (var key in Entries.Where(p => !p.Value.Imported).Select(p => p.Key).ToArray())
            {
                var e = Entries[key]; DestroyOwned(e.Clip); DestroyOwned(e.Texture); Entries.Remove(key);
            }
            var retained = new HashSet<object>(Entries.Values.Where(e => e.Playback != null).Select(e => e.Playback), ReferenceEqualityComparer.Instance);
            for (int i = playbacks.Count - 1; i >= 0; --i) if (!retained.Contains(playbacks[i])) playbacks.RemoveAt(i);
        }
    }

    // Called ONLY for intentional full rebuild or mod shutdown, not ordinary scene loads.
    public static void Reset()
    {
        foreach (var e in Entries.Values) { DestroyOwned(e.Clip); DestroyOwned(e.Texture); }
        Entries.Clear(); decodeCount = audioCacheHits = restoredCount = 0;
        initialAutoDone = false;
        Log("Session cache cleared.");
    }

    private static string Placement(GameObject disk)
    {
        try
        {
            var tr = disk.transform;
            return $"parent={(tr.parent != null ? tr.parent.name : "<root>")}; local={tr.localPosition}; world={tr.position}";
        }
        catch { return "placement unavailable"; }
    }

    public static void Report(IList disks, bool done)
    {
        long pcmBytes = Entries.Values.Sum(e => 4L * (e.Samples?.LongLength ?? 0L));
        Log($"Scene={scene}; imported={ImportedCount}; live={LiveCount}; missing={ImportedCount-LiveCount}; PCM~{pcmBytes/1048576.0:F1} MiB; decodes={decodeCount}; cacheHits={audioCacheHits}; restored={restoredCount}; tracked={disks.Count}; done={done}.");
        foreach (var e in Entries.Values.Where(e => e.Imported).OrderBy(e => e.Slot))
            Log($"Slot {e.Slot + 1}: {Path.GetFileName(e.Path)} | {(Live(e.Disk) ? e.Disk.scene.name + " / " + (e.Disk.activeInHierarchy ? "active" : "inactive") + " / " + Placement(e.Disk) : "missing; cached")}");
    }

    public static void Arm() { armed = true; reported = false; start = Now - Math.Max(0, delay); if (mode == ImportMode.None) mode = ImportMode.Scan; }

    public static int Poll(IList disks, IList playbacks, bool done)
    {
        try
        {
            var time = Now;
            if (time < next) return 0;
            next = time + .04;
            GetWindowThreadProcessId(GetForegroundWindow(), out var pid);
            bool focused = pid == (uint)Environment.ProcessId;
            bool f8 = focused && GetAsyncKeyState(0x77) < 0, f9 = focused && GetAsyncKeyState(0x78) < 0;
            bool reload = f8 && !held8, report = f9 && !held9;
            held8 = f8; held9 = f9;
            if (done && !reported)
            {
                reported = true; armed = false; initialAutoDone = true; mode = ImportMode.None; lockUntil = time + 1;
                Prune(disks, playbacks, true);
                Log($"Import/restore finished: {LiveCount}/{ImportedCount} live; F9 reports the cache.");
            }
            if (report) Report(disks, done);
            bool inMission = ActiveMission();
            if (reload)
            {
                if (time < lockUntil) { Log("Wait one second and tap F8 again."); return 0; }
                if (!inMission) { Log("Enter an active mission before importing/rebuilding records."); return 0; }
                Config(); mode = ImportMode.Scan; armed = true; reported = false; start = time; lockUntil = time + 2;
                foreach (var e in Entries.Values) e.Attempted = false;
                bool shift = GetAsyncKeyState(0x10) < 0;
                Log(shift ? "Shift+F8 full session rebuild requested." : "F8 scanning for new or missing records.");
                return shift ? 2 : 3;
            }
            if (time >= nextSweep)
            {
                nextSweep = time + .75;
                Prune(disks, playbacks, false);
                if (inMission && time >= sceneReadyAt && !armed && NeedsRestore())
                {
                    mode = ImportMode.Restore; armed = true; reported = false; start = time;
                    Log("Mission transition: restoring missing records from the session cache.");
                    return 3; // The original updater sets done=false and arms the template wait.
                }
            }
            if (!inMission || time < sceneReadyAt || done || !armed) return 0;
            if (mode == ImportMode.Restore && !NeedsRestore()) { armed = false; reported = true; mode = ImportMode.None; return 0; }
            return time - start >= (mode == ImportMode.Restore ? 0 : Math.Max(0, delay)) ? 1 : 0;
        }
        catch (Exception ex) { if (!failed) Log("Persistence control error: " + ex); failed = true; return 0; }
    }
}

