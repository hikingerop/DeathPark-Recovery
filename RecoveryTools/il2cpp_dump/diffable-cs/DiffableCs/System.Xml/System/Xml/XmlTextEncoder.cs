namespace System.Xml;

[Token(Token = "0x2000054")]
internal class XmlTextEncoder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001CF")]
	private TextWriter textWriter; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001D0")]
	private bool inAttribute; //Field offset: 0x18
	[FieldOffset(Offset = "0x1A")]
	[Token(Token = "0x40001D1")]
	private char quoteChar; //Field offset: 0x1A
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001D2")]
	private StringBuilder attrValue; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001D3")]
	private bool cacheAttrValue; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001D4")]
	private XmlCharType xmlCharType; //Field offset: 0x30

	[Token(Token = "0x170000BB")]
	internal string AttributeValue
	{
		[Address(RVA = "0x1611D40", Offset = "0x1611D40", Length = "0x3C")]
		[Token(Token = "0x60003A4")]
		internal get { } //Length: 60
	}

	[Token(Token = "0x170000BA")]
	internal char QuoteChar
	{
		[Address(RVA = "0x1611C68", Offset = "0x1611C68", Length = "0x8")]
		[Token(Token = "0x60003A1")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1611C2C", Offset = "0x1611C2C", Length = "0x3C")]
	[Token(Token = "0x60003A0")]
	internal XmlTextEncoder(TextWriter textWriter) { }

	[Address(RVA = "0x1611D08", Offset = "0x1611D08", Length = "0x38")]
	[Token(Token = "0x60003A3")]
	internal void EndAttribute() { }

	[Address(RVA = "0x1611D40", Offset = "0x1611D40", Length = "0x3C")]
	[Token(Token = "0x60003A4")]
	internal string get_AttributeValue() { }

	[Address(RVA = "0x1611C68", Offset = "0x1611C68", Length = "0x8")]
	[Token(Token = "0x60003A1")]
	internal void set_QuoteChar(char value) { }

	[Address(RVA = "0x1611C70", Offset = "0x1611C70", Length = "0x98")]
	[Token(Token = "0x60003A2")]
	internal void StartAttribute(bool cacheAttrValue) { }

	[Address(RVA = "0x1611E30", Offset = "0x1611E30", Length = "0x424")]
	[Token(Token = "0x60003A6")]
	internal void Write(Char[] array, int offset, int count) { }

	[Address(RVA = "0x16124C0", Offset = "0x16124C0", Length = "0x438")]
	[Token(Token = "0x60003A8")]
	internal void Write(string text) { }

	[Address(RVA = "0x1612CB8", Offset = "0x1612CB8", Length = "0x140")]
	[Token(Token = "0x60003AB")]
	internal void WriteCharEntity(char ch) { }

	[Address(RVA = "0x1612DF8", Offset = "0x1612DF8", Length = "0x98")]
	[Token(Token = "0x60003AF")]
	private void WriteCharEntityImpl(string strVal) { }

	[Address(RVA = "0x1612254", Offset = "0x1612254", Length = "0x7C")]
	[Token(Token = "0x60003AE")]
	private void WriteCharEntityImpl(char ch) { }

	[Address(RVA = "0x1612E90", Offset = "0x1612E90", Length = "0x6C")]
	[Token(Token = "0x60003AC")]
	internal void WriteEntityRef(string name) { }

	[Address(RVA = "0x16122D0", Offset = "0x16122D0", Length = "0x70")]
	[Token(Token = "0x60003B0")]
	private void WriteEntityRefImpl(string name) { }

	[Address(RVA = "0x1612B8C", Offset = "0x1612B8C", Length = "0x12C")]
	[Token(Token = "0x60003AA")]
	internal void WriteRaw(Char[] array, int offset, int count) { }

	[Address(RVA = "0x16129A0", Offset = "0x16129A0", Length = "0x1EC")]
	[Token(Token = "0x60003A9")]
	internal void WriteRawWithSurrogateChecking(string text) { }

	[Address(RVA = "0x16128F8", Offset = "0x16128F8", Length = "0xA8")]
	[Token(Token = "0x60003AD")]
	private void WriteStringFragment(string str, int offset, int count, Char[] helperBuffer) { }

	[Address(RVA = "0x1611D7C", Offset = "0x1611D7C", Length = "0xB4")]
	[Token(Token = "0x60003A5")]
	internal void WriteSurrogateChar(char lowChar, char highChar) { }

	[Address(RVA = "0x1612340", Offset = "0x1612340", Length = "0x180")]
	[Token(Token = "0x60003A7")]
	internal void WriteSurrogateCharEntity(char lowChar, char highChar) { }

}

