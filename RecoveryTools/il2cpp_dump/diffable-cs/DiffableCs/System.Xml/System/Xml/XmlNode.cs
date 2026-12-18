namespace System.Xml;

[DebuggerDisplay("{debuggerDisplayProxy}")]
[DefaultMember("Item")]
[Token(Token = "0x20000A4")]
public abstract class XmlNode : ICloneable, IEnumerable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000487")]
	internal XmlNode parentNode; //Field offset: 0x10

	[Token(Token = "0x1700025A")]
	public override XmlAttributeCollection Attributes
	{
		[Address(RVA = "0x163C20C", Offset = "0x163C20C", Length = "0x8")]
		[Token(Token = "0x60008E8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000268")]
	public override string BaseURI
	{
		[Address(RVA = "0x163DEC0", Offset = "0x163DEC0", Length = "0x124")]
		[Token(Token = "0x600090A")]
		 get { } //Length: 292
	}

	[Token(Token = "0x17000257")]
	public override XmlNodeList ChildNodes
	{
		[Address(RVA = "0x163C1A0", Offset = "0x163C1A0", Length = "0x5C")]
		[Token(Token = "0x60008E5")]
		 get { } //Length: 92
	}

	[Token(Token = "0x17000269")]
	internal XmlDocument Document
	{
		[Address(RVA = "0x163E04C", Offset = "0x163E04C", Length = "0xAC")]
		[Token(Token = "0x600090E")]
		internal get { } //Length: 172
	}

	[Token(Token = "0x1700025C")]
	public override XmlNode FirstChild
	{
		[Address(RVA = "0x163C2CC", Offset = "0x163C2CC", Length = "0x24")]
		[Token(Token = "0x60008EA")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000260")]
	public override bool HasChildNodes
	{
		[Address(RVA = "0x163D880", Offset = "0x163D880", Length = "0x24")]
		[Token(Token = "0x60008F9")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000265")]
	public override string InnerText
	{
		[Address(RVA = "0x163DC44", Offset = "0x163DC44", Length = "0xFC")]
		[Token(Token = "0x6000906")]
		 get { } //Length: 252
		[Address(RVA = "0x163DD40", Offset = "0x163DD40", Length = "0xD0")]
		[Token(Token = "0x6000907")]
		 set { } //Length: 208
	}

	[Token(Token = "0x17000266")]
	public override string InnerXml
	{
		[Address(RVA = "0x163DE10", Offset = "0x163DE10", Length = "0x58")]
		[Token(Token = "0x6000908")]
		 set { } //Length: 88
	}

	[Token(Token = "0x1700025E")]
	internal override bool IsContainer
	{
		[Address(RVA = "0x163C300", Offset = "0x163C300", Length = "0x8")]
		[Token(Token = "0x60008EC")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000264")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x163D974", Offset = "0x163D974", Length = "0x24")]
		[Token(Token = "0x6000900")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700026C")]
	internal override bool IsText
	{
		[Address(RVA = "0x163E9C8", Offset = "0x163E9C8", Length = "0x8")]
		[Token(Token = "0x600091A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700025D")]
	public override XmlNode LastChild
	{
		[Address(RVA = "0x163C2F0", Offset = "0x163C2F0", Length = "0x10")]
		[Token(Token = "0x60008EB")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700025F")]
	internal override XmlLinkedNode LastNode
	{
		[Address(RVA = "0x163C308", Offset = "0x163C308", Length = "0x8")]
		[Token(Token = "0x60008ED")]
		internal get { } //Length: 8
		[Address(RVA = "0x163C310", Offset = "0x163C310", Length = "0x4")]
		[Token(Token = "0x60008EE")]
		internal set { } //Length: 4
	}

	[Token(Token = "0x17000263")]
	public abstract string LocalName
	{
		[Token(Token = "0x60008FF")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000253")]
	public abstract string Name
	{
		[Token(Token = "0x60008E0")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000261")]
	public override string NamespaceURI
	{
		[Address(RVA = "0x163D940", Offset = "0x163D940", Length = "0x18")]
		[Token(Token = "0x60008FC")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000259")]
	public override XmlNode NextSibling
	{
		[Address(RVA = "0x163C204", Offset = "0x163C204", Length = "0x8")]
		[Token(Token = "0x60008E7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000255")]
	public abstract XmlNodeType NodeType
	{
		[Token(Token = "0x60008E3")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700025B")]
	public override XmlDocument OwnerDocument
	{
		[Address(RVA = "0x163C214", Offset = "0x163C214", Length = "0xB8")]
		[Token(Token = "0x60008E9")]
		 get { } //Length: 184
	}

	[Token(Token = "0x17000256")]
	public override XmlNode ParentNode
	{
		[Address(RVA = "0x163C0B8", Offset = "0x163C0B8", Length = "0xE8")]
		[Token(Token = "0x60008E4")]
		 get { } //Length: 232
	}

	[Token(Token = "0x17000262")]
	public override string Prefix
	{
		[Address(RVA = "0x163D958", Offset = "0x163D958", Length = "0x18")]
		[Token(Token = "0x60008FD")]
		 get { } //Length: 24
		[Address(RVA = "0x163D970", Offset = "0x163D970", Length = "0x4")]
		[Token(Token = "0x60008FE")]
		 set { } //Length: 4
	}

	[Token(Token = "0x17000258")]
	public override XmlNode PreviousSibling
	{
		[Address(RVA = "0x163C1FC", Offset = "0x163C1FC", Length = "0x8")]
		[Token(Token = "0x60008E6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000267")]
	public override IXmlSchemaInfo SchemaInfo
	{
		[Address(RVA = "0x163DE68", Offset = "0x163DE68", Length = "0x58")]
		[Token(Token = "0x6000909")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000254")]
	public override string Value
	{
		[Address(RVA = "0x163BFE4", Offset = "0x163BFE4", Length = "0x8")]
		[Token(Token = "0x60008E1")]
		 get { } //Length: 8
		[Address(RVA = "0x163BFEC", Offset = "0x163BFEC", Length = "0xCC")]
		[Token(Token = "0x60008E2")]
		 set { } //Length: 204
	}

	[Token(Token = "0x1700026B")]
	internal override string XmlLang
	{
		[Address(RVA = "0x163E8E0", Offset = "0x163E8E0", Length = "0xE8")]
		[Token(Token = "0x6000919")]
		internal get { } //Length: 232
	}

	[Token(Token = "0x1700026A")]
	internal override XmlSpace XmlSpace
	{
		[Address(RVA = "0x163E768", Offset = "0x163E768", Length = "0x178")]
		[Token(Token = "0x6000918")]
		internal get { } //Length: 376
	}

	[Address(RVA = "0x163BF60", Offset = "0x163BF60", Length = "0x8")]
	[Token(Token = "0x60008DE")]
	internal XmlNode() { }

	[Address(RVA = "0x163BF68", Offset = "0x163BF68", Length = "0x7C")]
	[Token(Token = "0x60008DF")]
	internal XmlNode(XmlDocument doc) { }

	[Address(RVA = "0x163E724", Offset = "0x163E724", Length = "0x44")]
	[Token(Token = "0x6000917")]
	internal override void AfterEvent(XmlNodeChangedEventArgs args) { }

	[Address(RVA = "0x163C314", Offset = "0x163C314", Length = "0x6C")]
	[Token(Token = "0x60008EF")]
	internal bool AncestorNode(XmlNode node) { }

	[Address(RVA = "0x163D234", Offset = "0x163D234", Length = "0x4A0")]
	[Token(Token = "0x60008F4")]
	public override XmlNode AppendChild(XmlNode newChild) { }

	[Address(RVA = "0x163D6D4", Offset = "0x163D6D4", Length = "0x194")]
	[Token(Token = "0x60008F5")]
	internal override XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc) { }

	[Address(RVA = "0x163DB40", Offset = "0x163DB40", Length = "0x104")]
	[Token(Token = "0x6000905")]
	private void AppendChildText(StringBuilder builder) { }

	[Address(RVA = "0x163E6E0", Offset = "0x163E6E0", Length = "0x44")]
	[Token(Token = "0x6000916")]
	internal override void BeforeEvent(XmlNodeChangedEventArgs args) { }

	[Address(RVA = "0x163D878", Offset = "0x163D878", Length = "0x8")]
	[Token(Token = "0x60008F8")]
	internal override bool CanInsertAfter(XmlNode newChild, XmlNode refChild) { }

	[Address(RVA = "0x163D870", Offset = "0x163D870", Length = "0x8")]
	[Token(Token = "0x60008F7")]
	internal override bool CanInsertBefore(XmlNode newChild, XmlNode refChild) { }

	[Token(Token = "0x60008FA")]
	public abstract XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x163D8A4", Offset = "0x163D8A4", Length = "0x9C")]
	[Token(Token = "0x60008FB")]
	internal override void CopyChildren(XmlDocument doc, XmlNode container, bool deep) { }

	[Address(RVA = "0x163E558", Offset = "0x163E558", Length = "0x64")]
	[Token(Token = "0x6000914")]
	internal override XmlNode FindChild(XmlNodeType type) { }

	[Address(RVA = "0x163C20C", Offset = "0x163C20C", Length = "0x8")]
	[Token(Token = "0x60008E8")]
	public override XmlAttributeCollection get_Attributes() { }

	[Address(RVA = "0x163DEC0", Offset = "0x163DEC0", Length = "0x124")]
	[Token(Token = "0x600090A")]
	public override string get_BaseURI() { }

	[Address(RVA = "0x163C1A0", Offset = "0x163C1A0", Length = "0x5C")]
	[Token(Token = "0x60008E5")]
	public override XmlNodeList get_ChildNodes() { }

	[Address(RVA = "0x163E04C", Offset = "0x163E04C", Length = "0xAC")]
	[Token(Token = "0x600090E")]
	internal XmlDocument get_Document() { }

	[Address(RVA = "0x163C2CC", Offset = "0x163C2CC", Length = "0x24")]
	[Token(Token = "0x60008EA")]
	public override XmlNode get_FirstChild() { }

	[Address(RVA = "0x163D880", Offset = "0x163D880", Length = "0x24")]
	[Token(Token = "0x60008F9")]
	public override bool get_HasChildNodes() { }

	[Address(RVA = "0x163DC44", Offset = "0x163DC44", Length = "0xFC")]
	[Token(Token = "0x6000906")]
	public override string get_InnerText() { }

	[Address(RVA = "0x163C300", Offset = "0x163C300", Length = "0x8")]
	[Token(Token = "0x60008EC")]
	internal override bool get_IsContainer() { }

	[Address(RVA = "0x163D974", Offset = "0x163D974", Length = "0x24")]
	[Token(Token = "0x6000900")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x163E9C8", Offset = "0x163E9C8", Length = "0x8")]
	[Token(Token = "0x600091A")]
	internal override bool get_IsText() { }

	[Address(RVA = "0x163C2F0", Offset = "0x163C2F0", Length = "0x10")]
	[Token(Token = "0x60008EB")]
	public override XmlNode get_LastChild() { }

	[Address(RVA = "0x163C308", Offset = "0x163C308", Length = "0x8")]
	[Token(Token = "0x60008ED")]
	internal override XmlLinkedNode get_LastNode() { }

	[Token(Token = "0x60008FF")]
	public abstract string get_LocalName() { }

	[Token(Token = "0x60008E0")]
	public abstract string get_Name() { }

	[Address(RVA = "0x163D940", Offset = "0x163D940", Length = "0x18")]
	[Token(Token = "0x60008FC")]
	public override string get_NamespaceURI() { }

	[Address(RVA = "0x163C204", Offset = "0x163C204", Length = "0x8")]
	[Token(Token = "0x60008E7")]
	public override XmlNode get_NextSibling() { }

	[Token(Token = "0x60008E3")]
	public abstract XmlNodeType get_NodeType() { }

	[Address(RVA = "0x163C214", Offset = "0x163C214", Length = "0xB8")]
	[Token(Token = "0x60008E9")]
	public override XmlDocument get_OwnerDocument() { }

	[Address(RVA = "0x163C0B8", Offset = "0x163C0B8", Length = "0xE8")]
	[Token(Token = "0x60008E4")]
	public override XmlNode get_ParentNode() { }

	[Address(RVA = "0x163D958", Offset = "0x163D958", Length = "0x18")]
	[Token(Token = "0x60008FD")]
	public override string get_Prefix() { }

	[Address(RVA = "0x163C1FC", Offset = "0x163C1FC", Length = "0x8")]
	[Token(Token = "0x60008E6")]
	public override XmlNode get_PreviousSibling() { }

	[Address(RVA = "0x163DE68", Offset = "0x163DE68", Length = "0x58")]
	[Token(Token = "0x6000909")]
	public override IXmlSchemaInfo get_SchemaInfo() { }

	[Address(RVA = "0x163BFE4", Offset = "0x163BFE4", Length = "0x8")]
	[Token(Token = "0x60008E1")]
	public override string get_Value() { }

	[Address(RVA = "0x163E8E0", Offset = "0x163E8E0", Length = "0xE8")]
	[Token(Token = "0x6000919")]
	internal override string get_XmlLang() { }

	[Address(RVA = "0x163E768", Offset = "0x163E768", Length = "0x178")]
	[Token(Token = "0x6000918")]
	internal override XmlSpace get_XmlSpace() { }

	[Address(RVA = "0x163DAE4", Offset = "0x163DAE4", Length = "0x5C")]
	[Token(Token = "0x6000904")]
	public IEnumerator GetEnumerator() { }

	[Address(RVA = "0x163E5BC", Offset = "0x163E5BC", Length = "0x124")]
	[Token(Token = "0x6000915")]
	internal override XmlNodeChangedEventArgs GetEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action) { }

	[Address(RVA = "0x163E0F8", Offset = "0x163E0F8", Length = "0x28")]
	[Token(Token = "0x600090F")]
	public override string GetPrefixOfNamespace(string namespaceURI) { }

	[Address(RVA = "0x163E120", Offset = "0x163E120", Length = "0x34C")]
	[Token(Token = "0x6000910")]
	internal string GetPrefixOfNamespaceStrict(string namespaceURI) { }

	[Address(RVA = "0x163D998", Offset = "0x163D998", Length = "0xDC")]
	[Token(Token = "0x6000901")]
	internal static bool HasReadOnlyParent(XmlNode n) { }

	[Address(RVA = "0x163C924", Offset = "0x163C924", Length = "0x548")]
	[Token(Token = "0x60008F1")]
	public override XmlNode InsertAfter(XmlNode newChild, XmlNode refChild) { }

	[Address(RVA = "0x163C380", Offset = "0x163C380", Length = "0x564")]
	[Token(Token = "0x60008F0")]
	public override XmlNode InsertBefore(XmlNode newChild, XmlNode refChild) { }

	[Address(RVA = "0x163D868", Offset = "0x163D868", Length = "0x8")]
	[Token(Token = "0x60008F6")]
	internal override bool IsValidChildType(XmlNodeType type) { }

	[Address(RVA = "0x163C8E4", Offset = "0x163C8E4", Length = "0x14")]
	[Token(Token = "0x600091B")]
	internal static void NestTextNodes(XmlNode prevNode, XmlNode nextNode) { }

	[Address(RVA = "0x163D1EC", Offset = "0x163D1EC", Length = "0x48")]
	[Token(Token = "0x60008F3")]
	public override XmlNode PrependChild(XmlNode newChild) { }

	[Address(RVA = "0x163DFE4", Offset = "0x163DFE4", Length = "0x68")]
	[Token(Token = "0x600090D")]
	public override void RemoveAll() { }

	[Address(RVA = "0x163CE6C", Offset = "0x163CE6C", Length = "0x380")]
	[Token(Token = "0x60008F2")]
	public override XmlNode RemoveChild(XmlNode oldChild) { }

	[Address(RVA = "0x163DD40", Offset = "0x163DD40", Length = "0xD0")]
	[Token(Token = "0x6000907")]
	public override void set_InnerText(string value) { }

	[Address(RVA = "0x163DE10", Offset = "0x163DE10", Length = "0x58")]
	[Token(Token = "0x6000908")]
	public override void set_InnerXml(string value) { }

	[Address(RVA = "0x163C310", Offset = "0x163C310", Length = "0x4")]
	[Token(Token = "0x60008EE")]
	internal override void set_LastNode(XmlLinkedNode value) { }

	[Address(RVA = "0x163D970", Offset = "0x163D970", Length = "0x4")]
	[Token(Token = "0x60008FE")]
	public override void set_Prefix(string value) { }

	[Address(RVA = "0x163BFEC", Offset = "0x163BFEC", Length = "0xCC")]
	[Token(Token = "0x60008E2")]
	public override void set_Value(string value) { }

	[Address(RVA = "0x163E478", Offset = "0x163E478", Length = "0x30")]
	[Token(Token = "0x6000911")]
	internal override void SetParent(XmlNode node) { }

	[Address(RVA = "0x163E4A8", Offset = "0x163E4A8", Length = "0x8")]
	[Token(Token = "0x6000912")]
	internal override void SetParentForLoad(XmlNode node) { }

	[Address(RVA = "0x163E4B0", Offset = "0x163E4B0", Length = "0xA8")]
	[Token(Token = "0x6000913")]
	internal static void SplitName(string name, out string prefix, out string localName) { }

	[Address(RVA = "0x163DA88", Offset = "0x163DA88", Length = "0x5C")]
	[Token(Token = "0x6000903")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x163DA74", Offset = "0x163DA74", Length = "0x14")]
	[Token(Token = "0x6000902")]
	private override object System.ICloneable.Clone() { }

	[Address(RVA = "0x163C8F8", Offset = "0x163C8F8", Length = "0x2C")]
	[Token(Token = "0x600091C")]
	internal static void UnnestTextNodes(XmlNode prevNode, XmlNode nextNode) { }

	[Token(Token = "0x600090C")]
	public abstract void WriteContentTo(XmlWriter w) { }

	[Token(Token = "0x600090B")]
	public abstract void WriteTo(XmlWriter w) { }

}

