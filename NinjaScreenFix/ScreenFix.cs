using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Il2CppInterop.Runtime.Injection;
using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace NinjaScreenFix;

[BepInPlugin(GUID, NAME, VERSION)]
public class Plugin : BasePlugin
{
    public const string GUID = "com.thai.ninjaschool.screenfix";
    public const string NAME = "Ninja School Screen Fix";
    public const string VERSION = "1.2.0";

    internal static ManualLogSource Logger;
    internal static readonly string DebugFile = @"D:\tmp\screenfix_debug.txt";

    public override void Load()
    {
        Logger = Log;
        try { Directory.CreateDirectory(@"D:\tmp"); } catch { }
        WriteDebug($"=== Plugin.Load fired at {DateTime.Now:O} ===");

        ClassInjector.RegisterTypeInIl2Cpp<ScreenFixComponent>();
        Log.LogInfo($"{NAME} v{VERSION} loaded");

        // BasePlugin.AddComponent<T> is the BepInEx 6 IL2CPP canonical way to spawn a persistent component.
        AddComponent<ScreenFixComponent>();
        WriteDebug("AddComponent<ScreenFixComponent>() called");
    }

    internal static void WriteDebug(string line)
    {
        try { File.AppendAllText(DebugFile, $"[{DateTime.Now:HH:mm:ss.fff}] {line}\n"); } catch { }
    }
}

public class ScreenFixComponent : MonoBehaviour
{
    public ScreenFixComponent(IntPtr ptr) : base(ptr) { }

    private int _lastW, _lastH;
    private bool _resolutionApplied;

    void Awake()
    {
        Plugin.WriteDebug($"Awake fired. Screen.width={Screen.width} height={Screen.height} fullScreen={Screen.fullScreen}");
        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        Plugin.WriteDebug($"Start fired. currentResolution={Screen.currentResolution.width}x{Screen.currentResolution.height}");
        StartCoroutine(DeferredApply().WrapToIl2Cpp());
    }

    private IEnumerator DeferredApply()
    {
        // Wait a few seconds for the game to finish its own SetResolution(540, 960, ...) calls,
        // then override.
        yield return new WaitForSeconds(2.5f);
        ApplyDesktopResolution("initial");
        yield return new WaitForSeconds(3f);
        if (Screen.width < 1200 || Screen.height < 700)
        {
            ApplyDesktopResolution("retry");
        }
    }

    void LateUpdate()
    {
        int w = Screen.width;
        int h = Screen.height;
        if (w <= 0 || h <= 0) return;
        if (w == _lastW && h == _lastH) return;
        _lastW = w; _lastH = h;

        float windowAspect = (float)w / h;
        int n = 0;
        try
        {
            // Camera.allCameras can throw AccessViolationException via Il2CppInterop when
            // the scene is mid-transition or has no active cameras. FindObjectsOfType is safer.
            var cams = UnityEngine.Object.FindObjectsOfType<Camera>();
            if (cams != null)
            {
                foreach (var cam in cams)
                {
                    if (cam == null) continue;
                    try
                    {
                        cam.aspect = windowAspect;
                        cam.rect = new Rect(0f, 0f, 1f, 1f);
                        cam.pixelRect = new Rect(0f, 0f, w, h);
                        n++;
                    }
                    catch (Exception camEx)
                    {
                        Plugin.WriteDebug($"LateUpdate cam err: {camEx.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.WriteDebug($"LateUpdate FindObjectsOfType err: {ex.GetType().Name}: {ex.Message}");
            return;
        }

        Plugin.Logger?.LogInfo($"Screen {w}x{h} aspect={windowAspect:F3} cams={n}");
        Plugin.WriteDebug($"LateUpdate resize: {w}x{h} aspect={windowAspect:F3} cams={n}");
    }

    [DllImport("user32.dll")] private static extern IntPtr GetActiveWindow();
    [DllImport("user32.dll")] private static extern IntPtr FindWindowW(string cls, string title);
    [DllImport("user32.dll")] private static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int W, int H, bool repaint);

    private void ApplyDesktopResolution(string tag)
    {
        try
        {
            // Hard-coded landscape 1440x810 (16:9). User-requested.
            int targetW = 1440;
            int targetH = 810;
            Screen.SetResolution(targetW, targetH, FullScreenMode.Windowed);
            _resolutionApplied = true;
            Plugin.Logger?.LogInfo($"[{tag}] SetResolution -> {targetW}x{targetH} Windowed");
            Plugin.WriteDebug($"[{tag}] SetResolution -> {targetW}x{targetH} Windowed");

            // Force OS-level window size via Win32 to bypass DPI shrink.
            // Add ~16px borders + 38px title for content == targetW x targetH.
            try
            {
                IntPtr hwnd = FindWindowW(null, Application.productName);
                if (hwnd == IntPtr.Zero) hwnd = GetActiveWindow();
                if (hwnd != IntPtr.Zero)
                {
                    MoveWindow(hwnd, 40, 6, targetW + 16, targetH + 42, true);
                    Plugin.WriteDebug($"[{tag}] MoveWindow OS hwnd={hwnd:X} -> {targetW + 16}x{targetH + 42}");
                }
            }
            catch (Exception inner) { Plugin.WriteDebug($"[{tag}] MoveWindow err: {inner.Message}"); }
        }
        catch (Exception ex)
        {
            Plugin.WriteDebug($"[{tag}] SetResolution err: {ex.Message}");
        }
    }
}
