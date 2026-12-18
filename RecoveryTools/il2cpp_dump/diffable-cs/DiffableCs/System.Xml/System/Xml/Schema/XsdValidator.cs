namespace System.Xml.Schema;

[Token(Token = "0x2000271")]
internal sealed class XsdValidator : BaseValidator
{
	[Token(Token = "0x4000DB6")]
	private static readonly XmlSchemaDatatype dtCDATA; //Field offset: 0x0
	[Token(Token = "0x4000DB7")]
	private static readonly XmlSchemaDatatype dtQName; //Field offset: 0x8
	[Token(Token = "0x4000DB8")]
	private static readonly XmlSchemaDatatype dtStringArray; //Field offset: 0x10
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000DAD")]
	private int startIDConstraint; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000DAE")]
	private HWStack validationStack; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000DAF")]
	private Hashtable attPresence; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000DB0")]
	private XmlNamespaceManager nsManager; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000DB1")]
	private bool bManageNamespaces; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000DB2")]
	private Hashtable IDs; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000DB3")]
	private IdRefNode idRefListHead; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000DB4")]
	private Parser inlineSchemaParser; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000DB5")]
	private XmlSchemaContentProcessing processContents; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000DB9")]
	private string NsXmlNs; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000DBA")]
	private string NsXs; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000DBB")]
	private string NsXsi; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000DBC")]
	private string XsiType; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000DBD")]
	private string XsiNil; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000DBE")]
	private string XsiSchemaLocation; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000DBF")]
	private string XsiNoNamespaceSchemaLocation; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000DC0")]
	private string XsdSchema; //Field offset: 0xF8

