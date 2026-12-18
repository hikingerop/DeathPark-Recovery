namespace System.Xml.Schema;

[Token(Token = "0x2000250")]
public sealed class XmlSchemaValidator
{
	[Token(Token = "0x4000C3A")]
	private static readonly XmlSchemaDatatype dtQName; //Field offset: 0x0
	[Token(Token = "0x4000C3B")]
	private static readonly XmlSchemaDatatype dtCDATA; //Field offset: 0x8
	[Token(Token = "0x4000C3C")]
	private static readonly XmlSchemaDatatype dtStringArray; //Field offset: 0x10
	[Token(Token = "0x4000C3D")]
	private static XmlSchemaParticle[] EmptyParticleArray; //Field offset: 0x18
	[Token(Token = "0x4000C3E")]
	private static XmlSchemaAttribute[] EmptyAttributeArray; //Field offset: 0x20
	[Token(Token = "0x4000C40")]
	internal static Boolean[2] ValidStates; //Field offset: 0x28
	[Token(Token = "0x4000C41")]
	private static String[] MethodNames; //Field offset: 0x30
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C14")]
	private XmlSchemaSet schemaSet; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C15")]
	private XmlSchemaValidationFlags validationFlags; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000C16")]
	private int startIDConstraint; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C17")]
	private bool isRoot; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x4000C18")]
	private bool rootHasSchema; //Field offset: 0x21
	[FieldOffset(Offset = "0x22")]
	[Token(Token = "0x4000C19")]
	private bool attrValid; //Field offset: 0x22
	[FieldOffset(Offset = "0x23")]
	[Token(Token = "0x4000C1A")]
	private bool checkEntity; //Field offset: 0x23
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C1B")]
	private SchemaInfo compiledSchemaInfo; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C1C")]
	private IDtdInfo dtdSchemaInfo; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C1D")]
	private Hashtable validatedNamespaces; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C1E")]
	private HWStack validationStack; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C1F")]
	private ValidationState context; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000C20")]
	private ValidatorState currentState; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000C21")]
	private Hashtable attPresence; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C22")]
	private SchemaAttDef wildID; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C23")]
	private Hashtable IDs; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C24")]
	private IdRefNode idRefListHead; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C25")]
	private XmlQualifiedName contextQName; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C26")]
	private string NsXs; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C27")]
	private string NsXsi; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000C28")]
	private string NsXmlNs; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000C29")]
	private string NsXml; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000C2A")]
	private XmlSchemaObject partialValidationType; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000C2B")]
	private StringBuilder textValue; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000C2C")]
	private ValidationEventHandler eventHandler; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000C2D")]
	private object validationEventSender; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000C2E")]
	private XmlNameTable nameTable; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000C2F")]
	private IXmlLineInfo positionInfo; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000C30")]
	private IXmlLineInfo dummyPositionInfo; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000C31")]
	private XmlResolver xmlResolver; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000C32")]
	private Uri sourceUri; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000C33")]
	private string sourceUriString; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000C34")]
	private IXmlNamespaceResolver nsResolver; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000C35")]
	private XmlSchemaContentProcessing processContents; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000C36")]
	private string xsiTypeString; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4000C37")]
	private string xsiNilString; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4000C38")]
	private string xsiSchemaLocationString; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4000C39")]
	private string xsiNoNamespaceSchemaLocationString; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4000C3F")]
	private XmlCharType xmlCharType; //Field offset: 0x120

	[Token(Token = "0x14000002")]
	public event ValidationEventHandler ValidationEventHandler
	{
		[Address(RVA = "0x15C68D8", Offset = "0x15C68D8", Length = "0x80")]
		[Token(Token = "0x60016D9")]
		 add { } //Length: 128
		[Address(RVA = "0x15C6958", Offset = "0x15C6958", Length = "0x80")]
		[Token(Token = "0x60016DA")]
		 remove { } //Length: 128
	}

