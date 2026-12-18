namespace System.Threading;

[Token(Token = "0x2000216")]
public static class Interlocked
{

	[Address(RVA = "0x13056B8", Offset = "0x13056B8", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012B2")]
	public static int Add(ref int location1, int value) { }

	[Address(RVA = "0x1303580", Offset = "0x1303580", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x600129D")]
	public static int CompareExchange(ref int location1, int value, int comparand) { }

	[Address(RVA = "0x1305628", Offset = "0x1305628", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x600129E")]
	internal static int CompareExchange(ref int location1, int value, int comparand, ref bool succeeded) { }

	[Address(RVA = "0x130562C", Offset = "0x130562C", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x600129F")]
	private static void CompareExchange(ref object location1, ref object value, ref object comparand, ref object result) { }

	[Address(RVA = "0x1305630", Offset = "0x1305630", Length = "0x2C")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012A0")]
	public static object CompareExchange(ref object location1, object value, object comparand) { }

	[Address(RVA = "0x130565C", Offset = "0x130565C", Length = "0x4")]
	[Token(Token = "0x60012A1")]
	public static float CompareExchange(ref float location1, float value, float comparand) { }

	[ComVisible(False)]
	[Intrinsic]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012AC")]
	public static T CompareExchange(ref T location1, T value, T comparand) { }

	[Address(RVA = "0x130569C", Offset = "0x130569C", Length = "0x4")]
	[Token(Token = "0x60012A9")]
	public static long CompareExchange(ref long location1, long value, long comparand) { }

	[Address(RVA = "0x13056A0", Offset = "0x13056A0", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012AA")]
	public static IntPtr CompareExchange(ref IntPtr location1, IntPtr value, IntPtr comparand) { }

	[Address(RVA = "0x13056A4", Offset = "0x13056A4", Length = "0x4")]
	[Token(Token = "0x60012AB")]
	public static double CompareExchange(ref double location1, double value, double comparand) { }

	[Address(RVA = "0x1305660", Offset = "0x1305660", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012A2")]
	public static int Decrement(ref int location) { }

	[ComVisible(False)]
	[Intrinsic]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012B0")]
	public static T Exchange(ref T location1, T value) { }

	[Address(RVA = "0x13056B0", Offset = "0x13056B0", Length = "0x4")]
	[Token(Token = "0x60012AF")]
	public static double Exchange(ref double location1, double value) { }

	[Address(RVA = "0x13056AC", Offset = "0x13056AC", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012AE")]
	public static IntPtr Exchange(ref IntPtr location1, IntPtr value) { }

	[Address(RVA = "0x13056A8", Offset = "0x13056A8", Length = "0x4")]
	[Token(Token = "0x60012AD")]
	public static long Exchange(ref long location1, long value) { }

	[Address(RVA = "0x1305698", Offset = "0x1305698", Length = "0x4")]
	[Token(Token = "0x60012A8")]
	public static float Exchange(ref float location1, float value) { }

	[Address(RVA = "0x1305670", Offset = "0x1305670", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012A6")]
	private static void Exchange(ref object location1, ref object value, ref object result) { }

	[Address(RVA = "0x130566C", Offset = "0x130566C", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012A5")]
	public static int Exchange(ref int location1, int value) { }

	[Address(RVA = "0x1305674", Offset = "0x1305674", Length = "0x24")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012A7")]
	public static object Exchange(ref object location1, object value) { }

	[Address(RVA = "0x1305668", Offset = "0x1305668", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012A4")]
	public static long Increment(ref long location) { }

	[Address(RVA = "0x1305664", Offset = "0x1305664", Length = "0x4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012A3")]
	public static int Increment(ref int location) { }

	[Address(RVA = "0x13056BC", Offset = "0x13056BC", Length = "0x8")]
	[Token(Token = "0x60012B3")]
	public static void MemoryBarrier() { }

	[Address(RVA = "0x13056B4", Offset = "0x13056B4", Length = "0x4")]
	[Token(Token = "0x60012B1")]
	public static long Read(ref long location) { }

}

