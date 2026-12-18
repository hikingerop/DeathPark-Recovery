namespace System.Xml.Schema;

[Token(Token = "0x20001E0")]
internal class SchemaNamespaceManager : XmlNamespaceManager
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000A2C")]
	private XmlSchemaObject node; //Field offset: 0x50

	[Address(RVA = "0x1594B74", Offset = "0x1594B74", Length = "0x28")]
	[Token(Token = "0x6001309")]
	public SchemaNamespaceManager(XmlSchemaObject node) { }

	[Address(RVA = "0x1594B9C", Offset = "0x1594B9C", Length = "0x124")]
	[Token(Token = "0x600130A")]
	public virtual string LookupNamespace(string prefix) { }

	[Address(RVA = "0x1594CC0", Offset = "0x1594CC0", Length = "0x3E0")]
	[Token(Token = "0x600130B")]
	public virtual string LookupPrefix(string ns) { }

}

