namespace System.Text;

[Token(Token = "0x2000284")]
public abstract class EncodingProvider
{
	[Token(Token = "0x4000AF7")]
	private static object s_InternalSyncObject; //Field offset: 0x0
	[Token(Token = "0x4000AF8")]
	private static EncodingProvider[] s_providers; //Field offset: 0x8

	[Address(RVA = "0x114C7E0", Offset = "0x114C7E0", Length = "0x70")]
	[Token(Token = "0x600155E")]
	private static EncodingProvider() { }

	[Token(Token = "0x6001558")]
	public abstract Encoding GetEncoding(string name) { }

	[Token(Token = "0x6001559")]
	public abstract Encoding GetEncoding(int codepage) { }

	[Address(RVA = "0x114C420", Offset = "0x114C420", Length = "0xFC")]
	[Token(Token = "0x600155A")]
	public override Encoding GetEncoding(int codepage, EncoderFallback encoderFallback, DecoderFallback decoderFallback) { }

	[Address(RVA = "0x114C51C", Offset = "0x114C51C", Length = "0xE4")]
	[Token(Token = "0x600155B")]
	internal static Encoding GetEncodingFromProvider(int codepage) { }

	[Address(RVA = "0x114C600", Offset = "0x114C600", Length = "0xE4")]
	[Token(Token = "0x600155C")]
	internal static Encoding GetEncodingFromProvider(string encodingName) { }

	[Address(RVA = "0x114C6E4", Offset = "0x114C6E4", Length = "0xFC")]
	[Token(Token = "0x600155D")]
	internal static Encoding GetEncodingFromProvider(int codepage, EncoderFallback enc, DecoderFallback dec) { }

}

