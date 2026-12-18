namespace System.Xml.Serialization;

[Token(Token = "0x20000FF")]
internal class XmlTypeSerializationSource : SerializationSource
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005F0")]
	private string attributeOverridesHash; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005F1")]
	private Type type; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005F2")]
	private string rootHash; //Field offset: 0x38

	[Address(RVA = "0x1661974", Offset = "0x1661974", Length = "0x104")]
	[Token(Token = "0x6000C01")]
	public XmlTypeSerializationSource(Type type, XmlRootAttribute root, XmlAttributeOverrides attributeOverrides, string namspace, Type[] includedTypes) { }

	[Address(RVA = "0x1661A78", Offset = "0x1661A78", Length = "0xD8")]
	[Token(Token = "0x6000C02")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x1661B50", Offset = "0x1661B50", Length = "0x1C")]
	[Token(Token = "0x6000C03")]
	public virtual int GetHashCode() { }

}

