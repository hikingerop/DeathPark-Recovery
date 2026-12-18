namespace System.Xml;

[Token(Token = "0x2000095")]
public class XmlDocument : XmlNode
{
	[Token(Token = "0x4000454")]
	internal static EmptyEnumerator EmptyEnumerator; //Field offset: 0x0
	[Token(Token = "0x4000455")]
	internal static IXmlSchemaInfo NotKnownSchemaInfo; //Field offset: 0x8
	[Token(Token = "0x4000456")]
	internal static IXmlSchemaInfo ValidSchemaInfo; //Field offset: 0x10
	[Token(Token = "0x4000457")]
	internal static IXmlSchemaInfo InvalidSchemaInfo; //Field offset: 0x18
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400042C")]
	private XmlImplementation implementation; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400042D")]
	private DomNameTable domNameTable; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400042E")]
	private XmlLinkedNode lastChild; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400042F")]
	private XmlNamedNodeMap entities; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000430")]
	private Hashtable htElementIdMap; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000431")]
	private Hashtable htElementIDAttrDecl; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000432")]
	private SchemaInfo schemaInfo; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000433")]
	private XmlSchemaSet schemas; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000434")]
	private bool reportValidity; //Field offset: 0x58
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x4000435")]
	private bool actualLoadingStatus; //Field offset: 0x59
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000436")]
	private XmlNodeChangedEventHandler onNodeInsertingDelegate; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000437")]
	private XmlNodeChangedEventHandler onNodeInsertedDelegate; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000438")]
	private XmlNodeChangedEventHandler onNodeRemovingDelegate; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000439")]
	private XmlNodeChangedEventHandler onNodeRemovedDelegate; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400043A")]
	private XmlNodeChangedEventHandler onNodeChangingDelegate; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400043B")]
	private XmlNodeChangedEventHandler onNodeChangedDelegate; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400043C")]
	internal bool fEntRefNodesPresent; //Field offset: 0x90
	[FieldOffset(Offset = "0x91")]
	[Token(Token = "0x400043D")]
	internal bool fCDataNodesPresent; //Field offset: 0x91
	[FieldOffset(Offset = "0x92")]
	[Token(Token = "0x400043E")]
	private bool preserveWhitespace; //Field offset: 0x92
	[FieldOffset(Offset = "0x93")]
	[Token(Token = "0x400043F")]
	private bool isLoading; //Field offset: 0x93
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000440")]
	internal string strDocumentName; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000441")]
	internal string strDocumentFragmentName; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000442")]
	internal string strCommentName; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000443")]
	internal string strTextName; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000444")]
	internal string strCDataSectionName; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000445")]
	internal string strEntityName; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000446")]
	internal string strID; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000447")]
	internal string strXmlns; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000448")]
	internal string strXml; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000449")]
	internal string strSpace; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x400044A")]
	internal string strLang; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x400044B")]
	internal string strEmpty; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x400044C")]
	internal string strNonSignificantWhitespaceName; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x400044D")]
	internal string strSignificantWhitespaceName; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x400044E")]
	internal string strReservedXmlns; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x400044F")]
	internal string strReservedXml; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4000450")]
	internal string baseURI; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4000451")]
	private XmlResolver resolver; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x4000452")]
	internal bool bSetResolver; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4000453")]
	internal object objLock; //Field offset: 0x130