	[Token(Token = "0x17000692")]
	private bool HasIdentityConstraints
	{
		[Address(RVA = "0x15FE604", Offset = "0x15FE604", Length = "0x10")]
		[Token(Token = "0x6001968")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000690")]
	private bool HasSchema
	{
		[Address(RVA = "0x15FD4CC", Offset = "0x15FD4CC", Length = "0x20")]
		[Token(Token = "0x600195D")]
		private get { } //Length: 32
	}

	[Token(Token = "0x1700068F")]
	private bool IsInlineSchemaStarted
	{
		[Address(RVA = "0x15FBD54", Offset = "0x15FBD54", Length = "0x10")]
		[Token(Token = "0x6001950")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000691")]
	public virtual bool PreserveWhitespace
	{
		[Address(RVA = "0x15FFB80", Offset = "0x15FFB80", Length = "0x38")]
		[Token(Token = "0x600195E")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x160058C", Offset = "0x160058C", Length = "0x9C")]
	[Token(Token = "0x600196E")]
	private static XsdValidator() { }

	[Address(RVA = "0x15FB838", Offset = "0x15FB838", Length = "0x24")]
	[Token(Token = "0x600194B")]
	internal XsdValidator(BaseValidator validator) { }

	[Address(RVA = "0x15FBB94", Offset = "0x15FBB94", Length = "0x24")]
	[Token(Token = "0x600194C")]
	internal XsdValidator(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling) { }

	[Address(RVA = "0x15FFDBC", Offset = "0x15FFDBC", Length = "0x90")]
	[Token(Token = "0x6001961")]
	internal void AddID(string name, object node) { }

	[Address(RVA = "0x15FFE68", Offset = "0x15FFE68", Length = "0x3DC")]
	[Token(Token = "0x6001969")]
	private void AddIdentityConstraints() { }

	[Address(RVA = "0x15FF374", Offset = "0x15FF374", Length = "0x2D8")]
	[Token(Token = "0x600196B")]
	private void AttributeIdentityConstraints(string name, string ns, object obj, string sobj, SchemaAttDef attdef) { }

	[Address(RVA = "0x15FC308", Offset = "0x15FC308", Length = "0x104")]
	[Token(Token = "0x6001966")]
	private void CheckForwardRefs() { }

	[Address(RVA = "0x15FE1B8", Offset = "0x15FE1B8", Length = "0x44C")]
	[Token(Token = "0x6001960")]
	private void CheckValue(string value, SchemaAttDef attdef) { }

	[Address(RVA = "0x15FC304", Offset = "0x15FC304", Length = "0x4")]
	[Token(Token = "0x600194F")]
	public virtual void CompleteValidation() { }

	[Address(RVA = "0x1600244", Offset = "0x1600244", Length = "0x348")]
	[Token(Token = "0x600196A")]
	private void ElementIdentityConstraints() { }

	[Address(RVA = "0x15FE614", Offset = "0x15FE614", Length = "0xC28")]
	[Token(Token = "0x600196D")]
	private void EndElementIdentityConstraints() { }

	[Address(RVA = "0x15FC880", Offset = "0x15FC880", Length = "0xDC")]
	[Token(Token = "0x6001957")]
	private SchemaElementDecl FastGetElementDecl(object particle) { }

	[Address(RVA = "0x15FFE4C", Offset = "0x15FFE4C", Length = "0x1C")]
	[Token(Token = "0x6001962")]
	public virtual object FindId(string name) { }

	[Address(RVA = "0x15FE604", Offset = "0x15FE604", Length = "0x10")]
	[Token(Token = "0x6001968")]
	private bool get_HasIdentityConstraints() { }

	[Address(RVA = "0x15FD4CC", Offset = "0x15FD4CC", Length = "0x20")]
	[Token(Token = "0x600195D")]
	private bool get_HasSchema() { }

	[Address(RVA = "0x15FBD54", Offset = "0x15FBD54", Length = "0x10")]
	[Token(Token = "0x6001950")]
	private bool get_IsInlineSchemaStarted() { }

	[Address(RVA = "0x15FFB80", Offset = "0x15FFB80", Length = "0x38")]
	[Token(Token = "0x600195E")]
	public virtual bool get_PreserveWhitespace() { }

	[Address(RVA = "0x15FB85C", Offset = "0x15FB85C", Length = "0x338")]
	[Token(Token = "0x600194D")]
	private void Init() { }

	[Address(RVA = "0x15FC5F8", Offset = "0x15FC5F8", Length = "0x50")]
	[Token(Token = "0x6001963")]
	public bool IsXSDRoot(string localName, string ns) { }

	[Address(RVA = "0x15FDFF8", Offset = "0x15FDFF8", Length = "0x1C0")]
	[Token(Token = "0x600195C")]
	private void LoadSchema(string uri, string url) { }

	[Address(RVA = "0x15FF64C", Offset = "0x15FF64C", Length = "0x534")]
	[Token(Token = "0x600195B")]
	private void LoadSchemaFromLocation(string uri, string url) { }

	[Address(RVA = "0x15FF23C", Offset = "0x15FF23C", Length = "0xC0")]
	[Token(Token = "0x6001965")]
	private void Pop() { }

	[Address(RVA = "0x15FC648", Offset = "0x15FC648", Length = "0x238")]
	[Token(Token = "0x6001954")]
	private void ProcessElement(object particle) { }

	[Address(RVA = "0x15FBD64", Offset = "0x15FBD64", Length = "0x264")]
	[Token(Token = "0x6001951")]
	private void ProcessInlineSchema() { }

	[Address(RVA = "0x15FFBB8", Offset = "0x15FFBB8", Length = "0x204")]
	[Token(Token = "0x600195F")]
	private void ProcessTokenizedType(XmlTokenizedType ttype, string name) { }

	[Address(RVA = "0x15FC95C", Offset = "0x15FC95C", Length = "0x7A0")]
	[Token(Token = "0x6001955")]
	private void ProcessXsiAttributes(out XmlQualifiedName xsiType, out string xsiNil) { }

	[Address(RVA = "0x15FBBB8", Offset = "0x15FBBB8", Length = "0xE4")]
	[Token(Token = "0x6001964")]
	private void Push(XmlQualifiedName elementName) { }

	[Address(RVA = "0x15FD0FC", Offset = "0x15FD0FC", Length = "0x3D0")]
	[Token(Token = "0x6001958")]
	private SchemaElementDecl ThoroughGetElementDecl(SchemaElementDecl elementDecl, XmlQualifiedName xsiType, string xsiNil) { }

	[Address(RVA = "0x15FF2FC", Offset = "0x15FF2FC", Length = "0x78")]
	[Token(Token = "0x600196C")]
	private object UnWrapUnion(object typedValue) { }

	[Address(RVA = "0x15FBC9C", Offset = "0x15FBC9C", Length = "0xB8")]
	[Token(Token = "0x600194E")]
	public virtual void Validate() { }

	[Address(RVA = "0x15FC40C", Offset = "0x15FC40C", Length = "0x1EC")]
	[Token(Token = "0x6001953")]
	private object ValidateChildElement() { }

	[Address(RVA = "0x15FBFC8", Offset = "0x15FBFC8", Length = "0x15C")]
	[Token(Token = "0x6001952")]
	private void ValidateElement() { }

	[Address(RVA = "0x15FC124", Offset = "0x15FC124", Length = "0x1E0")]
	[Token(Token = "0x6001956")]
	private void ValidateEndElement() { }

	[Address(RVA = "0x15FDC20", Offset = "0x15FDC20", Length = "0x3D8")]
	[Token(Token = "0x600195A")]
	private void ValidateEndStartElement() { }

	[Address(RVA = "0x15FD538", Offset = "0x15FD538", Length = "0x6E8")]
	[Token(Token = "0x6001959")]
	private void ValidateStartElement() { }

	[Address(RVA = "0x15FD4EC", Offset = "0x15FD4EC", Length = "0x4C")]
	[Token(Token = "0x6001967")]
	private void ValidateStartElementIdentityConstraints() { }

}

