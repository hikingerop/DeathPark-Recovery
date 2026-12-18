namespace System.Xml.Schema;

[Token(Token = "0x2000150")]
internal class BaseProcessor
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400070F")]
	private XmlNameTable nameTable; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000710")]
	private SchemaNames schemaNames; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000711")]
	private ValidationEventHandler eventHandler; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000712")]
	private XmlSchemaCompilationSettings compilationSettings; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000713")]
	private int errorCount; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000714")]
	private string NsXml; //Field offset: 0x38

	[Token(Token = "0x170003C0")]
	protected XmlSchemaCompilationSettings CompilationSettings
	{
		[Address(RVA = "0x168D588", Offset = "0x168D588", Length = "0x8")]
		[Token(Token = "0x6000E76")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003BF")]
	protected ValidationEventHandler EventHandler
	{
		[Address(RVA = "0x168D580", Offset = "0x168D580", Length = "0x8")]
		[Token(Token = "0x6000E75")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003C1")]
	protected bool HasErrors
	{
		[Address(RVA = "0x168D590", Offset = "0x168D590", Length = "0x10")]
		[Token(Token = "0x6000E77")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170003BD")]
	protected XmlNameTable NameTable
	{
		[Address(RVA = "0x168D50C", Offset = "0x168D50C", Length = "0x8")]
		[Token(Token = "0x6000E73")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003BE")]
	protected SchemaNames SchemaNames
	{
		[Address(RVA = "0x168D514", Offset = "0x168D514", Length = "0x6C")]
		[Token(Token = "0x6000E74")]
		 get { } //Length: 108
	}

	[Address(RVA = "0x168D3F4", Offset = "0x168D3F4", Length = "0x84")]
	[Token(Token = "0x6000E71")]
	public BaseProcessor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler) { }

	[Address(RVA = "0x168D478", Offset = "0x168D478", Length = "0x94")]
	[Token(Token = "0x6000E72")]
	public BaseProcessor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings) { }

	[Address(RVA = "0x168D5A0", Offset = "0x168D5A0", Length = "0x460")]
	[Token(Token = "0x6000E78")]
	protected void AddToTable(XmlSchemaObjectTable table, XmlQualifiedName qname, XmlSchemaObject item) { }

	[Address(RVA = "0x168D588", Offset = "0x168D588", Length = "0x8")]
	[Token(Token = "0x6000E76")]
	protected XmlSchemaCompilationSettings get_CompilationSettings() { }

	[Address(RVA = "0x168D580", Offset = "0x168D580", Length = "0x8")]
	[Token(Token = "0x6000E75")]
	protected ValidationEventHandler get_EventHandler() { }

	[Address(RVA = "0x168D590", Offset = "0x168D590", Length = "0x10")]
	[Token(Token = "0x6000E77")]
	protected bool get_HasErrors() { }

	[Address(RVA = "0x168D50C", Offset = "0x168D50C", Length = "0x8")]
	[Token(Token = "0x6000E73")]
	protected XmlNameTable get_NameTable() { }

	[Address(RVA = "0x168D514", Offset = "0x168D514", Length = "0x6C")]
	[Token(Token = "0x6000E74")]
	protected SchemaNames get_SchemaNames() { }

	[Address(RVA = "0x168DA00", Offset = "0x168DA00", Length = "0x12C")]
	[Token(Token = "0x6000E79")]
	private bool IsValidAttributeGroupRedefine(XmlSchemaObject existingObject, XmlSchemaObject item, XmlSchemaObjectTable table) { }

	[Address(RVA = "0x168DC58", Offset = "0x168DC58", Length = "0x118")]
	[Token(Token = "0x6000E7A")]
	private bool IsValidGroupRedefine(XmlSchemaObject existingObject, XmlSchemaObject item, XmlSchemaObjectTable table) { }

	[Address(RVA = "0x168DB2C", Offset = "0x168DB2C", Length = "0x12C")]
	[Token(Token = "0x6000E7B")]
	private bool IsValidTypeRedefine(XmlSchemaObject existingObject, XmlSchemaObject item, XmlSchemaObjectTable table) { }

	[Address(RVA = "0x168DDF8", Offset = "0x168DDF8", Length = "0x78")]
	[Token(Token = "0x6000E7C")]
	protected void SendValidationEvent(string code, XmlSchemaObject source) { }

	[Address(RVA = "0x168DD70", Offset = "0x168DD70", Length = "0x88")]
	[Token(Token = "0x6000E7D")]
	protected void SendValidationEvent(string code, string msg, XmlSchemaObject source) { }

	[Address(RVA = "0x168DF38", Offset = "0x168DF38", Length = "0xD4")]
	[Token(Token = "0x6000E7E")]
	protected void SendValidationEvent(string code, string msg1, string msg2, XmlSchemaObject source) { }

	[Address(RVA = "0x168E00C", Offset = "0x168E00C", Length = "0xBC")]
	[Token(Token = "0x6000E7F")]
	protected void SendValidationEvent(string code, String[] args, Exception innerException, XmlSchemaObject source) { }

	[Address(RVA = "0x168E0C8", Offset = "0x168E0C8", Length = "0xEC")]
	[Token(Token = "0x6000E80")]
	protected void SendValidationEvent(string code, string msg1, string msg2, string sourceUri, int lineNumber, int linePosition) { }

	[Address(RVA = "0x168E1B4", Offset = "0x168E1B4", Length = "0x84")]
	[Token(Token = "0x6000E81")]
	protected void SendValidationEvent(string code, XmlSchemaObject source, XmlSeverityType severity) { }

	[Address(RVA = "0x168E238", Offset = "0x168E238", Length = "0x8")]
	[Token(Token = "0x6000E82")]
	protected void SendValidationEvent(XmlSchemaException e) { }

	[Address(RVA = "0x168E240", Offset = "0x168E240", Length = "0x8C")]
	[Token(Token = "0x6000E83")]
	protected void SendValidationEvent(string code, string msg, XmlSchemaObject source, XmlSeverityType severity) { }

	[Address(RVA = "0x168DE70", Offset = "0x168DE70", Length = "0xC8")]
	[Token(Token = "0x6000E84")]
	protected void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity) { }

	[Address(RVA = "0x168E2CC", Offset = "0x168E2CC", Length = "0xA8")]
	[Token(Token = "0x6000E85")]
	protected void SendValidationEventNoThrow(XmlSchemaException e, XmlSeverityType severity) { }

}

