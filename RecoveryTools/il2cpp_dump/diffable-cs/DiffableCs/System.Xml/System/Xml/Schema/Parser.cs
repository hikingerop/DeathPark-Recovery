namespace System.Xml.Schema;

[Token(Token = "0x20001CE")]
internal sealed class Parser
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400088F")]
	private SchemaType schemaType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000890")]
	private XmlNameTable nameTable; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000891")]
	private SchemaNames schemaNames; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000892")]
	private ValidationEventHandler eventHandler; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000893")]
	private XmlNamespaceManager namespaceManager; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000894")]
	private XmlReader reader; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000895")]
	private PositionInfo positionInfo; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000896")]
	private bool isProcessNamespaces; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000897")]
	private int schemaXmlDepth; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000898")]
	private int markupDepth; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000899")]
	private SchemaBuilder builder; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400089A")]
	private XmlSchema schema; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400089B")]
	private SchemaInfo xdrSchema; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400089C")]
	private XmlResolver xmlResolver; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400089D")]
	private XmlDocument dummyDocument; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400089E")]
	private bool processMarkup; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400089F")]
	private XmlNode parentNode; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40008A0")]
	private XmlNamespaceManager annotationNSManager; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40008A1")]
	private string xmlns; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40008A2")]
	private XmlCharType xmlCharType; //Field offset: 0xA0

	[Token(Token = "0x170004D3")]
	public SchemaInfo XdrSchema
	{
		[Address(RVA = "0x156ACA4", Offset = "0x156ACA4", Length = "0x8")]
		[Token(Token = "0x60011BA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170004D2")]
	internal XmlResolver XmlResolver
	{
		[Address(RVA = "0x156AC9C", Offset = "0x156AC9C", Length = "0x8")]
		[Token(Token = "0x60011B9")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004D1")]
	public XmlSchema XmlSchema
	{
		[Address(RVA = "0x156AC94", Offset = "0x156AC94", Length = "0x8")]
		[Token(Token = "0x60011B8")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x156A070", Offset = "0x156A070", Length = "0xB4")]
	[Token(Token = "0x60011B3")]
	public Parser(SchemaType schemaType, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler) { }

	[Address(RVA = "0x156AB88", Offset = "0x156AB88", Length = "0x104")]
	[Token(Token = "0x60011B6")]
	private bool CheckSchemaRoot(SchemaType rootType, out string code) { }

	[Address(RVA = "0x156B450", Offset = "0x156B450", Length = "0x110")]
	[Token(Token = "0x60011BE")]
	private XmlAttribute CreateXmlNsAttribute(string prefix, string value) { }

	[Address(RVA = "0x156AC8C", Offset = "0x156AC8C", Length = "0x8")]
	[Token(Token = "0x60011B7")]
	public SchemaType FinishParsing() { }

	[Address(RVA = "0x156ACA4", Offset = "0x156ACA4", Length = "0x8")]
	[Token(Token = "0x60011BA")]
	public SchemaInfo get_XdrSchema() { }

	[Address(RVA = "0x156AC94", Offset = "0x156AC94", Length = "0x8")]
	[Token(Token = "0x60011B8")]
	public XmlSchema get_XmlSchema() { }

	[Address(RVA = "0x156B2DC", Offset = "0x156B2DC", Length = "0x174")]
	[Token(Token = "0x60011BF")]
	private XmlAttribute LoadAttributeNode() { }

	[Address(RVA = "0x156AF18", Offset = "0x156AF18", Length = "0x3C4")]
	[Token(Token = "0x60011BD")]
	private XmlElement LoadElementNode(bool root) { }

	[Address(RVA = "0x156B560", Offset = "0x156B560", Length = "0x1E8")]
	[Token(Token = "0x60011C0")]
	private XmlEntityReference LoadEntityReferenceInAttribute() { }

	[Address(RVA = "0x156A124", Offset = "0x156A124", Length = "0x50")]
	[Token(Token = "0x60011B4")]
	public SchemaType Parse(XmlReader reader, string targetNamespace) { }

	[Address(RVA = "0x156A524", Offset = "0x156A524", Length = "0x664")]
	[Token(Token = "0x60011BB")]
	public bool ParseReaderNode() { }

	[Address(RVA = "0x156ACAC", Offset = "0x156ACAC", Length = "0x26C")]
	[Token(Token = "0x60011BC")]
	private void ProcessAppInfoDocMarkup(bool root) { }

	[Address(RVA = "0x156AC9C", Offset = "0x156AC9C", Length = "0x8")]
	[Token(Token = "0x60011B9")]
	internal void set_XmlResolver(XmlResolver value) { }

	[Address(RVA = "0x156A174", Offset = "0x156A174", Length = "0x3B0")]
	[Token(Token = "0x60011B5")]
	public void StartParsing(XmlReader reader, string targetNamespace) { }

}

