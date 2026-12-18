namespace GooglePlayGames.OurUtils;

[Token(Token = "0x200006E")]
public static class Misc
{

	[Address(RVA = "0x10F00B0", Offset = "0x10F00B0", Length = "0x6C")]
	[Token(Token = "0x6000204")]
	public static bool BuffersAreIdentical(Byte[] a, Byte[] b) { }

	[Address(RVA = "0xF3FE08", Offset = "0xF3FE08", Length = "0x130")]
	[Token(Token = "0x6000206")]
	public static T CheckNotNull(T value) { }

	[Address(RVA = "0xF3FF38", Offset = "0xF3FF38", Length = "0x140")]
	[Token(Token = "0x6000207")]
	public static T CheckNotNull(T value, string paramName) { }

	[Address(RVA = "0x10F011C", Offset = "0x10F011C", Length = "0x14C")]
	[Token(Token = "0x6000205")]
	public static Byte[] GetSubsetBytes(Byte[] array, int offset, int length) { }

}

