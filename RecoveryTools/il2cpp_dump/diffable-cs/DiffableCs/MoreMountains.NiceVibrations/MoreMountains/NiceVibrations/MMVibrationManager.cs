namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000005")]
public static class MMVibrationManager
{
	[Token(Token = "0x400000A")]
	public static float iOSVersion; //Field offset: 0x0
	[Token(Token = "0x400000B")]
	public static long LightDuration; //Field offset: 0x8
	[Token(Token = "0x400000C")]
	public static long MediumDuration; //Field offset: 0x10
	[Token(Token = "0x400000D")]
	public static long HeavyDuration; //Field offset: 0x18
	[Token(Token = "0x400000E")]
	public static long RigidDuration; //Field offset: 0x20
	[Token(Token = "0x400000F")]
	public static long SoftDuration; //Field offset: 0x28
	[Token(Token = "0x4000010")]
	public static int LightAmplitude; //Field offset: 0x30
	[Token(Token = "0x4000011")]
	public static int MediumAmplitude; //Field offset: 0x34
	[Token(Token = "0x4000012")]
	public static int HeavyAmplitude; //Field offset: 0x38
	[Token(Token = "0x4000013")]
	public static int RigidAmplitude; //Field offset: 0x3C
	[Token(Token = "0x4000014")]
	public static int SoftAmplitude; //Field offset: 0x40
	[Token(Token = "0x4000015")]
	private static bool _vibrationsActive; //Field offset: 0x44
	[Token(Token = "0x4000016")]
	private static bool _debugLogActive; //Field offset: 0x45
	[Token(Token = "0x4000017")]
	private static bool _hapticsPlayedOnce; //Field offset: 0x46
	[Token(Token = "0x4000018")]
	private static Int64[] _rigidImpactPattern; //Field offset: 0x48
	[Token(Token = "0x4000019")]
	private static Int32[] _rigidImpactPatternAmplitude; //Field offset: 0x50
	[Token(Token = "0x400001A")]
	private static Int64[] _softImpactPattern; //Field offset: 0x58
	[Token(Token = "0x400001B")]
	private static Int32[] _softImpactPatternAmplitude; //Field offset: 0x60
	[Token(Token = "0x400001C")]
	private static Int64[] _lightImpactPattern; //Field offset: 0x68
	[Token(Token = "0x400001D")]
	private static Int32[] _lightImpactPatternAmplitude; //Field offset: 0x70
	[Token(Token = "0x400001E")]
	private static Int64[] _mediumImpactPattern; //Field offset: 0x78
	[Token(Token = "0x400001F")]
	private static Int32[] _mediumImpactPatternAmplitude; //Field offset: 0x80
	[Token(Token = "0x4000020")]
	private static Int64[] _HeavyImpactPattern; //Field offset: 0x88
	[Token(Token = "0x4000021")]
	private static Int32[] _HeavyImpactPatternAmplitude; //Field offset: 0x90
	[Token(Token = "0x4000022")]
	private static Int64[] _successPattern; //Field offset: 0x98
	[Token(Token = "0x4000023")]
	private static Int32[] _successPatternAmplitude; //Field offset: 0xA0
	[Token(Token = "0x4000024")]
	private static Int64[] _warningPattern; //Field offset: 0xA8
	[Token(Token = "0x4000025")]
	private static Int32[] _warningPatternAmplitude; //Field offset: 0xB0
	[Token(Token = "0x4000026")]
	private static Int64[] _failurePattern; //Field offset: 0xB8
	[Token(Token = "0x4000027")]
	private static Int32[] _failurePatternAmplitude; //Field offset: 0xC0

	[Address(RVA = "0x1114730", Offset = "0x1114730", Length = "0x510")]
	[Token(Token = "0x6000004")]
	private static MMVibrationManager() { }

	[Address(RVA = "0x1115F54", Offset = "0x1115F54", Length = "0x204")]
	[Token(Token = "0x6000015")]
	public static void AdvancedHapticPattern(bool ios, string iOSJSONString, bool android, Int64[] androidPattern, Int32[] androidAmplitudes, int androidRepeat, bool vibrateAndroidIfNoSupport, bool rumble, Int64[] rumblePattern, Int32[] rumbleLowFreqAmplitudes, Int32[] rumbleHighFreqAmplitudes, int rumbleRepeat, HapticTypes fallbackOldiOS = 9, MonoBehaviour coroutineSupport = null, int controllerID = -1, bool threaded = false) { }

	[Address(RVA = "0x1115EA8", Offset = "0x1115EA8", Length = "0xAC")]
	[Token(Token = "0x6000014")]
	public static void AdvancedHapticPattern(string iOSJSONString, Int64[] androidPattern, Int32[] androidAmplitudes, int androidRepeat, Int64[] rumblePattern, Int32[] rumbleLowFreqAmplitudes, Int32[] rumbleHighFreqAmplitudes, int rumbleRepeat, HapticTypes fallbackOldiOS = 9, MonoBehaviour coroutineSupport = null, int controllerID = -1, bool threaded = false) { }

