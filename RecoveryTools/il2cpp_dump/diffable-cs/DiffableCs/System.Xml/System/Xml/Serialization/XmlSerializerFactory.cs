namespace System.Xml.Serialization;

[Token(Token = "0x2000132")]
public class XmlSerializerFactory
{
	[Token(Token = "0x40006A8")]
	private static Hashtable serializersBySource; //Field offset: 0x0

	[Address(RVA = "0x168688C", Offset = "0x168688C", Length = "0x70")]
	[Token(Token = "0x6000DA0")]
	private static XmlSerializerFactory() { }

	[Address(RVA = "0x16865E0", Offset = "0x16865E0", Length = "0x8")]
	[Token(Token = "0x6000D9C")]
	public XmlSerializerFactory() { }

	[Address(RVA = "0x16865E8", Offset = "0x16865E8", Length = "0x14")]
	[Token(Token = "0x6000D9D")]
	public XmlSerializer CreateSerializer(Type type) { }

	[Address(RVA = "0x1686878", Offset = "0x1686878", Length = "0x14")]
	[Token(Token = "0x6000D9E")]
	public XmlSerializer CreateSerializer(Type type, XmlRootAttribute root) { }

	[Address(RVA = "0x16865FC", Offset = "0x16865FC", Length = "0x27C")]
	[Token(Token = "0x6000D9F")]
	public XmlSerializer CreateSerializer(Type type, XmlAttributeOverrides overrides, Type[] extraTypes, XmlRootAttribute root, string defaultNamespace) { }

}

