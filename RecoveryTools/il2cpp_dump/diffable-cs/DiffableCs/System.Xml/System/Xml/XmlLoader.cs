namespace System.Xml;

[Token(Token = "0x200009E")]
internal class XmlLoader
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000474")]
	private XmlDocument doc; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000475")]
	private XmlReader reader; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000476")]
	private bool preserveWhitespace; //Field offset: 0x20

	[Address(RVA = "0x162D264", Offset = "0x162D264", Length = "0x8")]
	[Token(Token = "0x6000890")]
	public XmlLoader() { }

	[Address(RVA = "0x1639DA0", Offset = "0x1639DA0", Length = "0x27C")]
	[Token(Token = "0x60008A8")]
	private XmlReader CreateInnerXmlReader(string xmlFragment, XmlNodeType nt, XmlParserContext context, XmlDocument doc) { }

	[Address(RVA = "0x163A2BC", Offset = "0x163A2BC", Length = "0x6C")]
	[Token(Token = "0x60008A5")]
	private string EntitizeName(string name) { }

	[Address(RVA = "0x1635E38", Offset = "0x1635E38", Length = "0x4C")]
	[Token(Token = "0x60008A6")]
	internal void ExpandEntity(XmlEntity ent) { }

	[Address(RVA = "0x16360A0", Offset = "0x16360A0", Length = "0x5BC")]
	[Token(Token = "0x60008A7")]
	internal void ExpandEntityReference(XmlEntityReference eref) { }

	[Address(RVA = "0x163950C", Offset = "0x163950C", Length = "0x894")]
	[Token(Token = "0x60008A0")]
	private XmlParserContext GetContext(XmlNode node) { }

	[Address(RVA = "0x1632D8C", Offset = "0x1632D8C", Length = "0x22C")]
	[Token(Token = "0x6000891")]
	internal void Load(XmlDocument doc, XmlReader reader, bool preserveWhitespace) { }

	[Address(RVA = "0x1637210", Offset = "0x1637210", Length = "0x308")]
	[Token(Token = "0x6000895")]
	private XmlAttribute LoadAttributeNode() { }

	[Address(RVA = "0x1639114", Offset = "0x1639114", Length = "0x140")]
	[Token(Token = "0x600089C")]
	private XmlAttribute LoadAttributeNodeDirect() { }

	[Address(RVA = "0x1637D1C", Offset = "0x1637D1C", Length = "0x300")]
	[Token(Token = "0x6000897")]
	private void LoadAttributeValue(XmlNode parent, bool direct) { }

	[Address(RVA = "0x16376F4", Offset = "0x16376F4", Length = "0x1C8")]
	[Token(Token = "0x6000899")]
	private XmlDeclaration LoadDeclarationNode() { }

	[Address(RVA = "0x1637B78", Offset = "0x1637B78", Length = "0x1A4")]
	[Token(Token = "0x6000896")]
	private XmlAttribute LoadDefaultAttribute() { }

	[Address(RVA = "0x1636C10", Offset = "0x1636C10", Length = "0x6C")]
	[Token(Token = "0x6000892")]
	private void LoadDocSequence(XmlDocument parentDoc) { }

	[Address(RVA = "0x16384CC", Offset = "0x16384CC", Length = "0xC48")]
	[Token(Token = "0x600089F")]
	private void LoadDocumentType(IDtdInfo dtdInfo, XmlDocumentType dtNode) { }

	[Address(RVA = "0x16378BC", Offset = "0x16378BC", Length = "0x1AC")]
	[Token(Token = "0x600089A")]
	private XmlDocumentType LoadDocumentTypeNode() { }

	[Address(RVA = "0x1637518", Offset = "0x1637518", Length = "0x1DC")]
	[Token(Token = "0x6000898")]
	private XmlEntityReference LoadEntityReferenceNode(bool direct) { }

	[Address(RVA = "0x162D26C", Offset = "0x162D26C", Length = "0x8")]
	[Token(Token = "0x60008A3")]
	internal void LoadInnerXmlAttribute(XmlAttribute node, string innerxmltext) { }

	[Address(RVA = "0x1635AD4", Offset = "0x1635AD4", Length = "0x74")]
	[Token(Token = "0x60008A2")]
	internal void LoadInnerXmlElement(XmlElement node, string innerxmltext) { }

	[Address(RVA = "0x1636C7C", Offset = "0x1636C7C", Length = "0x594")]
	[Token(Token = "0x6000894")]
	private XmlNode LoadNode(bool skipOverWhitespace) { }

	[Address(RVA = "0x163801C", Offset = "0x163801C", Length = "0x4B0")]
	[Token(Token = "0x600089B")]
	private XmlNode LoadNodeDirect() { }

	[Address(RVA = "0x1634554", Offset = "0x1634554", Length = "0x68")]
	[Token(Token = "0x600089D")]
	internal void ParseDocumentType(XmlDocumentType dtNode) { }

	[Address(RVA = "0x1639254", Offset = "0x1639254", Length = "0x2B8")]
	[Token(Token = "0x600089E")]
	private void ParseDocumentType(XmlDocumentType dtNode, bool bUseResolver, XmlResolver resolver) { }

	[Address(RVA = "0x1633EC0", Offset = "0x1633EC0", Length = "0x204")]
	[Token(Token = "0x60008A1")]
	internal XmlNamespaceManager ParsePartialContent(XmlNode parentNode, string innerxmltext, XmlNodeType nt) { }

	[Address(RVA = "0x162FA14", Offset = "0x162FA14", Length = "0x260")]
	[Token(Token = "0x60008A9")]
	internal static void ParseXmlDeclarationValue(string strValue, out string version, out string encoding, out string standalone) { }

	[Address(RVA = "0x1632B00", Offset = "0x1632B00", Length = "0x120")]
	[Token(Token = "0x6000893")]
	internal XmlNode ReadCurrentNode(XmlDocument doc, XmlReader reader) { }

	[Address(RVA = "0x163A01C", Offset = "0x163A01C", Length = "0x2A0")]
	[Token(Token = "0x60008A4")]
	private void RemoveDuplicateNamespace(XmlElement elem, XmlNamespaceManager mgr, bool fCheckElemAttrs) { }

	[Address(RVA = "0x1637A68", Offset = "0x1637A68", Length = "0x110")]
	[Token(Token = "0x60008AA")]
	internal static Exception UnexpectedNodeType(XmlNodeType nodetype) { }

}