	[Address(RVA = "0x1114F84", Offset = "0x1114F84", Length = "0x8")]
	[Token(Token = "0x6000008")]
	public static bool Android() { }

	[Address(RVA = "0x1115970", Offset = "0x1115970", Length = "0x2CC")]
	[Token(Token = "0x600000F")]
	public static void ContinuousHaptic(bool vibrateiOS, float iOSIntensity, float iOSSharpness, HapticTypes fallbackOldiOS, bool vibrateAndroid, float androidIntensity, float androidSharpness, bool vibrateAndroidIfNoSupport, bool rumble, float rumbleLowFrequency, float rumbleHighFrequency, int controllerID, float duration, MonoBehaviour mono = null, bool threaded = false, bool fullIntensity = true) { }

	[Address(RVA = "0x11158A4", Offset = "0x11158A4", Length = "0xCC")]
	[Token(Token = "0x600000E")]
	public static void ContinuousHaptic(float intensity, float sharpness, float duration, HapticTypes fallbackOldiOS = 9, MonoBehaviour mono = null, bool alsoRumble = false, int controllerID = -1, bool threaded = false, bool fullIntensity = true) { }

	[Address(RVA = "0x1114C40", Offset = "0x1114C40", Length = "0x98")]
	[Token(Token = "0x6000016")]
	private static void DebugLog(string log) { }

	[Address(RVA = "0x11151CC", Offset = "0x11151CC", Length = "0x368")]
	[Token(Token = "0x600000B")]
	public static void Haptic(HapticTypes type, bool defaultToRegularVibrate = false, bool alsoRumble = false, MonoBehaviour coroutineSupport = null, int controllerID = -1) { }

	[Address(RVA = "0x1114E68", Offset = "0x1114E68", Length = "0x114")]
	[Token(Token = "0x6000006")]
	public static bool HapticsSupported() { }

	[Address(RVA = "0x1114F7C", Offset = "0x1114F7C", Length = "0x8")]
	[Token(Token = "0x6000009")]
	public static bool iOS() { }

	[Address(RVA = "0x1115888", Offset = "0x1115888", Length = "0x1C")]
	[Token(Token = "0x6000017")]
	public static float Remap(float x, float A, float B, float C, float D) { }

	[Address(RVA = "0x1114F8C", Offset = "0x1114F8C", Length = "0x90")]
	[Token(Token = "0x6000007")]
	public static void SetDebugMode(bool log) { }

	[Address(RVA = "0x1114CD8", Offset = "0x1114CD8", Length = "0xD4")]
	[Token(Token = "0x6000005")]
	public static void SetHapticsActive(bool status) { }

	[Address(RVA = "0x1115DC4", Offset = "0x1115DC4", Length = "0xE4")]
	[Token(Token = "0x6000012")]
	public static void StopAllHaptics(bool alsoRumble = false) { }

	[Address(RVA = "0x1114DAC", Offset = "0x1114DAC", Length = "0xBC")]
	[Token(Token = "0x6000013")]
	public static void StopContinuousHaptic(bool alsoRumble = false) { }

	[Address(RVA = "0x1115534", Offset = "0x1115534", Length = "0x90")]
	[Token(Token = "0x600000C")]
	public static void TransientHaptic(float intensity, float sharpness, bool alsoRumble = false, MonoBehaviour coroutineSupport = null, int controllerID = -1) { }

	[Address(RVA = "0x11155C4", Offset = "0x11155C4", Length = "0x2C4")]
	[Token(Token = "0x600000D")]
	public static void TransientHaptic(bool vibrateiOS, float iOSIntensity, float iOSSharpness, bool vibrateAndroid, float androidIntensity = 1, float androidSharpness = 1, bool vibrateAndroidIfNoSupport = false, bool rumble = true, float rumbleLowFrequency = 1, float rumbleHighFrequency = 1, int controllerID = -1, MonoBehaviour coroutineSupport = null, bool threaded = true) { }

	[Address(RVA = "0x1115C3C", Offset = "0x1115C3C", Length = "0x78")]
	[Token(Token = "0x6000010")]
	public static void UpdateContinuousHaptic(float intensity, float sharpness, bool alsoRumble = false, int controllerID = -1, bool threaded = false) { }

	[Address(RVA = "0x1115CB4", Offset = "0x1115CB4", Length = "0x110")]
	[Token(Token = "0x6000011")]
	public static void UpdateContinuousHaptic(bool ios, float iosIntensity, float iosSharpness, bool android, float androidIntensity, float androidSharpness, bool rumble, float rumbleLowFrequency, float rumbleHighFrequency, int controllerID = -1, bool threaded = false) { }

	[Address(RVA = "0x111501C", Offset = "0x111501C", Length = "0x1B0")]
	[Token(Token = "0x600000A")]
	public static void Vibrate() { }

}

