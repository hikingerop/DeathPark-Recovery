namespace System.Xml;

[Token(Token = "0x20000A8")]
internal class XmlNodeReaderNavigator
{
	[Token(Token = "0x20000A9")]
	public struct VirtualAttribute
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400049F")]
		internal string name; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004A0")]
		internal string value; //Field offset: 0x8

		[Address(RVA = "0x163ED84", Offset = "0x163ED84", Length = "0x8")]
		[Token(Token = "0x600095C")]
		internal VirtualAttribute(string name, string value) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400048E")]
	private XmlNode curNode; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400048F")]
	private XmlNode elemNode; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000490")]
	private XmlNode logNode; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000491")]
	private int attrIndex; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000492")]
	private int logAttrIndex; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000493")]
	private XmlNameTable nameTable; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000494")]
	private XmlDocument doc; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000495")]
	private int nAttrInd; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000496")]
	private int nDeclarationAttrCount; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000497")]
	private int nDocTypeAttrCount; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000498")]
	private int nLogLevel; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000499")]
	private int nLogAttrInd; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400049A")]
	private bool bLogOnAttrVal; //Field offset: 0x54
	[FieldOffset(Offset = "0x55")]
	[Token(Token = "0x400049B")]
	private bool bCreatedOnAttribute; //Field offset: 0x55
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400049C")]
	internal VirtualAttribute[] decNodeAttributes; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400049D")]
	internal VirtualAttribute[] docTypeNodeAttributes; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400049E")]
	private bool bOnAttrVal; //Field offset: 0x68

	[Token(Token = "0x1700027E")]
	public int AttributeCount
	{
		[Address(RVA = "0x163F508", Offset = "0x163F508", Length = "0x13C")]
		[Token(Token = "0x6000938")]
		 get { } //Length: 316
	}

