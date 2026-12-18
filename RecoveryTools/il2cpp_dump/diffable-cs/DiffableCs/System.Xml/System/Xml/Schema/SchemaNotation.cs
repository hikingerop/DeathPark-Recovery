namespace System.Xml.Schema;

[Token(Token = "0x20001E1")]
internal sealed class SchemaNotation
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A2D")]
	private XmlQualifiedName name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A2E")]
	private string systemLiteral; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A2F")]
	private string pubid; //Field offset: 0x20

	[Token(Token = "0x17000531")]
	internal XmlQualifiedName Name
	{
		[Address(RVA = "0x15950C8", Offset = "0x15950C8", Length = "0x8")]
		[Token(Token = "0x600130D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000533")]
	internal string Pubid
	{
		[Address(RVA = "0x15950E0", Offset = "0x15950E0", Length = "0x8")]
		[Token(Token = "0x6001310")]
		internal get { } //Length: 8
		[Address(RVA = "0x15950E8", Offset = "0x15950E8", Length = "0x8")]
		[Token(Token = "0x6001311")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000532")]
	internal string SystemLiteral
	{
		[Address(RVA = "0x15950D0", Offset = "0x15950D0", Length = "0x8")]
		[Token(Token = "0x600130E")]
		internal get { } //Length: 8
		[Address(RVA = "0x15950D8", Offset = "0x15950D8", Length = "0x8")]
		[Token(Token = "0x600130F")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x15950A0", Offset = "0x15950A0", Length = "0x28")]
	[Token(Token = "0x600130C")]
	internal SchemaNotation(XmlQualifiedName name) { }

	[Address(RVA = "0x15950C8", Offset = "0x15950C8", Length = "0x8")]
	[Token(Token = "0x600130D")]
	internal XmlQualifiedName get_Name() { }

	[Address(RVA = "0x15950E0", Offset = "0x15950E0", Length = "0x8")]
	[Token(Token = "0x6001310")]
	internal string get_Pubid() { }

	[Address(RVA = "0x15950D0", Offset = "0x15950D0", Length = "0x8")]
	[Token(Token = "0x600130E")]
	internal string get_SystemLiteral() { }

	[Address(RVA = "0x15950E8", Offset = "0x15950E8", Length = "0x8")]
	[Token(Token = "0x6001311")]
	internal void set_Pubid(string value) { }

	[Address(RVA = "0x15950D8", Offset = "0x15950D8", Length = "0x8")]
	[Token(Token = "0x600130F")]
	internal void set_SystemLiteral(string value) { }

}

