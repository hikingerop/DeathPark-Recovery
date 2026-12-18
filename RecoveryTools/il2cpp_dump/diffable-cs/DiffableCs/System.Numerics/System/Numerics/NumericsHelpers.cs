namespace System.Numerics;

[Token(Token = "0x2000009")]
internal static class NumericsHelpers
{

	[Address(RVA = "0x1529088", Offset = "0x1529088", Length = "0xC")]
	[Token(Token = "0x600006C")]
	public static uint Abs(int a) { }

	[Address(RVA = "0x1529E50", Offset = "0x1529E50", Length = "0x78")]
	[Token(Token = "0x600006F")]
	public static int CbitHighZero(uint u) { }

	[Address(RVA = "0x152E540", Offset = "0x152E540", Length = "0x24")]
	[Token(Token = "0x6000070")]
	public static int CbitHighZero(ulong uu) { }

	[Address(RVA = "0x152E564", Offset = "0x152E564", Length = "0x8")]
	[Token(Token = "0x600006D")]
	public static uint CombineHash(uint u1, uint u2) { }

	[Address(RVA = "0x152824C", Offset = "0x152824C", Length = "0x8")]
	[Token(Token = "0x600006E")]
	public static int CombineHash(int n1, int n2) { }

	[Address(RVA = "0x1527D88", Offset = "0x1527D88", Length = "0xB4")]
	[Token(Token = "0x600006A")]
	public static void DangerousMakeTwosComplement(UInt32[] d) { }

	[Address(RVA = "0x1529EC8", Offset = "0x1529EC8", Length = "0xA8")]
	[Token(Token = "0x6000069")]
	public static double GetDoubleFromParts(int sign, int exp, ulong man) { }

	[Address(RVA = "0x15274E8", Offset = "0x15274E8", Length = "0x7C")]
	[Token(Token = "0x6000068")]
	public static void GetDoubleParts(double dbl, out int sign, out int exp, out ulong man, out bool fFinite) { }

	[Address(RVA = "0x1528424", Offset = "0x1528424", Length = "0xC")]
	[Token(Token = "0x600006B")]
	public static ulong MakeUlong(uint uHi, uint uLo) { }

}

