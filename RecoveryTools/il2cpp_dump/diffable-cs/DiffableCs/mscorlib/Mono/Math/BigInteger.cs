namespace Mono.Math;

[Token(Token = "0x200004E")]
internal class BigInteger
{
	[Token(Token = "0x2000051")]
	private sealed class Kernel
	{

		[Address(RVA = "0x113D6D4", Offset = "0x113D6D4", Length = "0x144")]
		[Token(Token = "0x60001C1")]
		public static Sign Compare(BigInteger bi1, BigInteger bi2) { }

		[Address(RVA = "0x113FFA0", Offset = "0x113FFA0", Length = "0x188")]
		[Token(Token = "0x60001C4")]
		public static BigInteger[] DwordDivMod(BigInteger n, uint d) { }

		[Address(RVA = "0x113D9C4", Offset = "0x113D9C4", Length = "0x64")]
		[Token(Token = "0x60001C3")]
		public static uint DwordMod(BigInteger n, uint d) { }

		[Address(RVA = "0x113E060", Offset = "0x113E060", Length = "0x1D0")]
		[Token(Token = "0x60001C6")]
		public static BigInteger LeftShift(BigInteger bi, int n) { }

		[Address(RVA = "0x113F970", Offset = "0x113F970", Length = "0x104")]
		[Token(Token = "0x60001BF")]
		public static void MinusEq(BigInteger big, BigInteger small) { }

		[Address(RVA = "0x1140128", Offset = "0x1140128", Length = "0xBC")]
		[Token(Token = "0x60001CB")]
		public static uint modInverse(BigInteger bi, uint modulus) { }

		[Address(RVA = "0x113ED90", Offset = "0x113ED90", Length = "0x51C")]
		[Token(Token = "0x60001CC")]
		public static BigInteger modInverse(BigInteger bi, BigInteger modulus) { }

		[Address(RVA = "0x113DA28", Offset = "0x113DA28", Length = "0x460")]
		[Token(Token = "0x60001C5")]
		public static BigInteger[] multiByteDivide(BigInteger bi1, BigInteger bi2) { }

		[Address(RVA = "0x113DE88", Offset = "0x113DE88", Length = "0xE4")]
		[Token(Token = "0x60001C9")]
		public static void Multiply(UInt32[] x, uint xOffset, uint xLen, UInt32[] y, uint yOffset, uint yLen, UInt32[] d, uint dOffset) { }

		[Address(RVA = "0x113DF6C", Offset = "0x113DF6C", Length = "0xF0")]
		[Token(Token = "0x60001C8")]
		public static BigInteger MultiplyByDword(BigInteger n, uint f) { }

		[Address(RVA = "0x113F860", Offset = "0x113F860", Length = "0x110")]
		[Token(Token = "0x60001CA")]
		public static void MultiplyMod2p32pmod(UInt32[] x, int xOffset, int xLen, UInt32[] y, int yOffest, int yLen, UInt32[] d, int dOffset, int mod) { }

		[Address(RVA = "0x113FA74", Offset = "0x113FA74", Length = "0x18C")]
		[Token(Token = "0x60001C0")]
		public static void PlusEq(BigInteger bi1, BigInteger bi2) { }

		[Address(RVA = "0x113E234", Offset = "0x113E234", Length = "0x170")]
		[Token(Token = "0x60001C7")]
		public static BigInteger RightShift(BigInteger bi, int n) { }

		[Address(RVA = "0x113EB5C", Offset = "0x113EB5C", Length = "0x70")]
		[Token(Token = "0x60001C2")]
		public static uint SingleByteDivideInPlace(BigInteger n, uint d) { }

		[Address(RVA = "0x113D818", Offset = "0x113D818", Length = "0x1AC")]
		[Token(Token = "0x60001BE")]
		public static BigInteger Subtract(BigInteger big, BigInteger small) { }

	}

	[Token(Token = "0x2000050")]
	public sealed class ModulusRing
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000185")]
		private BigInteger mod; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000186")]
		private BigInteger constant; //Field offset: 0x18

		[Address(RVA = "0x113F2AC", Offset = "0x113F2AC", Length = "0xD4")]
		[Token(Token = "0x60001B8")]
		public ModulusRing(BigInteger modulus) { }

		[Address(RVA = "0x113F608", Offset = "0x113F608", Length = "0x258")]
		[Token(Token = "0x60001B9")]
		public void BarrettReduction(BigInteger x) { }

		[Address(RVA = "0x113FD7C", Offset = "0x113FD7C", Length = "0x1B4")]
		[Token(Token = "0x60001BB")]
		public BigInteger Difference(BigInteger a, BigInteger b) { }

		[Address(RVA = "0x113FC00", Offset = "0x113FC00", Length = "0x17C")]
		[Token(Token = "0x60001BA")]
		public BigInteger Multiply(BigInteger a, BigInteger b) { }

