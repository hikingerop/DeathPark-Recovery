namespace System.Xml;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Token(Token = "0x2000055")]
public class XmlTextReader : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001D5")]
	private XmlTextReaderImpl impl; //Field offset: 0x10

	[Token(Token = "0x170000C9")]
	public virtual int AttributeCount
	{
		[Address(RVA = "0x1613330", Offset = "0x1613330", Length = "0x20")]
		[Token(Token = "0x60003C2")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000C3")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x1613270", Offset = "0x1613270", Length = "0x20")]
		[Token(Token = "0x60003BC")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000CE")]
	public virtual bool CanReadValueChunk
	{
		[Address(RVA = "0x1613590", Offset = "0x1613590", Length = "0x8")]
		[Token(Token = "0x60003D5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000CD")]
	public virtual bool CanResolveEntity
	{
		[Address(RVA = "0x1613568", Offset = "0x1613568", Length = "0x8")]
		[Token(Token = "0x60003D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C2")]
	public virtual int Depth
	{
		[Address(RVA = "0x1613254", Offset = "0x1613254", Length = "0x1C")]
		[Token(Token = "0x60003BB")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170000D9")]
	internal virtual IDtdInfo DtdInfo
	{
		[Address(RVA = "0x1613708", Offset = "0x1613708", Length = "0x20")]
		[Token(Token = "0x60003E6")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x170000D4")]
	public EntityHandling EntityHandling
	{
		[Address(RVA = "0x1613694", Offset = "0x1613694", Length = "0x18")]
		[Token(Token = "0x60003E1")]
		 set { } //Length: 24
	}

	[Token(Token = "0x170000CA")]
	public virtual bool EOF
	{
		[Address(RVA = "0x1613490", Offset = "0x1613490", Length = "0x20")]
		[Token(Token = "0x60003CD")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000D6")]
	internal XmlTextReaderImpl Impl
	{
		[Address(RVA = "0x16136C4", Offset = "0x16136C4", Length = "0x8")]
		[Token(Token = "0x60003E3")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000C5")]
	public virtual bool IsDefault
	{
		[Address(RVA = "0x16132B0", Offset = "0x16132B0", Length = "0x20")]
		[Token(Token = "0x60003BE")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000C4")]
	public virtual bool IsEmptyElement
	{
		[Address(RVA = "0x1613290", Offset = "0x1613290", Length = "0x20")]
		[Token(Token = "0x60003BD")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000CF")]
	public override int LineNumber
	{
		[Address(RVA = "0x16135C8", Offset = "0x16135C8", Length = "0x18")]
		[Token(Token = "0x60003D8")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000D0")]
	public override int LinePosition
	{
		[Address(RVA = "0x16135E0", Offset = "0x16135E0", Length = "0x18")]
		[Token(Token = "0x60003D9")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000BE")]
	public virtual string LocalName
	{
		[Address(RVA = "0x16131E4", Offset = "0x16131E4", Length = "0x1C")]
		[Token(Token = "0x60003B7")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170000BD")]
	public virtual string Name
	{
		[Address(RVA = "0x16131C8", Offset = "0x16131C8", Length = "0x1C")]
		[Token(Token = "0x60003B6")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170000D7")]
	internal virtual XmlNamespaceManager NamespaceManager
	{
		[Address(RVA = "0x16136CC", Offset = "0x16136CC", Length = "0x20")]
		[Token(Token = "0x60003E4")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x170000D1")]
	public bool Namespaces
	{
		[Address(RVA = "0x1610540", Offset = "0x1610540", Length = "0x18")]
		[Token(Token = "0x60003DD")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000BF")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x1613200", Offset = "0x1613200", Length = "0x1C")]
		[Token(Token = "0x60003B8")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170000CC")]
	public virtual XmlNameTable NameTable
	{
		[Address(RVA = "0x1613510", Offset = "0x1613510", Length = "0x20")]
		[Token(Token = "0x60003D1")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000BC")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x16131AC", Offset = "0x16131AC", Length = "0x1C")]
		[Token(Token = "0x60003B5")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170000D2")]
	public bool Normalization
	{
		[Address(RVA = "0x1613648", Offset = "0x1613648", Length = "0x18")]
		[Token(Token = "0x60003DE")]
		 get { } //Length: 24
		[Address(RVA = "0x1613660", Offset = "0x1613660", Length = "0x1C")]
		[Token(Token = "0x60003DF")]
		 set { } //Length: 28
	}

	[Token(Token = "0x170000C0")]
	public virtual string Prefix
	{
		[Address(RVA = "0x161321C", Offset = "0x161321C", Length = "0x1C")]
		[Token(Token = "0x60003B9")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170000C6")]
	public virtual char QuoteChar
	{
		[Address(RVA = "0x16132D0", Offset = "0x16132D0", Length = "0x20")]
		[Token(Token = "0x60003BF")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000CB")]
	public virtual ReadState ReadState
	{
		[Address(RVA = "0x16134D0", Offset = "0x16134D0", Length = "0x20")]
		[Token(Token = "0x60003CF")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000C1")]
	public virtual string Value
	{
		[Address(RVA = "0x1613238", Offset = "0x1613238", Length = "0x1C")]
		[Token(Token = "0x60003BA")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170000D3")]
	public WhitespaceHandling WhitespaceHandling
	{
		[Address(RVA = "0x161367C", Offset = "0x161367C", Length = "0x18")]
		[Token(Token = "0x60003E0")]
		 set { } //Length: 24
	}

	[Token(Token = "0x170000C8")]
	public virtual string XmlLang
	{
		[Address(RVA = "0x1613310", Offset = "0x1613310", Length = "0x20")]
		[Token(Token = "0x60003C1")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000D5")]
	public XmlResolver XmlResolver
	{
		[Address(RVA = "0x16136AC", Offset = "0x16136AC", Length = "0x18")]
		[Token(Token = "0x60003E2")]
		 set { } //Length: 24
	}

	[Token(Token = "0x170000C7")]
	public virtual XmlSpace XmlSpace
	{
		[Address(RVA = "0x16132F0", Offset = "0x16132F0", Length = "0x20")]
		[Token(Token = "0x60003C0")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000D8")]
	internal bool XmlValidatingReaderCompatibilityMode
	{
		[Address(RVA = "0x16136EC", Offset = "0x16136EC", Length = "0x1C")]
		[Token(Token = "0x60003E5")]
		internal set { } //Length: 28
	}

	[Address(RVA = "0x1612EFC", Offset = "0x1612EFC", Length = "0xA4")]
	[Token(Token = "0x60003B1")]
	public XmlTextReader(Stream input) { }

	[Address(RVA = "0x1612FA0", Offset = "0x1612FA0", Length = "0xBC")]
	[Token(Token = "0x60003B2")]
	public XmlTextReader(string url, Stream input, XmlNameTable nt) { }

	[Address(RVA = "0x161305C", Offset = "0x161305C", Length = "0xA4")]
	[Token(Token = "0x60003B3")]
	public XmlTextReader(TextReader input) { }

	[Address(RVA = "0x1613100", Offset = "0x1613100", Length = "0xAC")]
	[Token(Token = "0x60003B4")]
	public XmlTextReader(TextReader input, XmlNameTable nt) { }

	[Address(RVA = "0x16134B0", Offset = "0x16134B0", Length = "0x20")]
	[Token(Token = "0x60003CE")]
	public virtual void Close() { }

	[Address(RVA = "0x1613330", Offset = "0x1613330", Length = "0x20")]
	[Token(Token = "0x60003C2")]
	public virtual int get_AttributeCount() { }

	[Address(RVA = "0x1613270", Offset = "0x1613270", Length = "0x20")]
	[Token(Token = "0x60003BC")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x1613590", Offset = "0x1613590", Length = "0x8")]
	[Token(Token = "0x60003D5")]
	public virtual bool get_CanReadValueChunk() { }

	[Address(RVA = "0x1613568", Offset = "0x1613568", Length = "0x8")]
	[Token(Token = "0x60003D3")]
	public virtual bool get_CanResolveEntity() { }

	[Address(RVA = "0x1613254", Offset = "0x1613254", Length = "0x1C")]
	[Token(Token = "0x60003BB")]
	public virtual int get_Depth() { }

	[Address(RVA = "0x1613708", Offset = "0x1613708", Length = "0x20")]
	[Token(Token = "0x60003E6")]
	internal virtual IDtdInfo get_DtdInfo() { }

	[Address(RVA = "0x1613490", Offset = "0x1613490", Length = "0x20")]
	[Token(Token = "0x60003CD")]
	public virtual bool get_EOF() { }

	[Address(RVA = "0x16136C4", Offset = "0x16136C4", Length = "0x8")]
	[Token(Token = "0x60003E3")]
	internal XmlTextReaderImpl get_Impl() { }

	[Address(RVA = "0x16132B0", Offset = "0x16132B0", Length = "0x20")]
	[Token(Token = "0x60003BE")]
	public virtual bool get_IsDefault() { }

	[Address(RVA = "0x1613290", Offset = "0x1613290", Length = "0x20")]
	[Token(Token = "0x60003BD")]
	public virtual bool get_IsEmptyElement() { }

	[Address(RVA = "0x16135C8", Offset = "0x16135C8", Length = "0x18")]
	[Token(Token = "0x60003D8")]
	public override int get_LineNumber() { }

	[Address(RVA = "0x16135E0", Offset = "0x16135E0", Length = "0x18")]
	[Token(Token = "0x60003D9")]
	public override int get_LinePosition() { }

	[Address(RVA = "0x16131E4", Offset = "0x16131E4", Length = "0x1C")]
	[Token(Token = "0x60003B7")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x16131C8", Offset = "0x16131C8", Length = "0x1C")]
	[Token(Token = "0x60003B6")]
	public virtual string get_Name() { }

	[Address(RVA = "0x16136CC", Offset = "0x16136CC", Length = "0x20")]
	[Token(Token = "0x60003E4")]
	internal virtual XmlNamespaceManager get_NamespaceManager() { }

	[Address(RVA = "0x1610540", Offset = "0x1610540", Length = "0x18")]
	[Token(Token = "0x60003DD")]
	public bool get_Namespaces() { }

	[Address(RVA = "0x1613200", Offset = "0x1613200", Length = "0x1C")]
	[Token(Token = "0x60003B8")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x1613510", Offset = "0x1613510", Length = "0x20")]
	[Token(Token = "0x60003D1")]
	public virtual XmlNameTable get_NameTable() { }

	[Address(RVA = "0x16131AC", Offset = "0x16131AC", Length = "0x1C")]
	[Token(Token = "0x60003B5")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1613648", Offset = "0x1613648", Length = "0x18")]
	[Token(Token = "0x60003DE")]
	public bool get_Normalization() { }

	[Address(RVA = "0x161321C", Offset = "0x161321C", Length = "0x1C")]
	[Token(Token = "0x60003B9")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x16132D0", Offset = "0x16132D0", Length = "0x20")]
	[Token(Token = "0x60003BF")]
	public virtual char get_QuoteChar() { }

	[Address(RVA = "0x16134D0", Offset = "0x16134D0", Length = "0x20")]
	[Token(Token = "0x60003CF")]
	public virtual ReadState get_ReadState() { }

	[Address(RVA = "0x1613238", Offset = "0x1613238", Length = "0x1C")]
	[Token(Token = "0x60003BA")]
	public virtual string get_Value() { }

	[Address(RVA = "0x1613310", Offset = "0x1613310", Length = "0x20")]
	[Token(Token = "0x60003C1")]
	public virtual string get_XmlLang() { }

	[Address(RVA = "0x16132F0", Offset = "0x16132F0", Length = "0x20")]
	[Token(Token = "0x60003C0")]
	public virtual XmlSpace get_XmlSpace() { }

	[Address(RVA = "0x1613390", Offset = "0x1613390", Length = "0x20")]
	[Token(Token = "0x60003C5")]
	public virtual string GetAttribute(int i) { }

	[Address(RVA = "0x1613370", Offset = "0x1613370", Length = "0x20")]
	[Token(Token = "0x60003C4")]
	public virtual string GetAttribute(string localName, string namespaceURI) { }

	[Address(RVA = "0x1613350", Offset = "0x1613350", Length = "0x20")]
	[Token(Token = "0x60003C3")]
	public virtual string GetAttribute(string name) { }

	[Address(RVA = "0x16135C0", Offset = "0x16135C0", Length = "0x8")]
	[Token(Token = "0x60003D7")]
	public override bool HasLineInfo() { }

	[Address(RVA = "0x1613530", Offset = "0x1613530", Length = "0x38")]
	[Token(Token = "0x60003D2")]
	public virtual string LookupNamespace(string prefix) { }

	[Address(RVA = "0x16133D0", Offset = "0x16133D0", Length = "0x20")]
	[Token(Token = "0x60003C7")]
	public virtual void MoveToAttribute(int i) { }

	[Address(RVA = "0x16133B0", Offset = "0x16133B0", Length = "0x20")]
	[Token(Token = "0x60003C6")]
	public virtual bool MoveToAttribute(string name) { }

	[Address(RVA = "0x1613430", Offset = "0x1613430", Length = "0x20")]
	[Token(Token = "0x60003CA")]
	public virtual bool MoveToElement() { }

	[Address(RVA = "0x16133F0", Offset = "0x16133F0", Length = "0x20")]
	[Token(Token = "0x60003C8")]
	public virtual bool MoveToFirstAttribute() { }

	[Address(RVA = "0x1613410", Offset = "0x1613410", Length = "0x20")]
	[Token(Token = "0x60003C9")]
	public virtual bool MoveToNextAttribute() { }

	[Address(RVA = "0x1613470", Offset = "0x1613470", Length = "0x20")]
	[Token(Token = "0x60003CC")]
	public virtual bool Read() { }

	[Address(RVA = "0x1613450", Offset = "0x1613450", Length = "0x20")]
	[Token(Token = "0x60003CB")]
	public virtual bool ReadAttributeValue() { }

	[Address(RVA = "0x1613598", Offset = "0x1613598", Length = "0x28")]
	[Token(Token = "0x60003D6")]
	public virtual string ReadString() { }

	[Address(RVA = "0x1613570", Offset = "0x1613570", Length = "0x20")]
	[Token(Token = "0x60003D4")]
	public virtual void ResolveEntity() { }

	[Address(RVA = "0x1613694", Offset = "0x1613694", Length = "0x18")]
	[Token(Token = "0x60003E1")]
	public void set_EntityHandling(EntityHandling value) { }

	[Address(RVA = "0x1613660", Offset = "0x1613660", Length = "0x1C")]
	[Token(Token = "0x60003DF")]
	public void set_Normalization(bool value) { }

	[Address(RVA = "0x161367C", Offset = "0x161367C", Length = "0x18")]
	[Token(Token = "0x60003E0")]
	public void set_WhitespaceHandling(WhitespaceHandling value) { }

	[Address(RVA = "0x16136AC", Offset = "0x16136AC", Length = "0x18")]
	[Token(Token = "0x60003E2")]
	public void set_XmlResolver(XmlResolver value) { }

	[Address(RVA = "0x16136EC", Offset = "0x16136EC", Length = "0x1C")]
	[Token(Token = "0x60003E5")]
	internal void set_XmlValidatingReaderCompatibilityMode(bool value) { }

	[Address(RVA = "0x16134F0", Offset = "0x16134F0", Length = "0x20")]
	[Token(Token = "0x60003D0")]
	public virtual void Skip() { }

	[Address(RVA = "0x16135F8", Offset = "0x16135F8", Length = "0x18")]
	[Token(Token = "0x60003DA")]
	private override IDictionary<String, String> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Address(RVA = "0x1613610", Offset = "0x1613610", Length = "0x20")]
	[Token(Token = "0x60003DB")]
	private override string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	[Address(RVA = "0x1613630", Offset = "0x1613630", Length = "0x18")]
	[Token(Token = "0x60003DC")]
	private override string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

}

