namespace System.Xml;

[Token(Token = "0x200008A")]
internal class XsdValidatingReader : XmlReader, IXmlSchemaInfo, IXmlLineInfo, IXmlNamespaceResolver
{
	[Token(Token = "0x200008B")]
	private enum ValidatingReaderState
	{
		None = 0,
		Init = 1,
		Read = 2,
		OnDefaultAttribute = -1,
		OnReadAttributeValue = -2,
		OnAttribute = 3,
		ClearAttributes = 4,
		ParseInlineSchema = 5,
		ReadAhead = 6,
		OnReadBinaryContent = 7,
		ReaderClosed = 8,
		EOF = 9,
		Error = 10,
	}

	[Token(Token = "0x400040E")]
	private static Type TypeOfString; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003E8")]
	private XmlReader coreReader; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003E9")]
	private IXmlNamespaceResolver coreReaderNSResolver; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003EA")]
	private IXmlNamespaceResolver thisNSResolver; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003EB")]
	private XmlSchemaValidator validator; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40003EC")]
	private XmlResolver xmlResolver; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40003ED")]
	private ValidationEventHandler validationEvent; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40003EE")]
	private ValidatingReaderState validationState; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40003EF")]
	private XmlValueGetter valueGetter; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40003F0")]
	private XmlNamespaceManager nsManager; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40003F1")]
	private bool manageNamespaces; //Field offset: 0x58
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x40003F2")]
	private bool processInlineSchema; //Field offset: 0x59
	[FieldOffset(Offset = "0x5A")]
	[Token(Token = "0x40003F3")]
	private bool replayCache; //Field offset: 0x5A
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40003F4")]
	private ValidatingReaderNodeData cachedNode; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40003F5")]
	private AttributePSVIInfo attributePSVI; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40003F6")]
	private int attributeCount; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40003F7")]
	private int coreReaderAttributeCount; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40003F8")]
	private int currentAttrIndex; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40003F9")]
	private AttributePSVIInfo[] attributePSVINodes; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40003FA")]
	private ArrayList defaultAttributes; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40003FB")]
	private Parser inlineSchemaParser; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40003FC")]
	private object atomicValue; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40003FD")]
	private XmlSchemaInfo xmlSchemaInfo; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40003FE")]
	private string originalAtomicValueString; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40003FF")]
	private XmlNameTable coreReaderNameTable; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000400")]
	private XsdCachingReader cachingReader; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000401")]
	private ValidatingReaderNodeData textNode; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000402")]
	private string NsXmlNs; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000403")]
	private string NsXs; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000404")]
	private string NsXsi; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000405")]
	private string XsiType; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000406")]
	private string XsiNil; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000407")]
	private string XsdSchema; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000408")]
	private string XsiSchemaLocation; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000409")]
	private string XsiNoNamespaceSchemaLocation; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x400040A")]
	private XmlCharType xmlCharType; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x400040B")]
	private IXmlLineInfo lineInfo; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x400040C")]
	private ReadContentAsBinaryHelper readBinaryHelper; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x400040D")]
	private ValidatingReaderState savedState; //Field offset: 0x120

