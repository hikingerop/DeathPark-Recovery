namespace System.Xml;

[Token(Token = "0x2000052")]
public sealed class XmlReaderSettings
{
	[Token(Token = "0x40001CA")]
	private static Nullable<Boolean> s_enableLegacyXmlSettings; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001B6")]
	private bool useAsync; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001B7")]
	private XmlNameTable nameTable; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001B8")]
	private XmlResolver xmlResolver; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001B9")]
	private int lineNumberOffset; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40001BA")]
	private int linePositionOffset; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001BB")]
	private ConformanceLevel conformanceLevel; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40001BC")]
	private bool checkCharacters; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001BD")]
	private long maxCharactersInDocument; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001BE")]
	private long maxCharactersFromEntities; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001BF")]
	private bool ignoreWhitespace; //Field offset: 0x48
	[FieldOffset(Offset = "0x49")]
	[Token(Token = "0x40001C0")]
	private bool ignorePIs; //Field offset: 0x49
	[FieldOffset(Offset = "0x4A")]
	[Token(Token = "0x40001C1")]
	private bool ignoreComments; //Field offset: 0x4A
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40001C2")]
	private DtdProcessing dtdProcessing; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001C3")]
	private ValidationType validationType; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40001C4")]
	private XmlSchemaValidationFlags validationFlags; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40001C5")]
	private XmlSchemaSet schemas; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40001C6")]
	private ValidationEventHandler valEventHandler; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40001C7")]
	private bool closeInput; //Field offset: 0x68
	[FieldOffset(Offset = "0x69")]
	[Token(Token = "0x40001C8")]
	private bool isReadOnly; //Field offset: 0x69
	[CompilerGenerated]
	[FieldOffset(Offset = "0x6A")]
	[Token(Token = "0x40001C9")]
	private bool <IsXmlResolverSet>k__BackingField; //Field offset: 0x6A

	[Token(Token = "0x170000A7")]
	public bool Async
	{
		[Address(RVA = "0x1610FD4", Offset = "0x1610FD4", Length = "0x8")]
		[Token(Token = "0x600036F")]
		 get { } //Length: 8
		[Address(RVA = "0x16079EC", Offset = "0x16079EC", Length = "0x60")]
		[Token(Token = "0x6000370")]
		 set { } //Length: 96
	}

	[Token(Token = "0x170000AE")]
	public bool CheckCharacters
	{
		[Address(RVA = "0x1611314", Offset = "0x1611314", Length = "0x8")]
		[Token(Token = "0x600037E")]
		 get { } //Length: 8
		[Address(RVA = "0x161131C", Offset = "0x161131C", Length = "0x60")]
		[Token(Token = "0x600037F")]
		 set { } //Length: 96
	}

	[Token(Token = "0x170000B5")]
	public bool CloseInput
	{
		[Address(RVA = "0x16116C8", Offset = "0x16116C8", Length = "0x8")]
		[Token(Token = "0x600038C")]
		 get { } //Length: 8
		[Address(RVA = "0x16116D0", Offset = "0x16116D0", Length = "0x60")]
		[Token(Token = "0x600038D")]
		 set { } //Length: 96
	}

	[Token(Token = "0x170000AD")]
	public ConformanceLevel ConformanceLevel
	{
		[Address(RVA = "0x1611260", Offset = "0x1611260", Length = "0x8")]
		[Token(Token = "0x600037C")]
		 get { } //Length: 8
		[Address(RVA = "0x1611268", Offset = "0x1611268", Length = "0xAC")]
		[Token(Token = "0x600037D")]
		 set { } //Length: 172
	}

	[Token(Token = "0x170000B4")]
	public DtdProcessing DtdProcessing
	{
		[Address(RVA = "0x1611614", Offset = "0x1611614", Length = "0x8")]
		[Token(Token = "0x600038A")]
		 get { } //Length: 8
		[Address(RVA = "0x161161C", Offset = "0x161161C", Length = "0xAC")]
		[Token(Token = "0x600038B")]
		 set { } //Length: 172
	}

	[Token(Token = "0x170000B3")]
	public bool IgnoreComments
	{
		[Address(RVA = "0x16115AC", Offset = "0x16115AC", Length = "0x8")]
		[Token(Token = "0x6000388")]
		 get { } //Length: 8
		[Address(RVA = "0x16115B4", Offset = "0x16115B4", Length = "0x60")]
		[Token(Token = "0x6000389")]
		 set { } //Length: 96
	}

	[Token(Token = "0x170000B2")]
	public bool IgnoreProcessingInstructions
	{
		[Address(RVA = "0x1611544", Offset = "0x1611544", Length = "0x8")]
		[Token(Token = "0x6000386")]
		 get { } //Length: 8
		[Address(RVA = "0x161154C", Offset = "0x161154C", Length = "0x60")]
		[Token(Token = "0x6000387")]
		 set { } //Length: 96
	}

