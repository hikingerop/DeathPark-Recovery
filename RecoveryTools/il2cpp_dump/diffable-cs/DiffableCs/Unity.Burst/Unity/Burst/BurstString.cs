namespace Unity.Burst;

[Token(Token = "0x2000008")]
internal static class BurstString
{
	[Token(Token = "0x2000010")]
	internal enum CutoffMode
	{
		Unique = 0,
		TotalLength = 1,
		FractionLength = 2,
	}

	[Token(Token = "0x200000D")]
	internal struct FormatOptions
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001E")]
		public NumberFormatKind Kind; //Field offset: 0x0
		[FieldOffset(Offset = "0x1")]
		[Token(Token = "0x400001F")]
		public sbyte AlignAndSize; //Field offset: 0x1
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x4000020")]
		public byte Specifier; //Field offset: 0x2
		[FieldOffset(Offset = "0x3")]
		[Token(Token = "0x4000021")]
		public bool Lowercase; //Field offset: 0x3

		[Token(Token = "0x17000006")]
		public bool Uppercase
		{
			[Address(RVA = "0x17A5DE8", Offset = "0x17A5DE8", Length = "0x10")]
			[Token(Token = "0x6000045")]
			 get { } //Length: 16
		}

		[Address(RVA = "0x17A65E0", Offset = "0x17A65E0", Length = "0x18")]
		[Token(Token = "0x6000044")]
		public FormatOptions(NumberFormatKind kind, sbyte alignAndSize, byte specifier, bool lowercase) { }

		[Address(RVA = "0x17A5DE8", Offset = "0x17A5DE8", Length = "0x10")]
		[Token(Token = "0x6000045")]
		public bool get_Uppercase() { }

		[Address(RVA = "0x17A5DD0", Offset = "0x17A5DD0", Length = "0x18")]
		[Token(Token = "0x6000046")]
		public int GetBase() { }

		[Address(RVA = "0x17A8470", Offset = "0x17A8470", Length = "0x2B8")]
		[Token(Token = "0x6000047")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x200000B")]
	private struct NumberBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000014")]
		private readonly Byte* _buffer; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000015")]
		public NumberBufferKind Kind; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000016")]
		public int DigitsCount; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000017")]
		public int Scale; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000018")]
		public readonly bool IsNegative; //Field offset: 0x14

		[Address(RVA = "0x17A5E34", Offset = "0x17A5E34", Length = "0x14")]
		[Token(Token = "0x6000042")]
		public NumberBuffer(NumberBufferKind kind, Byte* buffer, int digitsCount, int scale, bool isNegative) { }

		[Address(RVA = "0x17A8468", Offset = "0x17A8468", Length = "0x8")]
		[Token(Token = "0x6000043")]
		public Byte* GetDigitsPointer() { }

	}

	[Token(Token = "0x200000A")]
	private enum NumberBufferKind
	{
		Integer = 0,
		Float = 1,
	}

	[Token(Token = "0x200000C")]
	internal enum NumberFormatKind
	{
		General = 0,
		Decimal = 1,
		DecimalForceSigned = 2,
		Hexadecimal = 3,
	}

	[Token(Token = "0x2000009")]
	public class PreserveAttribute : Attribute
	{

		[Address(RVA = "0x17A8460", Offset = "0x17A8460", Length = "0x8")]
		[Token(Token = "0x6000041")]
		public PreserveAttribute() { }

	}

	[Token(Token = "0x200000E")]
	internal struct tBigInt
	{
		[CompilerGenerated]
		[Token(Token = "0x200000F")]
		[UnsafeValueType]
		internal struct <m_blocks>e__FixedBuffer
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000024")]
			public uint FixedElementField; //Field offset: 0x0

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000022")]
		public int m_length; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[FixedBuffer(typeof(uint), 35)]
		[Token(Token = "0x4000023")]
		public <m_blocks>e__FixedBuffer m_blocks; //Field offset: 0x4

		[Address(RVA = "0x17A805C", Offset = "0x17A805C", Length = "0xC")]
		[Token(Token = "0x6000049")]
		public uint GetBlock(int idx) { }

		[Address(RVA = "0x17A8728", Offset = "0x17A8728", Length = "0x8")]
		[Token(Token = "0x6000048")]
		public int GetLength() { }

		[Address(RVA = "0x17A8068", Offset = "0x17A8068", Length = "0x10")]
		[Token(Token = "0x600004A")]
		public bool IsZero() { }

		[Address(RVA = "0x17A7030", Offset = "0x17A7030", Length = "0x1C")]
		[Token(Token = "0x600004C")]
		public void SetU32(uint val) { }

