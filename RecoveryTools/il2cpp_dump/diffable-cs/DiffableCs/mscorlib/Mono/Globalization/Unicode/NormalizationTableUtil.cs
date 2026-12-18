namespace Mono.Globalization.Unicode;

[Token(Token = "0x2000039")]
internal class NormalizationTableUtil
{
	[Token(Token = "0x4000100")]
	public static readonly CodePointIndexer Prop; //Field offset: 0x0
	[Token(Token = "0x4000101")]
	public static readonly CodePointIndexer Map; //Field offset: 0x8
	[Token(Token = "0x4000102")]
	public static readonly CodePointIndexer Combining; //Field offset: 0x10
	[Token(Token = "0x4000103")]
	public static readonly CodePointIndexer Composite; //Field offset: 0x18
	[Token(Token = "0x4000104")]
	public static readonly CodePointIndexer Helper; //Field offset: 0x20

	[Address(RVA = "0x112CAA0", Offset = "0x112CAA0", Length = "0x348")]
	[Token(Token = "0x60000BC")]
	private static NormalizationTableUtil() { }

	[Address(RVA = "0x112CE50", Offset = "0x112CE50", Length = "0x68")]
	[Token(Token = "0x60000BE")]
	public static int MapIdx(int cp) { }

	[Address(RVA = "0x112CDE8", Offset = "0x112CDE8", Length = "0x68")]
	[Token(Token = "0x60000BD")]
	public static int PropIdx(int cp) { }

}