	[Token(Token = "0x170001F9")]
	internal bool ActualLoadingStatus
	{
		[Address(RVA = "0x1632A20", Offset = "0x1632A20", Length = "0x8")]
		[Token(Token = "0x6000800")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000200")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x1633A88", Offset = "0x1633A88", Length = "0x8")]
		[Token(Token = "0x6000814")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F2")]
	internal bool CanReportValidity
	{
		[Address(RVA = "0x1630D1C", Offset = "0x1630D1C", Length = "0x8")]
		[Token(Token = "0x60007D9")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001E9")]
	internal override XmlDeclaration Declaration
	{
		[Address(RVA = "0x1630BAC", Offset = "0x1630BAC", Length = "0xA4")]
		[Token(Token = "0x60007CF")]
		internal get { } //Length: 164
	}

	[Token(Token = "0x170001ED")]
	public XmlElement DocumentElement
	{
		[Address(RVA = "0x1630C68", Offset = "0x1630C68", Length = "0x8C")]
		[Token(Token = "0x60007D3")]
		 get { } //Length: 140
	}

	[Token(Token = "0x170001E8")]
	public override XmlDocumentType DocumentType
	{
		[Address(RVA = "0x1630B20", Offset = "0x1630B20", Length = "0x8C")]
		[Token(Token = "0x60007CE")]
		 get { } //Length: 140
	}

	[Token(Token = "0x170001E5")]
	internal SchemaInfo DtdSchemaInfo
	{
		[Address(RVA = "0x1630270", Offset = "0x1630270", Length = "0x8")]
		[Token(Token = "0x60007BF")]
		internal get { } //Length: 8
		[Address(RVA = "0x1630278", Offset = "0x1630278", Length = "0x8")]
		[Token(Token = "0x60007C0")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170001FD")]
	internal string Encoding
	{
		[Address(RVA = "0x16337EC", Offset = "0x16337EC", Length = "0x24")]
		[Token(Token = "0x6000810")]
		internal get { } //Length: 36
	}

	[Token(Token = "0x170001F7")]
	internal XmlNamedNodeMap Entities
	{
		[Address(RVA = "0x16329A0", Offset = "0x16329A0", Length = "0x68")]
		[Token(Token = "0x60007FC")]
		internal get { } //Length: 104
		[Address(RVA = "0x1632A08", Offset = "0x1632A08", Length = "0x8")]
		[Token(Token = "0x60007FD")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170001F3")]
	internal bool HasSetResolver
	{
		[Address(RVA = "0x1630D24", Offset = "0x1630D24", Length = "0x8")]
		[Token(Token = "0x60007DA")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001EA")]
	public XmlImplementation Implementation
	{
		[Address(RVA = "0x1630C50", Offset = "0x1630C50", Length = "0x8")]
		[Token(Token = "0x60007D0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001FA")]
	public virtual string InnerText
	{
		[Address(RVA = "0x1633100", Offset = "0x1633100", Length = "0x58")]
		[Token(Token = "0x6000805")]
		 set { } //Length: 88
	}

	[Token(Token = "0x170001FB")]
	public virtual string InnerXml
	{
		[Address(RVA = "0x1633158", Offset = "0x1633158", Length = "0x10")]
		[Token(Token = "0x6000806")]
		 set { } //Length: 16
	}

	[Token(Token = "0x170001EE")]
	internal virtual bool IsContainer
	{
		[Address(RVA = "0x1630CF4", Offset = "0x1630CF4", Length = "0x8")]
		[Token(Token = "0x60007D4")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001F8")]
	internal bool IsLoading
	{
		[Address(RVA = "0x1632A10", Offset = "0x1632A10", Length = "0x8")]
		[Token(Token = "0x60007FE")]
		internal get { } //Length: 8
		[Address(RVA = "0x1632A18", Offset = "0x1632A18", Length = "0x8")]
		[Token(Token = "0x60007FF")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170001F6")]
	public virtual bool IsReadOnly
	{
		[Address(RVA = "0x1632998", Offset = "0x1632998", Length = "0x8")]
		[Token(Token = "0x60007FB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001EF")]
	internal virtual XmlLinkedNode LastNode
	{
		[Address(RVA = "0x1630CFC", Offset = "0x1630CFC", Length = "0x8")]
		[Token(Token = "0x60007D5")]
		internal get { } //Length: 8
		[Address(RVA = "0x1630D04", Offset = "0x1630D04", Length = "0x8")]
		[Token(Token = "0x60007D6")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170001EC")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1630C60", Offset = "0x1630C60", Length = "0x8")]
		[Token(Token = "0x60007D2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001EB")]
	public virtual string Name
	{
		[Address(RVA = "0x1630C58", Offset = "0x1630C58", Length = "0x8")]
		[Token(Token = "0x60007D1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F5")]
	public XmlNameTable NameTable
	{
		[Address(RVA = "0x162BF18", Offset = "0x162BF18", Length = "0x18")]
		[Token(Token = "0x60007F7")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170001E6")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1630B10", Offset = "0x1630B10", Length = "0x8")]
		[Token(Token = "0x60007CC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F0")]
	public virtual XmlDocument OwnerDocument
	{
		[Address(RVA = "0x1630D0C", Offset = "0x1630D0C", Length = "0x8")]
		[Token(Token = "0x60007D7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001E7")]
	public virtual XmlNode ParentNode
	{
		[Address(RVA = "0x1630B18", Offset = "0x1630B18", Length = "0x8")]
		[Token(Token = "0x60007CD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001FF")]
	public virtual IXmlSchemaInfo SchemaInfo
	{
		[Address(RVA = "0x163393C", Offset = "0x163393C", Length = "0x14C")]
		[Token(Token = "0x6000813")]
		 get { } //Length: 332
	}

	[Token(Token = "0x170001F1")]
	public XmlSchemaSet Schemas
	{
		[Address(RVA = "0x1630D14", Offset = "0x1630D14", Length = "0x8")]
		[Token(Token = "0x60007D8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001FE")]
	internal string Standalone
	{
		[Address(RVA = "0x163335C", Offset = "0x163335C", Length = "0x24")]
		[Token(Token = "0x6000811")]
		internal get { } //Length: 36
	}

	[Token(Token = "0x170001FC")]
	internal string Version
	{
		[Address(RVA = "0x16337C8", Offset = "0x16337C8", Length = "0x24")]
		[Token(Token = "0x600080F")]
		internal get { } //Length: 36
	}

	[Token(Token = "0x170001F4")]
	public override XmlResolver XmlResolver
	{
		[Address(RVA = "0x1630D34", Offset = "0x1630D34", Length = "0x17C")]
		[Token(Token = "0x60007DC")]
		 set { } //Length: 380
	}

	[Address(RVA = "0x1633C64", Offset = "0x1633C64", Length = "0xF8")]
	[Token(Token = "0x6000817")]
	private static XmlDocument() { }

	[Address(RVA = "0x162FE28", Offset = "0x162FE28", Length = "0x3B4")]
	[Token(Token = "0x60007BE")]
	protected private XmlDocument(XmlImplementation imp) { }

	[Address(RVA = "0x162FD6C", Offset = "0x162FD6C", Length = "0x58")]
	[Token(Token = "0x60007BC")]
	public XmlDocument() { }

	[Address(RVA = "0x16301DC", Offset = "0x16301DC", Length = "0x6C")]
	[Token(Token = "0x60007BD")]
	public XmlDocument(XmlNameTable nt) { }

	[Address(RVA = "0x162C618", Offset = "0x162C618", Length = "0x114")]
	[Token(Token = "0x60007C4")]
	internal XmlName AddAttrXmlName(string prefix, string localName, string namespaceURI, IXmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x163179C", Offset = "0x163179C", Length = "0x27C")]
	[Token(Token = "0x60007E9")]
	internal void AddDefaultAttributes(XmlElement elem) { }

	[Address(RVA = "0x162E918", Offset = "0x162E918", Length = "0x1E8")]
	[Token(Token = "0x60007C9")]
	internal void AddElementWithId(string id, XmlElement elem) { }

	[Address(RVA = "0x16302A8", Offset = "0x16302A8", Length = "0xC0")]
	[Token(Token = "0x60007C5")]
	internal bool AddIdInfo(XmlName eleName, XmlName attrName) { }

	[Address(RVA = "0x1630280", Offset = "0x1630280", Length = "0x14")]
	[Token(Token = "0x60007C2")]
	internal XmlName AddXmlName(string prefix, string localName, string namespaceURI, IXmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x1633774", Offset = "0x1633774", Length = "0x54")]
	[Token(Token = "0x600080D")]
	internal virtual void AfterEvent(XmlNodeChangedEventArgs args) { }

	[Address(RVA = "0x1633A98", Offset = "0x1633A98", Length = "0x1CC")]
	[Token(Token = "0x6000816")]
	internal virtual XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc) { }

	[Address(RVA = "0x1633720", Offset = "0x1633720", Length = "0x54")]
	[Token(Token = "0x600080C")]
	internal virtual void BeforeEvent(XmlNodeChangedEventArgs args) { }

	[Address(RVA = "0x1631214", Offset = "0x1631214", Length = "0xF4")]
	[Token(Token = "0x60007E1")]
	internal virtual bool CanInsertAfter(XmlNode newChild, XmlNode refChild) { }

	[Address(RVA = "0x16310B4", Offset = "0x16310B4", Length = "0x160")]
	[Token(Token = "0x60007E0")]
	internal virtual bool CanInsertBefore(XmlNode newChild, XmlNode refChild) { }

	[Address(RVA = "0x162C4F0", Offset = "0x162C4F0", Length = "0xD4")]
	[Token(Token = "0x60007C1")]
	internal static void CheckName(string name) { }

	[Address(RVA = "0x1630A18", Offset = "0x1630A18", Length = "0x60")]
	[Token(Token = "0x60007CB")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x1631FAC", Offset = "0x1631FAC", Length = "0x80")]
	[Token(Token = "0x60007F2")]
	public XmlAttribute CreateAttribute(string qualifiedName, string namespaceURI) { }

	[Address(RVA = "0x1631308", Offset = "0x1631308", Length = "0x80")]
	[Token(Token = "0x60007E2")]
	public XmlAttribute CreateAttribute(string name) { }

	[Address(RVA = "0x16326B8", Offset = "0x16326B8", Length = "0x98")]
	[Token(Token = "0x60007F8")]
	public override XmlAttribute CreateAttribute(string prefix, string localName, string namespaceURI) { }

	[Address(RVA = "0x1631418", Offset = "0x1631418", Length = "0x74")]
	[Token(Token = "0x60007E4")]
	public override XmlCDataSection CreateCDataSection(string data) { }

	[Address(RVA = "0x163148C", Offset = "0x163148C", Length = "0x6C")]
	[Token(Token = "0x60007E5")]
	public override XmlComment CreateComment(string data) { }

	[Address(RVA = "0x1632750", Offset = "0x1632750", Length = "0x84")]
	[Token(Token = "0x60007F9")]
	protected private override XmlAttribute CreateDefaultAttribute(string prefix, string localName, string namespaceURI) { }

	[Address(RVA = "0x1631648", Offset = "0x1631648", Length = "0x58")]
	[Token(Token = "0x60007E7")]
	public override XmlDocumentFragment CreateDocumentFragment() { }

	[Address(RVA = "0x16314F8", Offset = "0x16314F8", Length = "0x88")]
	[Token(Token = "0x60007E6")]
	public override XmlDocumentType CreateDocumentType(string name, string publicId, string systemId, string internalSubset) { }

	[Address(RVA = "0x163171C", Offset = "0x163171C", Length = "0x80")]
	[Token(Token = "0x60007E8")]
	public XmlElement CreateElement(string name) { }

	[Address(RVA = "0x16327D4", Offset = "0x16327D4", Length = "0xB0")]
	[Token(Token = "0x60007FA")]
	public override XmlElement CreateElement(string prefix, string localName, string namespaceURI) { }

	[Address(RVA = "0x163202C", Offset = "0x163202C", Length = "0x80")]
	[Token(Token = "0x60007F3")]
	public XmlElement CreateElement(string qualifiedName, string namespaceURI) { }

	[Address(RVA = "0x1631C24", Offset = "0x1631C24", Length = "0x68")]
	[Token(Token = "0x60007EC")]
	public override XmlEntityReference CreateEntityReference(string name) { }

	[Address(RVA = "0x1631D74", Offset = "0x1631D74", Length = "0x74")]
	[Token(Token = "0x60007ED")]
	public override XmlProcessingInstruction CreateProcessingInstruction(string target, string data) { }

	[Address(RVA = "0x1631ED4", Offset = "0x1631ED4", Length = "0x6C")]
	[Token(Token = "0x60007F0")]
	public override XmlSignificantWhitespace CreateSignificantWhitespace(string text) { }

	[Address(RVA = "0x1631E68", Offset = "0x1631E68", Length = "0x6C")]
	[Token(Token = "0x60007EF")]
	public override XmlText CreateTextNode(string text) { }

	[Address(RVA = "0x1631F40", Offset = "0x1631F40", Length = "0x6C")]
	[Token(Token = "0x60007F1")]
	public override XmlWhitespace CreateWhitespace(string text) { }

	[Address(RVA = "0x1631DE8", Offset = "0x1631DE8", Length = "0x80")]
	[Token(Token = "0x60007EE")]
	public override XmlDeclaration CreateXmlDeclaration(string version, string encoding, string standalone) { }

	[Address(RVA = "0x1632A20", Offset = "0x1632A20", Length = "0x8")]
	[Token(Token = "0x6000800")]
	internal bool get_ActualLoadingStatus() { }

	[Address(RVA = "0x1633A88", Offset = "0x1633A88", Length = "0x8")]
	[Token(Token = "0x6000814")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x1630D1C", Offset = "0x1630D1C", Length = "0x8")]
	[Token(Token = "0x60007D9")]
	internal bool get_CanReportValidity() { }

	[Address(RVA = "0x1630BAC", Offset = "0x1630BAC", Length = "0xA4")]
	[Token(Token = "0x60007CF")]
	internal override XmlDeclaration get_Declaration() { }

	[Address(RVA = "0x1630C68", Offset = "0x1630C68", Length = "0x8C")]
	[Token(Token = "0x60007D3")]
	public XmlElement get_DocumentElement() { }

	[Address(RVA = "0x1630B20", Offset = "0x1630B20", Length = "0x8C")]
	[Token(Token = "0x60007CE")]
	public override XmlDocumentType get_DocumentType() { }

	[Address(RVA = "0x1630270", Offset = "0x1630270", Length = "0x8")]
	[Token(Token = "0x60007BF")]
	internal SchemaInfo get_DtdSchemaInfo() { }

	[Address(RVA = "0x16337EC", Offset = "0x16337EC", Length = "0x24")]
	[Token(Token = "0x6000810")]
	internal string get_Encoding() { }

	[Address(RVA = "0x16329A0", Offset = "0x16329A0", Length = "0x68")]
	[Token(Token = "0x60007FC")]
	internal XmlNamedNodeMap get_Entities() { }

	[Address(RVA = "0x1630D24", Offset = "0x1630D24", Length = "0x8")]
	[Token(Token = "0x60007DA")]
	internal bool get_HasSetResolver() { }

	[Address(RVA = "0x1630C50", Offset = "0x1630C50", Length = "0x8")]
	[Token(Token = "0x60007D0")]
	public XmlImplementation get_Implementation() { }

	[Address(RVA = "0x1630CF4", Offset = "0x1630CF4", Length = "0x8")]
	[Token(Token = "0x60007D4")]
	internal virtual bool get_IsContainer() { }

	[Address(RVA = "0x1632A10", Offset = "0x1632A10", Length = "0x8")]
	[Token(Token = "0x60007FE")]
	internal bool get_IsLoading() { }

	[Address(RVA = "0x1632998", Offset = "0x1632998", Length = "0x8")]
	[Token(Token = "0x60007FB")]
	public virtual bool get_IsReadOnly() { }

	[Address(RVA = "0x1630CFC", Offset = "0x1630CFC", Length = "0x8")]
	[Token(Token = "0x60007D5")]
	internal virtual XmlLinkedNode get_LastNode() { }

	[Address(RVA = "0x1630C60", Offset = "0x1630C60", Length = "0x8")]
	[Token(Token = "0x60007D2")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1630C58", Offset = "0x1630C58", Length = "0x8")]
	[Token(Token = "0x60007D1")]
	public virtual string get_Name() { }

	[Address(RVA = "0x162BF18", Offset = "0x162BF18", Length = "0x18")]
	[Token(Token = "0x60007F7")]
	public XmlNameTable get_NameTable() { }

	[Address(RVA = "0x1630B10", Offset = "0x1630B10", Length = "0x8")]
	[Token(Token = "0x60007CC")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1630D0C", Offset = "0x1630D0C", Length = "0x8")]
	[Token(Token = "0x60007D7")]
	public virtual XmlDocument get_OwnerDocument() { }

	[Address(RVA = "0x1630B18", Offset = "0x1630B18", Length = "0x8")]
	[Token(Token = "0x60007CD")]
	public virtual XmlNode get_ParentNode() { }

	[Address(RVA = "0x163393C", Offset = "0x163393C", Length = "0x14C")]
	[Token(Token = "0x6000813")]
	public virtual IXmlSchemaInfo get_SchemaInfo() { }

	[Address(RVA = "0x163335C", Offset = "0x163335C", Length = "0x24")]
	[Token(Token = "0x6000811")]
	internal string get_Standalone() { }

	[Address(RVA = "0x16337C8", Offset = "0x16337C8", Length = "0x24")]
	[Token(Token = "0x600080F")]
	internal string get_Version() { }

	[Address(RVA = "0x162E670", Offset = "0x162E670", Length = "0x294")]
	[Token(Token = "0x600080E")]
	internal XmlAttribute GetDefaultAttribute(XmlElement elem, string attrPrefix, string attrLocalname, string attrNamespaceURI) { }

	[Address(RVA = "0x1630430", Offset = "0x1630430", Length = "0x5E8")]
	[Token(Token = "0x60007C8")]
	private WeakReference GetElement(ArrayList elementList, XmlElement elem) { }

	[Address(RVA = "0x1633810", Offset = "0x1633810", Length = "0xC4")]
	[Token(Token = "0x6000812")]
	internal XmlEntity GetEntityNode(string name) { }

	[Address(RVA = "0x1633628", Offset = "0x1633628", Length = "0xF8")]
	[Token(Token = "0x600080A")]
	internal virtual XmlNodeChangedEventArgs GetEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action) { }

	[Address(RVA = "0x162E904", Offset = "0x162E904", Length = "0x14")]
	[Token(Token = "0x60007C7")]
	internal XmlName GetIDInfoByElement(XmlName eleName) { }

	[Address(RVA = "0x1630368", Offset = "0x1630368", Length = "0xC8")]
	[Token(Token = "0x60007C6")]
	private XmlName GetIDInfoByElement_(XmlName eleName) { }

	[Address(RVA = "0x162CDF4", Offset = "0x162CDF4", Length = "0xB8")]
	[Token(Token = "0x600080B")]
	internal XmlNodeChangedEventArgs GetInsertEventArgsForLoad(XmlNode node, XmlNode newParent) { }

	[Address(RVA = "0x1630D2C", Offset = "0x1630D2C", Length = "0x8")]
	[Token(Token = "0x60007DB")]
	internal XmlResolver GetResolver() { }

	[Address(RVA = "0x1631A18", Offset = "0x1631A18", Length = "0x110")]
	[Token(Token = "0x60007EA")]
	private SchemaElementDecl GetSchemaElementDecl(XmlElement elem) { }

	[Address(RVA = "0x1630294", Offset = "0x1630294", Length = "0x14")]
	[Token(Token = "0x60007C3")]
	internal XmlName GetXmlName(string prefix, string localName, string namespaceURI, IXmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x1631050", Offset = "0x1631050", Length = "0x64")]
	[Token(Token = "0x60007DF")]
	private bool HasNodeTypeInNextSiblings(XmlNodeType nt, XmlNode refNode) { }

	[Address(RVA = "0x1630F9C", Offset = "0x1630F9C", Length = "0xB4")]
	[Token(Token = "0x60007DE")]
	private bool HasNodeTypeInPrevSiblings(XmlNodeType nt, XmlNode refNode) { }

	[Address(RVA = "0x16325A4", Offset = "0x16325A4", Length = "0x114")]
	[Token(Token = "0x60007F5")]
	private void ImportAttributes(XmlNode fromElem, XmlNode toElem) { }

	[Address(RVA = "0x1630A78", Offset = "0x1630A78", Length = "0x98")]
	[Token(Token = "0x60007F6")]
	private void ImportChildren(XmlNode fromNode, XmlNode toNode, bool deep) { }

	[Address(RVA = "0x16320AC", Offset = "0x16320AC", Length = "0x4F8")]
	[Token(Token = "0x60007F4")]
	private XmlNode ImportNodeInternal(XmlNode node, bool deep) { }

	[Address(RVA = "0x1630EB0", Offset = "0x1630EB0", Length = "0xEC")]
	[Token(Token = "0x60007DD")]
	internal virtual bool IsValidChildType(XmlNodeType type) { }

	[Address(RVA = "0x1632C80", Offset = "0x1632C80", Length = "0x10C")]
	[Token(Token = "0x6000803")]
	public override void Load(XmlReader reader) { }

	[Address(RVA = "0x1632FB8", Offset = "0x1632FB8", Length = "0x148")]
	[Token(Token = "0x6000804")]
	public override void LoadXml(string xml) { }

	[Address(RVA = "0x1631B28", Offset = "0x1631B28", Length = "0xFC")]
	[Token(Token = "0x60007EB")]
	private XmlAttribute PrepareDefaultAttribute(SchemaAttDef attdef, string attrPrefix, string attrLocalname, string attrNamespaceURI) { }

	[Address(RVA = "0x1632A28", Offset = "0x1632A28", Length = "0xD8")]
	[Token(Token = "0x6000801")]
	public override XmlNode ReadNode(XmlReader reader) { }

	[Address(RVA = "0x162EB00", Offset = "0x162EB00", Length = "0x144")]
	[Token(Token = "0x60007CA")]
	internal void RemoveElementWithId(string id, XmlElement elem) { }

	[Address(RVA = "0x1633168", Offset = "0x1633168", Length = "0x1F4")]
	[Token(Token = "0x6000807")]
	public override void Save(XmlWriter w) { }

	[Address(RVA = "0x1630278", Offset = "0x1630278", Length = "0x8")]
	[Token(Token = "0x60007C0")]
	internal void set_DtdSchemaInfo(SchemaInfo value) { }

	[Address(RVA = "0x1632A08", Offset = "0x1632A08", Length = "0x8")]
	[Token(Token = "0x60007FD")]
	internal void set_Entities(XmlNamedNodeMap value) { }

	[Address(RVA = "0x1633100", Offset = "0x1633100", Length = "0x58")]
	[Token(Token = "0x6000805")]
	public virtual void set_InnerText(string value) { }

	[Address(RVA = "0x1633158", Offset = "0x1633158", Length = "0x10")]
	[Token(Token = "0x6000806")]
	public virtual void set_InnerXml(string value) { }

	[Address(RVA = "0x1632A18", Offset = "0x1632A18", Length = "0x8")]
	[Token(Token = "0x60007FF")]
	internal void set_IsLoading(bool value) { }

	[Address(RVA = "0x1630D04", Offset = "0x1630D04", Length = "0x8")]
	[Token(Token = "0x60007D6")]
	internal virtual void set_LastNode(XmlLinkedNode value) { }

	[Address(RVA = "0x1630D14", Offset = "0x1630D14", Length = "0x8")]
	[Token(Token = "0x60007D8")]
	public void set_Schemas(XmlSchemaSet value) { }

	[Address(RVA = "0x1630D34", Offset = "0x1630D34", Length = "0x17C")]
	[Token(Token = "0x60007DC")]
	public override void set_XmlResolver(XmlResolver value) { }

	[Address(RVA = "0x1633A90", Offset = "0x1633A90", Length = "0x8")]
	[Token(Token = "0x6000815")]
	internal void SetBaseURI(string inBaseURI) { }

	[Address(RVA = "0x1631388", Offset = "0x1631388", Length = "0x90")]
	[Token(Token = "0x60007E3")]
	internal void SetDefaultNamespace(string prefix, string localName, ref string namespaceURI) { }

	[Address(RVA = "0x1632C20", Offset = "0x1632C20", Length = "0x60")]
	[Token(Token = "0x6000802")]
	private XmlTextReader SetupReader(XmlTextReader tr) { }

	[Address(RVA = "0x1633390", Offset = "0x1633390", Length = "0x298")]
	[Token(Token = "0x6000809")]
	public virtual void WriteContentTo(XmlWriter xw) { }

	[Address(RVA = "0x1633380", Offset = "0x1633380", Length = "0x10")]
	[Token(Token = "0x6000808")]
	public virtual void WriteTo(XmlWriter w) { }

}

