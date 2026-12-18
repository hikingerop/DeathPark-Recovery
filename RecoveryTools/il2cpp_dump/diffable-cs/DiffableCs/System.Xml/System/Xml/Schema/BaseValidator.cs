namespace System.Xml.Schema;

[Token(Token = "0x2000151")]
internal class BaseValidator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000715")]
	private XmlSchemaCollection schemaCollection; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000716")]
	private IValidationEventHandling eventHandling; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000717")]
	private XmlNameTable nameTable; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000718")]
	private SchemaNames schemaNames; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000719")]
	private PositionInfo positionInfo; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400071A")]
	private XmlResolver xmlResolver; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400071B")]
	private Uri baseUri; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400071C")]
	protected SchemaInfo schemaInfo; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400071D")]
	protected XmlValidatingReaderImpl reader; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400071E")]
	protected XmlQualifiedName elementName; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400071F")]
	protected ValidationState context; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000720")]
	protected StringBuilder textValue; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000721")]
	protected string textString; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000722")]
	protected bool hasSibling; //Field offset: 0x78
	[FieldOffset(Offset = "0x79")]
	[Token(Token = "0x4000723")]
	protected bool checkDatatype; //Field offset: 0x79

	[Token(Token = "0x170003C8")]
	public Uri BaseUri
	{
		[Address(RVA = "0x168E400", Offset = "0x168E400", Length = "0x8")]
		[Token(Token = "0x6000E8F")]
		 get { } //Length: 8
		[Address(RVA = "0x168E408", Offset = "0x168E408", Length = "0x8")]
		[Token(Token = "0x6000E90")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003CB")]
	public IDtdInfo DtdInfo
	{
		[Address(RVA = "0x168E4E8", Offset = "0x168E4E8", Length = "0xD8")]
		[Token(Token = "0x6000E93")]
		 set { } //Length: 216
	}

	[Token(Token = "0x170003C9")]
	public ValidationEventHandler EventHandler
	{
		[Address(RVA = "0x168E410", Offset = "0x168E410", Length = "0xD0")]
		[Token(Token = "0x6000E91")]
		 get { } //Length: 208
	}

	[Token(Token = "0x170003C4")]
	public XmlNameTable NameTable
	{
		[Address(RVA = "0x168E3E0", Offset = "0x168E3E0", Length = "0x8")]
		[Token(Token = "0x6000E8A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003C6")]
	public PositionInfo PositionInfo
	{
		[Address(RVA = "0x168E3E8", Offset = "0x168E3E8", Length = "0x8")]
		[Token(Token = "0x6000E8C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003CC")]
	public override bool PreserveWhitespace
	{
		[Address(RVA = "0x168E5C0", Offset = "0x168E5C0", Length = "0x8")]
		[Token(Token = "0x6000E94")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003C2")]
	public XmlValidatingReaderImpl Reader
	{
		[Address(RVA = "0x168E3D0", Offset = "0x168E3D0", Length = "0x8")]
		[Token(Token = "0x6000E88")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003C3")]
	public XmlSchemaCollection SchemaCollection
	{
		[Address(RVA = "0x168E3D8", Offset = "0x168E3D8", Length = "0x8")]
		[Token(Token = "0x6000E89")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003CA")]
	public SchemaInfo SchemaInfo
	{
		[Address(RVA = "0x168E4E0", Offset = "0x168E4E0", Length = "0x8")]
		[Token(Token = "0x6000E92")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003C5")]
	public SchemaNames SchemaNames
	{
		[Address(RVA = "0x168D36C", Offset = "0x168D36C", Length = "0x88")]
		[Token(Token = "0x6000E8B")]
		 get { } //Length: 136
	}

	[Token(Token = "0x170003C7")]
	public XmlResolver XmlResolver
	{
		[Address(RVA = "0x168E3F0", Offset = "0x168E3F0", Length = "0x8")]
		[Token(Token = "0x6000E8D")]
		 get { } //Length: 8
		[Address(RVA = "0x168E3F8", Offset = "0x168E3F8", Length = "0x8")]
		[Token(Token = "0x6000E8E")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x168E374", Offset = "0x168E374", Length = "0x5C")]
	[Token(Token = "0x6000E86")]
	public BaseValidator(BaseValidator other) { }

	[Address(RVA = "0x168CE7C", Offset = "0x168CE7C", Length = "0xB4")]
	[Token(Token = "0x6000E87")]
	public BaseValidator(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling) { }

	[Address(RVA = "0x168E5CC", Offset = "0x168E5CC", Length = "0x4")]
	[Token(Token = "0x6000E96")]
	public override void CompleteValidation() { }

	[Address(RVA = "0x168F250", Offset = "0x168F250", Length = "0x18C")]
	[Token(Token = "0x6000EA4")]
	public static BaseValidator CreateInstance(ValidationType valType, XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling, bool processIdentityConstraints) { }

	[Address(RVA = "0x168E5D0", Offset = "0x168E5D0", Length = "0x8")]
	[Token(Token = "0x6000E97")]
	public override object FindId(string name) { }

	[Address(RVA = "0x168E400", Offset = "0x168E400", Length = "0x8")]
	[Token(Token = "0x6000E8F")]
	public Uri get_BaseUri() { }

	[Address(RVA = "0x168E410", Offset = "0x168E410", Length = "0xD0")]
	[Token(Token = "0x6000E91")]
	public ValidationEventHandler get_EventHandler() { }

	[Address(RVA = "0x168E3E0", Offset = "0x168E3E0", Length = "0x8")]
	[Token(Token = "0x6000E8A")]
	public XmlNameTable get_NameTable() { }

	[Address(RVA = "0x168E3E8", Offset = "0x168E3E8", Length = "0x8")]
	[Token(Token = "0x6000E8C")]
	public PositionInfo get_PositionInfo() { }

	[Address(RVA = "0x168E5C0", Offset = "0x168E5C0", Length = "0x8")]
	[Token(Token = "0x6000E94")]
	public override bool get_PreserveWhitespace() { }

	[Address(RVA = "0x168E3D0", Offset = "0x168E3D0", Length = "0x8")]
	[Token(Token = "0x6000E88")]
	public XmlValidatingReaderImpl get_Reader() { }

	[Address(RVA = "0x168E3D8", Offset = "0x168E3D8", Length = "0x8")]
	[Token(Token = "0x6000E89")]
	public XmlSchemaCollection get_SchemaCollection() { }

	[Address(RVA = "0x168E4E0", Offset = "0x168E4E0", Length = "0x8")]
	[Token(Token = "0x6000E92")]
	public SchemaInfo get_SchemaInfo() { }

	[Address(RVA = "0x168D36C", Offset = "0x168D36C", Length = "0x88")]
	[Token(Token = "0x6000E8B")]
	public SchemaNames get_SchemaNames() { }

	[Address(RVA = "0x168E3F0", Offset = "0x168E3F0", Length = "0x8")]
	[Token(Token = "0x6000E8D")]
	public XmlResolver get_XmlResolver() { }

	[Address(RVA = "0x168F05C", Offset = "0x168F05C", Length = "0x1F4")]
	[Token(Token = "0x6000EA3")]
	protected static void ProcessEntity(SchemaInfo sinfo, string name, IValidationEventHandling eventHandling, string baseUriStr, int lineNumber, int linePosition) { }

	[Address(RVA = "0x168EE9C", Offset = "0x168EE9C", Length = "0x1C0")]
	[Token(Token = "0x6000EA2")]
	protected static void ProcessEntity(SchemaInfo sinfo, string name, object sender, ValidationEventHandler eventhandler, string baseUri, int lineNumber, int linePosition) { }

	[Address(RVA = "0x168EA0C", Offset = "0x168EA0C", Length = "0x74")]
	[Token(Token = "0x6000E9A")]
	private void SaveTextValue(string value) { }

	[Address(RVA = "0x168ECB4", Offset = "0x168ECB4", Length = "0xF4")]
	[Token(Token = "0x6000E9F")]
	protected void SendValidationEvent(string code, string msg, XmlSeverityType severity) { }

	[Address(RVA = "0x168EBC8", Offset = "0x168EBC8", Length = "0x8")]
	[Token(Token = "0x6000E9E")]
	protected void SendValidationEvent(XmlSchemaException e) { }

	[Address(RVA = "0x168E83C", Offset = "0x168E83C", Length = "0xE8")]
	[Token(Token = "0x6000E9D")]
	protected void SendValidationEvent(string code, string arg) { }

	[Address(RVA = "0x168E924", Offset = "0x168E924", Length = "0xE8")]
	[Token(Token = "0x6000E9C")]
	protected void SendValidationEvent(string code, String[] args) { }

	[Address(RVA = "0x168EBD0", Offset = "0x168EBD0", Length = "0xE4")]
	[Token(Token = "0x6000EA1")]
	protected void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity) { }

	[Address(RVA = "0x168EDA8", Offset = "0x168EDA8", Length = "0xF4")]
	[Token(Token = "0x6000EA0")]
	protected void SendValidationEvent(string code, String[] args, XmlSeverityType severity) { }

	[Address(RVA = "0x168EBB0", Offset = "0x168EBB0", Length = "0x18")]
	[Token(Token = "0x6000E9B")]
	protected void SendValidationEvent(string code) { }

	[Address(RVA = "0x168E408", Offset = "0x168E408", Length = "0x8")]
	[Token(Token = "0x6000E90")]
	public void set_BaseUri(Uri value) { }

	[Address(RVA = "0x168E4E8", Offset = "0x168E4E8", Length = "0xD8")]
	[Token(Token = "0x6000E93")]
	public void set_DtdInfo(IDtdInfo value) { }

	[Address(RVA = "0x168E3F8", Offset = "0x168E3F8", Length = "0x8")]
	[Token(Token = "0x6000E8E")]
	public void set_XmlResolver(XmlResolver value) { }

	[Address(RVA = "0x168E5C8", Offset = "0x168E5C8", Length = "0x4")]
	[Token(Token = "0x6000E95")]
	public override void Validate() { }

	[Address(RVA = "0x168E5D8", Offset = "0x168E5D8", Length = "0x264")]
	[Token(Token = "0x6000E98")]
	public void ValidateText() { }

	[Address(RVA = "0x168EA80", Offset = "0x168EA80", Length = "0x130")]
	[Token(Token = "0x6000E99")]
	public void ValidateWhitespace() { }

}

