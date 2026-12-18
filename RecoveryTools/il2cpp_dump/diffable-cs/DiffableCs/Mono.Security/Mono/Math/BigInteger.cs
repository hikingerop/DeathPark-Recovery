namespace Mono.Math;

[Token(Token = "0x2000042")]
public class BigInteger
{
	[Token(Token = "0x2000045")]
	private sealed class Kernel
	{

		[Address(RVA = "0x11113F0", Offset = "0x11113F0", Length = "0x144")]
		[Token(Token = "0x60001E5")]
		public static Sign Compare(BigInteger bi1, BigInteger bi2) { }

		[Address(RVA = "0x1113AD0", Offset = "0x1113AD0", Length = "0x188")]
		[Token(Token = "0x60001E8")]
		public static BigInteger[] DwordDivMod(BigInteger n, uint d) { }

		[Address(RVA = "0x11116E0", Offset = "0x11116E0", Length = "0x64")]
		[Token(Token = "0x60001E7")]
		public static uint DwordMod(BigInteger n, uint d) { }

		[Address(RVA = "0x1111CB4", Offset = "0x1111CB4", Length = "0x1D0")]
		[Token(Token = "0x60001EA")]
		public static BigInteger LeftShift(BigInteger bi, int n) { }

		[Address(RVA = "0x11134A0", Offset = "0x11134A0", Length = "0x104")]
		[Token(Token = "0x60001E3")]
		public static void MinusEq(BigInteger big, BigInteger small) { }

		[Address(RVA = "0x1113C58", Offset = "0x1113C58", Length = "0xBC")]
		[Token(Token = "0x60001EE")]
		public static uint modInverse(BigInteger bi, uint modulus) { }

		[Address(RVA = "0x111290C", Offset = "0x111290C", Length = "0x51C")]
		[Token(Token = "0x60001EF")]
		public static BigInteger modInverse(BigInteger bi, BigInteger modulus) { }

		[Address(RVA = "0x1111744", Offset = "0x1111744", Length = "0x460")]
		[Token(Token = "0x60001E9")]
		public static BigInteger[] multiByteDivide(BigInteger bi1, BigInteger bi2) { }

		[Address(RVA = "0x1111BCC", Offset = "0x1111BCC", Length = "0xE4")]
		[Token(Token = "0x60001EC")]
		public static void Multiply(UInt32[] x, uint xOffset, uint xLen, UInt32[] y, uint yOffset, uint yLen, UInt32[] d, uint dOffset) { }

		[Address(RVA = "0x1113390", Offset = "0x1113390", Length = "0x110")]
		[Token(Token = "0x60001ED")]
		public static void MultiplyMod2p32pmod(UInt32[] x, int xOffset, int xLen, UInt32[] y, int yOffest, int yLen, UInt32[] d, int dOffset, int mod) { }

		[Address(RVA = "0x11135A4", Offset = "0x11135A4", Length = "0x18C")]
		[Token(Token = "0x60001E4")]
		public static void PlusEq(BigInteger bi1, BigInteger bi2) { }

		[Address(RVA = "0x1111E88", Offset = "0x1111E88", Length = "0x170")]
		[Token(Token = "0x60001EB")]
		public static BigInteger RightShift(BigInteger bi, int n) { }

		[Address(RVA = "0x1112714", Offset = "0x1112714", Length = "0x70")]
		[Token(Token = "0x60001E6")]
		public static uint SingleByteDivideInPlace(BigInteger n, uint d) { }

		[Address(RVA = "0x1111534", Offset = "0x1111534", Length = "0x1AC")]
		[Token(Token = "0x60001E2")]
		public static BigInteger Subtract(BigInteger big, BigInteger small) { }

	}

	[Token(Token = "0x2000044")]
	internal sealed class ModulusRing
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000245")]
		private BigInteger mod; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000246")]
		private BigInteger constant; //Field offset: 0x18

		[Address(RVA = "0x1112E28", Offset = "0x1112E28", Length = "0xD4")]
		[Token(Token = "0x60001DC")]
		public ModulusRing(BigInteger modulus) { }

		[Address(RVA = "0x1113138", Offset = "0x1113138", Length = "0x258")]
		[Token(Token = "0x60001DD")]
		public void BarrettReduction(BigInteger x) { }

		[Address(RVA = "0x11138AC", Offset = "0x11138AC", Length = "0x1B4")]
		[Token(Token = "0x60001DF")]
		public BigInteger Difference(BigInteger a, BigInteger b) { }

