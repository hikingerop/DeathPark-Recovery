namespace System.Net;

[Token(Token = "0x2000227")]
internal struct HeaderVariantInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008B1")]
	private string m_name; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40008B2")]
	private CookieVariant m_variant; //Field offset: 0x8

	[Token(Token = "0x17000312")]
	internal string Name
	{
		[Address(RVA = "0x176D1BC", Offset = "0x176D1BC", Length = "0x8")]
		[Token(Token = "0x6000E30")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000313")]
	internal CookieVariant Variant
	{
		[Address(RVA = "0x176D1C4", Offset = "0x176D1C4", Length = "0x8")]
		[Token(Token = "0x6000E31")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x176D1B0", Offset = "0x176D1B0", Length = "0xC")]
	[Token(Token = "0x6000E2F")]
	internal HeaderVariantInfo(string name, CookieVariant variant) { }

	[Address(RVA = "0x176D1BC", Offset = "0x176D1BC", Length = "0x8")]
	[Token(Token = "0x6000E30")]
	internal string get_Name() { }

	[Address(RVA = "0x176D1C4", Offset = "0x176D1C4", Length = "0x8")]
	[Token(Token = "0x6000E31")]
	internal CookieVariant get_Variant() { }

}

