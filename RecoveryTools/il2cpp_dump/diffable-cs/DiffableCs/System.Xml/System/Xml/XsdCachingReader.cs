namespace System.Xml;

[DefaultMember("Item")]
[Token(Token = "0x2000086")]
internal class XsdCachingReader : XmlReader, IXmlLineInfo
{
	[Token(Token = "0x2000087")]
	private enum CachingReaderState
	{
		None = 0,
		Init = 1,
		Record = 2,
		Replay = 3,
		ReaderClosed = 4,
		Error = 5,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003CE")]
	private XmlReader coreReader; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003CF")]
	private XmlNameTable coreReaderNameTable; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003D0")]
	private ValidatingReaderNodeData[] contentEvents; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003D1")]
	private ValidatingReaderNodeData[] attributeEvents; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40003D2")]
	private ValidatingReaderNodeData cachedNode; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40003D3")]
	private CachingReaderState cacheState; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40003D4")]
	private int contentIndex; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40003D5")]
	private int attributeCount; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40003D6")]
	private bool returnOriginalStringValues; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40003D7")]
	private CachingEventHandler cacheHandler; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40003D8")]
	private int currentAttrIndex; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40003D9")]
	private int currentContentIndex; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40003DA")]
	private bool readAhead; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40003DB")]
	private IXmlLineInfo lineInfo; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40003DC")]
	private ValidatingReaderNodeData textNode; //Field offset: 0x68

