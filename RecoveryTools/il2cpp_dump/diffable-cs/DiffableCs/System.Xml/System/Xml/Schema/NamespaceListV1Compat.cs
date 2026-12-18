namespace System.Xml.Schema;

[Token(Token = "0x20001CD")]
internal class NamespaceListV1Compat : NamespaceList
{

	[Address(RVA = "0x156A048", Offset = "0x156A048", Length = "0x4")]
	[Token(Token = "0x60011B1")]
	public NamespaceListV1Compat(string namespaces, string targetNamespace) { }

	[Address(RVA = "0x156A04C", Offset = "0x156A04C", Length = "0x24")]
	[Token(Token = "0x60011B2")]
	public virtual bool Allows(string ns) { }

}

