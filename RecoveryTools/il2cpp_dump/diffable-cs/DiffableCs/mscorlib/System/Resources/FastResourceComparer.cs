namespace System.Resources;

[Token(Token = "0x200048F")]
internal sealed class FastResourceComparer : IComparer, IEqualityComparer, IComparer<String>, IEqualityComparer<String>
{
	[Token(Token = "0x4001215")]
	internal static readonly FastResourceComparer Default; //Field offset: 0x0

	[Address(RVA = "0x11DEF4C", Offset = "0x11DEF4C", Length = "0x5C")]
	[Token(Token = "0x60020E5")]
	private static FastResourceComparer() { }

	[Address(RVA = "0x11DEF44", Offset = "0x11DEF44", Length = "0x8")]
	[Token(Token = "0x60020E4")]
	public FastResourceComparer() { }

	[Address(RVA = "0x11DECA0", Offset = "0x11DECA0", Length = "0x6C")]
	[Token(Token = "0x60020DD")]
	public override int Compare(object a, object b) { }

	[Address(RVA = "0x11DED0C", Offset = "0x11DED0C", Length = "0x10")]
	[Token(Token = "0x60020DE")]
	public override int Compare(string a, string b) { }

	[Address(RVA = "0x11DED98", Offset = "0x11DED98", Length = "0xB0")]
	[Token(Token = "0x60020E1")]
	public static int CompareOrdinal(string a, Byte[] bytes, int bCharLength) { }

	[Address(RVA = "0x11DEE48", Offset = "0x11DEE48", Length = "0x74")]
	[Token(Token = "0x60020E2")]
	public static int CompareOrdinal(Byte[] bytes, int aCharLength, string b) { }

	[Address(RVA = "0x11DEEBC", Offset = "0x11DEEBC", Length = "0x88")]
	[Token(Token = "0x60020E3")]
	internal static int CompareOrdinal(Byte* a, int byteLen, string b) { }

	[Address(RVA = "0x11DED1C", Offset = "0x11DED1C", Length = "0x10")]
	[Token(Token = "0x60020DF")]
	public override bool Equals(string a, string b) { }

	[Address(RVA = "0x11DED2C", Offset = "0x11DED2C", Length = "0x6C")]
	[Token(Token = "0x60020E0")]
	public override bool Equals(object a, object b) { }

	[Address(RVA = "0x11DEB60", Offset = "0x11DEB60", Length = "0x80")]
	[Token(Token = "0x60020DA")]
	public override int GetHashCode(object key) { }

	[Address(RVA = "0x11DEC4C", Offset = "0x11DEC4C", Length = "0x54")]
	[Token(Token = "0x60020DB")]
	public override int GetHashCode(string key) { }

	[Address(RVA = "0x11DEBE0", Offset = "0x11DEBE0", Length = "0x6C")]
	[Token(Token = "0x60020DC")]
	internal static int HashFunction(string key) { }

}

