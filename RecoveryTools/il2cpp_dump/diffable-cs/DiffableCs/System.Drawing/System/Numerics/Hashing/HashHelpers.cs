namespace System.Numerics.Hashing;

[Token(Token = "0x2000002")]
internal static class HashHelpers
{
	[Token(Token = "0x4000001")]
	public static readonly int RandomSeed; //Field offset: 0x0

	[Address(RVA = "0x1523578", Offset = "0x1523578", Length = "0x6C")]
	[Token(Token = "0x6000002")]
	private static HashHelpers() { }

	[Address(RVA = "0x1523568", Offset = "0x1523568", Length = "0x10")]
	[Token(Token = "0x6000001")]
	public static int Combine(int h1, int h2) { }

}

