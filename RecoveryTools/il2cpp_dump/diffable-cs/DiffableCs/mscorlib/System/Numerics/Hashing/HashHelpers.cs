namespace System.Numerics.Hashing;

[Token(Token = "0x200050E")]
internal static class HashHelpers
{
	[Token(Token = "0x4001446")]
	public static readonly int RandomSeed; //Field offset: 0x0

	[Address(RVA = "0x11F83BC", Offset = "0x11F83BC", Length = "0x90")]
	[Token(Token = "0x6002510")]
	private static HashHelpers() { }

	[Address(RVA = "0x11F83AC", Offset = "0x11F83AC", Length = "0x10")]
	[Token(Token = "0x600250F")]
	public static int Combine(int h1, int h2) { }

}