		[Address(RVA = "0x1113730", Offset = "0x1113730", Length = "0x17C")]
		[Token(Token = "0x60001DE")]
		public BigInteger Multiply(BigInteger a, BigInteger b) { }

		[Address(RVA = "0x1112EFC", Offset = "0x1112EFC", Length = "0x104")]
		[Token(Token = "0x60001E0")]
		public BigInteger Pow(BigInteger a, BigInteger k) { }

		[Address(RVA = "0x1113A60", Offset = "0x1113A60", Length = "0x70")]
		[CLSCompliant(False)]
		[Token(Token = "0x60001E1")]
		public BigInteger Pow(uint b, BigInteger exp) { }

	}

	[Token(Token = "0x2000043")]
	internal enum Sign
	{
		Negative = -1,
		Zero = 0,
		Positive = 1,
	}

	[Token(Token = "0x400023F")]
	internal static readonly UInt32[] smallPrimes; //Field offset: 0x0
	[Token(Token = "0x4000240")]
	private static RandomNumberGenerator rng; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400023D")]
	private uint length; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400023E")]
	private UInt32[] data; //Field offset: 0x18

	[Token(Token = "0x17000083")]
	private static RandomNumberGenerator Rng
	{
		[Address(RVA = "0x1111FF8", Offset = "0x1111FF8", Length = "0xA8")]
		[Token(Token = "0x60001BF")]
		private get { } //Length: 168
	}

	[Address(RVA = "0x11130A4", Offset = "0x11130A4", Length = "0x94")]
	[Token(Token = "0x60001DB")]
	private static BigInteger() { }

	[Address(RVA = "0x11112FC", Offset = "0x11112FC", Length = "0x88")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001B5")]
	public BigInteger(uint ui) { }

	[Address(RVA = "0x110D754", Offset = "0x110D754", Length = "0x20C")]
	[Token(Token = "0x60001B4")]
	public BigInteger(Byte[] inData) { }

	[Address(RVA = "0x1111098", Offset = "0x1111098", Length = "0x74")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001B1")]
	public BigInteger(Sign sign, uint len) { }

	[Address(RVA = "0x111110C", Offset = "0x111110C", Length = "0xC0")]
	[Token(Token = "0x60001B2")]
	public BigInteger(BigInteger bi) { }

	[Address(RVA = "0x11111CC", Offset = "0x11111CC", Length = "0xD4")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001B3")]
	public BigInteger(BigInteger bi, uint len) { }

	[Address(RVA = "0x110D1A4", Offset = "0x110D1A4", Length = "0x6C")]
	[Token(Token = "0x60001C2")]
	public int BitCount() { }

	[Address(RVA = "0x110DA88", Offset = "0x110DA88", Length = "0x54")]
	[Token(Token = "0x60001D3")]
	public void Clear() { }

	[Address(RVA = "0x11127E0", Offset = "0x11127E0", Length = "0x12C")]
	[Token(Token = "0x60001D6")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x110CEDC", Offset = "0x110CEDC", Length = "0x6C")]
	[Token(Token = "0x60001D9")]
	public static BigInteger GeneratePseudoPrime(int bits) { }

	[Address(RVA = "0x1112200", Offset = "0x1112200", Length = "0x5C")]
	[Token(Token = "0x60001C1")]
	public static BigInteger GenerateRandom(int bits) { }

	[Address(RVA = "0x11120A0", Offset = "0x11120A0", Length = "0x160")]
	[Token(Token = "0x60001C0")]
	public static BigInteger GenerateRandom(int bits, RandomNumberGenerator rng) { }

	[Address(RVA = "0x1111FF8", Offset = "0x1111FF8", Length = "0xA8")]
	[Token(Token = "0x60001BF")]
	private static RandomNumberGenerator get_Rng() { }

	[Address(RVA = "0x110DE04", Offset = "0x110DE04", Length = "0x13C")]
	[Token(Token = "0x60001C7")]
	public Byte[] GetBytes() { }

	[Address(RVA = "0x1112784", Offset = "0x1112784", Length = "0x54")]
	[Token(Token = "0x60001D4")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1113008", Offset = "0x1113008", Length = "0x9C")]
	[Token(Token = "0x60001DA")]
	public void Incr2() { }

	[Address(RVA = "0x111236C", Offset = "0x111236C", Length = "0x7C")]
	[Token(Token = "0x60001C6")]
	public int LowestSetBit() { }

	[Address(RVA = "0x110D430", Offset = "0x110D430", Length = "0x4")]
	[Token(Token = "0x60001D7")]
	public BigInteger ModInverse(BigInteger modulus) { }

	[Address(RVA = "0x110D960", Offset = "0x110D960", Length = "0x78")]
	[Token(Token = "0x60001D8")]
	public BigInteger ModPow(BigInteger exp, BigInteger n) { }

	[Address(RVA = "0x11112A0", Offset = "0x11112A0", Length = "0x5C")]
	[Token(Token = "0x60001D2")]
	private void Normalize() { }

	[Address(RVA = "0x1111BA4", Offset = "0x1111BA4", Length = "0x28")]
	[Token(Token = "0x60001BB")]
	public static BigInteger op_Division(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x1111384", Offset = "0x1111384", Length = "0x6C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001C8")]
	public static bool op_Equality(BigInteger bi1, uint ui) { }

	[Address(RVA = "0x110D59C", Offset = "0x110D59C", Length = "0xB0")]
	[Token(Token = "0x60001CA")]
	public static bool op_Equality(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x1112454", Offset = "0x1112454", Length = "0x18")]
	[Token(Token = "0x60001CC")]
	public static bool op_GreaterThan(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x111246C", Offset = "0x111246C", Length = "0x18")]
	[Token(Token = "0x60001CE")]
	public static bool op_GreaterThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x110CE84", Offset = "0x110CE84", Length = "0x58")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001B6")]
	public static BigInteger op_Implicit(uint value) { }

	[Address(RVA = "0x110D224", Offset = "0x110D224", Length = "0xA4")]
	[Token(Token = "0x60001B7")]
	public static BigInteger op_Implicit(int value) { }

	[Address(RVA = "0x110CF4C", Offset = "0x110CF4C", Length = "0xB0")]
	[Token(Token = "0x60001CB")]
	public static bool op_Inequality(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x11123E8", Offset = "0x11123E8", Length = "0x6C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001C9")]
	public static bool op_Inequality(BigInteger bi1, uint ui) { }

	[Address(RVA = "0x1111CB0", Offset = "0x1111CB0", Length = "0x4")]
	[Token(Token = "0x60001BD")]
	public static BigInteger op_LeftShift(BigInteger bi1, int shiftVal) { }

	[Address(RVA = "0x110D210", Offset = "0x110D210", Length = "0x14")]
	[Token(Token = "0x60001CD")]
	public static bool op_LessThan(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x1112484", Offset = "0x1112484", Length = "0x18")]
	[Token(Token = "0x60001CF")]
	public static bool op_LessThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x110CF48", Offset = "0x110CF48", Length = "0x4")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001B9")]
	public static uint op_Modulus(BigInteger bi, uint ui) { }

	[Address(RVA = "0x110D434", Offset = "0x110D434", Length = "0x2C")]
	[Token(Token = "0x60001BA")]
	public static BigInteger op_Modulus(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x110CFFC", Offset = "0x110CFFC", Length = "0x1A8")]
	[Token(Token = "0x60001BC")]
	public static BigInteger op_Multiply(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x1111E84", Offset = "0x1111E84", Length = "0x4")]
	[Token(Token = "0x60001BE")]
	public static BigInteger op_RightShift(BigInteger bi1, int shiftVal) { }

	[Address(RVA = "0x110D2C8", Offset = "0x110D2C8", Length = "0x168")]
	[Token(Token = "0x60001B8")]
	public static BigInteger op_Subtraction(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x11122F0", Offset = "0x11122F0", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001C4")]
	public void SetBit(uint bitNum) { }

	[Address(RVA = "0x11122F8", Offset = "0x11122F8", Length = "0x74")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001C5")]
	public void SetBit(uint bitNum, bool value) { }

	[Address(RVA = "0x111225C", Offset = "0x111225C", Length = "0x94")]
	[Token(Token = "0x60001C3")]
	public bool TestBit(int bitNum) { }

	[Address(RVA = "0x111249C", Offset = "0x111249C", Length = "0x58")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001D0")]
	public string ToString(uint radix) { }

	[Address(RVA = "0x11127D8", Offset = "0x11127D8", Length = "0x8")]
	[Token(Token = "0x60001D5")]
	public virtual string ToString() { }

	[Address(RVA = "0x11124F4", Offset = "0x11124F4", Length = "0x220")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001D1")]
	public string ToString(uint radix, string characterSet) { }

}