		[Address(RVA = "0x17A802C", Offset = "0x17A802C", Length = "0x30")]
		[Token(Token = "0x600004B")]
		public void SetU64(ulong val) { }

	}

	[Token(Token = "0x2000011")]
	internal struct tFloatUnion32
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000029")]
		public float m_floatingPoint; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002A")]
		public uint m_integer; //Field offset: 0x0

		[Address(RVA = "0x17A8268", Offset = "0x17A8268", Length = "0xC")]
		[Token(Token = "0x600004E")]
		public uint GetExponent() { }

		[Address(RVA = "0x17A8274", Offset = "0x17A8274", Length = "0xC")]
		[Token(Token = "0x600004F")]
		public uint GetMantissa() { }

		[Address(RVA = "0x17A8280", Offset = "0x17A8280", Length = "0xC")]
		[Token(Token = "0x600004D")]
		public bool IsNegative() { }

	}

	[Token(Token = "0x2000012")]
	internal struct tFloatUnion64
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002B")]
		public double m_floatingPoint; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002C")]
		public ulong m_integer; //Field offset: 0x0

		[Address(RVA = "0x17A828C", Offset = "0x17A828C", Length = "0xC")]
		[Token(Token = "0x6000051")]
		public uint GetExponent() { }

		[Address(RVA = "0x17A8298", Offset = "0x17A8298", Length = "0xC")]
		[Token(Token = "0x6000052")]
		public ulong GetMantissa() { }

		[Address(RVA = "0x17A82A4", Offset = "0x17A82A4", Length = "0xC")]
		[Token(Token = "0x6000050")]
		public bool IsNegative() { }

	}

	[Token(Token = "0x400000C")]
	private static readonly Char[] SplitByColon; //Field offset: 0x0
	[Token(Token = "0x400000D")]
	private static readonly Byte[] logTable; //Field offset: 0x8
	[Token(Token = "0x400000E")]
	private static readonly UInt32[] g_PowerOf10_U32; //Field offset: 0x10
	[Token(Token = "0x400000F")]
	private static readonly Byte[] InfinityString; //Field offset: 0x18
	[Token(Token = "0x4000010")]
	private static readonly Byte[] NanString; //Field offset: 0x20

	[Address(RVA = "0x17A82B0", Offset = "0x17A82B0", Length = "0x1B0")]
	[Token(Token = "0x6000040")]
	private static BurstString() { }

	[Address(RVA = "0x17A4A5C", Offset = "0x17A4A5C", Length = "0x44")]
	[Token(Token = "0x6000027")]
	private static bool AlignLeft(Byte* dest, ref int destIndex, int destLength, int align, int length) { }

	[Address(RVA = "0x17A4AA0", Offset = "0x17A4AA0", Length = "0xC4")]
	[Token(Token = "0x6000026")]
	private static bool AlignRight(Byte* dest, ref int destIndex, int destLength, int align, int length) { }

	[Address(RVA = "0x17A67B8", Offset = "0x17A67B8", Length = "0x94")]
	[Token(Token = "0x600002E")]
	private static void BigInt_Add(out tBigInt pResult, in tBigInt lhs, in tBigInt rhs) { }

	[Address(RVA = "0x17A684C", Offset = "0x17A684C", Length = "0xA0")]
	[Token(Token = "0x600002F")]
	private static void BigInt_Add_internal(out tBigInt pResult, in tBigInt pLarge, in tBigInt pSmall) { }

	[Address(RVA = "0x17A675C", Offset = "0x17A675C", Length = "0x5C")]
	[Token(Token = "0x600002D")]
	private static int BigInt_Compare(in tBigInt lhs, in tBigInt rhs) { }

	[Address(RVA = "0x17A7278", Offset = "0x17A7278", Length = "0x164")]
	[Token(Token = "0x600003A")]
	private static uint BigInt_DivideWithRemainder_MaxQuotient9(ref tBigInt pDividend, in tBigInt divisor) { }

	[Address(RVA = "0x17A68EC", Offset = "0x17A68EC", Length = "0x94")]
	[Token(Token = "0x6000030")]
	private static void BigInt_Multiply(out tBigInt pResult, in tBigInt lhs, in tBigInt rhs) { }

	[Address(RVA = "0x17A6AB0", Offset = "0x17A6AB0", Length = "0x60")]
	[Token(Token = "0x6000032")]
	private static void BigInt_Multiply(out tBigInt pResult, in tBigInt lhs, uint rhs) { }

	[Address(RVA = "0x17A6980", Offset = "0x17A6980", Length = "0x130")]
	[Token(Token = "0x6000031")]
	private static void BigInt_Multiply_internal(out tBigInt pResult, in tBigInt pLarge, in tBigInt pSmall) { }

	[Address(RVA = "0x17A6BC4", Offset = "0x17A6BC4", Length = "0x58")]
	[Token(Token = "0x6000035")]
	private static void BigInt_Multiply10(ref tBigInt pResult) { }

	[Address(RVA = "0x17A6B10", Offset = "0x17A6B10", Length = "0x5C")]
	[Token(Token = "0x6000033")]
	private static void BigInt_Multiply2(out tBigInt pResult, in tBigInt input) { }

	[Address(RVA = "0x17A6B6C", Offset = "0x17A6B6C", Length = "0x58")]
	[Token(Token = "0x6000034")]
	private static void BigInt_Multiply2(ref tBigInt pResult) { }

	[Address(RVA = "0x17A704C", Offset = "0x17A704C", Length = "0x1D8")]
	[Token(Token = "0x6000038")]
	private static void BigInt_MultiplyPow10(out tBigInt pResult, in tBigInt input, uint exponent) { }

	[Address(RVA = "0x17A6E70", Offset = "0x17A6E70", Length = "0x1C0")]
	[Token(Token = "0x6000037")]
	private static void BigInt_Pow10(out tBigInt pResult, uint exponent) { }

	[Address(RVA = "0x17A7224", Offset = "0x17A7224", Length = "0x54")]
	[Token(Token = "0x6000039")]
	private static void BigInt_Pow2(out tBigInt pResult, uint exponent) { }

	[Address(RVA = "0x17A73DC", Offset = "0x17A73DC", Length = "0x120")]
	[Token(Token = "0x600003B")]
	private static void BigInt_ShiftLeft(ref tBigInt pResult, uint shift) { }

	[Address(RVA = "0x17A4F1C", Offset = "0x17A4F1C", Length = "0x2A0")]
	[Token(Token = "0x600003F")]
	private static void ConvertDoubleToString(Byte* dest, ref int destIndex, int destLength, double value, FormatOptions formatOptions) { }

	[Address(RVA = "0x17A4BF0", Offset = "0x17A4BF0", Length = "0x2A0")]
	[Token(Token = "0x600003E")]
	private static void ConvertFloatToString(Byte* dest, ref int destIndex, int destLength, float value, FormatOptions formatOptions) { }

	[Address(RVA = "0x17A59F0", Offset = "0x17A59F0", Length = "0x1A0")]
	[Token(Token = "0x6000022")]
	private static void ConvertIntegerToString(Byte* dest, ref int destIndex, int destLength, long value, FormatOptions options) { }

	[Address(RVA = "0x17A5790", Offset = "0x17A5790", Length = "0x1A0")]
	[Token(Token = "0x6000020")]
	private static void ConvertUnsignedIntegerToString(Byte* dest, ref int destIndex, int destLength, ulong value, FormatOptions options) { }

	[Address(RVA = "0x17A4910", Offset = "0x17A4910", Length = "0x24")]
	[Preserve]
	[Token(Token = "0x6000012")]
	public static void CopyFixedString(Byte* dest, int destLength, Byte* src, int srcLength) { }

	[Address(RVA = "0x17A74FC", Offset = "0x17A74FC", Length = "0xB30")]
	[Token(Token = "0x600003C")]
	private static uint Dragon4(ulong mantissa, int exponent, uint mantissaHighBitIdx, bool hasUnequalMargins, CutoffMode cutoffMode, uint cutoffNumber, Byte* pOutBuffer, uint bufferSize, out int pOutExponent) { }

	[Address(RVA = "0x17A570C", Offset = "0x17A570C", Length = "0x84")]
	[Preserve]
	[Token(Token = "0x600001A")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, uint value, int formatOptionsRaw) { }

	[Address(RVA = "0x17A4934", Offset = "0x17A4934", Length = "0x128")]
	[Preserve]
	[Token(Token = "0x6000013")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, Byte* src, int srcLength, int formatOptionsRaw) { }

	[Address(RVA = "0x17A4B64", Offset = "0x17A4B64", Length = "0x8C")]
	[Preserve]
	[Token(Token = "0x6000014")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, float value, int formatOptionsRaw) { }

	[Address(RVA = "0x17A4E90", Offset = "0x17A4E90", Length = "0x8C")]
	[Preserve]
	[Token(Token = "0x6000015")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, double value, int formatOptionsRaw) { }

	[Address(RVA = "0x17A51BC", Offset = "0x17A51BC", Length = "0x1C8")]
	[Preserve]
	[Token(Token = "0x6000016")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, bool value, int formatOptionsRaw) { }

	[Address(RVA = "0x17A5D10", Offset = "0x17A5D10", Length = "0xC0")]
	[Preserve]
	[Token(Token = "0x600001F")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, long value, int formatOptionsRaw) { }

	[Address(RVA = "0x17A5C50", Offset = "0x17A5C50", Length = "0xC0")]
	[Preserve]
	[Token(Token = "0x600001E")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, int value, int formatOptionsRaw) { }

	[Address(RVA = "0x17A5B90", Offset = "0x17A5B90", Length = "0xC0")]
	[Preserve]
	[Token(Token = "0x600001D")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, short value, int formatOptionsRaw) { }

	[Address(RVA = "0x17A5930", Offset = "0x17A5930", Length = "0xC0")]
	[Preserve]
	[Token(Token = "0x600001C")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, sbyte value, int formatOptionsRaw) { }

	[Address(RVA = "0x17A5604", Offset = "0x17A5604", Length = "0x84")]
	[Preserve]
	[Token(Token = "0x600001B")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, ulong value, int formatOptionsRaw) { }

	[Address(RVA = "0x17A5384", Offset = "0x17A5384", Length = "0x1FC")]
	[Preserve]
	[Token(Token = "0x6000017")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, char value, int formatOptionsRaw) { }

	[Address(RVA = "0x17A5688", Offset = "0x17A5688", Length = "0x84")]
	[Preserve]
	[Token(Token = "0x6000019")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, ushort value, int formatOptionsRaw) { }

	[Address(RVA = "0x17A5580", Offset = "0x17A5580", Length = "0x84")]
	[Preserve]
	[Token(Token = "0x6000018")]
	public static void Format(Byte* dest, ref int destIndex, int destLength, byte value, int formatOptionsRaw) { }

	[Address(RVA = "0x17A60CC", Offset = "0x17A60CC", Length = "0xA0")]
	[Token(Token = "0x6000024")]
	private static void FormatDecimalOrHexadecimal(Byte* dest, ref int destIndex, int destLength, ref NumberBuffer number, int zeroPadding, bool outputPositiveSign) { }

	[Address(RVA = "0x17A63F0", Offset = "0x17A63F0", Length = "0x1F0")]
	[Token(Token = "0x6000029")]
	private static void FormatGeneral(Byte* dest, ref int destIndex, int destLength, ref NumberBuffer number, int nMaxDigits, byte expChar) { }

	[Address(RVA = "0x17A8078", Offset = "0x17A8078", Length = "0x1F0")]
	[Token(Token = "0x600003D")]
	private static void FormatInfinityNaN(Byte* dest, ref int destIndex, int destLength, ulong mantissa, bool isNegative, FormatOptions formatOptions) { }

	[Address(RVA = "0x17A5E48", Offset = "0x17A5E48", Length = "0x258")]
	[Token(Token = "0x6000023")]
	private static void FormatNumber(Byte* dest, ref int destIndex, int destLength, ref NumberBuffer number, int nMaxDigits, FormatOptions options) { }

	[Address(RVA = "0x17A6C1C", Offset = "0x17A6C1C", Length = "0x254")]
	[Token(Token = "0x6000036")]
	private static tBigInt g_PowerOf10_Big(int i) { }

	[Address(RVA = "0x17A629C", Offset = "0x17A629C", Length = "0x154")]
	[Token(Token = "0x6000028")]
	private static int GetLengthForFormatGeneral(ref NumberBuffer number, int nMaxDigits) { }

	[Address(RVA = "0x17A60A0", Offset = "0x17A60A0", Length = "0x2C")]
	[Token(Token = "0x6000021")]
	private static int GetLengthIntegerToString(long value, int basis, int zeroPadding) { }

	[Address(RVA = "0x17A6614", Offset = "0x17A6614", Length = "0x148")]
	[Token(Token = "0x600002C")]
	private static uint LogBase2(uint val) { }

	[Address(RVA = "0x17A616C", Offset = "0x17A616C", Length = "0x130")]
	[Token(Token = "0x600002A")]
	private static void RoundNumber(ref NumberBuffer number, int pos, bool isCorrectlyRounded) { }

	[Address(RVA = "0x17A65F8", Offset = "0x17A65F8", Length = "0x1C")]
	[Token(Token = "0x600002B")]
	private static bool ShouldRoundUp(Byte* dig, int i, bool isCorrectlyRounded) { }

	[Address(RVA = "0x17A5DF8", Offset = "0x17A5DF8", Length = "0x3C")]
	[Token(Token = "0x6000025")]
	private static byte ValueToIntegerChar(int value, bool uppercase) { }

}

