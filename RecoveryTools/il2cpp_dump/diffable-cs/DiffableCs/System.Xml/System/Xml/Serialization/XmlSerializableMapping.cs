namespace System.Xml.Serialization;

[Token(Token = "0x2000142")]
internal class XmlSerializableMapping : XmlTypeMapping
{
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40006D6")]
	private XmlSchema _schema; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40006D7")]
	private XmlSchemaComplexType _schemaType; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40006D8")]
	private XmlQualifiedName _schemaTypeName; //Field offset: 0x88

	[Address(RVA = "0x168820C", Offset = "0x168820C", Length = "0x754")]
	[Token(Token = "0x6000E13")]
	internal XmlSerializableMapping(XmlRootAttribute root, string elementName, string ns, TypeData typeData, string xmlType, string xmlTypeNamespace) { }

}

