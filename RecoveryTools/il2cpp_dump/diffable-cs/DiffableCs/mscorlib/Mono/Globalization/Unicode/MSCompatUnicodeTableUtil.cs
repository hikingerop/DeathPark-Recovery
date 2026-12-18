namespace Mono.Globalization.Unicode;

[Token(Token = "0x2000038")]
internal class MSCompatUnicodeTableUtil
{
	[Token(Token = "0x40000F9")]
	public static readonly CodePointIndexer Ignorable; //Field offset: 0x0
	[Token(Token = "0x40000FA")]
	public static readonly CodePointIndexer Category; //Field offset: 0x8
	[Token(Token = "0x40000FB")]
	public static readonly CodePointIndexer Level1; //Field offset: 0x10
	[Token(Token = "0x40000FC")]
	public static readonly CodePointIndexer Level2; //Field offset: 0x18
	[Token(Token = "0x40000FD")]
	public static readonly CodePointIndexer Level3; //Field offset: 0x20
	[Token(Token = "0x40000FE")]
	public static readonly CodePointIndexer CjkCHS; //Field offset: 0x28
	[Token(Token = "0x40000FF")]
	public static readonly CodePointIndexer Cjk; //Field offset: 0x30

	[Address(RVA = "0x112C66C", Offset = "0x112C66C", Length = "0x434")]
	[Token(Token = "0x60000BB")]
	private static MSCompatUnicodeTableUtil() { }

}

