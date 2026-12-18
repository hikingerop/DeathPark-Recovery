namespace UnityEngine.Timeline;

[Token(Token = "0x2000081")]
internal static class TimeUtility
{
	[CompilerGenerated]
	[Token(Token = "0x2000082")]
	private sealed class <>c
	{
		[Token(Token = "0x4000199")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400019A")]
		public static Func<Char, Boolean> <>9__19_0; //Field offset: 0x8
		[Token(Token = "0x400019B")]
		public static Func<Char, Boolean> <>9__19_1; //Field offset: 0x10
		[Token(Token = "0x400019C")]
		public static Func<Char, Boolean> <>9__20_0; //Field offset: 0x18

		[Address(RVA = "0x19CADB8", Offset = "0x19CADB8", Length = "0x5C")]
		[Token(Token = "0x6000396")]
		private static <>c() { }

		[Address(RVA = "0x19CAE14", Offset = "0x19CAE14", Length = "0x8")]
		[Token(Token = "0x6000397")]
		public <>c() { }

		[Address(RVA = "0x19CAE1C", Offset = "0x19CAE1C", Length = "0x30")]
		[Token(Token = "0x6000398")]
		internal bool <ParseTimeCode>b__19_0(char c) { }

		[Address(RVA = "0x19CAE4C", Offset = "0x19CAE4C", Length = "0x18")]
		[Token(Token = "0x6000399")]
		internal bool <ParseTimeCode>b__19_1(char c) { }

		[Address(RVA = "0x19CAE64", Offset = "0x19CAE64", Length = "0x30")]
		[Token(Token = "0x600039A")]
		internal bool <ParseTimeSeconds>b__20_0(char c) { }

	}

	[Token(Token = "0x4000195")]
	public static readonly double kTimeEpsilon; //Field offset: 0x0
	[Token(Token = "0x4000196")]
	public static readonly double kFrameRateEpsilon; //Field offset: 0x8
	[Token(Token = "0x4000197")]
	public static readonly double k_MaxTimelineDurationInSeconds; //Field offset: 0x10
	[Token(Token = "0x4000198")]
	public static readonly double kFrameRateRounding; //Field offset: 0x18

	[Address(RVA = "0x19CAD60", Offset = "0x19CAD60", Length = "0x58")]
	[Token(Token = "0x6000395")]
	private static TimeUtility() { }

	[Address(RVA = "0x19C9350", Offset = "0x19C9350", Length = "0x6C")]
	[Token(Token = "0x6000382")]
	public static double FromFrames(int frames, double frameRate) { }

	[Address(RVA = "0x19C93BC", Offset = "0x19C93BC", Length = "0x68")]
	[Token(Token = "0x6000383")]
	public static double FromFrames(double frames, double frameRate) { }

	[Address(RVA = "0x19CA6BC", Offset = "0x19CA6BC", Length = "0x164")]
	[Token(Token = "0x6000390")]
	public static double GetAnimationClipLength(AnimationClip clip) { }

	[Address(RVA = "0x19CA820", Offset = "0x19CA820", Length = "0xF0")]
	[Token(Token = "0x6000392")]
	public static FrameRate GetClosestFrameRate(double frameRate) { }

	[Address(RVA = "0x19C9240", Offset = "0x19C9240", Length = "0xA8")]
	[Token(Token = "0x6000385")]
	public static double GetEpsilon(double time, double frameRate) { }

	[Address(RVA = "0x19C9658", Offset = "0x19C9658", Length = "0x6C")]
	[Token(Token = "0x6000387")]
	public static int NextFrame(double time, double frameRate) { }

	[Address(RVA = "0x19C9730", Offset = "0x19C9730", Length = "0x6C")]
	[Token(Token = "0x6000389")]
	public static double NextFrameTime(double time, double frameRate) { }

	[Address(RVA = "0x19C9498", Offset = "0x19C9498", Length = "0x120")]
	[Token(Token = "0x600038A")]
	public static bool OnFrameBoundary(double time, double frameRate, double epsilon) { }

	[Address(RVA = "0x19C9424", Offset = "0x19C9424", Length = "0x74")]
	[Token(Token = "0x6000384")]
	public static bool OnFrameBoundary(double time, double frameRate) { }

	[Address(RVA = "0x19C9D64", Offset = "0x19C9D64", Length = "0x4E8")]
	[Token(Token = "0x600038E")]
	public static double ParseTimeCode(string timeCode, double frameRate, double defaultValue) { }

	[Address(RVA = "0x19CA330", Offset = "0x19CA330", Length = "0x38C")]
	[Token(Token = "0x600038F")]
	public static double ParseTimeSeconds(string timeCode, double frameRate, double defaultValue) { }

	[Address(RVA = "0x19C95B8", Offset = "0x19C95B8", Length = "0xA0")]
	[Token(Token = "0x6000386")]
	public static int PreviousFrame(double time, double frameRate) { }

	[Address(RVA = "0x19C96C4", Offset = "0x19C96C4", Length = "0x6C")]
	[Token(Token = "0x6000388")]
	public static double PreviousFrameTime(double time, double frameRate) { }

	[Address(RVA = "0x19CA24C", Offset = "0x19CA24C", Length = "0xE4")]
	[Token(Token = "0x6000391")]
	private static string RemoveChar(string str, Func<Char, Boolean> charToRemoveFunc) { }

	[Address(RVA = "0x19C979C", Offset = "0x19C979C", Length = "0xDC")]
	[Token(Token = "0x600038B")]
	public static double RoundToFrame(double time, double frameRate) { }

	[Address(RVA = "0x19C9878", Offset = "0x19C9878", Length = "0xDC")]
	[Token(Token = "0x600038C")]
	public static string TimeAsFrames(double timeValue, double frameRate, string format = "F2") { }

	[Address(RVA = "0x19C9954", Offset = "0x19C9954", Length = "0x410")]
	[Token(Token = "0x600038D")]
	public static string TimeAsTimeCode(double timeValue, double frameRate, string format = "F2") { }

	[Address(RVA = "0x19C92E8", Offset = "0x19C92E8", Length = "0x68")]
	[Token(Token = "0x6000381")]
	public static double ToExactFrames(double time, double frameRate) { }

	[Address(RVA = "0x19CA910", Offset = "0x19CA910", Length = "0x1CC")]
	[Token(Token = "0x6000393")]
	public static FrameRate ToFrameRate(StandardFrameRates enumValue) { }

	[Address(RVA = "0x19C911C", Offset = "0x19C911C", Length = "0x124")]
	[Token(Token = "0x6000380")]
	public static int ToFrames(double time, double frameRate) { }

	[Address(RVA = "0x19CAADC", Offset = "0x19CAADC", Length = "0x284")]
	[Token(Token = "0x6000394")]
	internal static bool ToStandardFrameRate(FrameRate rate, out StandardFrameRates standard) { }

	[Address(RVA = "0x19C9068", Offset = "0x19C9068", Length = "0xB4")]
	[Token(Token = "0x600037F")]
	private static void ValidateFrameRate(double frameRate) { }

}

