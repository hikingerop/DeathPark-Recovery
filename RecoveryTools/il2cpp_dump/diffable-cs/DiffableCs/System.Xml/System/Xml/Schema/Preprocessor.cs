namespace System.Xml.Schema;

[Token(Token = "0x20001D1")]
internal sealed class Preprocessor : BaseProcessor
{
	[Token(Token = "0x40008BB")]
	private static XmlSchema builtInSchemaForXmlNS; //Field offset: 0x0
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40008AA")]
	private string Xmlns; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40008AB")]
	private string NsXsi; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40008AC")]
	private string targetNamespace; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40008AD")]
	private XmlSchema rootSchema; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40008AE")]
	private XmlSchema currentSchema; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40008AF")]
	private XmlSchemaForm elementFormDefault; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40008B0")]
	private XmlSchemaForm attributeFormDefault; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40008B1")]
	private XmlSchemaDerivationMethod blockDefault; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40008B2")]
	private XmlSchemaDerivationMethod finalDefault; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40008B3")]
	private Hashtable schemaLocations; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40008B4")]
	private Hashtable chameleonSchemas; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40008B5")]
	private Hashtable referenceNamespaces; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40008B6")]
	private Hashtable processedExternals; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40008B7")]
	private SortedList lockList; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40008B8")]
	private XmlReaderSettings readerSettings; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40008B9")]
	private XmlSchema rootSchemaForRedefine; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40008BA")]
	private ArrayList redefinedList; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40008BC")]
	private XmlResolver xmlResolver; //Field offset: 0xB8