	[Token(Token = "0x17000191")]
	public virtual int AttributeCount
	{
		[Address(RVA = "0x16276D8", Offset = "0x16276D8", Length = "0x8")]
		[Token(Token = "0x60006D7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700018B")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x1627648", Offset = "0x1627648", Length = "0x20")]
		[Token(Token = "0x60006D1")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700018A")]
	public virtual int Depth
	{
		[Address(RVA = "0x1627630", Offset = "0x1627630", Length = "0x18")]
		[Token(Token = "0x60006D0")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000192")]
	public virtual bool EOF
	{
		[Address(RVA = "0x16281C8", Offset = "0x16281C8", Length = "0x34")]
		[Token(Token = "0x60006E4")]
		 get { } //Length: 52
	}

	[Token(Token = "0x1700018D")]
	public virtual bool IsDefault
	{
		[Address(RVA = "0x1627670", Offset = "0x1627670", Length = "0x8")]
		[Token(Token = "0x60006D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700018C")]
	public virtual bool IsEmptyElement
	{
		[Address(RVA = "0x1627668", Offset = "0x1627668", Length = "0x8")]
		[Token(Token = "0x60006D2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000186")]
	public virtual string LocalName
	{
		[Address(RVA = "0x16275B4", Offset = "0x16275B4", Length = "0x18")]
		[Token(Token = "0x60006CC")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000185")]
	public virtual string Name
	{
		[Address(RVA = "0x1627594", Offset = "0x1627594", Length = "0x20")]
		[Token(Token = "0x60006CB")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000187")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x16275CC", Offset = "0x16275CC", Length = "0x18")]
		[Token(Token = "0x60006CD")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000194")]
	public virtual XmlNameTable NameTable
	{
		[Address(RVA = "0x1628364", Offset = "0x1628364", Length = "0x8")]
		[Token(Token = "0x60006E8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000184")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x162757C", Offset = "0x162757C", Length = "0x18")]
		[Token(Token = "0x60006CA")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000188")]
	public virtual string Prefix
	{
		[Address(RVA = "0x16275E4", Offset = "0x16275E4", Length = "0x18")]
		[Token(Token = "0x60006CE")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700018E")]
	public virtual char QuoteChar
	{
		[Address(RVA = "0x1627678", Offset = "0x1627678", Length = "0x20")]
		[Token(Token = "0x60006D4")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000193")]
	public virtual ReadState ReadState
	{
		[Address(RVA = "0x1628230", Offset = "0x1628230", Length = "0x20")]
		[Token(Token = "0x60006E6")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000183")]
	public virtual XmlReaderSettings Settings
	{
		[Address(RVA = "0x1627560", Offset = "0x1627560", Length = "0x1C")]
		[Token(Token = "0x60006C9")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000195")]
	private override int System.Xml.IXmlLineInfo.LineNumber
	{
		[Address(RVA = "0x16284A0", Offset = "0x16284A0", Length = "0x18")]
		[Token(Token = "0x60006ED")]
		private get { } //Length: 24
	}

	[Token(Token = "0x17000196")]
	private override int System.Xml.IXmlLineInfo.LinePosition
	{
		[Address(RVA = "0x16284B8", Offset = "0x16284B8", Length = "0x18")]
		[Token(Token = "0x60006EE")]
		private get { } //Length: 24
	}

	[Token(Token = "0x17000189")]
	public virtual string Value
	{
		[Address(RVA = "0x16275FC", Offset = "0x16275FC", Length = "0x34")]
		[Token(Token = "0x60006CF")]
		 get { } //Length: 52
	}

	[Token(Token = "0x17000190")]
	public virtual string XmlLang
	{
		[Address(RVA = "0x16276B8", Offset = "0x16276B8", Length = "0x20")]
		[Token(Token = "0x60006D6")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700018F")]
	public virtual XmlSpace XmlSpace
	{
		[Address(RVA = "0x1627698", Offset = "0x1627698", Length = "0x20")]
		[Token(Token = "0x60006D5")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x1627058", Offset = "0x1627058", Length = "0xC4")]
	[Token(Token = "0x60006C6")]
	internal XsdCachingReader(XmlReader reader, IXmlLineInfo lineInfo, CachingEventHandler handlerMethod) { }

	[Address(RVA = "0x1628500", Offset = "0x1628500", Length = "0x15C")]
	[Token(Token = "0x60006F3")]
	private ValidatingReaderNodeData AddAttribute(int attIndex) { }

	[Address(RVA = "0x162726C", Offset = "0x162726C", Length = "0x170")]
	[Token(Token = "0x60006F4")]
	private ValidatingReaderNodeData AddContent(XmlNodeType nodeType) { }

	[Address(RVA = "0x1627F10", Offset = "0x1627F10", Length = "0x10")]
	[Token(Token = "0x60006F2")]
	private void ClearAttributesInfo() { }

	[Address(RVA = "0x16281FC", Offset = "0x16281FC", Length = "0x34")]
	[Token(Token = "0x60006E5")]
	public virtual void Close() { }

	[Address(RVA = "0x1628410", Offset = "0x1628410", Length = "0x88")]
	[Token(Token = "0x60006F8")]
	private ValidatingReaderNodeData CreateDummyTextNode(string attributeValue, int depth) { }

	[Address(RVA = "0x16276D8", Offset = "0x16276D8", Length = "0x8")]
	[Token(Token = "0x60006D7")]
	public virtual int get_AttributeCount() { }

	[Address(RVA = "0x1627648", Offset = "0x1627648", Length = "0x20")]
	[Token(Token = "0x60006D1")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x1627630", Offset = "0x1627630", Length = "0x18")]
	[Token(Token = "0x60006D0")]
	public virtual int get_Depth() { }

	[Address(RVA = "0x16281C8", Offset = "0x16281C8", Length = "0x34")]
	[Token(Token = "0x60006E4")]
	public virtual bool get_EOF() { }

	[Address(RVA = "0x1627670", Offset = "0x1627670", Length = "0x8")]
	[Token(Token = "0x60006D3")]
	public virtual bool get_IsDefault() { }

	[Address(RVA = "0x1627668", Offset = "0x1627668", Length = "0x8")]
	[Token(Token = "0x60006D2")]
	public virtual bool get_IsEmptyElement() { }

	[Address(RVA = "0x16275B4", Offset = "0x16275B4", Length = "0x18")]
	[Token(Token = "0x60006CC")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1627594", Offset = "0x1627594", Length = "0x20")]
	[Token(Token = "0x60006CB")]
	public virtual string get_Name() { }

	[Address(RVA = "0x16275CC", Offset = "0x16275CC", Length = "0x18")]
	[Token(Token = "0x60006CD")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x1628364", Offset = "0x1628364", Length = "0x8")]
	[Token(Token = "0x60006E8")]
	public virtual XmlNameTable get_NameTable() { }

	[Address(RVA = "0x162757C", Offset = "0x162757C", Length = "0x18")]
	[Token(Token = "0x60006CA")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x16275E4", Offset = "0x16275E4", Length = "0x18")]
	[Token(Token = "0x60006CE")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x1627678", Offset = "0x1627678", Length = "0x20")]
	[Token(Token = "0x60006D4")]
	public virtual char get_QuoteChar() { }

	[Address(RVA = "0x1628230", Offset = "0x1628230", Length = "0x20")]
	[Token(Token = "0x60006E6")]
	public virtual ReadState get_ReadState() { }

	[Address(RVA = "0x1627560", Offset = "0x1627560", Length = "0x1C")]
	[Token(Token = "0x60006C9")]
	public virtual XmlReaderSettings get_Settings() { }

	[Address(RVA = "0x16275FC", Offset = "0x16275FC", Length = "0x34")]
	[Token(Token = "0x60006CF")]
	public virtual string get_Value() { }

	[Address(RVA = "0x16276B8", Offset = "0x16276B8", Length = "0x20")]
	[Token(Token = "0x60006D6")]
	public virtual string get_XmlLang() { }

	[Address(RVA = "0x1627698", Offset = "0x1627698", Length = "0x20")]
	[Token(Token = "0x60006D5")]
	public virtual XmlSpace get_XmlSpace() { }

	[Address(RVA = "0x16279B4", Offset = "0x16279B4", Length = "0x90")]
	[Token(Token = "0x60006DA")]
	public virtual string GetAttribute(int i) { }

	[Address(RVA = "0x16278BC", Offset = "0x16278BC", Length = "0xF8")]
	[Token(Token = "0x60006D9")]
	public virtual string GetAttribute(string name, string namespaceURI) { }

	[Address(RVA = "0x16276E0", Offset = "0x16276E0", Length = "0x8C")]
	[Token(Token = "0x60006D8")]
	public virtual string GetAttribute(string name) { }

	[Address(RVA = "0x162776C", Offset = "0x162776C", Length = "0xB0")]
	[Token(Token = "0x60006F6")]
	private int GetAttributeIndexWithoutPrefix(string name) { }

	[Address(RVA = "0x162781C", Offset = "0x162781C", Length = "0xA0")]
	[Token(Token = "0x60006F7")]
	private int GetAttributeIndexWithPrefix(string name) { }

	[Address(RVA = "0x16284F0", Offset = "0x16284F0", Length = "0x8")]
	[Token(Token = "0x60006F0")]
	internal XmlReader GetCoreReader() { }

	[Address(RVA = "0x16284F8", Offset = "0x16284F8", Length = "0x8")]
	[Token(Token = "0x60006F1")]
	internal IXmlLineInfo GetLineInfo() { }

	[Address(RVA = "0x162711C", Offset = "0x162711C", Length = "0x150")]
	[Token(Token = "0x60006C7")]
	private void Init() { }

	[Address(RVA = "0x162836C", Offset = "0x162836C", Length = "0x20")]
	[Token(Token = "0x60006E9")]
	public virtual string LookupNamespace(string prefix) { }

	[Address(RVA = "0x1627AD4", Offset = "0x1627AD4", Length = "0x90")]
	[Token(Token = "0x60006DC")]
	public virtual void MoveToAttribute(int i) { }

	[Address(RVA = "0x1627A44", Offset = "0x1627A44", Length = "0x90")]
	[Token(Token = "0x60006DB")]
	public virtual bool MoveToAttribute(string name) { }

	[Address(RVA = "0x1627BF8", Offset = "0x1627BF8", Length = "0x54")]
	[Token(Token = "0x60006DF")]
	public virtual bool MoveToElement() { }

	[Address(RVA = "0x1627B64", Offset = "0x1627B64", Length = "0x40")]
	[Token(Token = "0x60006DD")]
	public virtual bool MoveToFirstAttribute() { }

	[Address(RVA = "0x1627BA4", Offset = "0x1627BA4", Length = "0x54")]
	[Token(Token = "0x60006DE")]
	public virtual bool MoveToNextAttribute() { }

	[Address(RVA = "0x1627C4C", Offset = "0x1627C4C", Length = "0x2C4")]
	[Token(Token = "0x60006E0")]
	public virtual bool Read() { }

	[Address(RVA = "0x16283C4", Offset = "0x16283C4", Length = "0x4C")]
	[Token(Token = "0x60006EB")]
	public virtual bool ReadAttributeValue() { }

	[Address(RVA = "0x16273DC", Offset = "0x16273DC", Length = "0x17C")]
	[Token(Token = "0x60006F5")]
	private void RecordAttributes() { }

	[Address(RVA = "0x1628098", Offset = "0x1628098", Length = "0x130")]
	[Token(Token = "0x60006E3")]
	internal void RecordEndElementNode() { }

	[Address(RVA = "0x1627F20", Offset = "0x1627F20", Length = "0x78")]
	[Token(Token = "0x60006E1")]
	internal ValidatingReaderNodeData RecordTextNode(string textValue, string originalStringValue, int depth, int lineNo, int linePos) { }

	[Address(RVA = "0x1627558", Offset = "0x1627558", Length = "0x8")]
	[Token(Token = "0x60006C8")]
	internal void Reset(XmlReader reader) { }

	[Address(RVA = "0x162838C", Offset = "0x162838C", Length = "0x38")]
	[Token(Token = "0x60006EA")]
	public virtual void ResolveEntity() { }

	[Address(RVA = "0x16284D0", Offset = "0x16284D0", Length = "0x20")]
	[Token(Token = "0x60006EF")]
	internal void SetToReplayMode() { }

	[Address(RVA = "0x1628250", Offset = "0x1628250", Length = "0x114")]
	[Token(Token = "0x60006E7")]
	public virtual void Skip() { }

	[Address(RVA = "0x1627F98", Offset = "0x1627F98", Length = "0x100")]
	[Token(Token = "0x60006E2")]
	internal void SwitchTextNodeAndEndElement(string textValue, string originalStringValue) { }

	[Address(RVA = "0x16284A0", Offset = "0x16284A0", Length = "0x18")]
	[Token(Token = "0x60006ED")]
	private override int System.Xml.IXmlLineInfo.get_LineNumber() { }

	[Address(RVA = "0x16284B8", Offset = "0x16284B8", Length = "0x18")]
	[Token(Token = "0x60006EE")]
	private override int System.Xml.IXmlLineInfo.get_LinePosition() { }

	[Address(RVA = "0x1628498", Offset = "0x1628498", Length = "0x8")]
	[Token(Token = "0x60006EC")]
	private override bool System.Xml.IXmlLineInfo.HasLineInfo() { }

}