		[Address(RVA = "0x113F380", Offset = "0x113F380", Length = "0x104")]
		[Token(Token = "0x60001BC")]
		public BigInteger Pow(BigInteger a, BigInteger k) { }

		[Address(RVA = "0x113FF30", Offset = "0x113FF30", Length = "0x70")]
		[Token(Token = "0x60001BD")]
		public BigInteger Pow(uint b, BigInteger exp) { }

	}

	[Token(Token = "0x200004F")]
	internal enum Sign
	{
		Negative = -1,
		Zero = 0,
		Positive = 1,
	}

	[Token(Token = "0x400017F")]
	internal static readonly UInt32[] smallPrimes; //Field offset: 0x0
	[Token(Token = "0x4000180")]
	private static RandomNumberGenerator rng; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400017D")]
	private uint length; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400017E")]
	private UInt32[] data; //Field offset: 0x18

	[Token(Token = "0x1700002B")]
	private static RandomNumberGenerator Rng
	{
		[Address(RVA = "0x113E3A4", Offset = "0x113E3A4", Length = "0xA8")]
		[Token(Token = "0x6000197")]
		private get { } //Length: 168
	}

	[Address(RVA = "0x113F574", Offset = "0x113F574", Length = "0x94")]
	[Token(Token = "0x60001B7")]
	private static BigInteger() { }

	[Address(RVA = "0x113D64C", Offset = "0x113D64C", Length = "0x88")]
	[Token(Token = "0x600018C")]
	public BigInteger(uint ui) { }

	[Address(RVA = "0x1138964", Offset = "0x1138964", Length = "0x20C")]
	[Token(Token = "0x600018B")]
	public BigInteger(Byte[] inData) { }

	[Address(RVA = "0x113D3E8", Offset = "0x113D3E8", Length = "0x74")]
	[Token(Token = "0x6000188")]
	public BigInteger(Sign sign, uint len) { }

	[Address(RVA = "0x113D45C", Offset = "0x113D45C", Length = "0xC0")]
	[Token(Token = "0x6000189")]
	public BigInteger(BigInteger bi) { }

	[Address(RVA = "0x113D51C", Offset = "0x113D51C", Length = "0xD4")]
	[Token(Token = "0x600018A")]
	public BigInteger(BigInteger bi, uint len) { }

	[Address(RVA = "0x11383B4", Offset = "0x11383B4", Length = "0x6C")]
	[Token(Token = "0x600019C")]
	public int BitCount() { }

	[Address(RVA = "0x1138C98", Offset = "0x1138C98", Length = "0x54")]
	[Token(Token = "0x60001AE")]
	public void Clear() { }

	[Address(RVA = "0x113EC64", Offset = "0x113EC64", Length = "0x12C")]
	[Token(Token = "0x60001B1")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x11380EC", Offset = "0x11380EC", Length = "0x6C")]
	[Token(Token = "0x60001B5")]
	public static BigInteger GeneratePseudoPrime(int bits) { }

	[Address(RVA = "0x113BFA8", Offset = "0x113BFA8", Length = "0x5C")]
	[Token(Token = "0x6000199")]
	public static BigInteger GenerateRandom(int bits) { }

	[Address(RVA = "0x113E44C", Offset = "0x113E44C", Length = "0x160")]
	[Token(Token = "0x6000198")]
	public static BigInteger GenerateRandom(int bits, RandomNumberGenerator rng) { }

	[Address(RVA = "0x113E3A4", Offset = "0x113E3A4", Length = "0xA8")]
	[Token(Token = "0x6000197")]
	private static RandomNumberGenerator get_Rng() { }

	[Address(RVA = "0x1139014", Offset = "0x1139014", Length = "0x13C")]
	[Token(Token = "0x60001A2")]
	public Byte[] GetBytes() { }

	[Address(RVA = "0x113EC08", Offset = "0x113EC08", Length = "0x54")]
	[Token(Token = "0x60001AF")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x113F4D8", Offset = "0x113F4D8", Length = "0x9C")]
	[Token(Token = "0x60001B6")]
	public void Incr2() { }

	[Address(RVA = "0x113C19C", Offset = "0x113C19C", Length = "0x1A8")]
	[Token(Token = "0x60001B4")]
	public bool IsProbablePrime() { }

	[Address(RVA = "0x113E83C", Offset = "0x113E83C", Length = "0x7C")]
	[Token(Token = "0x60001A1")]
	public int LowestSetBit() { }

	[Address(RVA = "0x1138640", Offset = "0x1138640", Length = "0x4")]
	[Token(Token = "0x60001B2")]
	public BigInteger ModInverse(BigInteger modulus) { }

	[Address(RVA = "0x1138B70", Offset = "0x1138B70", Length = "0x78")]
	[Token(Token = "0x60001B3")]
	public BigInteger ModPow(BigInteger exp, BigInteger n) { }

	[Address(RVA = "0x113D5F0", Offset = "0x113D5F0", Length = "0x5C")]
	[Token(Token = "0x60001AD")]
	private void Normalize() { }

	[Address(RVA = "0x113C470", Offset = "0x113C470", Length = "0x28")]
	[Token(Token = "0x6000192")]
	public static BigInteger op_Division(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x113C060", Offset = "0x113C060", Length = "0x6C")]
	[Token(Token = "0x60001A3")]
	public static bool op_Equality(BigInteger bi1, uint ui) { }

	[Address(RVA = "0x11387AC", Offset = "0x11387AC", Length = "0xB0")]
	[Token(Token = "0x60001A5")]
	public static bool op_Equality(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x113E8B8", Offset = "0x113E8B8", Length = "0x18")]
	[Token(Token = "0x60001A7")]
	public static bool op_GreaterThan(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x113C0CC", Offset = "0x113C0CC", Length = "0x18")]
	[Token(Token = "0x60001A9")]
	public static bool op_GreaterThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x1138094", Offset = "0x1138094", Length = "0x58")]
	[Token(Token = "0x600018D")]
	public static BigInteger op_Implicit(uint value) { }

	[Address(RVA = "0x1138434", Offset = "0x1138434", Length = "0xA4")]
	[Token(Token = "0x600018E")]
	public static BigInteger op_Implicit(int value) { }

	[Address(RVA = "0x113C854", Offset = "0x113C854", Length = "0x6C")]
	[Token(Token = "0x60001A4")]
	public static bool op_Inequality(BigInteger bi1, uint ui) { }

	[Address(RVA = "0x113815C", Offset = "0x113815C", Length = "0xB0")]
	[Token(Token = "0x60001A6")]
	public static bool op_Inequality(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x113E05C", Offset = "0x113E05C", Length = "0x4")]
	[Token(Token = "0x6000195")]
	public static BigInteger op_LeftShift(BigInteger bi1, int shiftVal) { }

	[Address(RVA = "0x1138420", Offset = "0x1138420", Length = "0x14")]
	[Token(Token = "0x60001A8")]
	public static bool op_LessThan(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x113C498", Offset = "0x113C498", Length = "0x18")]
	[Token(Token = "0x60001AA")]
	public static bool op_LessThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x1138158", Offset = "0x1138158", Length = "0x4")]
	[Token(Token = "0x6000190")]
	public static uint op_Modulus(BigInteger bi, uint ui) { }

	[Address(RVA = "0x1138644", Offset = "0x1138644", Length = "0x2C")]
	[Token(Token = "0x6000191")]
	public static BigInteger op_Modulus(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x113C344", Offset = "0x113C344", Length = "0xF0")]
	[Token(Token = "0x6000194")]
	public static BigInteger op_Multiply(BigInteger bi, int i) { }

	[Address(RVA = "0x113820C", Offset = "0x113820C", Length = "0x1A8")]
	[Token(Token = "0x6000193")]
	public static BigInteger op_Multiply(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x113E230", Offset = "0x113E230", Length = "0x4")]
	[Token(Token = "0x6000196")]
	public static BigInteger op_RightShift(BigInteger bi1, int shiftVal) { }

	[Address(RVA = "0x11384D8", Offset = "0x11384D8", Length = "0x168")]
	[Token(Token = "0x600018F")]
	public static BigInteger op_Subtraction(BigInteger bi1, BigInteger bi2) { }

	[Address(RVA = "0x113E5AC", Offset = "0x113E5AC", Length = "0x180")]
	[Token(Token = "0x600019A")]
	public void Randomize(RandomNumberGenerator rng) { }

	[Address(RVA = "0x113C004", Offset = "0x113C004", Length = "0x5C")]
	[Token(Token = "0x600019B")]
	public void Randomize() { }

	[Address(RVA = "0x113E7C8", Offset = "0x113E7C8", Length = "0x74")]
	[Token(Token = "0x60001A0")]
	public void SetBit(uint bitNum, bool value) { }

	[Address(RVA = "0x113E7C0", Offset = "0x113E7C0", Length = "0x8")]
	[Token(Token = "0x600019F")]
	public void SetBit(uint bitNum) { }

	[Address(RVA = "0x113E72C", Offset = "0x113E72C", Length = "0x94")]
	[Token(Token = "0x600019E")]
	public bool TestBit(int bitNum) { }

	[Address(RVA = "0x113C434", Offset = "0x113C434", Length = "0x3C")]
	[Token(Token = "0x600019D")]
	public bool TestBit(uint bitNum) { }

	[Address(RVA = "0x113EC5C", Offset = "0x113EC5C", Length = "0x8")]
	[Token(Token = "0x60001B0")]
	public virtual string ToString() { }

	[Address(RVA = "0x113E8D0", Offset = "0x113E8D0", Length = "0x58")]
	[Token(Token = "0x60001AB")]
	public string ToString(uint radix) { }

	[Address(RVA = "0x113E928", Offset = "0x113E928", Length = "0x234")]
	[Token(Token = "0x60001AC")]
	public string ToString(uint radix, string characterSet) { }

}

