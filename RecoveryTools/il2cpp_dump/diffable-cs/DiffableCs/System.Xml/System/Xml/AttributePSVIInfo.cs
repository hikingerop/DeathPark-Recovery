namespace System.Xml;

[Token(Token = "0x2000089")]
internal class AttributePSVIInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003E4")]
	internal string localName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003E5")]
	internal string namespaceUri; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003E6")]
	internal object typedAttributeValue; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003E7")]
	internal XmlSchemaInfo attributeSchemaInfo; //Field offset: 0x28

	[Address(RVA = "0x1628770", Offset = "0x1628770", Length = "0x64")]
	[Token(Token = "0x60006FB")]
	internal AttributePSVIInfo() { }

	[Address(RVA = "0x16287D4", Offset = "0x16287D4", Length = "0x38")]
	[Token(Token = "0x60006FC")]
	internal void Reset() { }

}