	[Token(Token = "0x170000B1")]
	public bool IgnoreWhitespace
	{
		[Address(RVA = "0x16114DC", Offset = "0x16114DC", Length = "0x8")]
		[Token(Token = "0x6000384")]
		 get { } //Length: 8
		[Address(RVA = "0x16114E4", Offset = "0x16114E4", Length = "0x60")]
		[Token(Token = "0x6000385")]
		 set { } //Length: 96
	}

	[Token(Token = "0x170000A9")]
	internal bool IsXmlResolverSet
	{
		[Address(RVA = "0x16110EC", Offset = "0x16110EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000373")]
		internal get { } //Length: 8
		[Address(RVA = "0x16110F4", Offset = "0x16110F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000374")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170000AB")]
	public int LineNumberOffset
	{
		[Address(RVA = "0x1611198", Offset = "0x1611198", Length = "0x8")]
		[Token(Token = "0x6000378")]
		 get { } //Length: 8
		[Address(RVA = "0x16111A0", Offset = "0x16111A0", Length = "0x5C")]
		[Token(Token = "0x6000379")]
		 set { } //Length: 92
	}

	[Token(Token = "0x170000AC")]
	public int LinePositionOffset
	{
		[Address(RVA = "0x16111FC", Offset = "0x16111FC", Length = "0x8")]
		[Token(Token = "0x600037A")]
		 get { } //Length: 8
		[Address(RVA = "0x1611204", Offset = "0x1611204", Length = "0x5C")]
		[Token(Token = "0x600037B")]
		 set { } //Length: 92
	}

	[Token(Token = "0x170000B0")]
	public long MaxCharactersFromEntities
	{
		[Address(RVA = "0x161142C", Offset = "0x161142C", Length = "0x8")]
		[Token(Token = "0x6000382")]
		 get { } //Length: 8
		[Address(RVA = "0x1611434", Offset = "0x1611434", Length = "0xA8")]
		[Token(Token = "0x6000383")]
		 set { } //Length: 168
	}

	[Token(Token = "0x170000AF")]
	public long MaxCharactersInDocument
	{
		[Address(RVA = "0x161137C", Offset = "0x161137C", Length = "0x8")]
		[Token(Token = "0x6000380")]
		 get { } //Length: 8
		[Address(RVA = "0x1611384", Offset = "0x1611384", Length = "0xA8")]
		[Token(Token = "0x6000381")]
		 set { } //Length: 168
	}

	[Token(Token = "0x170000A8")]
	public XmlNameTable NameTable
	{
		[Address(RVA = "0x1611088", Offset = "0x1611088", Length = "0x8")]
		[Token(Token = "0x6000371")]
		 get { } //Length: 8
		[Address(RVA = "0x1611090", Offset = "0x1611090", Length = "0x5C")]
		[Token(Token = "0x6000372")]
		 set { } //Length: 92
	}

	[Token(Token = "0x170000B9")]
	internal bool ReadOnly
	{
		[Address(RVA = "0x1611960", Offset = "0x1611960", Length = "0x8")]
		[Token(Token = "0x6000398")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170000B8")]
	public XmlSchemaSet Schemas
	{
		[Address(RVA = "0x1611898", Offset = "0x1611898", Length = "0x64")]
		[Token(Token = "0x6000392")]
		 get { } //Length: 100
		[Address(RVA = "0x16118FC", Offset = "0x16118FC", Length = "0x5C")]
		[Token(Token = "0x6000393")]
		 set { } //Length: 92
	}

	[Token(Token = "0x170000B7")]
	public XmlSchemaValidationFlags ValidationFlags
	{
		[Address(RVA = "0x16117E4", Offset = "0x16117E4", Length = "0x8")]
		[Token(Token = "0x6000390")]
		 get { } //Length: 8
		[Address(RVA = "0x16117EC", Offset = "0x16117EC", Length = "0xAC")]
		[Token(Token = "0x6000391")]
		 set { } //Length: 172
	}

	[Token(Token = "0x170000B6")]
	public ValidationType ValidationType
	{
		[Address(RVA = "0x1611730", Offset = "0x1611730", Length = "0x8")]
		[Token(Token = "0x600038E")]
		 get { } //Length: 8
		[Address(RVA = "0x1611738", Offset = "0x1611738", Length = "0xAC")]
		[Token(Token = "0x600038F")]
		 set { } //Length: 172
	}

	[Token(Token = "0x170000AA")]
	public XmlResolver XmlResolver
	{
		[Address(RVA = "0x16110FC", Offset = "0x16110FC", Length = "0x64")]
		[Token(Token = "0x6000375")]
		 set { } //Length: 100
	}

	[Address(RVA = "0x16079CC", Offset = "0x16079CC", Length = "0x20")]
	[Token(Token = "0x600036E")]
	public XmlReaderSettings() { }

	[Address(RVA = "0x1610E74", Offset = "0x1610E74", Length = "0xFC")]
	[Token(Token = "0x600039D")]
	internal XmlReader AddValidation(XmlReader reader) { }

	[Address(RVA = "0x1610FDC", Offset = "0x1610FDC", Length = "0xAC")]
	[Token(Token = "0x6000399")]
	private void CheckReadOnly(string propertyName) { }

	[Address(RVA = "0x1607964", Offset = "0x1607964", Length = "0x68")]
	[Token(Token = "0x6000394")]
	public XmlReaderSettings Clone() { }

	[Address(RVA = "0x1611B60", Offset = "0x1611B60", Length = "0x54")]
	[Token(Token = "0x600039C")]
	private static XmlResolver CreateDefaultResolver() { }

	[Address(RVA = "0x1611BB4", Offset = "0x1611BB4", Length = "0x78")]
	[Token(Token = "0x600039E")]
	private XmlValidatingReaderImpl CreateDtdValidatingReader(XmlReader baseReader) { }

	[Address(RVA = "0x16109CC", Offset = "0x16109CC", Length = "0x114")]
	[Token(Token = "0x6000397")]
	internal XmlReader CreateReader(TextReader input, string baseUriString, XmlParserContext inputContext) { }

	[Address(RVA = "0x16107A4", Offset = "0x16107A4", Length = "0x19C")]
	[Token(Token = "0x6000396")]
	internal XmlReader CreateReader(Stream input, Uri baseUri, string baseUriString, XmlParserContext inputContext) { }

	[Address(RVA = "0x16119EC", Offset = "0x16119EC", Length = "0x174")]
	[Token(Token = "0x600039F")]
	internal static bool EnableLegacyXmlSettings() { }

	[Address(RVA = "0x1610FD4", Offset = "0x1610FD4", Length = "0x8")]
	[Token(Token = "0x600036F")]
	public bool get_Async() { }

	[Address(RVA = "0x1611314", Offset = "0x1611314", Length = "0x8")]
	[Token(Token = "0x600037E")]
	public bool get_CheckCharacters() { }

	[Address(RVA = "0x16116C8", Offset = "0x16116C8", Length = "0x8")]
	[Token(Token = "0x600038C")]
	public bool get_CloseInput() { }

	[Address(RVA = "0x1611260", Offset = "0x1611260", Length = "0x8")]
	[Token(Token = "0x600037C")]
	public ConformanceLevel get_ConformanceLevel() { }

	[Address(RVA = "0x1611614", Offset = "0x1611614", Length = "0x8")]
	[Token(Token = "0x600038A")]
	public DtdProcessing get_DtdProcessing() { }

	[Address(RVA = "0x16115AC", Offset = "0x16115AC", Length = "0x8")]
	[Token(Token = "0x6000388")]
	public bool get_IgnoreComments() { }

	[Address(RVA = "0x1611544", Offset = "0x1611544", Length = "0x8")]
	[Token(Token = "0x6000386")]
	public bool get_IgnoreProcessingInstructions() { }

	[Address(RVA = "0x16114DC", Offset = "0x16114DC", Length = "0x8")]
	[Token(Token = "0x6000384")]
	public bool get_IgnoreWhitespace() { }

	[Address(RVA = "0x16110EC", Offset = "0x16110EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000373")]
	internal bool get_IsXmlResolverSet() { }

	[Address(RVA = "0x1611198", Offset = "0x1611198", Length = "0x8")]
	[Token(Token = "0x6000378")]
	public int get_LineNumberOffset() { }

	[Address(RVA = "0x16111FC", Offset = "0x16111FC", Length = "0x8")]
	[Token(Token = "0x600037A")]
	public int get_LinePositionOffset() { }

	[Address(RVA = "0x161142C", Offset = "0x161142C", Length = "0x8")]
	[Token(Token = "0x6000382")]
	public long get_MaxCharactersFromEntities() { }

	[Address(RVA = "0x161137C", Offset = "0x161137C", Length = "0x8")]
	[Token(Token = "0x6000380")]
	public long get_MaxCharactersInDocument() { }

	[Address(RVA = "0x1611088", Offset = "0x1611088", Length = "0x8")]
	[Token(Token = "0x6000371")]
	public XmlNameTable get_NameTable() { }

	[Address(RVA = "0x1611898", Offset = "0x1611898", Length = "0x64")]
	[Token(Token = "0x6000392")]
	public XmlSchemaSet get_Schemas() { }

	[Address(RVA = "0x16117E4", Offset = "0x16117E4", Length = "0x8")]
	[Token(Token = "0x6000390")]
	public XmlSchemaValidationFlags get_ValidationFlags() { }

	[Address(RVA = "0x1611730", Offset = "0x1611730", Length = "0x8")]
	[Token(Token = "0x600038E")]
	public ValidationType get_ValidationType() { }

	[Address(RVA = "0x1611958", Offset = "0x1611958", Length = "0x8")]
	[Token(Token = "0x6000395")]
	internal ValidationEventHandler GetEventHandler() { }

	[Address(RVA = "0x1611160", Offset = "0x1611160", Length = "0x8")]
	[Token(Token = "0x6000376")]
	internal XmlResolver GetXmlResolver() { }

	[Address(RVA = "0x1611168", Offset = "0x1611168", Length = "0x30")]
	[Token(Token = "0x6000377")]
	internal XmlResolver GetXmlResolver_CheckConfig() { }

	[Address(RVA = "0x1611968", Offset = "0x1611968", Length = "0x84")]
	[Token(Token = "0x600039B")]
	private void Initialize(XmlResolver resolver) { }

	[Address(RVA = "0x1610FCC", Offset = "0x1610FCC", Length = "0x8")]
	[Token(Token = "0x600039A")]
	private void Initialize() { }

	[Address(RVA = "0x16079EC", Offset = "0x16079EC", Length = "0x60")]
	[Token(Token = "0x6000370")]
	public void set_Async(bool value) { }

	[Address(RVA = "0x161131C", Offset = "0x161131C", Length = "0x60")]
	[Token(Token = "0x600037F")]
	public void set_CheckCharacters(bool value) { }

	[Address(RVA = "0x16116D0", Offset = "0x16116D0", Length = "0x60")]
	[Token(Token = "0x600038D")]
	public void set_CloseInput(bool value) { }

	[Address(RVA = "0x1611268", Offset = "0x1611268", Length = "0xAC")]
	[Token(Token = "0x600037D")]
	public void set_ConformanceLevel(ConformanceLevel value) { }

	[Address(RVA = "0x161161C", Offset = "0x161161C", Length = "0xAC")]
	[Token(Token = "0x600038B")]
	public void set_DtdProcessing(DtdProcessing value) { }

	[Address(RVA = "0x16115B4", Offset = "0x16115B4", Length = "0x60")]
	[Token(Token = "0x6000389")]
	public void set_IgnoreComments(bool value) { }

	[Address(RVA = "0x161154C", Offset = "0x161154C", Length = "0x60")]
	[Token(Token = "0x6000387")]
	public void set_IgnoreProcessingInstructions(bool value) { }

	[Address(RVA = "0x16114E4", Offset = "0x16114E4", Length = "0x60")]
	[Token(Token = "0x6000385")]
	public void set_IgnoreWhitespace(bool value) { }

	[Address(RVA = "0x16110F4", Offset = "0x16110F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000374")]
	internal void set_IsXmlResolverSet(bool value) { }

	[Address(RVA = "0x16111A0", Offset = "0x16111A0", Length = "0x5C")]
	[Token(Token = "0x6000379")]
	public void set_LineNumberOffset(int value) { }

	[Address(RVA = "0x1611204", Offset = "0x1611204", Length = "0x5C")]
	[Token(Token = "0x600037B")]
	public void set_LinePositionOffset(int value) { }

	[Address(RVA = "0x1611434", Offset = "0x1611434", Length = "0xA8")]
	[Token(Token = "0x6000383")]
	public void set_MaxCharactersFromEntities(long value) { }

	[Address(RVA = "0x1611384", Offset = "0x1611384", Length = "0xA8")]
	[Token(Token = "0x6000381")]
	public void set_MaxCharactersInDocument(long value) { }

	[Address(RVA = "0x1611090", Offset = "0x1611090", Length = "0x5C")]
	[Token(Token = "0x6000372")]
	public void set_NameTable(XmlNameTable value) { }

	[Address(RVA = "0x1611960", Offset = "0x1611960", Length = "0x8")]
	[Token(Token = "0x6000398")]
	internal void set_ReadOnly(bool value) { }

	[Address(RVA = "0x16118FC", Offset = "0x16118FC", Length = "0x5C")]
	[Token(Token = "0x6000393")]
	public void set_Schemas(XmlSchemaSet value) { }

	[Address(RVA = "0x16117EC", Offset = "0x16117EC", Length = "0xAC")]
	[Token(Token = "0x6000391")]
	public void set_ValidationFlags(XmlSchemaValidationFlags value) { }

	[Address(RVA = "0x1611738", Offset = "0x1611738", Length = "0xAC")]
	[Token(Token = "0x600038F")]
	public void set_ValidationType(ValidationType value) { }

	[Address(RVA = "0x16110FC", Offset = "0x16110FC", Length = "0x64")]
	[Token(Token = "0x6000375")]
	public void set_XmlResolver(XmlResolver value) { }

}

