using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace NinjaOniHelmet;

[BepInPlugin(GUID, NAME, VERSION)]
public class Plugin : BasePlugin
{
    public const string GUID = "com.thai.ninjaschool.onihelmet";
    public const string NAME = "Ninja School Oni Helmet Sprite Inject";
    public const string VERSION = "2.0.0";

    internal static ManualLogSource Logger;
    internal static readonly string DebugFile = @"D:\tmp\oni_debug.txt";

    /// <summary>
    /// Pre-resized oni Texture2Ds keyed by client atlas WIDTH (255/510/765/1020 = z1..z4).
    /// Sizes chosen to match nj_image 1314 (existing mặt nạ thợ) so we can overlay at same coords.
    /// </summary>
    internal static readonly Dictionary<int, Texture2D> OniByZoomWidth = new();

    /// <summary>
    /// Sprite anchor coords IN THE TARGET ATLAS at each zoom level.
    /// Source: nj_image 1314 = {x:297, y:174, w:21, h:19, atlas:3}.
    /// Existing mặt nạ thợ sprite renders at these coords on Big3.
    /// </summary>
    internal static readonly Dictionary<int, (int x, int y, int w, int h)> AnchorByWidth = new()
    {
        { 255,  (148, 87, 10, 9) },     // z1: scaled down from 510-base
        { 510,  (297, 174, 21, 19) },   // z2: native coords from nj_image 1314
        { 765,  (445, 261, 31, 28) },   // z3: scaled up
        { 1020, (594, 348, 42, 38) },   // z4
    };

    public override void Load()
    {
        Logger = Log;
        try { Directory.CreateDirectory(@"D:\tmp"); } catch { }
        WriteDebug($"=== Plugin.Load v{VERSION} fired at {DateTime.Now:O} ===");
        ClassInjector.RegisterTypeInIl2Cpp<OniHelmetComponent>();

        var variants = new (int width, string file)[] {
            (255,  "oni_z1.png"),
            (510,  "oni_z2.png"),
            (765,  "oni_z3.png"),
            (1020, "oni_z4.png"),
        };

        foreach (var (w, file) in variants)
        {
            string path = Path.Combine(BepInEx.Paths.PluginPath, file);
            if (!File.Exists(path)) { WriteDebug($"missing: {path}"); continue; }
            try
            {
                byte[] bytes = File.ReadAllBytes(path);
                var tex = new Texture2D(2, 2);
                ImageConversion.LoadImage(tex, bytes);
                OniByZoomWidth[w] = tex;
                WriteDebug($"loaded {file}: {tex.width}x{tex.height} for atlas-width {w}");
            }
            catch (Exception ex) { WriteDebug($"load {file} err: {ex.Message}"); }
        }

        if (OniByZoomWidth.Count == 0) { WriteDebug("no variants — abort"); return; }
        AddComponent<OniHelmetComponent>();
        WriteDebug($"AddComponent fired ({OniByZoomWidth.Count} variants ready)");
    }

    internal static void WriteDebug(string line)
    {
        try { File.AppendAllText(DebugFile, $"[{DateTime.Now:HH:mm:ss.fff}] {line}\n"); } catch { }
    }
}

public class OniHelmetComponent : MonoBehaviour
{
    public OniHelmetComponent(IntPtr ptr) : base(ptr) { }

    private HashSet<int> _patched = new HashSet<int>();
    private float _nextScan = 0f;

    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        Plugin.WriteDebug("OniHelmetComponent.Awake fired");
    }

    void Update()
    {
        if (Plugin.OniByZoomWidth.Count == 0) return;
        if (Time.time < _nextScan) return;
        _nextScan = Time.time + 0.5f;

        Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase<UnityEngine.Object> objArr = null;
        try { objArr = UnityEngine.Object.FindObjectsOfTypeAll(Il2CppType.Of<Texture2D>()); }
        catch (Exception ex) { Plugin.WriteDebug($"Find err: {ex.Message}"); return; }
        if (objArr == null) return;

        int patched = 0;
        for (int i = 0; i < objArr.Count; i++)
        {
            UnityEngine.Object o;
            try { o = objArr[i]; } catch { continue; }
            if (o == null) continue;
            Texture2D tex = o.TryCast<Texture2D>();
            if (tex == null) continue;
            string n = null;
            try { n = tex.name; } catch { continue; }
            if (string.IsNullOrEmpty(n)) continue;
            // Only patch Big3 (where mặt nạ thợ lives, atlas 3 in nj_image)
            if (n != "Big3") continue;
            int id = tex.GetInstanceID();
            if (_patched.Contains(id)) continue;

            int w = tex.width, h = tex.height;
            if (!Plugin.AnchorByWidth.TryGetValue(w, out var anchor)) continue;
            if (!Plugin.OniByZoomWidth.TryGetValue(w, out var oniSized)) continue;

            int sx = anchor.x, sy = anchor.y, sw = oniSized.width, sh = oniSized.height;
            if (sx + sw > w || sy + sh > h) continue;

            try
            {
                bool wroteSetPixels = false;
                if (tex.isReadable)
                {
                    try
                    {
                        var pixels = oniSized.GetPixels32(0);
                        tex.SetPixels32(sx, sy, sw, sh, pixels, 0);
                        tex.Apply(false);
                        wroteSetPixels = true;
                    }
                    catch (Exception se) { Plugin.WriteDebug($"  SetPixels32 err: {se.Message}"); }
                }
                if (!wroteSetPixels)
                {
                    Graphics.CopyTexture(oniSized, 0, 0, 0, 0, sw, sh, tex, 0, 0, sx, sy);
                }
                _patched.Add(id);
                patched++;
                Plugin.Logger?.LogInfo($"[Oni] patched {n} {w}x{h} fmt={tex.format} read={tex.isReadable} via={(wroteSetPixels?"SetPixels":"CopyTexture")} at ({sx},{sy}) {sw}x{sh}");
                Plugin.WriteDebug($"PATCHED {n} {w}x{h} fmt={tex.format} read={tex.isReadable} via={(wroteSetPixels?"SetPixels":"CopyTexture")} at ({sx},{sy}) {sw}x{sh}");
            }
            catch (Exception ex)
            {
                Plugin.WriteDebug($"patch err on {n} {w}x{h}: {ex.Message}");
            }
        }
        if (patched > 0)
            Plugin.WriteDebug($"scan: total={objArr.Count} patched_now={patched} total={_patched.Count}");
    }
}