	[Token(Token = "0x170001A7")]
	public virtual int AttributeCount
	{
		[Address(RVA = "0x16293E0", Offset = "0x16293E0", Length = "0x8")]
		[Token(Token = "0x6000711")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001B4")]
	private XmlSchemaInfo AttributeSchemaInfo
	{
		[Address(RVA = "0x16293C8", Offset = "0x16293C8", Length = "0x18")]
		[Token(Token = "0x6000731")]
		private get { } //Length: 24
	}

	[Token(Token = "0x1700019F")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x1629228", Offset = "0x1629228", Length = "0x20")]
		[Token(Token = "0x6000709")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700019E")]
	public virtual int Depth
	{
		[Address(RVA = "0x16291EC", Offset = "0x16291EC", Length = "0x3C")]
		[Token(Token = "0x6000708")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170001A8")]
	public virtual bool EOF
	{
		[Address(RVA = "0x162A3C4", Offset = "0x162A3C4", Length = "0x20")]
		[Token(Token = "0x600071B")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170001A1")]
	public virtual bool IsDefault
	{
		[Address(RVA = "0x1629268", Offset = "0x1629268", Length = "0x34")]
		[Token(Token = "0x600070B")]
		 get { } //Length: 52
	}

	[Token(Token = "0x170001A0")]
	public virtual bool IsEmptyElement
	{
		[Address(RVA = "0x1629248", Offset = "0x1629248", Length = "0x20")]
		[Token(Token = "0x600070A")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170001B2")]
	public override int LineNumber
	{
		[Address(RVA = "0x162AE0C", Offset = "0x162AE0C", Length = "0xB0")]
		[Token(Token = "0x600072B")]
		 get { } //Length: 176
	}

	[Token(Token = "0x170001B3")]
	public override int LinePosition
	{
		[Address(RVA = "0x162AEBC", Offset = "0x162AEBC", Length = "0xB0")]
		[Token(Token = "0x600072C")]
		 get { } //Length: 176
	}

	[Token(Token = "0x1700019A")]
	public virtual string LocalName
	{
		[Address(RVA = "0x16290FC", Offset = "0x16290FC", Length = "0x3C")]
		[Token(Token = "0x6000704")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000199")]
	public virtual string Name
	{
		[Address(RVA = "0x1628FEC", Offset = "0x1628FEC", Length = "0x110")]
		[Token(Token = "0x6000703")]
		 get { } //Length: 272
	}

	[Token(Token = "0x1700019B")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x1629138", Offset = "0x1629138", Length = "0x3C")]
		[Token(Token = "0x6000705")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170001AA")]
	public virtual XmlNameTable NameTable
	{
		[Address(RVA = "0x162A5A8", Offset = "0x162A5A8", Length = "0x8")]
		[Token(Token = "0x600071F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000198")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1628F64", Offset = "0x1628F64", Length = "0x88")]
		[Token(Token = "0x6000702")]
		 get { } //Length: 136
	}

	[Token(Token = "0x1700019C")]
	public virtual string Prefix
	{
		[Address(RVA = "0x1629174", Offset = "0x1629174", Length = "0x3C")]
		[Token(Token = "0x6000706")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170001A2")]
	public virtual char QuoteChar
	{
		[Address(RVA = "0x162929C", Offset = "0x162929C", Length = "0x20")]
		[Token(Token = "0x600070C")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170001A9")]
	public virtual ReadState ReadState
	{
		[Address(RVA = "0x162A418", Offset = "0x162A418", Length = "0x34")]
		[Token(Token = "0x600071D")]
		 get { } //Length: 52
	}

	[Token(Token = "0x170001A5")]
	public virtual IXmlSchemaInfo SchemaInfo
	{
		[Address(RVA = "0x16292FC", Offset = "0x16292FC", Length = "0x4")]
		[Token(Token = "0x600070F")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000197")]
	public virtual XmlReaderSettings Settings
	{
		[Address(RVA = "0x1628E94", Offset = "0x1628E94", Length = "0xD0")]
		[Token(Token = "0x6000701")]
		 get { } //Length: 208
	}

	[Token(Token = "0x170001AB")]
	private override bool System.Xml.Schema.IXmlSchemaInfo.IsDefault
	{
		[Address(RVA = "0x162A7C8", Offset = "0x162A7C8", Length = "0x88")]
		[Token(Token = "0x6000723")]
		private get { } //Length: 136
	}

	[Token(Token = "0x170001AC")]
	private override bool System.Xml.Schema.IXmlSchemaInfo.IsNil
	{
		[Address(RVA = "0x162AAC0", Offset = "0x162AAC0", Length = "0x48")]
		[Token(Token = "0x6000724")]
		private get { } //Length: 72
	}

	[Token(Token = "0x170001AE")]
	private override XmlSchemaSimpleType System.Xml.Schema.IXmlSchemaInfo.MemberType
	{
		[Address(RVA = "0x162AB98", Offset = "0x162AB98", Length = "0x80")]
		[Token(Token = "0x6000726")]
		private get { } //Length: 128
	}

	[Token(Token = "0x170001B1")]
	private override XmlSchemaAttribute System.Xml.Schema.IXmlSchemaInfo.SchemaAttribute
	{
		[Address(RVA = "0x162ADC0", Offset = "0x162ADC0", Length = "0x44")]
		[Token(Token = "0x6000729")]
		private get { } //Length: 68
	}

	[Token(Token = "0x170001B0")]
	private override XmlSchemaElement System.Xml.Schema.IXmlSchemaInfo.SchemaElement
	{
		[Address(RVA = "0x162AD6C", Offset = "0x162AD6C", Length = "0x54")]
		[Token(Token = "0x6000728")]
		private get { } //Length: 84
	}

	[Token(Token = "0x170001AF")]
	private override XmlSchemaType System.Xml.Schema.IXmlSchemaInfo.SchemaType
	{
		[Address(RVA = "0x162AD10", Offset = "0x162AD10", Length = "0x5C")]
		[Token(Token = "0x6000727")]
		private get { } //Length: 92
	}

	[Token(Token = "0x170001AD")]
	private override XmlSchemaValidity System.Xml.Schema.IXmlSchemaInfo.Validity
	{
		[Address(RVA = "0x162AB08", Offset = "0x162AB08", Length = "0x90")]
		[Token(Token = "0x6000725")]
		private get { } //Length: 144
	}

	[Token(Token = "0x1700019D")]
	public virtual string Value
	{
		[Address(RVA = "0x16291B0", Offset = "0x16291B0", Length = "0x3C")]
		[Token(Token = "0x6000707")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170001A6")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x1629300", Offset = "0x1629300", Length = "0xC8")]
		[Token(Token = "0x6000710")]
		 get { } //Length: 200
	}

	[Token(Token = "0x170001A4")]
	public virtual string XmlLang
	{
		[Address(RVA = "0x16292DC", Offset = "0x16292DC", Length = "0x20")]
		[Token(Token = "0x600070E")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170001A3")]
	public virtual XmlSpace XmlSpace
	{
		[Address(RVA = "0x16292BC", Offset = "0x16292BC", Length = "0x20")]
		[Token(Token = "0x600070D")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x162880C", Offset = "0x162880C", Length = "0x198")]
	[Token(Token = "0x60006FD")]
	internal XsdValidatingReader(XmlReader reader, XmlResolver xmlResolver, XmlReaderSettings readerSettings, XmlSchemaObject partialValidationType) { }

	[Address(RVA = "0x1628E8C", Offset = "0x1628E8C", Length = "0x8")]
	[Token(Token = "0x60006FE")]
	internal XsdValidatingReader(XmlReader reader, XmlResolver xmlResolver, XmlReaderSettings readerSettings) { }

	[Address(RVA = "0x162BAC4", Offset = "0x162BAC4", Length = "0x14C")]
	[Token(Token = "0x600073B")]
	private AttributePSVIInfo AddAttributePSVI(int attIndex) { }

	[Address(RVA = "0x162BE70", Offset = "0x162BE70", Length = "0x24")]
	[Token(Token = "0x6000743")]
	internal void CachingCallBack(XsdCachingReader cachingReader) { }

	[Address(RVA = "0x162A388", Offset = "0x162A388", Length = "0x3C")]
	[Token(Token = "0x6000736")]
	private void ClearAttributesInfo() { }

	[Address(RVA = "0x162A3E4", Offset = "0x162A3E4", Length = "0x34")]
	[Token(Token = "0x600071C")]
	public virtual void Close() { }

	[Address(RVA = "0x162A740", Offset = "0x162A740", Length = "0x88")]
	[Token(Token = "0x6000742")]
	internal ValidatingReaderNodeData CreateDummyTextNode(string attributeValue, int depth) { }

	[Address(RVA = "0x16293E0", Offset = "0x16293E0", Length = "0x8")]
	[Token(Token = "0x6000711")]
	public virtual int get_AttributeCount() { }

	[Address(RVA = "0x16293C8", Offset = "0x16293C8", Length = "0x18")]
	[Token(Token = "0x6000731")]
	private XmlSchemaInfo get_AttributeSchemaInfo() { }

	[Address(RVA = "0x1629228", Offset = "0x1629228", Length = "0x20")]
	[Token(Token = "0x6000709")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x16291EC", Offset = "0x16291EC", Length = "0x3C")]
	[Token(Token = "0x6000708")]
	public virtual int get_Depth() { }

	[Address(RVA = "0x162A3C4", Offset = "0x162A3C4", Length = "0x20")]
	[Token(Token = "0x600071B")]
	public virtual bool get_EOF() { }

	[Address(RVA = "0x1629268", Offset = "0x1629268", Length = "0x34")]
	[Token(Token = "0x600070B")]
	public virtual bool get_IsDefault() { }

	[Address(RVA = "0x1629248", Offset = "0x1629248", Length = "0x20")]
	[Token(Token = "0x600070A")]
	public virtual bool get_IsEmptyElement() { }

	[Address(RVA = "0x162AE0C", Offset = "0x162AE0C", Length = "0xB0")]
	[Token(Token = "0x600072B")]
	public override int get_LineNumber() { }

	[Address(RVA = "0x162AEBC", Offset = "0x162AEBC", Length = "0xB0")]
	[Token(Token = "0x600072C")]
	public override int get_LinePosition() { }

	[Address(RVA = "0x16290FC", Offset = "0x16290FC", Length = "0x3C")]
	[Token(Token = "0x6000704")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1628FEC", Offset = "0x1628FEC", Length = "0x110")]
	[Token(Token = "0x6000703")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1629138", Offset = "0x1629138", Length = "0x3C")]
	[Token(Token = "0x6000705")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x162A5A8", Offset = "0x162A5A8", Length = "0x8")]
	[Token(Token = "0x600071F")]
	public virtual XmlNameTable get_NameTable() { }

	[Address(RVA = "0x1628F64", Offset = "0x1628F64", Length = "0x88")]
	[Token(Token = "0x6000702")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1629174", Offset = "0x1629174", Length = "0x3C")]
	[Token(Token = "0x6000706")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x162929C", Offset = "0x162929C", Length = "0x20")]
	[Token(Token = "0x600070C")]
	public virtual char get_QuoteChar() { }

	[Address(RVA = "0x162A418", Offset = "0x162A418", Length = "0x34")]
	[Token(Token = "0x600071D")]
	public virtual ReadState get_ReadState() { }

	[Address(RVA = "0x16292FC", Offset = "0x16292FC", Length = "0x4")]
	[Token(Token = "0x600070F")]
	public virtual IXmlSchemaInfo get_SchemaInfo() { }

	[Address(RVA = "0x1628E94", Offset = "0x1628E94", Length = "0xD0")]
	[Token(Token = "0x6000701")]
	public virtual XmlReaderSettings get_Settings() { }

	[Address(RVA = "0x16291B0", Offset = "0x16291B0", Length = "0x3C")]
	[Token(Token = "0x6000707")]
	public virtual string get_Value() { }

	[Address(RVA = "0x1629300", Offset = "0x1629300", Length = "0xC8")]
	[Token(Token = "0x6000710")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x16292DC", Offset = "0x16292DC", Length = "0x20")]
	[Token(Token = "0x600070E")]
	public virtual string get_XmlLang() { }

	[Address(RVA = "0x16292BC", Offset = "0x16292BC", Length = "0x20")]
	[Token(Token = "0x600070D")]
	public virtual XmlSpace get_XmlSpace() { }

	[Address(RVA = "0x16297E0", Offset = "0x16297E0", Length = "0xD8")]
	[Token(Token = "0x6000714")]
	public virtual string GetAttribute(int i) { }

	[Address(RVA = "0x16295D0", Offset = "0x16295D0", Length = "0xD0")]
	[Token(Token = "0x6000713")]
	public virtual string GetAttribute(string name, string namespaceURI) { }

	[Address(RVA = "0x16293E8", Offset = "0x16293E8", Length = "0x6C")]
	[Token(Token = "0x6000712")]
	public virtual string GetAttribute(string name) { }

	[Address(RVA = "0x162BC10", Offset = "0x162BC10", Length = "0xA8")]
	[Token(Token = "0x6000738")]
	private AttributePSVIInfo GetAttributePSVI(string localName, string ns) { }

	[Address(RVA = "0x1629970", Offset = "0x1629970", Length = "0x178")]
	[Token(Token = "0x6000737")]
	private AttributePSVIInfo GetAttributePSVI(string name) { }

	[Address(RVA = "0x162B9F4", Offset = "0x162B9F4", Length = "0xD0")]
	[Token(Token = "0x6000741")]
	private XsdCachingReader GetCachingReader() { }

	[Address(RVA = "0x1629454", Offset = "0x1629454", Length = "0x17C")]
	[Token(Token = "0x6000739")]
	private ValidatingReaderNodeData GetDefaultAttribute(string name, bool updatePosition) { }

	[Address(RVA = "0x16296A0", Offset = "0x16296A0", Length = "0x140")]
	[Token(Token = "0x600073A")]
	private ValidatingReaderNodeData GetDefaultAttribute(string attrLocalName, string ns, bool updatePosition) { }

	[Address(RVA = "0x162A850", Offset = "0x162A850", Length = "0x270")]
	[Token(Token = "0x600073F")]
	private void GetIsDefault() { }

	[Address(RVA = "0x162AC18", Offset = "0x162AC18", Length = "0xF8")]
	[Token(Token = "0x6000740")]
	private void GetMemberType() { }

	[Address(RVA = "0x162B994", Offset = "0x162B994", Length = "0x60")]
	[Token(Token = "0x6000744")]
	private string GetOriginalAtomicValueStringOfElement() { }

	[Address(RVA = "0x162B1B4", Offset = "0x162B1B4", Length = "0x1C")]
	[Token(Token = "0x6000730")]
	private object GetStringValue() { }

	[Address(RVA = "0x162AE04", Offset = "0x162AE04", Length = "0x8")]
	[Token(Token = "0x600072A")]
	public override bool HasLineInfo() { }

	[Address(RVA = "0x16289A4", Offset = "0x16289A4", Length = "0x304")]
	[Token(Token = "0x60006FF")]
	private void Init() { }

	[Address(RVA = "0x162B794", Offset = "0x162B794", Length = "0x50")]
	[Token(Token = "0x600073C")]
	private bool IsXSDRoot(string localName, string ns) { }

	[Address(RVA = "0x162A5B0", Offset = "0x162A5B0", Length = "0xAC")]
	[Token(Token = "0x6000720")]
	public virtual string LookupNamespace(string prefix) { }

	[Address(RVA = "0x16298B8", Offset = "0x16298B8", Length = "0xB8")]
	[Token(Token = "0x6000715")]
	public virtual bool MoveToAttribute(string name) { }

	[Address(RVA = "0x1629AE8", Offset = "0x1629AE8", Length = "0x198")]
	[Token(Token = "0x6000716")]
	public virtual void MoveToAttribute(int i) { }

	[Address(RVA = "0x1629F38", Offset = "0x1629F38", Length = "0x54")]
	[Token(Token = "0x6000719")]
	public virtual bool MoveToElement() { }

	[Address(RVA = "0x1629C80", Offset = "0x1629C80", Length = "0x158")]
	[Token(Token = "0x6000717")]
	public virtual bool MoveToFirstAttribute() { }

	[Address(RVA = "0x1629DD8", Offset = "0x1629DD8", Length = "0x160")]
	[Token(Token = "0x6000718")]
	public virtual bool MoveToNextAttribute() { }

	[Address(RVA = "0x162B1D0", Offset = "0x162B1D0", Length = "0x494")]
	[Token(Token = "0x6000733")]
	private void ProcessElementEvent() { }

	[Address(RVA = "0x162B664", Offset = "0x162B664", Length = "0x130")]
	[Token(Token = "0x6000734")]
	private void ProcessEndElementEvent() { }

	[Address(RVA = "0x162A2D8", Offset = "0x162A2D8", Length = "0xB0")]
	[Token(Token = "0x600073D")]
	private void ProcessInlineSchema() { }

	[Address(RVA = "0x162A110", Offset = "0x162A110", Length = "0x1C8")]
	[Token(Token = "0x6000732")]
	private void ProcessReaderEvent() { }

	[Address(RVA = "0x1629F8C", Offset = "0x1629F8C", Length = "0x184")]
	[Token(Token = "0x600071A")]
	public virtual bool Read() { }

	[Address(RVA = "0x162BCB8", Offset = "0x162BCB8", Length = "0x1B8")]
	[Token(Token = "0x600073E")]
	private void ReadAheadForMemberType() { }

	[Address(RVA = "0x162A694", Offset = "0x162A694", Length = "0xAC")]
	[Token(Token = "0x6000722")]
	public virtual bool ReadAttributeValue() { }

	[Address(RVA = "0x162A65C", Offset = "0x162A65C", Length = "0x38")]
	[Token(Token = "0x6000721")]
	public virtual void ResolveEntity() { }

	[Address(RVA = "0x1628CA8", Offset = "0x1628CA8", Length = "0x1E4")]
	[Token(Token = "0x6000700")]
	private void SetupValidator(XmlReaderSettings readerSettings, XmlReader reader, XmlSchemaObject partialValidationType) { }

	[Address(RVA = "0x162A44C", Offset = "0x162A44C", Length = "0x15C")]
	[Token(Token = "0x600071E")]
	public virtual void Skip() { }

	[Address(RVA = "0x162AF6C", Offset = "0x162AF6C", Length = "0xC0")]
	[Token(Token = "0x600072D")]
	private override IDictionary<String, String> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Address(RVA = "0x162B02C", Offset = "0x162B02C", Length = "0xC4")]
	[Token(Token = "0x600072E")]
	private override string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	[Address(RVA = "0x162B0F0", Offset = "0x162B0F0", Length = "0xC4")]
	[Token(Token = "0x600072F")]
	private override string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	[Address(RVA = "0x162A7C8", Offset = "0x162A7C8", Length = "0x88")]
	[Token(Token = "0x6000723")]
	private override bool System.Xml.Schema.IXmlSchemaInfo.get_IsDefault() { }

	[Address(RVA = "0x162AAC0", Offset = "0x162AAC0", Length = "0x48")]
	[Token(Token = "0x6000724")]
	private override bool System.Xml.Schema.IXmlSchemaInfo.get_IsNil() { }

	[Address(RVA = "0x162AB98", Offset = "0x162AB98", Length = "0x80")]
	[Token(Token = "0x6000726")]
	private override XmlSchemaSimpleType System.Xml.Schema.IXmlSchemaInfo.get_MemberType() { }

	[Address(RVA = "0x162ADC0", Offset = "0x162ADC0", Length = "0x44")]
	[Token(Token = "0x6000729")]
	private override XmlSchemaAttribute System.Xml.Schema.IXmlSchemaInfo.get_SchemaAttribute() { }

	[Address(RVA = "0x162AD6C", Offset = "0x162AD6C", Length = "0x54")]
	[Token(Token = "0x6000728")]
	private override XmlSchemaElement System.Xml.Schema.IXmlSchemaInfo.get_SchemaElement() { }

	[Address(RVA = "0x162AD10", Offset = "0x162AD10", Length = "0x5C")]
	[Token(Token = "0x6000727")]
	private override XmlSchemaType System.Xml.Schema.IXmlSchemaInfo.get_SchemaType() { }

	[Address(RVA = "0x162AB08", Offset = "0x162AB08", Length = "0x90")]
	[Token(Token = "0x6000725")]
	private override XmlSchemaValidity System.Xml.Schema.IXmlSchemaInfo.get_Validity() { }

	[Address(RVA = "0x162B7E4", Offset = "0x162B7E4", Length = "0x1B0")]
	[Token(Token = "0x6000735")]
	private void ValidateAttributes() { }

}

