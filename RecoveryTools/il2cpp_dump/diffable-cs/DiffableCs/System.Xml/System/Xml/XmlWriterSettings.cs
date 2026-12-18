namespace System.Xml;

[Token(Token = "0x2000085")]
public sealed class XmlWriterSettings
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003B7")]
	private bool useAsync; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003B8")]
	private Encoding encoding; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003B9")]
	private bool omitXmlDecl; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40003BA")]
	private NewLineHandling newLineHandling; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003BB")]
	private string newLineChars; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40003BC")]
	private TriState indent; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40003BD")]
	private string indentChars; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40003BE")]
	private bool newLineOnAttributes; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[Token(Token = "0x40003BF")]
	private bool closeOutput; //Field offset: 0x41
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40003C0")]
	private NamespaceHandling namespaceHandling; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40003C1")]
	private ConformanceLevel conformanceLevel; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40003C2")]
	private bool checkCharacters; //Field offset: 0x4C
	[FieldOffset(Offset = "0x4D")]
	[Token(Token = "0x40003C3")]
	private bool writeEndDocumentOnClose; //Field offset: 0x4D
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40003C4")]
	private XmlOutputMethod outputMethod; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40003C5")]
	private List<XmlQualifiedName> cdataSections; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40003C6")]
	private bool doNotEscapeUriAttributes; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x40003C7")]
	private bool mergeCDataSections; //Field offset: 0x61
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40003C8")]
	private string mediaType; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40003C9")]
	private string docTypeSystem; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40003CA")]
	private string docTypePublic; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40003CB")]
	private XmlStandalone standalone; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40003CC")]
	private bool autoXmlDecl; //Field offset: 0x84
	[FieldOffset(Offset = "0x85")]
	[Token(Token = "0x40003CD")]
	private bool isReadOnly; //Field offset: 0x85

	[Token(Token = "0x1700016A")]
	public bool Async
	{
		[Address(RVA = "0x1626B84", Offset = "0x1626B84", Length = "0x8")]
		[Token(Token = "0x60006A3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700017F")]
	internal bool AutoXmlDeclaration
	{
		[Address(RVA = "0x1626FD0", Offset = "0x1626FD0", Length = "0x8")]
		[Token(Token = "0x60006BE")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000178")]
	internal List<XmlQualifiedName> CDataSectionElements
	{
		[Address(RVA = "0x1626F98", Offset = "0x1626F98", Length = "0x8")]
		[Token(Token = "0x60006B7")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000174")]
	public bool CheckCharacters
	{
		[Address(RVA = "0x1626DFC", Offset = "0x1626DFC", Length = "0x8")]
		[Token(Token = "0x60006B0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000172")]
	public bool CloseOutput
	{
		[Address(RVA = "0x1626D40", Offset = "0x1626D40", Length = "0x8")]
		[Token(Token = "0x60006AD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000173")]
	public ConformanceLevel ConformanceLevel
	{
		[Address(RVA = "0x1626D48", Offset = "0x1626D48", Length = "0x8")]
		[Token(Token = "0x60006AE")]
		 get { } //Length: 8
		[Address(RVA = "0x1626D50", Offset = "0x1626D50", Length = "0xAC")]
		[Token(Token = "0x60006AF")]
		 set { } //Length: 172
	}

	[Token(Token = "0x1700017D")]
	internal string DocTypePublic
	{
		[Address(RVA = "0x1626FC0", Offset = "0x1626FC0", Length = "0x8")]
		[Token(Token = "0x60006BC")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700017C")]
	internal string DocTypeSystem
	{
		[Address(RVA = "0x1626FB8", Offset = "0x1626FB8", Length = "0x8")]
		[Token(Token = "0x60006BB")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000179")]
	public bool DoNotEscapeUriAttributes
	{
		[Address(RVA = "0x1626FA0", Offset = "0x1626FA0", Length = "0x8")]
		[Token(Token = "0x60006B8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700016B")]
	public Encoding Encoding
	{
		[Address(RVA = "0x1626B8C", Offset = "0x1626B8C", Length = "0x8")]
		[Token(Token = "0x60006A4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700016F")]
	public bool Indent
	{
		[Address(RVA = "0x1626CB8", Offset = "0x1626CB8", Length = "0x10")]
		[Token(Token = "0x60006A9")]
		 get { } //Length: 16
		[Address(RVA = "0x1626CC8", Offset = "0x1626CC8", Length = "0x68")]
		[Token(Token = "0x60006AA")]
		 set { } //Length: 104
	}

	[Token(Token = "0x17000170")]
	public string IndentChars
	{
		[Address(RVA = "0x1626D30", Offset = "0x1626D30", Length = "0x8")]
		[Token(Token = "0x60006AB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000180")]
	internal TriState IndentInternal
	{
		[Address(RVA = "0x1626FD8", Offset = "0x1626FD8", Length = "0x8")]
		[Token(Token = "0x60006BF")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000181")]
	internal bool IsQuerySpecific
	{
		[Address(RVA = "0x1626FE0", Offset = "0x1626FE0", Length = "0x70")]
		[Token(Token = "0x60006C0")]
		internal get { } //Length: 112
	}

	[Token(Token = "0x1700017B")]
	internal string MediaType
	{
		[Address(RVA = "0x1626FB0", Offset = "0x1626FB0", Length = "0x8")]
		[Token(Token = "0x60006BA")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700017A")]
	internal bool MergeCDataSections
	{
		[Address(RVA = "0x1626FA8", Offset = "0x1626FA8", Length = "0x8")]
		[Token(Token = "0x60006B9")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000175")]
	public NamespaceHandling NamespaceHandling
	{
		[Address(RVA = "0x1626E04", Offset = "0x1626E04", Length = "0x8")]
		[Token(Token = "0x60006B1")]
		 get { } //Length: 8
		[Address(RVA = "0x1626E0C", Offset = "0x1626E0C", Length = "0xAC")]
		[Token(Token = "0x60006B2")]
		 set { } //Length: 172
	}

	[Token(Token = "0x1700016E")]
	public string NewLineChars
	{
		[Address(RVA = "0x1626CB0", Offset = "0x1626CB0", Length = "0x8")]
		[Token(Token = "0x60006A8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700016D")]
	public NewLineHandling NewLineHandling
	{
		[Address(RVA = "0x1626CA8", Offset = "0x1626CA8", Length = "0x8")]
		[Token(Token = "0x60006A7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000171")]
	public bool NewLineOnAttributes
	{
		[Address(RVA = "0x1626D38", Offset = "0x1626D38", Length = "0x8")]
		[Token(Token = "0x60006AC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700016C")]
	public bool OmitXmlDeclaration
	{
		[Address(RVA = "0x1626B94", Offset = "0x1626B94", Length = "0x8")]
		[Token(Token = "0x60006A5")]
		 get { } //Length: 8
		[Address(RVA = "0x1626B9C", Offset = "0x1626B9C", Length = "0x60")]
		[Token(Token = "0x60006A6")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000177")]
	public internal XmlOutputMethod OutputMethod
	{
		[Address(RVA = "0x1626EC0", Offset = "0x1626EC0", Length = "0x8")]
		[Token(Token = "0x60006B4")]
		 get { } //Length: 8
		[Address(RVA = "0x1626EC8", Offset = "0x1626EC8", Length = "0x8")]
		[Token(Token = "0x60006B5")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000182")]
	internal bool ReadOnly
	{
		[Address(RVA = "0x1627050", Offset = "0x1627050", Length = "0x8")]
		[Token(Token = "0x60006C3")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700017E")]
	internal XmlStandalone Standalone
	{
		[Address(RVA = "0x1626FC8", Offset = "0x1626FC8", Length = "0x8")]
		[Token(Token = "0x60006BD")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000176")]
	public bool WriteEndDocumentOnClose
	{
		[Address(RVA = "0x1626EB8", Offset = "0x1626EB8", Length = "0x8")]
		[Token(Token = "0x60006B3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1626208", Offset = "0x1626208", Length = "0x84")]
	[Token(Token = "0x60006A2")]
	public XmlWriterSettings() { }

	[Address(RVA = "0x1626BFC", Offset = "0x1626BFC", Length = "0xAC")]
	[Token(Token = "0x60006C4")]
	private void CheckReadOnly(string propertyName) { }

	[Address(RVA = "0x1626ED0", Offset = "0x1626ED0", Length = "0xC8")]
	[Token(Token = "0x60006B6")]
	public XmlWriterSettings Clone() { }

	[Address(RVA = "0x1626768", Offset = "0x1626768", Length = "0x304")]
	[Token(Token = "0x60006C2")]
	internal XmlWriter CreateWriter(TextWriter output) { }

	[Address(RVA = "0x162628C", Offset = "0x162628C", Length = "0x474")]
	[Token(Token = "0x60006C1")]
	internal XmlWriter CreateWriter(Stream output) { }

	[Address(RVA = "0x1626B84", Offset = "0x1626B84", Length = "0x8")]
	[Token(Token = "0x60006A3")]
	public bool get_Async() { }

	[Address(RVA = "0x1626FD0", Offset = "0x1626FD0", Length = "0x8")]
	[Token(Token = "0x60006BE")]
	internal bool get_AutoXmlDeclaration() { }

	[Address(RVA = "0x1626F98", Offset = "0x1626F98", Length = "0x8")]
	[Token(Token = "0x60006B7")]
	internal List<XmlQualifiedName> get_CDataSectionElements() { }

	[Address(RVA = "0x1626DFC", Offset = "0x1626DFC", Length = "0x8")]
	[Token(Token = "0x60006B0")]
	public bool get_CheckCharacters() { }

	[Address(RVA = "0x1626D40", Offset = "0x1626D40", Length = "0x8")]
	[Token(Token = "0x60006AD")]
	public bool get_CloseOutput() { }

	[Address(RVA = "0x1626D48", Offset = "0x1626D48", Length = "0x8")]
	[Token(Token = "0x60006AE")]
	public ConformanceLevel get_ConformanceLevel() { }

	[Address(RVA = "0x1626FC0", Offset = "0x1626FC0", Length = "0x8")]
	[Token(Token = "0x60006BC")]
	internal string get_DocTypePublic() { }

	[Address(RVA = "0x1626FB8", Offset = "0x1626FB8", Length = "0x8")]
	[Token(Token = "0x60006BB")]
	internal string get_DocTypeSystem() { }

	[Address(RVA = "0x1626FA0", Offset = "0x1626FA0", Length = "0x8")]
	[Token(Token = "0x60006B8")]
	public bool get_DoNotEscapeUriAttributes() { }

	[Address(RVA = "0x1626B8C", Offset = "0x1626B8C", Length = "0x8")]
	[Token(Token = "0x60006A4")]
	public Encoding get_Encoding() { }

	[Address(RVA = "0x1626CB8", Offset = "0x1626CB8", Length = "0x10")]
	[Token(Token = "0x60006A9")]
	public bool get_Indent() { }

	[Address(RVA = "0x1626D30", Offset = "0x1626D30", Length = "0x8")]
	[Token(Token = "0x60006AB")]
	public string get_IndentChars() { }

	[Address(RVA = "0x1626FD8", Offset = "0x1626FD8", Length = "0x8")]
	[Token(Token = "0x60006BF")]
	internal TriState get_IndentInternal() { }

	[Address(RVA = "0x1626FE0", Offset = "0x1626FE0", Length = "0x70")]
	[Token(Token = "0x60006C0")]
	internal bool get_IsQuerySpecific() { }

	[Address(RVA = "0x1626FB0", Offset = "0x1626FB0", Length = "0x8")]
	[Token(Token = "0x60006BA")]
	internal string get_MediaType() { }

	[Address(RVA = "0x1626FA8", Offset = "0x1626FA8", Length = "0x8")]
	[Token(Token = "0x60006B9")]
	internal bool get_MergeCDataSections() { }

	[Address(RVA = "0x1626E04", Offset = "0x1626E04", Length = "0x8")]
	[Token(Token = "0x60006B1")]
	public NamespaceHandling get_NamespaceHandling() { }

	[Address(RVA = "0x1626CB0", Offset = "0x1626CB0", Length = "0x8")]
	[Token(Token = "0x60006A8")]
	public string get_NewLineChars() { }

	[Address(RVA = "0x1626CA8", Offset = "0x1626CA8", Length = "0x8")]
	[Token(Token = "0x60006A7")]
	public NewLineHandling get_NewLineHandling() { }

	[Address(RVA = "0x1626D38", Offset = "0x1626D38", Length = "0x8")]
	[Token(Token = "0x60006AC")]
	public bool get_NewLineOnAttributes() { }

	[Address(RVA = "0x1626B94", Offset = "0x1626B94", Length = "0x8")]
	[Token(Token = "0x60006A5")]
	public bool get_OmitXmlDeclaration() { }

	[Address(RVA = "0x1626EC0", Offset = "0x1626EC0", Length = "0x8")]
	[Token(Token = "0x60006B4")]
	public XmlOutputMethod get_OutputMethod() { }

	[Address(RVA = "0x1626FC8", Offset = "0x1626FC8", Length = "0x8")]
	[Token(Token = "0x60006BD")]
	internal XmlStandalone get_Standalone() { }

	[Address(RVA = "0x1626EB8", Offset = "0x1626EB8", Length = "0x8")]
	[Token(Token = "0x60006B3")]
	public bool get_WriteEndDocumentOnClose() { }

	[Address(RVA = "0x1626A74", Offset = "0x1626A74", Length = "0x110")]
	[Token(Token = "0x60006C5")]
	private void Initialize() { }

	[Address(RVA = "0x1626D50", Offset = "0x1626D50", Length = "0xAC")]
	[Token(Token = "0x60006AF")]
	public void set_ConformanceLevel(ConformanceLevel value) { }

	[Address(RVA = "0x1626CC8", Offset = "0x1626CC8", Length = "0x68")]
	[Token(Token = "0x60006AA")]
	public void set_Indent(bool value) { }

	[Address(RVA = "0x1626E0C", Offset = "0x1626E0C", Length = "0xAC")]
	[Token(Token = "0x60006B2")]
	public void set_NamespaceHandling(NamespaceHandling value) { }

	[Address(RVA = "0x1626B9C", Offset = "0x1626B9C", Length = "0x60")]
	[Token(Token = "0x60006A6")]
	public void set_OmitXmlDeclaration(bool value) { }

	[Address(RVA = "0x1626EC8", Offset = "0x1626EC8", Length = "0x8")]
	[Token(Token = "0x60006B5")]
	internal void set_OutputMethod(XmlOutputMethod value) { }

	[Address(RVA = "0x1627050", Offset = "0x1627050", Length = "0x8")]
	[Token(Token = "0x60006C3")]
	internal void set_ReadOnly(bool value) { }

}

