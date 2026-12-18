namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200000C")]
public static class MMNVAndroid
{
	[Token(Token = "0x200000D")]
	internal struct MMNVAndroidVibrateThreadData
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000027")]
		public Int64[] Pattern; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000028")]
		public Int32[] Amplitudes; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000029")]
		public int Repeat; //Field offset: 0x10

		[Address(RVA = "0x1125094", Offset = "0x1125094", Length = "0xC")]
		[Token(Token = "0x600001E")]
		public MMNVAndroidVibrateThreadData(Int64[] pattern, Int32[] amplitudes, int repeat) { }

	}

	[Token(Token = "0x400001C")]
	private static MMNVAltThread<MMNVAndroidVibrateThreadData> _androidVibrateThread; //Field offset: 0x0
	[Token(Token = "0x400001D")]
	private static MMNVAndroidVibrateThreadData _androidVibrateThreadData; //Field offset: 0x8
	[Token(Token = "0x400001E")]
	private static int _sdkVersion; //Field offset: 0x20
	[Token(Token = "0x400001F")]
	private static AndroidJavaClass UnityPlayer; //Field offset: 0x28
	[Token(Token = "0x4000020")]
	private static AndroidJavaObject CurrentActivity; //Field offset: 0x30
	[Token(Token = "0x4000021")]
	private static AndroidJavaObject AndroidVibrator; //Field offset: 0x38
	[Token(Token = "0x4000022")]
	private static AndroidJavaClass VibrationEffectClass; //Field offset: 0x40
	[Token(Token = "0x4000023")]
	private static AndroidJavaObject VibrationEffect; //Field offset: 0x48
	[Token(Token = "0x4000024")]
	private static int DefaultAmplitude; //Field offset: 0x50
	[Token(Token = "0x4000025")]
	private static IntPtr AndroidVibrateMethodRawClass; //Field offset: 0x58
	[Token(Token = "0x4000026")]
	private static jvalue[] AndroidVibrateMethodRawClassParameters; //Field offset: 0x60

	[Address(RVA = "0x1124E54", Offset = "0x1124E54", Length = "0x240")]
	[Token(Token = "0x600001D")]
	private static MMNVAndroid() { }

	[Address(RVA = "0x1124B24", Offset = "0x1124B24", Length = "0xEC")]
	[Token(Token = "0x6000018")]
	public static void AndroidCancelVibrations() { }

	[Address(RVA = "0x1124D1C", Offset = "0x1124D1C", Length = "0x138")]
	[Token(Token = "0x600001A")]
	public static bool AndroidHasAmplitudeControl() { }

	[Address(RVA = "0x1124C10", Offset = "0x1124C10", Length = "0x10C")]
	[Token(Token = "0x6000019")]
	public static bool AndroidHasVibrator() { }

	[Address(RVA = "0x1123FAC", Offset = "0x1123FAC", Length = "0x100")]
	[Token(Token = "0x600001C")]
	public static int AndroidSDKVersion() { }

	[Address(RVA = "0x1123CCC", Offset = "0x1123CCC", Length = "0x98")]
	[Token(Token = "0x6000011")]
	public static void AndroidVibrate(long milliseconds) { }

	[Address(RVA = "0x1123D6C", Offset = "0x1123D6C", Length = "0x240")]
	[Token(Token = "0x6000012")]
	public static void AndroidVibrate(long milliseconds, int amplitude) { }

	[Address(RVA = "0x1124164", Offset = "0x1124164", Length = "0x3D8")]
	[Token(Token = "0x6000013")]
	public static void AndroidVibrate(Int64[] pattern, int repeat) { }

	[Address(RVA = "0x112453C", Offset = "0x112453C", Length = "0x2D4")]
	[Token(Token = "0x6000014")]
	public static void AndroidVibrate(Int64[] pattern, Int32[] amplitudes, int repeat, bool threaded = false) { }

	[Address(RVA = "0x1124810", Offset = "0x1124810", Length = "0x214")]
	[Token(Token = "0x6000016")]
	private static void AndroidVibrateNoThread(Int64[] pattern, Int32[] amplitudes, int repeat) { }

	[Address(RVA = "0x1124A24", Offset = "0x1124A24", Length = "0x74")]
	[Token(Token = "0x6000015")]
	private static void AndroidVibrateThread(MMNVAndroidVibrateThreadData threadData) { }

	[Address(RVA = "0x11240AC", Offset = "0x11240AC", Length = "0xB8")]
	[Token(Token = "0x600001B")]
	private static void AndroidVibrationEffectClassInitialization() { }

	[Address(RVA = "0x1124A98", Offset = "0x1124A98", Length = "0x8C")]
	[Token(Token = "0x6000017")]
	public static void ClearThreads() { }

}

