namespace System.Numerics;

[Token(Token = "0x2000005")]
internal static class BigIntegerCalculator
{
	[Token(Token = "0x400000C")]
	private static int ReducerThreshold; //Field offset: 0x0
	[Token(Token = "0x400000D")]
	private static int SquareThreshold; //Field offset: 0x4
	[Token(Token = "0x400000E")]
	private static int AllocationThreshold; //Field offset: 0x8
	[Token(Token = "0x400000F")]
	private static int MultiplyThreshold; //Field offset: 0xC

	[Address(RVA = "0x152C328", Offset = "0x152C328", Length = "0x50")]
	[Token(Token = "0x600005C")]
	private static BigIntegerCalculator() { }

	[Address(RVA = "0x152B394", Offset = "0x152B394", Length = "0x84")]
	[Token(Token = "0x6000048")]
	private static void Add(UInt32* left, int leftLength, UInt32* right, int rightLength, UInt32* bits, int bitsLength) { }

	[Address(RVA = "0x1529094", Offset = "0x1529094", Length = "0xD8")]
	[Token(Token = "0x6000046")]
	public static UInt32[] Add(UInt32[] left, uint right) { }

	[Address(RVA = "0x152916C", Offset = "0x152916C", Length = "0xEC")]
	[Token(Token = "0x6000047")]
	public static UInt32[] Add(UInt32[] left, UInt32[] right) { }

	[Address(RVA = "0x152B998", Offset = "0x152B998", Length = "0x40")]
	[Token(Token = "0x6000051")]
	private static uint AddDivisor(UInt32* left, int leftLength, UInt32* right, int rightLength) { }

	[Address(RVA = "0x152B418", Offset = "0x152B418", Length = "0x6C")]
	[Token(Token = "0x6000049")]
	private static void AddSelf(UInt32* left, int leftLength, UInt32* right, int rightLength) { }

	[Address(RVA = "0x1529558", Offset = "0x1529558", Length = "0x8C")]
	[Token(Token = "0x600004D")]
	public static int Compare(UInt32[] left, UInt32[] right) { }

	[Address(RVA = "0x152B4FC", Offset = "0x152B4FC", Length = "0x7C")]
	[Token(Token = "0x6000054")]
	private static UInt32[] CreateCopy(UInt32[] value) { }

	[Address(RVA = "0x152AD0C", Offset = "0x152AD0C", Length = "0xBC")]
	[Token(Token = "0x600004E")]
	public static UInt32[] Divide(UInt32[] left, uint right) { }

	[Address(RVA = "0x152ADC8", Offset = "0x152ADC8", Length = "0xDC")]
	[Token(Token = "0x600004F")]
	public static UInt32[] Divide(UInt32[] left, UInt32[] right) { }

	[Address(RVA = "0x152B578", Offset = "0x152B578", Length = "0x320")]
	[Token(Token = "0x6000050")]
	private static void Divide(UInt32* left, int leftLength, UInt32* right, int rightLength, UInt32* bits, int bitsLength) { }

	[Address(RVA = "0x152B910", Offset = "0x152B910", Length = "0x40")]
	[Token(Token = "0x6000053")]
	private static bool DivideGuessTooBig(ulong q, ulong valHi, uint valLo, uint divHi, uint divLo) { }

	[Address(RVA = "0x152B898", Offset = "0x152B898", Length = "0x78")]
	[Token(Token = "0x6000055")]
	private static int LeadingZeros(uint value) { }

	[Address(RVA = "0x152BE7C", Offset = "0x152BE7C", Length = "0x4AC")]
	[Token(Token = "0x600005A")]
	private static void Multiply(UInt32* left, int leftLength, UInt32* right, int rightLength, UInt32* bits, int bitsLength) { }

	[Address(RVA = "0x152AAD0", Offset = "0x152AAD0", Length = "0xF0")]
	[Token(Token = "0x6000059")]
	public static UInt32[] Multiply(UInt32[] left, UInt32[] right) { }

	[Address(RVA = "0x152A934", Offset = "0x152A934", Length = "0xD8")]
	[Token(Token = "0x6000058")]
	public static UInt32[] Multiply(UInt32[] left, uint right) { }

	[Address(RVA = "0x152AA0C", Offset = "0x152AA0C", Length = "0xC4")]
	[Token(Token = "0x6000056")]
	public static UInt32[] Square(UInt32[] value) { }

	[Address(RVA = "0x152B9D8", Offset = "0x152B9D8", Length = "0x3E0")]
	[Token(Token = "0x6000057")]
	private static void Square(UInt32* value, int valueLength, UInt32* bits, int bitsLength) { }

	[Address(RVA = "0x152B484", Offset = "0x152B484", Length = "0x78")]
	[Token(Token = "0x600004C")]
	private static void Subtract(UInt32* left, int leftLength, UInt32* right, int rightLength, UInt32* bits, int bitsLength) { }

	[Address(RVA = "0x15294A4", Offset = "0x15294A4", Length = "0xB4")]
	[Token(Token = "0x600004A")]
	public static UInt32[] Subtract(UInt32[] left, uint right) { }

	[Address(RVA = "0x15295E4", Offset = "0x15295E4", Length = "0xF4")]
	[Token(Token = "0x600004B")]
	public static UInt32[] Subtract(UInt32[] left, UInt32[] right) { }

	[Address(RVA = "0x152BDB8", Offset = "0x152BDB8", Length = "0xC4")]
	[Token(Token = "0x600005B")]
	private static void SubtractCore(UInt32* left, int leftLength, UInt32* right, int rightLength, UInt32* core, int coreLength) { }

	[Address(RVA = "0x152B950", Offset = "0x152B950", Length = "0x48")]
	[Token(Token = "0x6000052")]
	private static uint SubtractDivisor(UInt32* left, int leftLength, UInt32* right, int rightLength, ulong q) { }

}