	[Token(Token = "0x170004D7")]
	internal Hashtable ChameleonSchemas
	{
		[Address(RVA = "0x156F024", Offset = "0x156F024", Length = "0x8")]
		[Token(Token = "0x60011C9")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004D5")]
	internal XmlReaderSettings ReaderSettings
	{
		[Address(RVA = "0x156F014", Offset = "0x156F014", Length = "0x8")]
		[Token(Token = "0x60011C7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004D8")]
	internal XmlSchema RootSchema
	{
		[Address(RVA = "0x156F02C", Offset = "0x156F02C", Length = "0x8")]
		[Token(Token = "0x60011CA")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170004D6")]
	internal Hashtable SchemaLocations
	{
		[Address(RVA = "0x156F01C", Offset = "0x156F01C", Length = "0x8")]
		[Token(Token = "0x60011C8")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004D4")]
	internal XmlResolver XmlResolver
	{
		[Address(RVA = "0x156F00C", Offset = "0x156F00C", Length = "0x8")]
		[Token(Token = "0x60011C6")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x156B774", Offset = "0x156B774", Length = "0xE0")]
	[Token(Token = "0x60011C2")]
	public Preprocessor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings) { }

	[Address(RVA = "0x156F098", Offset = "0x156F098", Length = "0x214")]
	[Token(Token = "0x60011CE")]
	private void BuildRefNamespaces(XmlSchema schema) { }

	[Address(RVA = "0x156CA80", Offset = "0x156CA80", Length = "0x16C")]
	[Token(Token = "0x60011CB")]
	private void BuildSchemaList(XmlSchema schema) { }

	[Address(RVA = "0x1572380", Offset = "0x1572380", Length = "0x158")]
	[Token(Token = "0x60011D8")]
	private void CheckRefinedAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	[Address(RVA = "0x15724D8", Offset = "0x15724D8", Length = "0x320")]
	[Token(Token = "0x60011DA")]
	private void CheckRefinedComplexType(XmlSchemaComplexType ctype) { }

	[Address(RVA = "0x15722E0", Offset = "0x15722E0", Length = "0xA0")]
	[Token(Token = "0x60011D7")]
	private void CheckRefinedGroup(XmlSchemaGroup group) { }

	[Address(RVA = "0x15727F8", Offset = "0x15727F8", Length = "0x10C")]
	[Token(Token = "0x60011D9")]
	private void CheckRefinedSimpleType(XmlSchemaSimpleType stype) { }

	[Address(RVA = "0x156E8F0", Offset = "0x156E8F0", Length = "0xD4")]
	[Token(Token = "0x60011C4")]
	private void Cleanup(XmlSchema schema) { }

	[Address(RVA = "0x156EF6C", Offset = "0x156EF6C", Length = "0xA0")]
	[Token(Token = "0x60011C5")]
	private void CleanupRedefine(XmlSchemaExternal include) { }

	[Address(RVA = "0x156F89C", Offset = "0x156F89C", Length = "0x113C")]
	[Token(Token = "0x60011D1")]
	private void CopyIncludedComponents(XmlSchema includedSchema, XmlSchema schema) { }

	[Address(RVA = "0x1572904", Offset = "0x1572904", Length = "0x2E8")]
	[Token(Token = "0x60011D6")]
	private int CountGroupSelfReference(XmlSchemaObjectCollection items, XmlQualifiedName name, XmlSchemaGroup redefined) { }

	[Address(RVA = "0x156B854", Offset = "0x156B854", Length = "0x4B8")]
	[Token(Token = "0x60011C3")]
	public bool Execute(XmlSchema schema, string targetNamespace, bool loadExternals) { }

	[Address(RVA = "0x156F02C", Offset = "0x156F02C", Length = "0x8")]
	[Token(Token = "0x60011CA")]
	internal XmlSchema get_RootSchema() { }

	[Address(RVA = "0x156E9C4", Offset = "0x156E9C4", Length = "0x5A8")]
	[Token(Token = "0x60011CD")]
	internal static XmlSchema GetBuildInSchema() { }

	[Address(RVA = "0x156BD0C", Offset = "0x156BD0C", Length = "0x130")]
	[Token(Token = "0x60011EE")]
	private XmlSchema GetChameleonSchema(string targetNamespace, XmlSchema schema) { }

	[Address(RVA = "0x15721B4", Offset = "0x15721B4", Length = "0x12C")]
	[Token(Token = "0x60011D3")]
	private void GetIncludedSet(XmlSchema schema, ArrayList includesList) { }

	[Address(RVA = "0x1572120", Offset = "0x1572120", Length = "0x94")]
	[Token(Token = "0x60011D4")]
	internal static XmlSchema GetParentSchema(XmlSchemaObject currentSchemaObject) { }

	[Address(RVA = "0x156F074", Offset = "0x156F074", Length = "0x24")]
	[Token(Token = "0x60011ED")]
	private object GetSchemaEntity(Uri ruri) { }

	[Address(RVA = "0x156BE3C", Offset = "0x156BE3C", Length = "0xC44")]
	[Token(Token = "0x60011CC")]
	private void LoadExternals(XmlSchema schema) { }

	[Address(RVA = "0x156F2AC", Offset = "0x156F2AC", Length = "0x144")]
	[Token(Token = "0x60011CF")]
	private void ParseUri(string uri, string code, XmlSchemaObject sourceSchemaObject) { }

	[Address(RVA = "0x156CBEC", Offset = "0x156CBEC", Length = "0x11AC")]
	[Token(Token = "0x60011D0")]
	private void Preprocess(XmlSchema schema, string targetNamespace, ArrayList imports) { }

	[Address(RVA = "0x15720AC", Offset = "0x15720AC", Length = "0x74")]
	[Token(Token = "0x60011F1")]
	private void PreprocessAnnotation(XmlSchemaAnnotation annotation) { }

	[Address(RVA = "0x156F404", Offset = "0x156F404", Length = "0x8C")]
	[Token(Token = "0x60011F0")]
	private void PreprocessAnnotation(XmlSchemaObject schemaObject) { }

	[Address(RVA = "0x15709D8", Offset = "0x15709D8", Length = "0x164")]
	[Token(Token = "0x60011DB")]
	private void PreprocessAttribute(XmlSchemaAttribute attribute) { }

	[Address(RVA = "0x1572E88", Offset = "0x1572E88", Length = "0x228")]
	[Token(Token = "0x60011DD")]
	private void PreprocessAttributeContent(XmlSchemaAttribute attribute) { }

	[Address(RVA = "0x1570B3C", Offset = "0x1570B3C", Length = "0xF8")]
	[Token(Token = "0x60011DE")]
	private void PreprocessAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	[Address(RVA = "0x157346C", Offset = "0x157346C", Length = "0x360")]
	[Token(Token = "0x60011E8")]
	private void PreprocessAttributes(XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaObject parent) { }

	[Address(RVA = "0x1570C34", Offset = "0x1570C34", Length = "0x878")]
	[Token(Token = "0x60011E4")]
	private void PreprocessComplexType(XmlSchemaComplexType complexType, bool local) { }

	[Address(RVA = "0x1571A4C", Offset = "0x1571A4C", Length = "0x248")]
	[Token(Token = "0x60011DF")]
	private void PreprocessElement(XmlSchemaElement element) { }

	[Address(RVA = "0x15737CC", Offset = "0x15737CC", Length = "0x324")]
	[Token(Token = "0x60011E1")]
	private void PreprocessElementContent(XmlSchemaElement element) { }

	[Address(RVA = "0x1571C94", Offset = "0x1571C94", Length = "0x1C4")]
	[Token(Token = "0x60011E5")]
	private void PreprocessGroup(XmlSchemaGroup group) { }

	[Address(RVA = "0x1573E5C", Offset = "0x1573E5C", Length = "0x344")]
	[Token(Token = "0x60011E2")]
	private void PreprocessIdentityConstraint(XmlSchemaIdentityConstraint constraint) { }

	[Address(RVA = "0x15730B0", Offset = "0x15730B0", Length = "0x1A8")]
	[Token(Token = "0x60011DC")]
	private void PreprocessLocalAttribute(XmlSchemaAttribute attribute) { }

	[Address(RVA = "0x1573AF0", Offset = "0x1573AF0", Length = "0x36C")]
	[Token(Token = "0x60011E0")]
	private void PreprocessLocalElement(XmlSchemaElement element) { }

	[Address(RVA = "0x1571E58", Offset = "0x1571E58", Length = "0x254")]
	[Token(Token = "0x60011E6")]
	private void PreprocessNotation(XmlSchemaNotation notation) { }

	[Address(RVA = "0x15741A0", Offset = "0x15741A0", Length = "0x8D4")]
	[Token(Token = "0x60011E7")]
	private void PreprocessParticle(XmlSchemaParticle particle) { }

	[Address(RVA = "0x156DD98", Offset = "0x156DD98", Length = "0xB58")]
	[Token(Token = "0x60011D2")]
	private void PreprocessRedefine(RedefineEntry redefineEntry) { }

	[Address(RVA = "0x15714AC", Offset = "0x15714AC", Length = "0x5A0")]
	[Token(Token = "0x60011E3")]
	private void PreprocessSimpleType(XmlSchemaSimpleType simpleType, bool local) { }

	[Address(RVA = "0x156F034", Offset = "0x156F034", Length = "0x40")]
	[Token(Token = "0x60011EC")]
	private Uri ResolveSchemaLocationUri(XmlSchema enclosingSchema, string location) { }

	[Address(RVA = "0x156F024", Offset = "0x156F024", Length = "0x8")]
	[Token(Token = "0x60011C9")]
	internal void set_ChameleonSchemas(Hashtable value) { }

	[Address(RVA = "0x156F014", Offset = "0x156F014", Length = "0x8")]
	[Token(Token = "0x60011C7")]
	internal void set_ReaderSettings(XmlReaderSettings value) { }

	[Address(RVA = "0x156F01C", Offset = "0x156F01C", Length = "0x8")]
	[Token(Token = "0x60011C8")]
	internal void set_SchemaLocations(Hashtable value) { }

	[Address(RVA = "0x156F00C", Offset = "0x156F00C", Length = "0x8")]
	[Token(Token = "0x60011C6")]
	internal void set_XmlResolver(XmlResolver value) { }

	[Address(RVA = "0x156F3F0", Offset = "0x156F3F0", Length = "0x14")]
	[Token(Token = "0x60011EF")]
	private void SetParent(XmlSchemaObject child, XmlSchemaObject parent) { }

	[Address(RVA = "0x156F790", Offset = "0x156F790", Length = "0x10C")]
	[Token(Token = "0x60011D5")]
	private void SetSchemaDefaults(XmlSchema schema) { }

	[Address(RVA = "0x156F490", Offset = "0x156F490", Length = "0x300")]
	[Token(Token = "0x60011E9")]
	private void ValidateIdAttribute(XmlSchemaObject xso) { }

	[Address(RVA = "0x1572BEC", Offset = "0x1572BEC", Length = "0x29C")]
	[Token(Token = "0x60011EA")]
	private void ValidateNameAttribute(XmlSchemaObject xso) { }

	[Address(RVA = "0x1573258", Offset = "0x1573258", Length = "0x214")]
	[Token(Token = "0x60011EB")]
	private void ValidateQNameAttribute(XmlSchemaObject xso, string attributeName, XmlQualifiedName value) { }

}

