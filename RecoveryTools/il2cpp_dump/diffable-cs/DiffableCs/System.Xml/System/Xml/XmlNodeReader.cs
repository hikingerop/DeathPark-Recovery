namespace System.Xml;

[Token(Token = "0x20000AA")]
public class XmlNodeReader : XmlReader, IXmlNamespaceResolver
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004A1")]
	private XmlNodeReaderNavigator readerNav; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004A2")]
	private XmlNodeType nodeType; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40004A3")]
	private int curDepth; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004A4")]
	private ReadState readState; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40004A5")]
	private bool fEOF; //Field offset: 0x24
	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x40004A6")]
	private bool bResolveEntity; //Field offset: 0x25
	[FieldOffset(Offset = "0x26")]
	[Token(Token = "0x40004A7")]
	private bool bStartFromDocument; //Field offset: 0x26
	[FieldOffset(Offset = "0x27")]
	[Token(Token = "0x40004A8")]
	private bool bInReadBinary; //Field offset: 0x27
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004A9")]
	private ReadContentAsBinaryHelper readBinaryHelper; //Field offset: 0x28

	[Token(Token = "0x1700028F")]
	public virtual int AttributeCount
	{
		[Address(RVA = "0x1641C50", Offset = "0x1641C50", Length = "0x34")]
		[Token(Token = "0x600096D")]
		 get { } //Length: 52
	}

	[Token(Token = "0x17000288")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x1641AF0", Offset = "0x1641AF0", Length = "0x2C")]
		[Token(Token = "0x6000966")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000289")]
	public virtual bool CanResolveEntity
	{
		[Address(RVA = "0x1641B1C", Offset = "0x1641B1C", Length = "0x8")]
		[Token(Token = "0x6000967")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000287")]
	public virtual int Depth
	{
		[Address(RVA = "0x1641AE8", Offset = "0x1641AE8", Length = "0x8")]
		[Token(Token = "0x6000965")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000294")]
	internal virtual IDtdInfo DtdInfo
	{
		[Address(RVA = "0x1642980", Offset = "0x1642980", Length = "0x24")]
		[Token(Token = "0x600098B")]
		internal get { } //Length: 36
	}

	[Token(Token = "0x17000290")]
	public virtual bool EOF
	{
		[Address(RVA = "0x16426D8", Offset = "0x16426D8", Length = "0x24")]
		[Token(Token = "0x600097D")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000292")]
	public virtual bool HasAttributes
	{
		[Address(RVA = "0x16427BC", Offset = "0x16427BC", Length = "0x24")]
		[Token(Token = "0x6000982")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700028B")]
	public virtual bool IsDefault
	{
		[Address(RVA = "0x1641B4C", Offset = "0x1641B4C", Length = "0x28")]
		[Token(Token = "0x6000969")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700028A")]
	public virtual bool IsEmptyElement
	{
		[Address(RVA = "0x1641B24", Offset = "0x1641B24", Length = "0x28")]
		[Token(Token = "0x6000968")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000283")]
	public virtual string LocalName
	{
		[Address(RVA = "0x16419D0", Offset = "0x16419D0", Length = "0x38")]
		[Token(Token = "0x6000961")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000282")]
	public virtual string Name
	{
		[Address(RVA = "0x1641998", Offset = "0x1641998", Length = "0x38")]
		[Token(Token = "0x6000960")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000284")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x1641A08", Offset = "0x1641A08", Length = "0x54")]
		[Token(Token = "0x6000962")]
		 get { } //Length: 84
	}

	[Token(Token = "0x17000293")]
	public virtual XmlNameTable NameTable
	{
		[Address(RVA = "0x16427E0", Offset = "0x16427E0", Length = "0x18")]
		[Token(Token = "0x6000983")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000281")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x164197C", Offset = "0x164197C", Length = "0x1C")]
		[Token(Token = "0x600095F")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000285")]
	public virtual string Prefix
	{
		[Address(RVA = "0x1641A5C", Offset = "0x1641A5C", Length = "0x54")]
		[Token(Token = "0x6000963")]
		 get { } //Length: 84
	}

	[Token(Token = "0x17000291")]
	public virtual ReadState ReadState
	{
		[Address(RVA = "0x1642708", Offset = "0x1642708", Length = "0x8")]
		[Token(Token = "0x600097F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700028E")]
	public virtual IXmlSchemaInfo SchemaInfo
	{
		[Address(RVA = "0x1641C0C", Offset = "0x1641C0C", Length = "0x44")]
		[Token(Token = "0x600096C")]
		 get { } //Length: 68
	}

	[Token(Token = "0x17000286")]
	public virtual string Value
	{
		[Address(RVA = "0x1641AB0", Offset = "0x1641AB0", Length = "0x38")]
		[Token(Token = "0x6000964")]
		 get { } //Length: 56
	}

	[Token(Token = "0x1700028D")]
	public virtual string XmlLang
	{
		[Address(RVA = "0x1641BB8", Offset = "0x1641BB8", Length = "0x54")]
		[Token(Token = "0x600096B")]
		 get { } //Length: 84
	}

	[Token(Token = "0x1700028C")]
	public virtual XmlSpace XmlSpace
	{
		[Address(RVA = "0x1641B74", Offset = "0x1641B74", Length = "0x44")]
		[Token(Token = "0x600096A")]
		 get { } //Length: 68
	}

	[Address(RVA = "0x1641888", Offset = "0x1641888", Length = "0xE4")]
	[Token(Token = "0x600095D")]
	public XmlNodeReader(XmlNode node) { }

	[Address(RVA = "0x16426FC", Offset = "0x16426FC", Length = "0xC")]
	[Token(Token = "0x600097E")]
	public virtual void Close() { }

	[Address(RVA = "0x1641E30", Offset = "0x1641E30", Length = "0x20")]
	[Token(Token = "0x6000987")]
	private void FinishReadBinary() { }

	[Address(RVA = "0x1641C50", Offset = "0x1641C50", Length = "0x34")]
	[Token(Token = "0x600096D")]
	public virtual int get_AttributeCount() { }

	[Address(RVA = "0x1641AF0", Offset = "0x1641AF0", Length = "0x2C")]
	[Token(Token = "0x6000966")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x1641B1C", Offset = "0x1641B1C", Length = "0x8")]
	[Token(Token = "0x6000967")]
	public virtual bool get_CanResolveEntity() { }

	[Address(RVA = "0x1641AE8", Offset = "0x1641AE8", Length = "0x8")]
	[Token(Token = "0x6000965")]
	public virtual int get_Depth() { }

	[Address(RVA = "0x1642980", Offset = "0x1642980", Length = "0x24")]
	[Token(Token = "0x600098B")]
	internal virtual IDtdInfo get_DtdInfo() { }

	[Address(RVA = "0x16426D8", Offset = "0x16426D8", Length = "0x24")]
	[Token(Token = "0x600097D")]
	public virtual bool get_EOF() { }

	[Address(RVA = "0x16427BC", Offset = "0x16427BC", Length = "0x24")]
	[Token(Token = "0x6000982")]
	public virtual bool get_HasAttributes() { }

	[Address(RVA = "0x1641B4C", Offset = "0x1641B4C", Length = "0x28")]
	[Token(Token = "0x6000969")]
	public virtual bool get_IsDefault() { }

	[Address(RVA = "0x1641B24", Offset = "0x1641B24", Length = "0x28")]
	[Token(Token = "0x6000968")]
	public virtual bool get_IsEmptyElement() { }

	[Address(RVA = "0x16419D0", Offset = "0x16419D0", Length = "0x38")]
	[Token(Token = "0x6000961")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1641998", Offset = "0x1641998", Length = "0x38")]
	[Token(Token = "0x6000960")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1641A08", Offset = "0x1641A08", Length = "0x54")]
	[Token(Token = "0x6000962")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x16427E0", Offset = "0x16427E0", Length = "0x18")]
	[Token(Token = "0x6000983")]
	public virtual XmlNameTable get_NameTable() { }

	[Address(RVA = "0x164197C", Offset = "0x164197C", Length = "0x1C")]
	[Token(Token = "0x600095F")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1641A5C", Offset = "0x1641A5C", Length = "0x54")]
	[Token(Token = "0x6000963")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x1642708", Offset = "0x1642708", Length = "0x8")]
	[Token(Token = "0x600097F")]
	public virtual ReadState get_ReadState() { }

	[Address(RVA = "0x1641C0C", Offset = "0x1641C0C", Length = "0x44")]
	[Token(Token = "0x600096C")]
	public virtual IXmlSchemaInfo get_SchemaInfo() { }

	[Address(RVA = "0x1641AB0", Offset = "0x1641AB0", Length = "0x38")]
	[Token(Token = "0x6000964")]
	public virtual string get_Value() { }

	[Address(RVA = "0x1641BB8", Offset = "0x1641BB8", Length = "0x54")]
	[Token(Token = "0x600096B")]
	public virtual string get_XmlLang() { }

	[Address(RVA = "0x1641B74", Offset = "0x1641B74", Length = "0x44")]
	[Token(Token = "0x600096A")]
	public virtual XmlSpace get_XmlSpace() { }

	[Address(RVA = "0x1641CAC", Offset = "0x1641CAC", Length = "0x40")]
	[Token(Token = "0x600096F")]
	public virtual string GetAttribute(string name, string namespaceURI) { }

	[Address(RVA = "0x1641C84", Offset = "0x1641C84", Length = "0x28")]
	[Token(Token = "0x600096E")]
	public virtual string GetAttribute(string name) { }

	[Address(RVA = "0x1641CEC", Offset = "0x1641CEC", Length = "0x6C")]
	[Token(Token = "0x6000970")]
	public virtual string GetAttribute(int attributeIndex) { }

	[Address(RVA = "0x164196C", Offset = "0x164196C", Length = "0x10")]
	[Token(Token = "0x600095E")]
	internal bool IsInReadingStates() { }

	[Address(RVA = "0x16427F8", Offset = "0x16427F8", Length = "0x38")]
	[Token(Token = "0x6000984")]
	public virtual string LookupNamespace(string prefix) { }

	[Address(RVA = "0x1641D58", Offset = "0x1641D58", Length = "0xD8")]
	[Token(Token = "0x6000971")]
	public virtual bool MoveToAttribute(string name) { }

	[Address(RVA = "0x1641E50", Offset = "0x1641E50", Length = "0x1C8")]
	[Token(Token = "0x6000972")]
	public virtual void MoveToAttribute(int attributeIndex) { }

	[Address(RVA = "0x16421C0", Offset = "0x16421C0", Length = "0xD4")]
	[Token(Token = "0x6000975")]
	public virtual bool MoveToElement() { }

	[Address(RVA = "0x1642018", Offset = "0x1642018", Length = "0xD0")]
	[Token(Token = "0x6000973")]
	public virtual bool MoveToFirstAttribute() { }

	[Address(RVA = "0x16420E8", Offset = "0x16420E8", Length = "0xD8")]
	[Token(Token = "0x6000974")]
	public virtual bool MoveToNextAttribute() { }

	[Address(RVA = "0x164229C", Offset = "0x164229C", Length = "0x104")]
	[Token(Token = "0x6000977")]
	private bool Read(bool fSkipChildren) { }

	[Address(RVA = "0x1642294", Offset = "0x1642294", Length = "0x8")]
	[Token(Token = "0x6000976")]
	public virtual bool Read() { }

	[Address(RVA = "0x16428AC", Offset = "0x16428AC", Length = "0x4C")]
	[Token(Token = "0x6000986")]
	public virtual bool ReadAttributeValue() { }

	[Address(RVA = "0x1642668", Offset = "0x1642668", Length = "0x70")]
	[Token(Token = "0x600097A")]
	private bool ReadAtZeroLevel(bool fSkipChildren) { }

	[Address(RVA = "0x1642564", Offset = "0x1642564", Length = "0xEC")]
	[Token(Token = "0x600097B")]
	private bool ReadForward(bool fSkipChildren) { }

	[Address(RVA = "0x16423A0", Offset = "0x16423A0", Length = "0x1A4")]
	[Token(Token = "0x6000978")]
	private bool ReadNextNode(bool fSkipChildren) { }

	[Address(RVA = "0x1642718", Offset = "0x1642718", Length = "0xA4")]
	[Token(Token = "0x6000981")]
	public virtual string ReadString() { }

	[Address(RVA = "0x1642544", Offset = "0x1642544", Length = "0x20")]
	[Token(Token = "0x600097C")]
	private void ReSetReadingMarks() { }

	[Address(RVA = "0x1642830", Offset = "0x1642830", Length = "0x7C")]
	[Token(Token = "0x6000985")]
	public virtual void ResolveEntity() { }

	[Address(RVA = "0x1642650", Offset = "0x1642650", Length = "0x18")]
	[Token(Token = "0x6000979")]
	private void SetEndOfFile() { }

	[Address(RVA = "0x1642710", Offset = "0x1642710", Length = "0x8")]
	[Token(Token = "0x6000980")]
	public virtual void Skip() { }

	[Address(RVA = "0x16428F8", Offset = "0x16428F8", Length = "0x14")]
	[Token(Token = "0x6000988")]
	private override IDictionary<String, String> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Address(RVA = "0x1642920", Offset = "0x1642920", Length = "0x60")]
	[Token(Token = "0x600098A")]
	private override string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	[Address(RVA = "0x164290C", Offset = "0x164290C", Length = "0x14")]
	[Token(Token = "0x6000989")]
	private override string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

}

