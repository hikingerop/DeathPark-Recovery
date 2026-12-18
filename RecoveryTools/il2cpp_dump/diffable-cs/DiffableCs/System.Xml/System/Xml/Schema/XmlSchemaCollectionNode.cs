namespace System.Xml.Schema;

[Token(Token = "0x2000203")]
internal sealed class XmlSchemaCollectionNode
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B13")]
	private string namespaceUri; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B14")]
	private SchemaInfo schemaInfo; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B15")]
	private XmlSchema schema; //Field offset: 0x20

	[Token(Token = "0x17000596")]
	internal string NamespaceURI
	{
		[Address(RVA = "0x15B7090", Offset = "0x15B7090", Length = "0x8")]
		[Token(Token = "0x60014AE")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000598")]
	internal XmlSchema Schema
	{
		[Address(RVA = "0x15B70A8", Offset = "0x15B70A8", Length = "0x8")]
		[Token(Token = "0x60014B1")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B70B0", Offset = "0x15B70B0", Length = "0x8")]
		[Token(Token = "0x60014B2")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000597")]
	internal SchemaInfo SchemaInfo
	{
		[Address(RVA = "0x15B7098", Offset = "0x15B7098", Length = "0x8")]
		[Token(Token = "0x60014AF")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B70A0", Offset = "0x15B70A0", Length = "0x8")]
		[Token(Token = "0x60014B0")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x15B6F38", Offset = "0x15B6F38", Length = "0x8")]
	[Token(Token = "0x60014B3")]
	public XmlSchemaCollectionNode() { }

	[Address(RVA = "0x15B70A8", Offset = "0x15B70A8", Length = "0x8")]
	[Token(Token = "0x60014B1")]
	internal XmlSchema get_Schema() { }

	[Address(RVA = "0x15B7098", Offset = "0x15B7098", Length = "0x8")]
	[Token(Token = "0x60014AF")]
	internal SchemaInfo get_SchemaInfo() { }

	[Address(RVA = "0x15B7090", Offset = "0x15B7090", Length = "0x8")]
	[Token(Token = "0x60014AE")]
	internal void set_NamespaceURI(string value) { }

	[Address(RVA = "0x15B70B0", Offset = "0x15B70B0", Length = "0x8")]
	[Token(Token = "0x60014B2")]
	internal void set_Schema(XmlSchema value) { }

	[Address(RVA = "0x15B70A0", Offset = "0x15B70A0", Length = "0x8")]
	[Token(Token = "0x60014B0")]
	internal void set_SchemaInfo(SchemaInfo value) { }

}