	[Token(Token = "0x1700066E")]
	internal XmlSchemaContentType CurrentContentType
	{
		[Address(RVA = "0x15CC2F0", Offset = "0x15CC2F0", Length = "0x34")]
		[Token(Token = "0x60016EC")]
		internal get { } //Length: 52
	}

	[Token(Token = "0x17000671")]
	private bool HasIdentityConstraints
	{
		[Address(RVA = "0x15C9DB0", Offset = "0x15C9DB0", Length = "0x20")]
		[Token(Token = "0x600170B")]
		private get { } //Length: 32
	}

	[Token(Token = "0x17000670")]
	private bool HasSchema
	{
		[Address(RVA = "0x15CC374", Offset = "0x15CC374", Length = "0x48")]
		[Token(Token = "0x60016EF")]
		private get { } //Length: 72
	}

	[Token(Token = "0x17000669")]
	public IXmlLineInfo LineInfoProvider
	{
		[Address(RVA = "0x15C688C", Offset = "0x15C688C", Length = "0x10")]
		[Token(Token = "0x60016D6")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000672")]
	internal bool ProcessIdentityConstraints
	{
		[Address(RVA = "0x15CE9E8", Offset = "0x15CE9E8", Length = "0xC")]
		[Token(Token = "0x600170C")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x17000674")]
	internal bool ProcessSchemaHints
	{
		[Address(RVA = "0x15C6874", Offset = "0x15C6874", Length = "0x10")]
		[Token(Token = "0x600170E")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000673")]
	internal bool ReportValidationWarnings
	{
		[Address(RVA = "0x15CF918", Offset = "0x15CF918", Length = "0xC")]
		[Token(Token = "0x600170D")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x1700066C")]
	internal XmlSchemaSet SchemaSet
	{
		[Address(RVA = "0x15CC2E0", Offset = "0x15CC2E0", Length = "0x8")]
		[Token(Token = "0x60016EA")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700066A")]
	public Uri SourceUri
	{
		[Address(RVA = "0x15C689C", Offset = "0x15C689C", Length = "0x34")]
		[Token(Token = "0x60016D7")]
		 set { } //Length: 52
	}

	[Token(Token = "0x1700066F")]
	private bool StrictlyAssessed
	{
		[Address(RVA = "0x15CC334", Offset = "0x15CC334", Length = "0x40")]
		[Token(Token = "0x60016EE")]
		private get { } //Length: 64
	}

	[Token(Token = "0x1700066B")]
	public object ValidationEventSender
	{
		[Address(RVA = "0x15C68D0", Offset = "0x15C68D0", Length = "0x8")]
		[Token(Token = "0x60016D8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700066D")]
	internal XmlSchemaValidationFlags ValidationFlags
	{
		[Address(RVA = "0x15CC2E8", Offset = "0x15CC2E8", Length = "0x8")]
		[Token(Token = "0x60016EB")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000668")]
	public XmlResolver XmlResolver
	{
		[Address(RVA = "0x15C6884", Offset = "0x15C6884", Length = "0x8")]
		[Token(Token = "0x60016D5")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15D0218", Offset = "0x15D0218", Length = "0x354")]
	[Token(Token = "0x600172D")]
	private static XmlSchemaValidator() { }

	[Address(RVA = "0x15C6154", Offset = "0x15C6154", Length = "0x1DC")]
	[Token(Token = "0x60016D2")]
	public XmlSchemaValidator(XmlNameTable nameTable, XmlSchemaSet schemas, IXmlNamespaceResolver namespaceResolver, XmlSchemaValidationFlags validationFlags) { }

	[Address(RVA = "0x15C68D8", Offset = "0x15C68D8", Length = "0x80")]
	[Token(Token = "0x60016D9")]
	public void add_ValidationEventHandler(ValidationEventHandler value) { }

	[Address(RVA = "0x15CE9F4", Offset = "0x15CE9F4", Length = "0x3D0")]
	[Token(Token = "0x6001714")]
	private void AddIdentityConstraints() { }

	[Address(RVA = "0x15C69D8", Offset = "0x15C69D8", Length = "0x3F8")]
	[Token(Token = "0x60016DB")]
	public void AddSchema(XmlSchema schema) { }

	[Address(RVA = "0x15CF174", Offset = "0x15CF174", Length = "0x88")]
	[Token(Token = "0x6001701")]
	private void AddXmlNamespaceSchema() { }

	[Address(RVA = "0x15C9DD0", Offset = "0x15C9DD0", Length = "0x2A0")]
	[Token(Token = "0x6001716")]
	private void AttributeIdentityConstraints(string name, string ns, object obj, string sobj, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x15CA7E0", Offset = "0x15CA7E0", Length = "0x12C")]
	[Token(Token = "0x6001720")]
	internal static string BuildElementName(string localName, string ns) { }

	[Address(RVA = "0x15CDF50", Offset = "0x15CDF50", Length = "0x64")]
	[Token(Token = "0x600171F")]
	internal static string BuildElementName(XmlQualifiedName qname) { }

	[Address(RVA = "0x15C9A34", Offset = "0x15C9A34", Length = "0x1FC")]
	[Token(Token = "0x6001706")]
	private object CheckAttributeValue(object value, SchemaAttDef attdef) { }

	[Address(RVA = "0x15C8AB0", Offset = "0x15C8AB0", Length = "0xB4")]
	[Token(Token = "0x60016FE")]
	private void CheckElementProperties() { }

	[Address(RVA = "0x15CE78C", Offset = "0x15CE78C", Length = "0x1DC")]
	[Token(Token = "0x6001707")]
	private object CheckElementValue(string stringValue) { }

	[Address(RVA = "0x15CB804", Offset = "0x15CB804", Length = "0xE8")]
	[Token(Token = "0x600170A")]
	private void CheckForwardRefs() { }

	[Address(RVA = "0x15C97D8", Offset = "0x15C97D8", Length = "0xC8")]
	[Token(Token = "0x6001700")]
	private SchemaAttDef CheckIsXmlAttribute(XmlQualifiedName attQName) { }

	[Address(RVA = "0x15CC8E0", Offset = "0x15CC8E0", Length = "0xDC")]
	[Token(Token = "0x6001702")]
	internal object CheckMixedValueConstraint(string elementValue) { }

	[Address(RVA = "0x15CA138", Offset = "0x15CA138", Length = "0x268")]
	[Token(Token = "0x6001711")]
	private void CheckRequiredAttributes(SchemaElementDecl currentElementDecl) { }

	[Address(RVA = "0x15C7848", Offset = "0x15C7848", Length = "0x1F4")]
	[Token(Token = "0x600170F")]
	private void CheckStateTransition(ValidatorState toState, string methodName) { }

	[Address(RVA = "0x15C9C30", Offset = "0x15C9C30", Length = "0x180")]
	[Token(Token = "0x6001708")]
	private void CheckTokenizedTypes(XmlSchemaDatatype dtype, object typedValue, bool attrValue) { }

	[Address(RVA = "0x15C8408", Offset = "0x15C8408", Length = "0x568")]
	[Token(Token = "0x60016FC")]
	private SchemaElementDecl CheckXsiTypeAndNil(SchemaElementDecl elementDecl, string xsiType, string xsiNil, ref bool declFound) { }

	[Address(RVA = "0x15C7A3C", Offset = "0x15C7A3C", Length = "0x44")]
	[Token(Token = "0x6001710")]
	private void ClearPSVI() { }

	[Address(RVA = "0x15CC9BC", Offset = "0x15CC9BC", Length = "0x3C0")]
	[Token(Token = "0x6001719")]
	internal static void CompleteValidationError(ValidationState context, ValidationEventHandler eventHandler, object sender, string sourceUri, int lineNo, int linePos, XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x15CEDC4", Offset = "0x15CEDC4", Length = "0x3B0")]
	[Token(Token = "0x6001715")]
	private void ElementIdentityConstraints() { }

	[Address(RVA = "0x15CE190", Offset = "0x15CE190", Length = "0x5FC")]
	[Token(Token = "0x6001718")]
	internal static void ElementValidationError(XmlQualifiedName name, ValidationState context, ValidationEventHandler eventHandler, object sender, string sourceUri, int lineNo, int linePos, XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x15CCD7C", Offset = "0x15CCD7C", Length = "0xB4C")]
	[Token(Token = "0x6001717")]
	private void EndElementIdentityConstraints(object typedValue, string stringValue, XmlSchemaDatatype datatype) { }

	[Address(RVA = "0x15CB718", Offset = "0x15CB718", Length = "0xEC")]
	[Token(Token = "0x60016E8")]
	public void EndValidation() { }

	[Address(RVA = "0x15CFFE4", Offset = "0x15CFFE4", Length = "0x234")]
	[Token(Token = "0x600171D")]
	private static void EnumerateAny(StringBuilder builder, string namespaces) { }

	[Address(RVA = "0x15C7EAC", Offset = "0x15C7EAC", Length = "0x25C")]
	[Token(Token = "0x60016FB")]
	private SchemaElementDecl FastGetElementDecl(XmlQualifiedName elementName, object particle) { }

	[Address(RVA = "0x15CF66C", Offset = "0x15CF66C", Length = "0x1C")]
	[Token(Token = "0x6001709")]
	private object FindId(string name) { }

	[Address(RVA = "0x15CC2F0", Offset = "0x15CC2F0", Length = "0x34")]
	[Token(Token = "0x60016EC")]
	internal XmlSchemaContentType get_CurrentContentType() { }

	[Address(RVA = "0x15C9DB0", Offset = "0x15C9DB0", Length = "0x20")]
	[Token(Token = "0x600170B")]
	private bool get_HasIdentityConstraints() { }

	[Address(RVA = "0x15CC374", Offset = "0x15CC374", Length = "0x48")]
	[Token(Token = "0x60016EF")]
	private bool get_HasSchema() { }

	[Address(RVA = "0x15CE9E8", Offset = "0x15CE9E8", Length = "0xC")]
	[Token(Token = "0x600170C")]
	internal bool get_ProcessIdentityConstraints() { }

	[Address(RVA = "0x15C6874", Offset = "0x15C6874", Length = "0x10")]
	[Token(Token = "0x600170E")]
	internal bool get_ProcessSchemaHints() { }

	[Address(RVA = "0x15CF918", Offset = "0x15CF918", Length = "0xC")]
	[Token(Token = "0x600170D")]
	internal bool get_ReportValidationWarnings() { }

	[Address(RVA = "0x15CC2E0", Offset = "0x15CC2E0", Length = "0x8")]
	[Token(Token = "0x60016EA")]
	internal XmlSchemaSet get_SchemaSet() { }

	[Address(RVA = "0x15CC334", Offset = "0x15CC334", Length = "0x40")]
	[Token(Token = "0x60016EE")]
	private bool get_StrictlyAssessed() { }

	[Address(RVA = "0x15CC2E8", Offset = "0x15CC2E8", Length = "0x8")]
	[Token(Token = "0x60016EB")]
	internal XmlSchemaValidationFlags get_ValidationFlags() { }

	[Address(RVA = "0x15CC3BC", Offset = "0x15CC3BC", Length = "0x1C")]
	[Token(Token = "0x60016F0")]
	internal string GetConcatenatedValue() { }

	[Address(RVA = "0x15CBE4C", Offset = "0x15CBE4C", Length = "0x494")]
	[Token(Token = "0x6001713")]
	internal string GetDefaultAttributePrefix(string attributeNS) { }

	[Address(RVA = "0x15C8BC0", Offset = "0x15C8BC0", Length = "0x108")]
	[Token(Token = "0x6001712")]
	private XmlSchemaElement GetSchemaElement() { }

	[Address(RVA = "0x15CDDA0", Offset = "0x15CDDA0", Length = "0x1B0")]
	[Token(Token = "0x60016F4")]
	private XmlSchemaElement GetSubstitutionGroupHead(XmlQualifiedName member) { }

	[Address(RVA = "0x15CE968", Offset = "0x15CE968", Length = "0x68")]
	[Token(Token = "0x60016F7")]
	private string GetTypeName(SchemaDeclBase decl) { }

	[Address(RVA = "0x15CB8EC", Offset = "0x15CB8EC", Length = "0x560")]
	[Token(Token = "0x60016E9")]
	internal void GetUnspecifiedDefaultAttributes(ArrayList defaultAttributes, bool createNodeData) { }

	[Address(RVA = "0x15C6330", Offset = "0x15C6330", Length = "0x30C")]
	[Token(Token = "0x60016D3")]
	private void Init() { }

	[Address(RVA = "0x15C7114", Offset = "0x15C7114", Length = "0x12C")]
	[Token(Token = "0x60016DC")]
	public void Initialize() { }

	[Address(RVA = "0x15C7240", Offset = "0x15C7240", Length = "0x28C")]
	[Token(Token = "0x60016DD")]
	public void Initialize(XmlSchemaObject partialValidationType) { }

	[Address(RVA = "0x15CAF10", Offset = "0x15CAF10", Length = "0x4D8")]
	[Token(Token = "0x60016F1")]
	private object InternalValidateEndElement(XmlSchemaInfo schemaInfo, object typedValue) { }

	[Address(RVA = "0x15CD8C8", Offset = "0x15CD8C8", Length = "0x42C")]
	[Token(Token = "0x6001703")]
	private void LoadSchema(string uri, string url) { }

	[Address(RVA = "0x15CB5E4", Offset = "0x15CB5E4", Length = "0x134")]
	[Token(Token = "0x60016FA")]
	private void Pop() { }

	[Address(RVA = "0x15CA90C", Offset = "0x15CA90C", Length = "0x3E0")]
	[Token(Token = "0x600171A")]
	internal static string PrintExpectedElements(ArrayList expected, bool getParticles) { }

	[Address(RVA = "0x15CFE68", Offset = "0x15CFE68", Length = "0x17C")]
	[Token(Token = "0x600171B")]
	private static string PrintNames(ArrayList expected) { }

	[Address(RVA = "0x15CF9E0", Offset = "0x15CF9E0", Length = "0x488")]
	[Token(Token = "0x600171C")]
	private static void PrintNamesWithNS(ArrayList expected, StringBuilder builder) { }

	[Address(RVA = "0x15CF688", Offset = "0x15CF688", Length = "0x174")]
	[Token(Token = "0x6001721")]
	private void ProcessEntity(string name) { }

	[Address(RVA = "0x15C8108", Offset = "0x15C8108", Length = "0x300")]
	[Token(Token = "0x60016F2")]
	private void ProcessSchemaLocations(string xsiSchemaLocation, string xsiNoNamespaceSchemaLocation) { }

	[Address(RVA = "0x15CF3D0", Offset = "0x15CF3D0", Length = "0x29C")]
	[Token(Token = "0x6001705")]
	private void ProcessTokenizedType(XmlTokenizedType ttype, string name, bool attrValue) { }

	[Address(RVA = "0x15C663C", Offset = "0x15C663C", Length = "0xEC")]
	[Token(Token = "0x60016F9")]
	private void Push(XmlQualifiedName elementName) { }

	[Address(RVA = "0x15CA72C", Offset = "0x15CA72C", Length = "0x74")]
	[Token(Token = "0x600171E")]
	internal static string QNameString(string localName, string ns) { }

	[Address(RVA = "0x15C67B4", Offset = "0x15C67B4", Length = "0xC0")]
	[Token(Token = "0x6001704")]
	internal void RecompileSchemaSet() { }

	[Address(RVA = "0x15C6958", Offset = "0x15C6958", Length = "0x80")]
	[Token(Token = "0x60016DA")]
	public void remove_ValidationEventHandler(ValidationEventHandler value) { }

	[Address(RVA = "0x15C6728", Offset = "0x15C6728", Length = "0x8C")]
	[Token(Token = "0x60016D4")]
	private void Reset() { }

	[Address(RVA = "0x15CA7A0", Offset = "0x15CA7A0", Length = "0x40")]
	[Token(Token = "0x60016F8")]
	private void SaveTextValue(object value) { }

	[Address(RVA = "0x15CF1FC", Offset = "0x15CF1FC", Length = "0x1D4")]
	[Token(Token = "0x6001726")]
	private void SendValidationEvent(string code, String[] args, Exception innerException, XmlSeverityType severity) { }

	[Address(RVA = "0x15CE9D0", Offset = "0x15CE9D0", Length = "0x18")]
	[Token(Token = "0x6001722")]
	private void SendValidationEvent(string code) { }

	[Address(RVA = "0x15CF92C", Offset = "0x15CF92C", Length = "0xB4")]
	[Token(Token = "0x600172C")]
	internal static void SendValidationEvent(ValidationEventHandler eventHandler, object sender, XmlSchemaValidationException e, XmlSeverityType severity) { }

	[Address(RVA = "0x15CDFB4", Offset = "0x15CDFB4", Length = "0x1DC")]
	[Token(Token = "0x6001725")]
	private void SendValidationEvent(string code, string arg1, string arg2) { }

	[Address(RVA = "0x15C98A0", Offset = "0x15C98A0", Length = "0x194")]
	[Token(Token = "0x6001723")]
	private void SendValidationEvent(string code, String[] args) { }

	[Address(RVA = "0x15C6F7C", Offset = "0x15C6F7C", Length = "0x198")]
	[Token(Token = "0x6001727")]
	private void SendValidationEvent(string code, String[] args, Exception innerException) { }

	[Address(RVA = "0x15CF924", Offset = "0x15CF924", Length = "0x8")]
	[Token(Token = "0x6001728")]
	private void SendValidationEvent(XmlSchemaValidationException e) { }

	[Address(RVA = "0x15C9658", Offset = "0x15C9658", Length = "0x180")]
	[Token(Token = "0x6001724")]
	private void SendValidationEvent(string code, string arg) { }

	[Address(RVA = "0x15C6DD0", Offset = "0x15C6DD0", Length = "0x1AC")]
	[Token(Token = "0x600172A")]
	private void SendValidationEvent(string code, string msg, XmlSeverityType severity) { }

	[Address(RVA = "0x15CF7FC", Offset = "0x15CF7FC", Length = "0x11C")]
	[Token(Token = "0x600172B")]
	private void SendValidationEvent(XmlSchemaValidationException e, XmlSeverityType severity) { }

	[Address(RVA = "0x15CDCF4", Offset = "0x15CDCF4", Length = "0xAC")]
	[Token(Token = "0x6001729")]
	private void SendValidationEvent(XmlSchemaException e) { }

	[Address(RVA = "0x15C688C", Offset = "0x15C688C", Length = "0x10")]
	[Token(Token = "0x60016D6")]
	public void set_LineInfoProvider(IXmlLineInfo value) { }

	[Address(RVA = "0x15C689C", Offset = "0x15C689C", Length = "0x34")]
	[Token(Token = "0x60016D7")]
	public void set_SourceUri(Uri value) { }

	[Address(RVA = "0x15C68D0", Offset = "0x15C68D0", Length = "0x8")]
	[Token(Token = "0x60016D8")]
	public void set_ValidationEventSender(object value) { }

	[Address(RVA = "0x15C6884", Offset = "0x15C6884", Length = "0x8")]
	[Token(Token = "0x60016D5")]
	public void set_XmlResolver(XmlResolver value) { }

	[Address(RVA = "0x15CC324", Offset = "0x15CC324", Length = "0x10")]
	[Token(Token = "0x60016ED")]
	internal void SetDtdSchemaInfo(IDtdInfo dtdSchemaInfo) { }

	[Address(RVA = "0x15CB3E8", Offset = "0x15CB3E8", Length = "0x1FC")]
	[Token(Token = "0x60016E7")]
	public void SkipToEndElement(XmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x15C8970", Offset = "0x15C8970", Length = "0x140")]
	[Token(Token = "0x60016FD")]
	private void ThrowDeclNotFoundWarningOrError(bool declFound) { }

	[Address(RVA = "0x15CC3D8", Offset = "0x15CC3D8", Length = "0x254")]
	[Token(Token = "0x60016F5")]
	private object ValidateAtomicValue(string stringValue, out XmlSchemaSimpleType memberType) { }

	[Address(RVA = "0x15CC62C", Offset = "0x15CC62C", Length = "0x2B4")]
	[Token(Token = "0x60016F6")]
	private object ValidateAtomicValue(object parsedValue, out XmlSchemaSimpleType memberType) { }

	[Address(RVA = "0x15C8D24", Offset = "0x15C8D24", Length = "0x934")]
	[Token(Token = "0x60016E0")]
	private object ValidateAttribute(string lName, string ns, XmlValueGetter attributeValueGetter, string attributeStringValue, XmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x15C8CC8", Offset = "0x15C8CC8", Length = "0x5C")]
	[Token(Token = "0x60016DF")]
	public object ValidateAttribute(string localName, string namespaceUri, XmlValueGetter attributeValue, XmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x15C74CC", Offset = "0x15C74CC", Length = "0x37C")]
	[Token(Token = "0x60016DE")]
	public void ValidateElement(string localName, string namespaceUri, XmlSchemaInfo schemaInfo, string xsiType, string xsiNil, string xsiSchemaLocation, string xsiNoNamespaceSchemaLocation) { }

	[Address(RVA = "0x15C7A80", Offset = "0x15C7A80", Length = "0x42C")]
	[Token(Token = "0x60016F3")]
	private object ValidateElementContext(XmlQualifiedName elementName, out bool invalidElementInContext) { }

	[Address(RVA = "0x15CAF08", Offset = "0x15CAF08", Length = "0x8")]
	[Token(Token = "0x60016E6")]
	public object ValidateEndElement(XmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x15CA070", Offset = "0x15CA070", Length = "0xC8")]
	[Token(Token = "0x60016E1")]
	public void ValidateEndOfAttributes(XmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x15C8B64", Offset = "0x15C8B64", Length = "0x5C")]
	[Token(Token = "0x60016FF")]
	private void ValidateStartElementIdentityConstraints() { }

	[Address(RVA = "0x15CA3A0", Offset = "0x15CA3A0", Length = "0x5C")]
	[Token(Token = "0x60016E2")]
	public void ValidateText(XmlValueGetter elementValue) { }

	[Address(RVA = "0x15CA3FC", Offset = "0x15CA3FC", Length = "0x330")]
	[Token(Token = "0x60016E3")]
	private void ValidateText(string elementStringValue, XmlValueGetter elementValueGetter) { }

	[Address(RVA = "0x15CACEC", Offset = "0x15CACEC", Length = "0x5C")]
	[Token(Token = "0x60016E4")]
	public void ValidateWhitespace(XmlValueGetter elementValue) { }

	[Address(RVA = "0x15CAD48", Offset = "0x15CAD48", Length = "0x1C0")]
	[Token(Token = "0x60016E5")]
	private void ValidateWhitespace(string elementStringValue, XmlValueGetter elementValueGetter) { }

}

