namespace System.Xml.Schema;

[Token(Token = "0x20001F3")]
internal sealed class XdrValidator : BaseValidator
{
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000AB5")]
	private HWStack validationStack; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000AB6")]
	private Hashtable attPresence; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000AB7")]
	private XmlQualifiedName name; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000AB8")]
	private XmlNamespaceManager nsManager; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000AB9")]
	private bool isProcessContents; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000ABA")]
	private Hashtable IDs; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000ABB")]
	private IdRefNode idRefListHead; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000ABC")]
	private Parser inlineSchemaParser; //Field offset: 0xB8

	[Token(Token = "0x17000538")]
	private bool HasSchema
	{
		[Address(RVA = "0x15B1DD8", Offset = "0x15B1DD8", Length = "0x20")]
		[Token(Token = "0x60013DB")]
		private get { } //Length: 32
	}

	[Token(Token = "0x17000537")]
	private bool IsInlineSchemaStarted
	{
		[Address(RVA = "0x15AFD24", Offset = "0x15AFD24", Length = "0x10")]
		[Token(Token = "0x60013D2")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000539")]
	public virtual bool PreserveWhitespace
	{
		[Address(RVA = "0x15B1DF8", Offset = "0x15B1DF8", Length = "0x38")]
		[Token(Token = "0x60013DC")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x15AF8E4", Offset = "0x15AF8E4", Length = "0x80")]
	[Token(Token = "0x60013CC")]
	internal XdrValidator(BaseValidator validator) { }

	[Address(RVA = "0x15AFB00", Offset = "0x15AFB00", Length = "0x98")]
	[Token(Token = "0x60013CD")]
	internal XdrValidator(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling) { }

	[Address(RVA = "0x15B2034", Offset = "0x15B2034", Length = "0x90")]
	[Token(Token = "0x60013E1")]
	internal void AddID(string name, object node) { }

	[Address(RVA = "0x15AD7C4", Offset = "0x15AD7C4", Length = "0x450")]
	[Token(Token = "0x60013E0")]
	public static void CheckDefaultValue(string value, SchemaAttDef attdef, SchemaInfo sinfo, XmlNamespaceManager nsManager, XmlNameTable NameTable, object sender, ValidationEventHandler eventhandler, string baseUri, int lineNo, int linePos) { }

	[Address(RVA = "0x15B2178", Offset = "0x15B2178", Length = "0x100")]
	[Token(Token = "0x60013E5")]
	private void CheckForwardRefs() { }

	[Address(RVA = "0x15B0F28", Offset = "0x15B0F28", Length = "0x5D4")]
	[Token(Token = "0x60013DF")]
	private void CheckValue(string value, SchemaAttDef attdef) { }

	[Address(RVA = "0x15B20C4", Offset = "0x15B20C4", Length = "0xB4")]
	[Token(Token = "0x60013DE")]
	public virtual void CompleteValidation() { }

	[Address(RVA = "0x15B2328", Offset = "0x15B2328", Length = "0x1C")]
	[Token(Token = "0x60013E2")]
	public virtual object FindId(string name) { }

	[Address(RVA = "0x15B1DD8", Offset = "0x15B1DD8", Length = "0x20")]
	[Token(Token = "0x60013DB")]
	private bool get_HasSchema() { }

	[Address(RVA = "0x15AFD24", Offset = "0x15AFD24", Length = "0x10")]
	[Token(Token = "0x60013D2")]
	private bool get_IsInlineSchemaStarted() { }

	[Address(RVA = "0x15B1DF8", Offset = "0x15B1DF8", Length = "0x38")]
	[Token(Token = "0x60013DC")]
	public virtual bool get_PreserveWhitespace() { }

	[Address(RVA = "0x15AF964", Offset = "0x15AF964", Length = "0x19C")]
	[Token(Token = "0x60013CE")]
	private void Init() { }

	[Address(RVA = "0x15B1598", Offset = "0x15B1598", Length = "0x190")]
	[Token(Token = "0x60013DA")]
	private void LoadSchema(string uri) { }

	[Address(RVA = "0x15B17CC", Offset = "0x15B17CC", Length = "0x574")]
	[Token(Token = "0x60013D9")]
	private void LoadSchemaFromLocation(string uri) { }

	[Address(RVA = "0x15B14FC", Offset = "0x15B14FC", Length = "0x9C")]
	[Token(Token = "0x60013E4")]
	private void Pop() { }

	[Address(RVA = "0x15B043C", Offset = "0x15B043C", Length = "0xA8")]
	[Token(Token = "0x60013D4")]
	private void ProcessElement() { }

	[Address(RVA = "0x15AFD34", Offset = "0x15AFD34", Length = "0x27C")]
	[Token(Token = "0x60013D3")]
	private void ProcessInlineSchema() { }

	[Address(RVA = "0x15B1E30", Offset = "0x15B1E30", Length = "0x204")]
	[Token(Token = "0x60013DD")]
	private void ProcessTokenizedType(XmlTokenizedType ttype, string name) { }

	[Address(RVA = "0x15AFB98", Offset = "0x15AFB98", Length = "0xD4")]
	[Token(Token = "0x60013E3")]
	private void Push(XmlQualifiedName elementName) { }

	[Address(RVA = "0x15B1728", Offset = "0x15B1728", Length = "0x98")]
	[Token(Token = "0x60013E6")]
	private XmlQualifiedName QualifiedName(string name, string ns) { }

	[Address(RVA = "0x15B04EC", Offset = "0x15B04EC", Length = "0x310")]
	[Token(Token = "0x60013D6")]
	private SchemaElementDecl ThoroughGetElementDecl() { }

	[Address(RVA = "0x15AFC6C", Offset = "0x15AFC6C", Length = "0xB8")]
	[Token(Token = "0x60013CF")]
	public virtual void Validate() { }

	[Address(RVA = "0x15B02F4", Offset = "0x15B02F4", Length = "0x148")]
	[Token(Token = "0x60013D1")]
	private void ValidateChildElement() { }

	[Address(RVA = "0x15AFFB0", Offset = "0x15AFFB0", Length = "0x190")]
	[Token(Token = "0x60013D0")]
	private void ValidateElement() { }

	[Address(RVA = "0x15B0140", Offset = "0x15B0140", Length = "0x1B4")]
	[Token(Token = "0x60013D5")]
	private void ValidateEndElement() { }

	[Address(RVA = "0x15B0BD8", Offset = "0x15B0BD8", Length = "0x350")]
	[Token(Token = "0x60013D8")]
	private void ValidateEndStartElement() { }

	[Address(RVA = "0x15B07FC", Offset = "0x15B07FC", Length = "0x3DC")]
	[Token(Token = "0x60013D7")]
	private void ValidateStartElement() { }

}

