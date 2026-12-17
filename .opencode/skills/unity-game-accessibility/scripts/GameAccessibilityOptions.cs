using System;
using System.IO;
using UnityEngine;

/// <summary>
/// One place for every accessibility option. Load it in the Boot scene before the first screen,
/// bind the options menu to its fields, and have each consumer (text scaler, subtitle view,
/// camera, input) subscribe to <see cref="Changed"/> in OnEnable and unsubscribe in OnDisable.
/// Saved as JSON in persistentDataPath with a version number for later migrations.
/// </summary>
[Serializable]
public sealed class GameAccessibilityOptions
{
    public enum ColourPalette { Default, Protanopia, Deuteranopia, Tritanopia, HighContrast }

    const int CurrentVersion = 1;
    const string FileName = "accessibility.json";

    public int version = CurrentVersion;

    [Header("Text")]
    [Range(1f, 2f)] public float textScale = 1f;

    [Header("Subtitles and captions")]
    public bool subtitles = true;
    public bool captions;
    public bool speakerNames = true;
    [Range(0, 2)] public int subtitleSize = 1;            // 0 small, 1 medium, 2 large
    [Range(0f, 1f)] public float subtitleBackground = 0.6f;

    [Header("Visual and motion")]
    public ColourPalette palette = ColourPalette.Default;
    public bool flashes = true;
    [Range(0f, 1f)] public float cameraShake = 1f;
    public bool motionBlur = true;
    public bool headBob = true;

    [Header("Input and timing")]
    public bool holdToToggle;
    [Range(0.5f, 1.5f)] public float lookSensitivity = 1f;
    public bool invertY;
    public bool extendTimedInputs;

    public static GameAccessibilityOptions Current { get; private set; }

    /// <summary>Raised after any change is applied. Consumers re-read the fields they use.</summary>
    public static event Action<GameAccessibilityOptions> Changed;

    static string PathOnDisk => Path.Combine(Application.persistentDataPath, FileName);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { Current = null; Changed = null; }

    /// <summary>Loads saved options, or builds defaults from the OS settings on first launch.</summary>
    public static GameAccessibilityOptions Load()
    {
        GameAccessibilityOptions loaded = null;
        try
        {
            if (File.Exists(PathOnDisk)) loaded = JsonUtility.FromJson<GameAccessibilityOptions>(File.ReadAllText(PathOnDisk));
        }
        catch (Exception e) { Debug.LogWarning($"Accessibility options unreadable, using defaults: {e.Message}"); }

        Current = loaded != null ? Migrate(loaded) : FromOsDefaults();
        Changed?.Invoke(Current);
        return Current;
    }

    /// <summary>Call after the menu changes a field: saves and notifies every consumer.</summary>
    public void Apply()
    {
        textScale = Mathf.Clamp(textScale, 1f, 2f);
        lookSensitivity = Mathf.Clamp(lookSensitivity, 0.5f, 1.5f);
        Current = this;
        Save();
        Changed?.Invoke(this);
    }

    void Save()
    {
        string tmp = PathOnDisk + ".tmp";
        File.WriteAllText(tmp, JsonUtility.ToJson(this, true));
        if (File.Exists(PathOnDisk)) File.Replace(tmp, PathOnDisk, null);
        else File.Move(tmp, PathOnDisk);
    }

    static GameAccessibilityOptions Migrate(GameAccessibilityOptions o)
    {
        // Add one step per version bump, for example: if (o.version < 2) { o.newField = default; o.version = 2; }
        o.version = CurrentVersion;
        return o;
    }

    static GameAccessibilityOptions FromOsDefaults()
    {
        var o = new GameAccessibilityOptions();
#if UNITY_6000_0_OR_NEWER && (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        // Unity 6 Accessibility module. Check these member names in the Script Reference for your version.
        o.textScale = Mathf.Clamp(UnityEngine.Accessibility.AccessibilitySettings.fontScale, 1f, 2f);
        o.captions = UnityEngine.Accessibility.AccessibilitySettings.isClosedCaptioningEnabled;
#endif
        return o;
    }
}
