namespace System.Xml.Linq;

[Token(Token = "0x2000015")]
internal struct NamespaceCache
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400002C")]
	private XNamespace _ns; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400002D")]
	private string _namespaceName; //Field offset: 0x8

	[Address(RVA = "0x15471CC", Offset = "0x15471CC", Length = "0x34")]
	[Token(Token = "0x6000088")]
	public XNamespace Get(string namespaceName) { }

}

