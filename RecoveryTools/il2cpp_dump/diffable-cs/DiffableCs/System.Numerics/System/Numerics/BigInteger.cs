namespace System.Numerics;

[IsReadOnly]
[Token(Token = "0x2000003")]
public struct BigInteger : IFormattable, IComparable, IComparable<BigInteger>, IEquatable<BigInteger>
{
	[Token(Token = "0x2000004")]
	private enum GetBytesMode
	{
		AllocateArray = 0,
		Count = 1,
		Span = 2,
	}

	[Token(Token = "0x4000003")]
	private static readonly BigInteger s_bnMinInt; //Field offset: 0x0
	[Token(Token = "0x4000004")]
	private static readonly BigInteger s_bnOneInt; //Field offset: 0x10
	[Token(Token = "0x4000005")]
	private static readonly BigInteger s_bnZeroInt; //Field offset: 0x20
	[Token(Token = "0x4000006")]
	private static readonly BigInteger s_bnMinusOneInt; //Field offset: 0x30
	[Token(Token = "0x4000007")]
	private static readonly Byte[] s_success; //Field offset: 0x40
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000001")]
	internal readonly int _sign; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000002")]
	internal readonly UInt32[] _bits; //Field offset: 0x8

	[Token(Token = "0x17000003")]
	public bool IsZero
	{
		[Address(RVA = "0x1528084", Offset = "0x1528084", Length = "0x10")]
		[Token(Token = "0x600000F")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000002")]
	public static BigInteger MinusOne
	{
		[Address(RVA = "0x152802C", Offset = "0x152802C", Length = "0x58")]
		[Token(Token = "0x600000E")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000001")]
	public static BigInteger Zero
	{
		[Address(RVA = "0x1527FD4", Offset = "0x1527FD4", Length = "0x58")]
		[Token(Token = "0x600000D")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x152B23C", Offset = "0x152B23C", Length = "0x158")]
	[Token(Token = "0x6000045")]
	private static BigInteger() { }

	[Address(RVA = "0x1527E48", Offset = "0x1527E48", Length = "0x18C")]
	[Token(Token = "0x600000C")]
	internal BigInteger(UInt32[] value, bool negative) { }

	[Address(RVA = "0x1527E3C", Offset = "0x1527E3C", Length = "0xC")]
	[Token(Token = "0x600000B")]
	internal BigInteger(int n, UInt32[] rgu) { }

	[Address(RVA = "0x1527818", Offset = "0x1527818", Length = "0x570")]
	[Token(Token = "0x600000A")]
	public BigInteger(ReadOnlySpan<Byte> value, bool isUnsigned = false, bool isBigEndian = false) { }

	[Address(RVA = "0x1527754", Offset = "0x1527754", Length = "0xC4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000009")]
	public BigInteger(Byte[] value) { }

	[Address(RVA = "0x152758C", Offset = "0x152758C", Length = "0x1C8")]
	[Token(Token = "0x6000008")]
	public BigInteger(decimal value) { }

	[Address(RVA = "0x1526F3C", Offset = "0x1526F3C", Length = "0x7C")]
	[Token(Token = "0x6000002")]
	public BigInteger(int value) { }

	[Address(RVA = "0x152720C", Offset = "0x152720C", Length = "0x64")]
	[Token(Token = "0x6000006")]
	public BigInteger(float value) { }

	[Address(RVA = "0x1527150", Offset = "0x1527150", Length = "0xBC")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000005")]
	public BigInteger(ulong value) { }

	[Address(RVA = "0x152703C", Offset = "0x152703C", Length = "0x114")]
	[Token(Token = "0x6000004")]
	public BigInteger(long value) { }

	[Address(RVA = "0x1526FB8", Offset = "0x1526FB8", Length = "0x84")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000003")]
	public BigInteger(uint value) { }

	[Address(RVA = "0x1527270", Offset = "0x1527270", Length = "0x278")]
	[Token(Token = "0x6000007")]
	public BigInteger(double value) { }

	[Address(RVA = "0x1528EFC", Offset = "0x1528EFC", Length = "0x164")]
	[Token(Token = "0x600001F")]
	private static BigInteger Add(UInt32[] leftBits, int leftSign, UInt32[] rightBits, int rightSign) { }

	[Address(RVA = "0x1528538", Offset = "0x1528538", Length = "0x124")]
	[Token(Token = "0x6000017")]
	public override int CompareTo(BigInteger other) { }

	[Address(RVA = "0x15284A8", Offset = "0x15284A8", Length = "0x90")]
	[Token(Token = "0x6000016")]
	public int CompareTo(long other) { }

	[Address(RVA = "0x152865C", Offset = "0x152865C", Length = "0x108")]
	[Token(Token = "0x6000018")]
	public override int CompareTo(object obj) { }

	[Address(RVA = "0x1528254", Offset = "0x1528254", Length = "0xAC")]
	[Token(Token = "0x6000013")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x15283BC", Offset = "0x15283BC", Length = "0x68")]
	[Token(Token = "0x6000014")]
	public bool Equals(long other) { }

	[Address(RVA = "0x1528300", Offset = "0x1528300", Length = "0xBC")]
	[Token(Token = "0x6000015")]
	public override bool Equals(BigInteger other) { }

	[Address(RVA = "0x1528084", Offset = "0x1528084", Length = "0x10")]
	[Token(Token = "0x600000F")]
	public bool get_IsZero() { }

	[Address(RVA = "0x152802C", Offset = "0x152802C", Length = "0x58")]
	[Token(Token = "0x600000E")]
	public static BigInteger get_MinusOne() { }

	[Address(RVA = "0x1527FD4", Offset = "0x1527FD4", Length = "0x58")]
	[Token(Token = "0x600000D")]
	public static BigInteger get_Zero() { }

	[Address(RVA = "0x1528430", Offset = "0x1528430", Length = "0x78")]
	[Token(Token = "0x6000044")]
	internal static int GetDiffLength(UInt32[] rgu1, UInt32[] rgu2, int cu) { }

	[Address(RVA = "0x15281FC", Offset = "0x15281FC", Length = "0x50")]
	[Token(Token = "0x6000012")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x152A640", Offset = "0x152A640", Length = "0xC4")]
	[Token(Token = "0x6000043")]
	private static bool GetPartsForBitManipulation(ref BigInteger x, out UInt32[] xd, out int xl) { }

	[Address(RVA = "0x152A70C", Offset = "0x152A70C", Length = "0xB0")]
	[Token(Token = "0x6000038")]
	public static BigInteger op_Addition(BigInteger left, BigInteger right) { }

	[Address(RVA = "0x152ABC0", Offset = "0x152ABC0", Length = "0x14C")]
	[Token(Token = "0x600003A")]
	public static BigInteger op_Division(BigInteger dividend, BigInteger divisor) { }

	[Address(RVA = "0x152B080", Offset = "0x152B080", Length = "0x6C")]
	[Token(Token = "0x600003F")]
	public static bool op_Equality(BigInteger left, long right) { }

	[Address(RVA = "0x152993C", Offset = "0x152993C", Length = "0x90")]
	[CLSCompliant(False)]
	[Token(Token = "0x600002B")]
	public static sbyte op_Explicit(BigInteger value) { }

	[Address(RVA = "0x15299CC", Offset = "0x15299CC", Length = "0x90")]
	[Token(Token = "0x600002C")]
	public static short op_Explicit(BigInteger value) { }

	[Address(RVA = "0x1529A5C", Offset = "0x1529A5C", Length = "0x90")]
	[CLSCompliant(False)]
	[Token(Token = "0x600002D")]
	public static ushort op_Explicit(BigInteger value) { }

	[Address(RVA = "0x1529860", Offset = "0x1529860", Length = "0xDC")]
	[Token(Token = "0x600002E")]
	public static int op_Explicit(BigInteger value) { }

	[Address(RVA = "0x1529CF8", Offset = "0x1529CF8", Length = "0x6C")]
	[Token(Token = "0x6000032")]
	public static float op_Explicit(BigInteger value) { }

	[Address(RVA = "0x1529B94", Offset = "0x1529B94", Length = "0xA8")]
	[Token(Token = "0x6000030")]
	public static long op_Explicit(BigInteger value) { }

	[Address(RVA = "0x1529C3C", Offset = "0x1529C3C", Length = "0xBC")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000031")]
	public static ulong op_Explicit(BigInteger value) { }

	[Address(RVA = "0x1529D64", Offset = "0x1529D64", Length = "0xEC")]
	[Token(Token = "0x6000033")]
	public static double op_Explicit(BigInteger value) { }

	[Address(RVA = "0x1529F70", Offset = "0x1529F70", Length = "0x170")]
	[Token(Token = "0x6000034")]
	public static decimal op_Explicit(BigInteger value) { }

	[Address(RVA = "0x1529AEC", Offset = "0x1529AEC", Length = "0xA8")]
	[CLSCompliant(False)]
	[Token(Token = "0x600002F")]
	public static uint op_Explicit(BigInteger value) { }

	[Address(RVA = "0x15297D0", Offset = "0x15297D0", Length = "0x90")]
	[Token(Token = "0x600002A")]
	public static byte op_Explicit(BigInteger value) { }

	[Address(RVA = "0x15297A8", Offset = "0x15297A8", Length = "0x28")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000027")]
	public static BigInteger op_Implicit(uint value) { }

	[Address(RVA = "0x1529060", Offset = "0x1529060", Length = "0x28")]
	[Token(Token = "0x6000028")]
	public static BigInteger op_Implicit(long value) { }

	[Address(RVA = "0x1527564", Offset = "0x1527564", Length = "0x28")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000029")]
	public static BigInteger op_Implicit(ulong value) { }

	[Address(RVA = "0x15296D8", Offset = "0x15296D8", Length = "0x2C")]
	[Token(Token = "0x6000022")]
	public static BigInteger op_Implicit(byte value) { }

	[Address(RVA = "0x1529704", Offset = "0x1529704", Length = "0x28")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000023")]
	public static BigInteger op_Implicit(sbyte value) { }

	[Address(RVA = "0x1529754", Offset = "0x1529754", Length = "0x2C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000025")]
	public static BigInteger op_Implicit(ushort value) { }

	[Address(RVA = "0x1529780", Offset = "0x1529780", Length = "0x28")]
	[Token(Token = "0x6000026")]
	public static BigInteger op_Implicit(int value) { }

	[Address(RVA = "0x152972C", Offset = "0x152972C", Length = "0x28")]
	[Token(Token = "0x6000024")]
	public static BigInteger op_Implicit(short value) { }

	[Address(RVA = "0x152B0EC", Offset = "0x152B0EC", Length = "0x70")]
	[Token(Token = "0x6000040")]
	public static bool op_Inequality(BigInteger left, long right) { }

	[Address(RVA = "0x152AF24", Offset = "0x152AF24", Length = "0x80")]
	[Token(Token = "0x600003C")]
	public static bool op_Inequality(BigInteger left, BigInteger right) { }

	[Address(RVA = "0x152A0E0", Offset = "0x152A0E0", Length = "0x244")]
	[Token(Token = "0x6000035")]
	public static BigInteger op_LeftShift(BigInteger value, int shift) { }

	[Address(RVA = "0x152B15C", Offset = "0x152B15C", Length = "0x70")]
	[Token(Token = "0x6000041")]
	public static bool op_LessThan(long left, BigInteger right) { }

	[Address(RVA = "0x152AFA4", Offset = "0x152AFA4", Length = "0x6C")]
	[Token(Token = "0x600003D")]
	public static bool op_LessThan(BigInteger left, long right) { }

	[Address(RVA = "0x152B1CC", Offset = "0x152B1CC", Length = "0x70")]
	[Token(Token = "0x6000042")]
	public static bool op_LessThanOrEqual(long left, BigInteger right) { }

	[Address(RVA = "0x152B010", Offset = "0x152B010", Length = "0x70")]
	[Token(Token = "0x600003E")]
	public static bool op_LessThanOrEqual(BigInteger left, long right) { }

	[Address(RVA = "0x152AEA4", Offset = "0x152AEA4", Length = "0x80")]
	[Token(Token = "0x600003B")]
	public static bool op_LessThanOrEqual(BigInteger left, BigInteger right) { }

	[Address(RVA = "0x152A7BC", Offset = "0x152A7BC", Length = "0x178")]
	[Token(Token = "0x6000039")]
	public static BigInteger op_Multiply(BigInteger left, BigInteger right) { }

	[Address(RVA = "0x152A324", Offset = "0x152A324", Length = "0x31C")]
	[Token(Token = "0x6000036")]
	public static BigInteger op_RightShift(BigInteger value, int shift) { }

	[Address(RVA = "0x1529258", Offset = "0x1529258", Length = "0xB0")]
	[Token(Token = "0x6000020")]
	public static BigInteger op_Subtraction(BigInteger left, BigInteger right) { }

	[Address(RVA = "0x152A704", Offset = "0x152A704", Length = "0x8")]
	[Token(Token = "0x6000037")]
	public static BigInteger op_UnaryNegation(BigInteger value) { }

	[Address(RVA = "0x152811C", Offset = "0x152811C", Length = "0x34")]
	[Token(Token = "0x6000011")]
	public static BigInteger Parse(string value, NumberStyles style, IFormatProvider provider) { }

	[Address(RVA = "0x1528094", Offset = "0x1528094", Length = "0x88")]
	[Token(Token = "0x6000010")]
	public static BigInteger Parse(string value, IFormatProvider provider) { }

	[Address(RVA = "0x1529308", Offset = "0x1529308", Length = "0x19C")]
	[Token(Token = "0x6000021")]
	private static BigInteger Subtract(UInt32[] leftBits, int leftSign, UInt32[] rightBits, int rightSign) { }

	[Address(RVA = "0x1528DB4", Offset = "0x1528DB4", Length = "0x30")]
	[Token(Token = "0x600001C")]
	public virtual string ToString() { }

	[Address(RVA = "0x1528E90", Offset = "0x1528E90", Length = "0x34")]
	[Token(Token = "0x600001D")]
	public string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x1528EC4", Offset = "0x1528EC4", Length = "0x38")]
	[Token(Token = "0x600001E")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x1528814", Offset = "0x1528814", Length = "0x4F8")]
	[Token(Token = "0x600001B")]
	private Byte[] TryGetBytes(GetBytesMode mode, Span<Byte> destination, bool isUnsigned, bool isBigEndian, ref int bytesWritten) { }

	[Address(RVA = "0x1528764", Offset = "0x1528764", Length = "0xB0")]
	[Token(Token = "0x6000019")]
	public bool TryWriteBytes(Span<Byte> destination, out int bytesWritten, bool isUnsigned = false, bool isBigEndian = false) { }

	[Address(RVA = "0x1528D0C", Offset = "0x1528D0C", Length = "0xA8")]
	[Token(Token = "0x600001A")]
	internal bool TryWriteOrCountBytes(Span<Byte> destination, out int bytesWritten, bool isUnsigned = false, bool isBigEndian = false) { }

}