	[Token(Token = "0x17000277")]
	public string BaseURI
	{
		[Address(RVA = "0x163F320", Offset = "0x163F320", Length = "0x20")]
		[Token(Token = "0x6000931")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000274")]
	internal bool CreatedOnAttribute
	{
		[Address(RVA = "0x163EF50", Offset = "0x163EF50", Length = "0x8")]
		[Token(Token = "0x600092D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000280")]
	public XmlDocument Document
	{
		[Address(RVA = "0x1641880", Offset = "0x1641880", Length = "0x8")]
		[Token(Token = "0x600095B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700027B")]
	public bool IsDefault
	{
		[Address(RVA = "0x163F42C", Offset = "0x163F42C", Length = "0xB4")]
		[Token(Token = "0x6000935")]
		 get { } //Length: 180
	}

	[Token(Token = "0x1700027A")]
	public bool IsEmptyElement
	{
		[Address(RVA = "0x163F380", Offset = "0x163F380", Length = "0xAC")]
		[Token(Token = "0x6000934")]
		 get { } //Length: 172
	}

	[Token(Token = "0x1700027F")]
	private bool IsOnDeclOrDocType
	{
		[Address(RVA = "0x16400D4", Offset = "0x16400D4", Length = "0x30")]
		[Token(Token = "0x6000949")]
		private get { } //Length: 48
	}

	[Token(Token = "0x17000273")]
	public string LocalName
	{
		[Address(RVA = "0x163EED4", Offset = "0x163EED4", Length = "0x7C")]
		[Token(Token = "0x600092C")]
		 get { } //Length: 124
	}

	[Token(Token = "0x17000272")]
	public string Name
	{
		[Address(RVA = "0x163EDF0", Offset = "0x163EDF0", Length = "0xC4")]
		[Token(Token = "0x600092B")]
		 get { } //Length: 196
	}

	[Token(Token = "0x17000271")]
	public string NamespaceURI
	{
		[Address(RVA = "0x163EDD0", Offset = "0x163EDD0", Length = "0x20")]
		[Token(Token = "0x600092A")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700027D")]
	public XmlNameTable NameTable
	{
		[Address(RVA = "0x163F500", Offset = "0x163F500", Length = "0x8")]
		[Token(Token = "0x6000937")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000270")]
	public XmlNodeType NodeType
	{
		[Address(RVA = "0x163ED8C", Offset = "0x163ED8C", Length = "0x44")]
		[Token(Token = "0x6000929")]
		 get { } //Length: 68
	}

	[Token(Token = "0x17000275")]
	public string Prefix
	{
		[Address(RVA = "0x163EF58", Offset = "0x163EF58", Length = "0x20")]
		[Token(Token = "0x600092F")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700027C")]
	public IXmlSchemaInfo SchemaInfo
	{
		[Address(RVA = "0x163F4E0", Offset = "0x163F4E0", Length = "0x20")]
		[Token(Token = "0x6000936")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000276")]
	public string Value
	{
		[Address(RVA = "0x163EF78", Offset = "0x163EF78", Length = "0x274")]
		[Token(Token = "0x6000930")]
		 get { } //Length: 628
	}

	[Token(Token = "0x17000279")]
	public string XmlLang
	{
		[Address(RVA = "0x163F360", Offset = "0x163F360", Length = "0x20")]
		[Token(Token = "0x6000933")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000278")]
	public XmlSpace XmlSpace
	{
		[Address(RVA = "0x163F340", Offset = "0x163F340", Length = "0x20")]
		[Token(Token = "0x6000932")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x163EBB0", Offset = "0x163EBB0", Length = "0x1D4")]
	[Token(Token = "0x6000928")]
	public XmlNodeReaderNavigator(XmlNode node) { }

	[Address(RVA = "0x163F718", Offset = "0x163F718", Length = "0x68")]
	[Token(Token = "0x6000939")]
	private void CheckIndexCondition(int attributeIndex) { }

	[Address(RVA = "0x1640CF0", Offset = "0x1640CF0", Length = "0x11C")]
	[Token(Token = "0x6000957")]
	internal string DefaultLookupNamespace(string prefix) { }

	[Address(RVA = "0x163F508", Offset = "0x163F508", Length = "0x13C")]
	[Token(Token = "0x6000938")]
	public int get_AttributeCount() { }

	[Address(RVA = "0x163F320", Offset = "0x163F320", Length = "0x20")]
	[Token(Token = "0x6000931")]
	public string get_BaseURI() { }

	[Address(RVA = "0x163EF50", Offset = "0x163EF50", Length = "0x8")]
	[Token(Token = "0x600092D")]
	internal bool get_CreatedOnAttribute() { }

	[Address(RVA = "0x1641880", Offset = "0x1641880", Length = "0x8")]
	[Token(Token = "0x600095B")]
	public XmlDocument get_Document() { }

	[Address(RVA = "0x163F42C", Offset = "0x163F42C", Length = "0xB4")]
	[Token(Token = "0x6000935")]
	public bool get_IsDefault() { }

	[Address(RVA = "0x163F380", Offset = "0x163F380", Length = "0xAC")]
	[Token(Token = "0x6000934")]
	public bool get_IsEmptyElement() { }

	[Address(RVA = "0x16400D4", Offset = "0x16400D4", Length = "0x30")]
	[Token(Token = "0x6000949")]
	private bool get_IsOnDeclOrDocType() { }

	[Address(RVA = "0x163EED4", Offset = "0x163EED4", Length = "0x7C")]
	[Token(Token = "0x600092C")]
	public string get_LocalName() { }

	[Address(RVA = "0x163EDF0", Offset = "0x163EDF0", Length = "0xC4")]
	[Token(Token = "0x600092B")]
	public string get_Name() { }

	[Address(RVA = "0x163EDD0", Offset = "0x163EDD0", Length = "0x20")]
	[Token(Token = "0x600092A")]
	public string get_NamespaceURI() { }

	[Address(RVA = "0x163F500", Offset = "0x163F500", Length = "0x8")]
	[Token(Token = "0x6000937")]
	public XmlNameTable get_NameTable() { }

	[Address(RVA = "0x163ED8C", Offset = "0x163ED8C", Length = "0x44")]
	[Token(Token = "0x6000929")]
	public XmlNodeType get_NodeType() { }

	[Address(RVA = "0x163EF58", Offset = "0x163EF58", Length = "0x20")]
	[Token(Token = "0x600092F")]
	public string get_Prefix() { }

	[Address(RVA = "0x163F4E0", Offset = "0x163F4E0", Length = "0x20")]
	[Token(Token = "0x6000936")]
	public IXmlSchemaInfo get_SchemaInfo() { }

	[Address(RVA = "0x163EF78", Offset = "0x163EF78", Length = "0x274")]
	[Token(Token = "0x6000930")]
	public string get_Value() { }

	[Address(RVA = "0x163F360", Offset = "0x163F360", Length = "0x20")]
	[Token(Token = "0x6000933")]
	public string get_XmlLang() { }

	[Address(RVA = "0x163F340", Offset = "0x163F340", Length = "0x20")]
	[Token(Token = "0x6000932")]
	public XmlSpace get_XmlSpace() { }

	[Address(RVA = "0x163FEDC", Offset = "0x163FEDC", Length = "0x1A8")]
	[Token(Token = "0x6000946")]
	public string GetAttribute(int attributeIndex) { }

	[Address(RVA = "0x163FB28", Offset = "0x163FB28", Length = "0x19C")]
	[Token(Token = "0x6000943")]
	public string GetAttribute(string name) { }

	[Address(RVA = "0x163FD0C", Offset = "0x163FD0C", Length = "0x1D0")]
	[Token(Token = "0x6000945")]
	public string GetAttribute(string name, string ns) { }

	[Address(RVA = "0x163FAE4", Offset = "0x163FAE4", Length = "0x44")]
	[Token(Token = "0x6000942")]
	private string GetAttributeFromElement(XmlElement elem, string name) { }

	[Address(RVA = "0x163FCC4", Offset = "0x163FCC4", Length = "0x48")]
	[Token(Token = "0x6000944")]
	private string GetAttributeFromElement(XmlElement elem, string name, string ns) { }

	[Address(RVA = "0x163F8B4", Offset = "0x163F8B4", Length = "0x98")]
	[Token(Token = "0x600093D")]
	public int GetDecAttrInd(string name) { }

	[Address(RVA = "0x163F780", Offset = "0x163F780", Length = "0xE0")]
	[Token(Token = "0x600093B")]
	public string GetDeclarationAttr(XmlDeclaration decl, string name) { }

	[Address(RVA = "0x163F860", Offset = "0x163F860", Length = "0x54")]
	[Token(Token = "0x600093C")]
	public string GetDeclarationAttr(int i) { }

	[Address(RVA = "0x163FA4C", Offset = "0x163FA4C", Length = "0x98")]
	[Token(Token = "0x6000941")]
	public int GetDocTypeAttrInd(string name) { }

	[Address(RVA = "0x163F94C", Offset = "0x163F94C", Length = "0xAC")]
	[Token(Token = "0x600093F")]
	public string GetDocumentTypeAttr(XmlDocumentType docType, string name) { }

	[Address(RVA = "0x163F9F8", Offset = "0x163F9F8", Length = "0x54")]
	[Token(Token = "0x6000940")]
	public string GetDocumentTypeAttr(int i) { }

	[Address(RVA = "0x16411D4", Offset = "0x16411D4", Length = "0x4DC")]
	[Token(Token = "0x6000959")]
	internal IDictionary<String, String> GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Address(RVA = "0x163F1EC", Offset = "0x163F1EC", Length = "0x134")]
	[Token(Token = "0x600093A")]
	private void InitDecAttr() { }

	[Address(RVA = "0x163F644", Offset = "0x163F644", Length = "0xD4")]
	[Token(Token = "0x600093E")]
	private void InitDocTypeAttr() { }

	[Address(RVA = "0x163EEB4", Offset = "0x163EEB4", Length = "0x20")]
	[Token(Token = "0x600092E")]
	private bool IsLocalNameEmpty(XmlNodeType nt) { }

	[Address(RVA = "0x1640084", Offset = "0x1640084", Length = "0x24")]
	[Token(Token = "0x6000947")]
	public void LogMove(int level) { }

	[Address(RVA = "0x1640A50", Offset = "0x1640A50", Length = "0x2A0")]
	[Token(Token = "0x6000956")]
	public string LookupNamespace(string prefix) { }

	[Address(RVA = "0x1640E0C", Offset = "0x1640E0C", Length = "0x3C8")]
	[Token(Token = "0x6000958")]
	internal string LookupPrefix(string namespaceName) { }

	[Address(RVA = "0x1640334", Offset = "0x1640334", Length = "0x18")]
	[Token(Token = "0x600094C")]
	public bool MoveToAttribute(string name) { }

	[Address(RVA = "0x164034C", Offset = "0x164034C", Length = "0x158")]
	[Token(Token = "0x600094E")]
	public bool MoveToAttribute(string name, string namespaceURI) { }

	[Address(RVA = "0x1640564", Offset = "0x1640564", Length = "0x184")]
	[Token(Token = "0x600094F")]
	public void MoveToAttribute(int attributeIndex) { }

	[Address(RVA = "0x16404A4", Offset = "0x16404A4", Length = "0xC0")]
	[Token(Token = "0x600094D")]
	private bool MoveToAttributeFromElement(XmlElement elem, string name, string ns) { }

	[Address(RVA = "0x16409D4", Offset = "0x16409D4", Length = "0x7C")]
	[Token(Token = "0x6000955")]
	public bool MoveToElement() { }

	[Address(RVA = "0x16408F8", Offset = "0x16408F8", Length = "0x4C")]
	[Token(Token = "0x6000952")]
	public bool MoveToFirstChild() { }

	[Address(RVA = "0x1640994", Offset = "0x1640994", Length = "0x40")]
	[Token(Token = "0x6000954")]
	public bool MoveToNext() { }

	[Address(RVA = "0x16406E8", Offset = "0x16406E8", Length = "0x1CC")]
	[Token(Token = "0x6000950")]
	public bool MoveToNextAttribute(ref int level) { }

	[Address(RVA = "0x1640944", Offset = "0x1640944", Length = "0x50")]
	[Token(Token = "0x6000953")]
	private bool MoveToNextSibling(XmlNode node) { }

	[Address(RVA = "0x16408B4", Offset = "0x16408B4", Length = "0x44")]
	[Token(Token = "0x6000951")]
	public bool MoveToParent() { }

	[Address(RVA = "0x16416B0", Offset = "0x16416B0", Length = "0x1D0")]
	[Token(Token = "0x600095A")]
	public bool ReadAttributeValue(ref int level, ref bool bResolveEntity, ref XmlNodeType nt) { }

	[Address(RVA = "0x1640198", Offset = "0x1640198", Length = "0x19C")]
	[Token(Token = "0x600094B")]
	public void ResetMove(ref int level, ref XmlNodeType nt) { }

	[Address(RVA = "0x1640104", Offset = "0x1640104", Length = "0x94")]
	[Token(Token = "0x600094A")]
	public void ResetToAttribute(ref int level) { }

	[Address(RVA = "0x16400A8", Offset = "0x16400A8", Length = "0x2C")]
	[Token(Token = "0x6000948")]
	public void RollBackMove(ref int level) { }

}

