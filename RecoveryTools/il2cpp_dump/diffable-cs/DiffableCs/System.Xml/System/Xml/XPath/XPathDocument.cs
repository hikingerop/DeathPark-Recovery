namespace System.Xml.XPath;

[Token(Token = "0x20000E7")]
public class XPathDocument
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005AC")]
	private XPathNode[] pageXmlNmsp; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005AD")]
	private int idxXmlNmsp; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005AE")]
	private XmlNameTable nameTable; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005AF")]
	private bool hasLineInfo; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005B0")]
	private Dictionary<XPathNodeRef, XPathNodeRef> mapNmsp; //Field offset: 0x30

	[Token(Token = "0x170002E4")]
	internal bool HasLineInfo
	{
		[Address(RVA = "0x165D148", Offset = "0x165D148", Length = "0x8")]
		[Token(Token = "0x6000B99")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170002E3")]
	internal XmlNameTable NameTable
	{
		[Address(RVA = "0x165D140", Offset = "0x165D140", Length = "0x8")]
		[Token(Token = "0x6000B98")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x165D148", Offset = "0x165D148", Length = "0x8")]
	[Token(Token = "0x6000B99")]
	internal bool get_HasLineInfo() { }

	[Address(RVA = "0x165D140", Offset = "0x165D140", Length = "0x8")]
	[Token(Token = "0x6000B98")]
	internal XmlNameTable get_NameTable() { }

	[Address(RVA = "0x165D150", Offset = "0x165D150", Length = "0x14")]
	[Token(Token = "0x6000B9A")]
	internal int GetXmlNamespaceNode(out XPathNode[] pageXmlNmsp) { }

	[Address(RVA = "0x165D164", Offset = "0x165D164", Length = "0xE4")]
	[Token(Token = "0x6000B9B")]
	internal int LookupNamespaces(XPathNode[] pageElem, int idxElem, out XPathNode[] pageNmsp) { }

}

