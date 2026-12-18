namespace System.Xml.Schema;

[Token(Token = "0x2000261")]
internal sealed class XsdBuilder : SchemaBuilder
{
	[Token(Token = "0x2000268")]
	private class BuilderNamespaceManager : XmlNamespaceManager
	{
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000D55")]
		private XmlNamespaceManager nsMgr; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000D56")]
		private XmlReader reader; //Field offset: 0x58

		[Address(RVA = "0x15F6984", Offset = "0x15F6984", Length = "0x2C")]
		[Token(Token = "0x600190D")]
		public BuilderNamespaceManager(XmlNamespaceManager nsMgr, XmlReader reader) { }

		[Address(RVA = "0x15F69B0", Offset = "0x15F69B0", Length = "0x60")]
		[Token(Token = "0x600190E")]
		public virtual string LookupNamespace(string prefix) { }

	}

	[Token(Token = "0x2000262")]
	private enum State
	{
		Root = 0,
		Schema = 1,
		Annotation = 2,
		Include = 3,
		Import = 4,
		Element = 5,
		Attribute = 6,
		AttributeGroup = 7,
		AttributeGroupRef = 8,
		AnyAttribute = 9,
		Group = 10,
		GroupRef = 11,
		All = 12,
		Choice = 13,
		Sequence = 14,
		Any = 15,
		Notation = 16,
		SimpleType = 17,
		ComplexType = 18,
		ComplexContent = 19,
		ComplexContentRestriction = 20,
		ComplexContentExtension = 21,
		SimpleContent = 22,
		SimpleContentExtension = 23,
		SimpleContentRestriction = 24,
		SimpleTypeUnion = 25,
		SimpleTypeList = 26,
		SimpleTypeRestriction = 27,
		Unique = 28,
		Key = 29,
		KeyRef = 30,
		Selector = 31,
		Field = 32,
		MinExclusive = 33,
		MinInclusive = 34,
		MaxExclusive = 35,
		MaxInclusive = 36,
		TotalDigits = 37,
		FractionDigits = 38,
		Length = 39,
		MinLength = 40,
		MaxLength = 41,
		Enumeration = 42,
		Pattern = 43,
		WhiteSpace = 44,
		AppInfo = 45,
		Documentation = 46,
		Redefine = 47,
	}

	[Token(Token = "0x2000266")]
	private sealed class XsdAttributeEntry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000D4C")]
		public Token Attribute; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000D4D")]
		public XsdBuildFunction BuildFunc; //Field offset: 0x18

		[Address(RVA = "0x15F68F0", Offset = "0x15F68F0", Length = "0x30")]
		[Token(Token = "0x600190B")]
		public XsdAttributeEntry(Token a, XsdBuildFunction build) { }

	}

	[Token(Token = "0x2000263")]
	private sealed class XsdBuildFunction : MulticastDelegate
	{

		[Address(RVA = "0x15F66D8", Offset = "0x15F66D8", Length = "0xA0")]
		[Token(Token = "0x6001905")]
		public XsdBuildFunction(object object, IntPtr method) { }

		[Address(RVA = "0x15F6778", Offset = "0x15F6778", Length = "0x14")]
		[Token(Token = "0x6001906")]
		public override void Invoke(XsdBuilder builder, string value) { }

	}

	[Token(Token = "0x2000265")]
	private sealed class XsdEndChildFunction : MulticastDelegate
	{

		[Address(RVA = "0x15F6840", Offset = "0x15F6840", Length = "0x9C")]
		[Token(Token = "0x6001909")]
		public XsdEndChildFunction(object object, IntPtr method) { }

		[Address(RVA = "0x15F68DC", Offset = "0x15F68DC", Length = "0x14")]
		[Token(Token = "0x600190A")]
		public override void Invoke(XsdBuilder builder) { }

	}

	[Token(Token = "0x2000267")]
	private sealed class XsdEntry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000D4E")]
		public Token Name; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000D4F")]
		public State CurrentState; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000D50")]
		public State[] NextStates; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000D51")]
		public XsdAttributeEntry[] Attributes; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000D52")]
		public XsdInitFunction InitFunc; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000D53")]
		public XsdEndChildFunction EndChildFunc; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000D54")]
		public bool ParseContent; //Field offset: 0x38

		[Address(RVA = "0x15F6920", Offset = "0x15F6920", Length = "0x64")]
		[Token(Token = "0x600190C")]
		public XsdEntry(Token n, State state, State[] nextStates, XsdAttributeEntry[] attributes, XsdInitFunction init, XsdEndChildFunction end, bool parseContent) { }

	}

	[Token(Token = "0x2000264")]
	private sealed class XsdInitFunction : MulticastDelegate
	{

		[Address(RVA = "0x15F678C", Offset = "0x15F678C", Length = "0xA0")]
		[Token(Token = "0x6001907")]
		public XsdInitFunction(object object, IntPtr method) { }

		[Address(RVA = "0x15F682C", Offset = "0x15F682C", Length = "0x14")]
		[Token(Token = "0x6001908")]
		public override void Invoke(XsdBuilder builder, string value) { }

	}

	[Token(Token = "0x4000CAC")]
	private static readonly State[] SchemaElement; //Field offset: 0x0
	[Token(Token = "0x4000CAD")]
	private static readonly State[] SchemaSubelements; //Field offset: 0x8
	[Token(Token = "0x4000CAE")]
	private static readonly State[] AttributeSubelements; //Field offset: 0x10
	[Token(Token = "0x4000CAF")]
	private static readonly State[] ElementSubelements; //Field offset: 0x18
	[Token(Token = "0x4000CB0")]
	private static readonly State[] ComplexTypeSubelements; //Field offset: 0x20
	[Token(Token = "0x4000CB1")]
	private static readonly State[] SimpleContentSubelements; //Field offset: 0x28
	[Token(Token = "0x4000CB2")]
	private static readonly State[] SimpleContentExtensionSubelements; //Field offset: 0x30
	[Token(Token = "0x4000CB3")]
	private static readonly State[] SimpleContentRestrictionSubelements; //Field offset: 0x38
	[Token(Token = "0x4000CB4")]
	private static readonly State[] ComplexContentSubelements; //Field offset: 0x40
	[Token(Token = "0x4000CB5")]
	private static readonly State[] ComplexContentExtensionSubelements; //Field offset: 0x48
	[Token(Token = "0x4000CB6")]
	private static readonly State[] ComplexContentRestrictionSubelements; //Field offset: 0x50
	[Token(Token = "0x4000CB7")]
	private static readonly State[] SimpleTypeSubelements; //Field offset: 0x58
	[Token(Token = "0x4000CB8")]
	private static readonly State[] SimpleTypeRestrictionSubelements; //Field offset: 0x60
	[Token(Token = "0x4000CB9")]
	private static readonly State[] SimpleTypeListSubelements; //Field offset: 0x68
	[Token(Token = "0x4000CBA")]
	private static readonly State[] SimpleTypeUnionSubelements; //Field offset: 0x70
	[Token(Token = "0x4000CBB")]
	private static readonly State[] RedefineSubelements; //Field offset: 0x78
	[Token(Token = "0x4000CBC")]
	private static readonly State[] AttributeGroupSubelements; //Field offset: 0x80
	[Token(Token = "0x4000CBD")]
	private static readonly State[] GroupSubelements; //Field offset: 0x88
	[Token(Token = "0x4000CBE")]
	private static readonly State[] AllSubelements; //Field offset: 0x90
	[Token(Token = "0x4000CBF")]
	private static readonly State[] ChoiceSequenceSubelements; //Field offset: 0x98
	[Token(Token = "0x4000CC0")]
	private static readonly State[] IdentityConstraintSubelements; //Field offset: 0xA0
	[Token(Token = "0x4000CC1")]
	private static readonly State[] AnnotationSubelements; //Field offset: 0xA8
	[Token(Token = "0x4000CC2")]
	private static readonly State[] AnnotatedSubelements; //Field offset: 0xB0
	[Token(Token = "0x4000CC3")]
	private static readonly XsdAttributeEntry[] SchemaAttributes; //Field offset: 0xB8
	[Token(Token = "0x4000CC4")]
	private static readonly XsdAttributeEntry[] AttributeAttributes; //Field offset: 0xC0
	[Token(Token = "0x4000CC5")]
	private static readonly XsdAttributeEntry[] ElementAttributes; //Field offset: 0xC8
	[Token(Token = "0x4000CC6")]
	private static readonly XsdAttributeEntry[] ComplexTypeAttributes; //Field offset: 0xD0
	[Token(Token = "0x4000CC7")]
	private static readonly XsdAttributeEntry[] SimpleContentAttributes; //Field offset: 0xD8
	[Token(Token = "0x4000CC8")]
	private static readonly XsdAttributeEntry[] SimpleContentExtensionAttributes; //Field offset: 0xE0
	[Token(Token = "0x4000CC9")]
	private static readonly XsdAttributeEntry[] SimpleContentRestrictionAttributes; //Field offset: 0xE8
	[Token(Token = "0x4000CCA")]
	private static readonly XsdAttributeEntry[] ComplexContentAttributes; //Field offset: 0xF0
	[Token(Token = "0x4000CCB")]
	private static readonly XsdAttributeEntry[] ComplexContentExtensionAttributes; //Field offset: 0xF8
	[Token(Token = "0x4000CCC")]
	private static readonly XsdAttributeEntry[] ComplexContentRestrictionAttributes; //Field offset: 0x100
	[Token(Token = "0x4000CCD")]
	private static readonly XsdAttributeEntry[] SimpleTypeAttributes; //Field offset: 0x108
	[Token(Token = "0x4000CCE")]
	private static readonly XsdAttributeEntry[] SimpleTypeRestrictionAttributes; //Field offset: 0x110
	[Token(Token = "0x4000CCF")]
	private static readonly XsdAttributeEntry[] SimpleTypeUnionAttributes; //Field offset: 0x118
	[Token(Token = "0x4000CD0")]
	private static readonly XsdAttributeEntry[] SimpleTypeListAttributes; //Field offset: 0x120
	[Token(Token = "0x4000CD1")]
	private static readonly XsdAttributeEntry[] AttributeGroupAttributes; //Field offset: 0x128
	[Token(Token = "0x4000CD2")]
	private static readonly XsdAttributeEntry[] AttributeGroupRefAttributes; //Field offset: 0x130
	[Token(Token = "0x4000CD3")]
	private static readonly XsdAttributeEntry[] GroupAttributes; //Field offset: 0x138
	[Token(Token = "0x4000CD4")]
	private static readonly XsdAttributeEntry[] GroupRefAttributes; //Field offset: 0x140
	[Token(Token = "0x4000CD5")]
	private static readonly XsdAttributeEntry[] ParticleAttributes; //Field offset: 0x148
	[Token(Token = "0x4000CD6")]
	private static readonly XsdAttributeEntry[] AnyAttributes; //Field offset: 0x150
	[Token(Token = "0x4000CD7")]
	private static readonly XsdAttributeEntry[] IdentityConstraintAttributes; //Field offset: 0x158
	[Token(Token = "0x4000CD8")]
	private static readonly XsdAttributeEntry[] SelectorAttributes; //Field offset: 0x160
	[Token(Token = "0x4000CD9")]
	private static readonly XsdAttributeEntry[] FieldAttributes; //Field offset: 0x168
	[Token(Token = "0x4000CDA")]
	private static readonly XsdAttributeEntry[] NotationAttributes; //Field offset: 0x170
	[Token(Token = "0x4000CDB")]
	private static readonly XsdAttributeEntry[] IncludeAttributes; //Field offset: 0x178
	[Token(Token = "0x4000CDC")]
	private static readonly XsdAttributeEntry[] ImportAttributes; //Field offset: 0x180
	[Token(Token = "0x4000CDD")]
	private static readonly XsdAttributeEntry[] FacetAttributes; //Field offset: 0x188
	[Token(Token = "0x4000CDE")]
	private static readonly XsdAttributeEntry[] AnyAttributeAttributes; //Field offset: 0x190
	[Token(Token = "0x4000CDF")]
	private static readonly XsdAttributeEntry[] DocumentationAttributes; //Field offset: 0x198
	[Token(Token = "0x4000CE0")]
	private static readonly XsdAttributeEntry[] AppinfoAttributes; //Field offset: 0x1A0
	[Token(Token = "0x4000CE1")]
	private static readonly XsdAttributeEntry[] RedefineAttributes; //Field offset: 0x1A8
	[Token(Token = "0x4000CE2")]
	private static readonly XsdAttributeEntry[] AnnotationAttributes; //Field offset: 0x1B0
	[Token(Token = "0x4000CE3")]
	private static readonly XsdEntry[] SchemaEntries; //Field offset: 0x1B8
	[Token(Token = "0x4000CE4")]
	private static readonly Int32[] DerivationMethodValues; //Field offset: 0x1C0
	[Token(Token = "0x4000CE5")]
	private static readonly String[] DerivationMethodStrings; //Field offset: 0x1C8
	[Token(Token = "0x4000CE6")]
	private static readonly String[] FormStringValues; //Field offset: 0x1D0
	[Token(Token = "0x4000CE7")]
	private static readonly String[] UseStringValues; //Field offset: 0x1D8
	[Token(Token = "0x4000CE8")]
	private static readonly String[] ProcessContentsStringValues; //Field offset: 0x1E0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000CE9")]
	private XmlReader reader; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000CEA")]
	private PositionInfo positionInfo; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000CEB")]
	private XsdEntry currentEntry; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000CEC")]
	private XsdEntry nextEntry; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000CED")]
	private bool hasChild; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000CEE")]
	private HWStack stateHistory; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000CEF")]
	private Stack containerStack; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000CF0")]
	private XmlNameTable nameTable; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000CF1")]
	private SchemaNames schemaNames; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000CF2")]
	private XmlNamespaceManager namespaceManager; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000CF3")]
	private bool canIncludeImport; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000CF4")]
	private XmlSchema schema; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000CF5")]
	private XmlSchemaObject xso; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000CF6")]
	private XmlSchemaElement element; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000CF7")]
	private XmlSchemaAny anyElement; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000CF8")]
	private XmlSchemaAttribute attribute; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000CF9")]
	private XmlSchemaAnyAttribute anyAttribute; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000CFA")]
	private XmlSchemaComplexType complexType; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000CFB")]
	private XmlSchemaSimpleType simpleType; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000CFC")]
	private XmlSchemaComplexContent complexContent; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000CFD")]
	private XmlSchemaComplexContentExtension complexContentExtension; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000CFE")]
	private XmlSchemaComplexContentRestriction complexContentRestriction; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000CFF")]
	private XmlSchemaSimpleContent simpleContent; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000D00")]
	private XmlSchemaSimpleContentExtension simpleContentExtension; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000D01")]
	private XmlSchemaSimpleContentRestriction simpleContentRestriction; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000D02")]
	private XmlSchemaSimpleTypeUnion simpleTypeUnion; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000D03")]
	private XmlSchemaSimpleTypeList simpleTypeList; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000D04")]
	private XmlSchemaSimpleTypeRestriction simpleTypeRestriction; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000D05")]
	private XmlSchemaGroup group; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000D06")]
	private XmlSchemaGroupRef groupRef; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000D07")]
	private XmlSchemaAll all; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4000D08")]
	private XmlSchemaChoice choice; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4000D09")]
	private XmlSchemaSequence sequence; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4000D0A")]
	private XmlSchemaParticle particle; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4000D0B")]
	private XmlSchemaAttributeGroup attributeGroup; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x4000D0C")]
	private XmlSchemaAttributeGroupRef attributeGroupRef; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4000D0D")]
	private XmlSchemaNotation notation; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x4000D0E")]
	private XmlSchemaIdentityConstraint identityConstraint; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x4000D0F")]
	private XmlSchemaXPath xpath; //Field offset: 0x140
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x4000D10")]
	private XmlSchemaInclude include; //Field offset: 0x148
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x4000D11")]
	private XmlSchemaImport import; //Field offset: 0x150
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x4000D12")]
	private XmlSchemaAnnotation annotation; //Field offset: 0x158
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x4000D13")]
	private XmlSchemaAppInfo appInfo; //Field offset: 0x160
	[FieldOffset(Offset = "0x168")]
	[Token(Token = "0x4000D14")]
	private XmlSchemaDocumentation documentation; //Field offset: 0x168
	[FieldOffset(Offset = "0x170")]
	[Token(Token = "0x4000D15")]
	private XmlSchemaFacet facet; //Field offset: 0x170
	[FieldOffset(Offset = "0x178")]
	[Token(Token = "0x4000D16")]
	private XmlNode[] markup; //Field offset: 0x178
	[FieldOffset(Offset = "0x180")]
	[Token(Token = "0x4000D17")]
	private XmlSchemaRedefine redefine; //Field offset: 0x180
	[FieldOffset(Offset = "0x188")]
	[Token(Token = "0x4000D18")]
	private ValidationEventHandler validationEventHandler; //Field offset: 0x188
	[FieldOffset(Offset = "0x190")]
	[Token(Token = "0x4000D19")]
	private ArrayList unhandledAttributes; //Field offset: 0x190
	[FieldOffset(Offset = "0x198")]
	[Token(Token = "0x4000D1A")]
	private Hashtable namespaces; //Field offset: 0x198

	[Token(Token = "0x17000679")]
	private Token CurrentElement
	{
		[Address(RVA = "0x15EDAA4", Offset = "0x15EDAA4", Length = "0x18")]
		[Token(Token = "0x6001885")]
		private get { } //Length: 24
	}

	[Token(Token = "0x1700067B")]
	private XmlSchemaObject ParentContainer
	{
		[Address(RVA = "0x15EDB34", Offset = "0x15EDB34", Length = "0x90")]
		[Token(Token = "0x6001887")]
		private get { } //Length: 144
	}

	[Token(Token = "0x1700067A")]
	private Token ParentElement
	{
		[Address(RVA = "0x15EDABC", Offset = "0x15EDABC", Length = "0x78")]
		[Token(Token = "0x6001886")]
		private get { } //Length: 120
	}

	[Address(RVA = "0x15F2094", Offset = "0x15F2094", Length = "0x4644")]
	[Token(Token = "0x6001904")]
	private static XsdBuilder() { }

	[Address(RVA = "0x15EBFC4", Offset = "0x15EBFC4", Length = "0x1B4")]
	[Token(Token = "0x600187B")]
	internal XsdBuilder(XmlReader reader, XmlNamespaceManager curmgr, XmlSchema schema, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventhandler) { }

	[Address(RVA = "0x15EE4C0", Offset = "0x15EE4C0", Length = "0x234")]
	[Token(Token = "0x60018F3")]
	private void AddAttribute(XmlSchemaObject value) { }

	[Address(RVA = "0x15F0B40", Offset = "0x15F0B40", Length = "0x2D8")]
	[Token(Token = "0x60018F4")]
	private void AddParticle(XmlSchemaParticle particle) { }

	[Address(RVA = "0x15EDBC4", Offset = "0x15EDBC4", Length = "0x24")]
	[Token(Token = "0x600188A")]
	private static void BuildAnnotated_Id(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1074", Offset = "0x15F1074", Length = "0x20")]
	[Token(Token = "0x60018DB")]
	private static void BuildAny_Namespace(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1094", Offset = "0x15F1094", Length = "0xA0")]
	[Token(Token = "0x60018DC")]
	private static void BuildAny_ProcessContents(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0938", Offset = "0x15F0938", Length = "0x20")]
	[Token(Token = "0x60018CF")]
	private static void BuildAnyAttribute_Namespace(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0958", Offset = "0x15F0958", Length = "0xA0")]
	[Token(Token = "0x60018D0")]
	private static void BuildAnyAttribute_ProcessContents(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1B80", Offset = "0x15F1B80", Length = "0x68")]
	[Token(Token = "0x60018ED")]
	private static void BuildAppinfo_Source(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE6F4", Offset = "0x15EE6F4", Length = "0x20")]
	[Token(Token = "0x600189B")]
	private static void BuildAttribute_Default(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE714", Offset = "0x15EE714", Length = "0x20")]
	[Token(Token = "0x600189C")]
	private static void BuildAttribute_Fixed(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE734", Offset = "0x15EE734", Length = "0xA0")]
	[Token(Token = "0x600189D")]
	private static void BuildAttribute_Form(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EEA68", Offset = "0x15EEA68", Length = "0x20")]
	[Token(Token = "0x60018A0")]
	private static void BuildAttribute_Name(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE874", Offset = "0x15EE874", Length = "0x70")]
	[Token(Token = "0x600189F")]
	private static void BuildAttribute_Ref(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EEA88", Offset = "0x15EEA88", Length = "0x70")]
	[Token(Token = "0x60018A1")]
	private static void BuildAttribute_Type(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE7D4", Offset = "0x15EE7D4", Length = "0xA0")]
	[Token(Token = "0x600189E")]
	private static void BuildAttribute_Use(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F05C0", Offset = "0x15F05C0", Length = "0x20")]
	[Token(Token = "0x60018CB")]
	private static void BuildAttributeGroup_Name(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F064C", Offset = "0x15F064C", Length = "0x70")]
	[Token(Token = "0x60018CD")]
	private static void BuildAttributeGroupRef_Ref(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EFF04", Offset = "0x15EFF04", Length = "0x70")]
	[Token(Token = "0x60018C0")]
	private static void BuildComplexContent_Mixed(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0044", Offset = "0x15F0044", Length = "0x70")]
	[Token(Token = "0x60018C2")]
	private static void BuildComplexContentExtension_Base(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0130", Offset = "0x15F0130", Length = "0x70")]
	[Token(Token = "0x60018C4")]
	private static void BuildComplexContentRestriction_Base(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EFC44", Offset = "0x15EFC44", Length = "0x70")]
	[Token(Token = "0x60018BA")]
	private static void BuildComplexType_Abstract(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EFCB4", Offset = "0x15EFCB4", Length = "0x68")]
	[Token(Token = "0x60018BB")]
	private static void BuildComplexType_Block(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EFD1C", Offset = "0x15EFD1C", Length = "0x68")]
	[Token(Token = "0x60018BC")]
	private static void BuildComplexType_Final(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EFD84", Offset = "0x15EFD84", Length = "0x78")]
	[Token(Token = "0x60018BD")]
	private static void BuildComplexType_Mixed(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EFDFC", Offset = "0x15EFDFC", Length = "0x20")]
	[Token(Token = "0x60018BE")]
	private static void BuildComplexType_Name(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1CB4", Offset = "0x15F1CB4", Length = "0x68")]
	[Token(Token = "0x60018F0")]
	private static void BuildDocumentation_Source(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1D1C", Offset = "0x15F1D1C", Length = "0x140")]
	[Token(Token = "0x60018F1")]
	private static void BuildDocumentation_XmlLang(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EEBE8", Offset = "0x15EEBE8", Length = "0x70")]
	[Token(Token = "0x60018A3")]
	private static void BuildElement_Abstract(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EED64", Offset = "0x15EED64", Length = "0x68")]
	[Token(Token = "0x60018A4")]
	private static void BuildElement_Block(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EEDCC", Offset = "0x15EEDCC", Length = "0x20")]
	[Token(Token = "0x60018A5")]
	private static void BuildElement_Default(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EEEFC", Offset = "0x15EEEFC", Length = "0x68")]
	[Token(Token = "0x60018A8")]
	private static void BuildElement_Final(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EEF64", Offset = "0x15EEF64", Length = "0x20")]
	[Token(Token = "0x60018A9")]
	private static void BuildElement_Fixed(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EEDEC", Offset = "0x15EEDEC", Length = "0xA0")]
	[Token(Token = "0x60018A6")]
	private static void BuildElement_Form(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EEF84", Offset = "0x15EEF84", Length = "0x18")]
	[Token(Token = "0x60018AA")]
	private static void BuildElement_MaxOccurs(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF05C", Offset = "0x15EF05C", Length = "0x18")]
	[Token(Token = "0x60018AB")]
	private static void BuildElement_MinOccurs(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF134", Offset = "0x15EF134", Length = "0x20")]
	[Token(Token = "0x60018AC")]
	private static void BuildElement_Name(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF154", Offset = "0x15EF154", Length = "0x70")]
	[Token(Token = "0x60018AD")]
	private static void BuildElement_Nillable(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF1C4", Offset = "0x15EF1C4", Length = "0x70")]
	[Token(Token = "0x60018AE")]
	private static void BuildElement_Ref(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EEE8C", Offset = "0x15EEE8C", Length = "0x70")]
	[Token(Token = "0x60018A7")]
	private static void BuildElement_SubstitutionGroup(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF234", Offset = "0x15EF234", Length = "0x70")]
	[Token(Token = "0x60018AF")]
	private static void BuildElement_Type(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F156C", Offset = "0x15F156C", Length = "0x78")]
	[Token(Token = "0x60018E2")]
	private static void BuildFacet_Fixed(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F15E4", Offset = "0x15F15E4", Length = "0x20")]
	[Token(Token = "0x60018E3")]
	private static void BuildFacet_Value(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F19F4", Offset = "0x15F19F4", Length = "0x20")]
	[Token(Token = "0x60018EA")]
	private static void BuildField_XPath(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0AB0", Offset = "0x15F0AB0", Length = "0x20")]
	[Token(Token = "0x60018D2")]
	private static void BuildGroup_Name(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0E48", Offset = "0x15F0E48", Length = "0x70")]
	[Token(Token = "0x60018D6")]
	private static void BuildGroupRef_Ref(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1740", Offset = "0x15F1740", Length = "0x20")]
	[Token(Token = "0x60018E5")]
	private static void BuildIdentityConstraint_Name(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1760", Offset = "0x15F1760", Length = "0x120")]
	[Token(Token = "0x60018E6")]
	private static void BuildIdentityConstraint_Refer(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE2FC", Offset = "0x15EE2FC", Length = "0x20")]
	[Token(Token = "0x6001895")]
	private static void BuildImport_Namespace(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE31C", Offset = "0x15EE31C", Length = "0x20")]
	[Token(Token = "0x6001896")]
	private static void BuildImport_SchemaLocation(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE234", Offset = "0x15EE234", Length = "0x20")]
	[Token(Token = "0x6001893")]
	private static void BuildInclude_SchemaLocation(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F11B4", Offset = "0x15F11B4", Length = "0x20")]
	[Token(Token = "0x60018DE")]
	private static void BuildNotation_Name(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F11D4", Offset = "0x15F11D4", Length = "0x20")]
	[Token(Token = "0x60018DF")]
	private static void BuildNotation_Public(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F11F4", Offset = "0x15F11F4", Length = "0x20")]
	[Token(Token = "0x60018E0")]
	private static void BuildNotation_System(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0E18", Offset = "0x15F0E18", Length = "0x18")]
	[Token(Token = "0x60018D4")]
	private static void BuildParticle_MaxOccurs(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0E30", Offset = "0x15F0E30", Length = "0x18")]
	[Token(Token = "0x60018D5")]
	private static void BuildParticle_MinOccurs(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE3E4", Offset = "0x15EE3E4", Length = "0x20")]
	[Token(Token = "0x6001898")]
	private static void BuildRedefine_SchemaLocation(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EDBE8", Offset = "0x15EDBE8", Length = "0xA0")]
	[Token(Token = "0x600188B")]
	private static void BuildSchema_AttributeFormDefault(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE104", Offset = "0x15EE104", Length = "0x68")]
	[Token(Token = "0x6001890")]
	private static void BuildSchema_BlockDefault(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EDD6C", Offset = "0x15EDD6C", Length = "0xA0")]
	[Token(Token = "0x600188C")]
	private static void BuildSchema_ElementFormDefault(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EDE4C", Offset = "0x15EDE4C", Length = "0x68")]
	[Token(Token = "0x600188F")]
	private static void BuildSchema_FinalDefault(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EDE0C", Offset = "0x15EDE0C", Length = "0x20")]
	[Token(Token = "0x600188D")]
	private static void BuildSchema_TargetNamespace(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EDE2C", Offset = "0x15EDE2C", Length = "0x20")]
	[Token(Token = "0x600188E")]
	private static void BuildSchema_Version(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1924", Offset = "0x15F1924", Length = "0x20")]
	[Token(Token = "0x60018E8")]
	private static void BuildSelector_XPath(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0358", Offset = "0x15F0358", Length = "0x70")]
	[Token(Token = "0x60018C7")]
	private static void BuildSimpleContentExtension_Base(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0498", Offset = "0x15F0498", Length = "0x70")]
	[Token(Token = "0x60018C9")]
	private static void BuildSimpleContentRestriction_Base(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF5D0", Offset = "0x15EF5D0", Length = "0x68")]
	[Token(Token = "0x60018B2")]
	private static void BuildSimpleType_Final(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF5B0", Offset = "0x15EF5B0", Length = "0x20")]
	[Token(Token = "0x60018B1")]
	private static void BuildSimpleType_Name(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF964", Offset = "0x15EF964", Length = "0x70")]
	[Token(Token = "0x60018B6")]
	private static void BuildSimpleTypeList_ItemType(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EFA78", Offset = "0x15EFA78", Length = "0x70")]
	[Token(Token = "0x60018B8")]
	private static void BuildSimpleTypeRestriction_Base(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF6DC", Offset = "0x15EF6DC", Length = "0x1DC")]
	[Token(Token = "0x60018B4")]
	private static void BuildSimpleTypeUnion_MemberTypes(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1BEC", Offset = "0x15F1BEC", Length = "0x24")]
	[Token(Token = "0x60018EE")]
	private static void EndAppinfo(XsdBuilder builder) { }

	[Address(RVA = "0x15ECD6C", Offset = "0x15ECD6C", Length = "0x3C")]
	[Token(Token = "0x6001882")]
	internal virtual void EndChildren() { }

	[Address(RVA = "0x15F1E5C", Offset = "0x15F1E5C", Length = "0x24")]
	[Token(Token = "0x60018F2")]
	private static void EndDocumentation(XsdBuilder builder) { }

	[Address(RVA = "0x15EE404", Offset = "0x15EE404", Length = "0x18")]
	[Token(Token = "0x6001899")]
	private static void EndRedefine(XsdBuilder builder) { }

	[Address(RVA = "0x15EDAA4", Offset = "0x15EDAA4", Length = "0x18")]
	[Token(Token = "0x6001885")]
	private Token get_CurrentElement() { }

	[Address(RVA = "0x15EDB34", Offset = "0x15EDB34", Length = "0x90")]
	[Token(Token = "0x6001887")]
	private XmlSchemaObject get_ParentContainer() { }

	[Address(RVA = "0x15EDABC", Offset = "0x15EDABC", Length = "0x78")]
	[Token(Token = "0x6001886")]
	private Token get_ParentElement() { }

	[Address(RVA = "0x15ECE64", Offset = "0x15ECE64", Length = "0x138")]
	[Token(Token = "0x6001888")]
	private XmlSchemaObject GetContainer(State state) { }

	[Address(RVA = "0x15EC290", Offset = "0x15EC290", Length = "0x158")]
	[Token(Token = "0x60018F5")]
	private bool GetNextState(XmlQualifiedName qname) { }

	[Address(RVA = "0x15F0EB8", Offset = "0x15F0EB8", Length = "0x70")]
	[Token(Token = "0x60018D7")]
	private static void InitAll(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1A14", Offset = "0x15F1A14", Length = "0xC8")]
	[Token(Token = "0x60018EB")]
	private static void InitAnnotation(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1004", Offset = "0x15F1004", Length = "0x70")]
	[Token(Token = "0x60018DA")]
	private static void InitAny(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F06BC", Offset = "0x15F06BC", Length = "0x27C")]
	[Token(Token = "0x60018CE")]
	private static void InitAnyAttribute(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1ADC", Offset = "0x15F1ADC", Length = "0xA4")]
	[Token(Token = "0x60018EC")]
	private static void InitAppinfo(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE41C", Offset = "0x15EE41C", Length = "0xA4")]
	[Token(Token = "0x600189A")]
	private static void InitAttribute(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0508", Offset = "0x15F0508", Length = "0xB8")]
	[Token(Token = "0x60018CA")]
	private static void InitAttributeGroup(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F05E0", Offset = "0x15F05E0", Length = "0x6C")]
	[Token(Token = "0x60018CC")]
	private static void InitAttributeGroupRef(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0F28", Offset = "0x15F0F28", Length = "0x70")]
	[Token(Token = "0x60018D8")]
	private static void InitChoice(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EFE1C", Offset = "0x15EFE1C", Length = "0xE8")]
	[Token(Token = "0x60018BF")]
	private static void InitComplexContent(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EFF74", Offset = "0x15EFF74", Length = "0xD0")]
	[Token(Token = "0x60018C1")]
	private static void InitComplexContentExtension(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F00B4", Offset = "0x15F00B4", Length = "0x7C")]
	[Token(Token = "0x60018C3")]
	private static void InitComplexContentRestriction(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EFAE8", Offset = "0x15EFAE8", Length = "0x15C")]
	[Token(Token = "0x60018B9")]
	private static void InitComplexType(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1C10", Offset = "0x15F1C10", Length = "0xA4")]
	[Token(Token = "0x60018EF")]
	private static void InitDocumentation(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EEAF8", Offset = "0x15EEAF8", Length = "0xF0")]
	[Token(Token = "0x60018A2")]
	private static void InitElement(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1214", Offset = "0x15F1214", Length = "0x358")]
	[Token(Token = "0x60018E1")]
	private static void InitFacet(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1944", Offset = "0x15F1944", Length = "0xB0")]
	[Token(Token = "0x60018E9")]
	private static void InitField(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F09F8", Offset = "0x15F09F8", Length = "0xB8")]
	[Token(Token = "0x60018D1")]
	private static void InitGroup(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0AD0", Offset = "0x15F0AD0", Length = "0x70")]
	[Token(Token = "0x60018D3")]
	private static void InitGroupRef(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1604", Offset = "0x15F1604", Length = "0x13C")]
	[Token(Token = "0x60018E4")]
	private static void InitIdentityConstraint(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE254", Offset = "0x15EE254", Length = "0xA8")]
	[Token(Token = "0x6001894")]
	private static void InitImport(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE18C", Offset = "0x15EE18C", Length = "0xA8")]
	[Token(Token = "0x6001892")]
	private static void InitInclude(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1134", Offset = "0x15F1134", Length = "0x80")]
	[Token(Token = "0x60018DD")]
	private static void InitNotation(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE33C", Offset = "0x15EE33C", Length = "0xA8")]
	[Token(Token = "0x6001897")]
	private static void InitRedefine(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EE16C", Offset = "0x15EE16C", Length = "0x20")]
	[Token(Token = "0x6001891")]
	private static void InitSchema(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F1880", Offset = "0x15F1880", Length = "0xA4")]
	[Token(Token = "0x60018E7")]
	private static void InitSelector(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0F98", Offset = "0x15F0F98", Length = "0x6C")]
	[Token(Token = "0x60018D9")]
	private static void InitSequence(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F01A0", Offset = "0x15F01A0", Length = "0xE8")]
	[Token(Token = "0x60018C5")]
	private static void InitSimpleContent(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F0288", Offset = "0x15F0288", Length = "0xD0")]
	[Token(Token = "0x60018C6")]
	private static void InitSimpleContentExtension(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15F03C8", Offset = "0x15F03C8", Length = "0xD0")]
	[Token(Token = "0x60018C8")]
	private static void InitSimpleContentRestriction(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF2A4", Offset = "0x15EF2A4", Length = "0x30C")]
	[Token(Token = "0x60018B0")]
	private static void InitSimpleType(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF8C0", Offset = "0x15EF8C0", Length = "0xA4")]
	[Token(Token = "0x60018B5")]
	private static void InitSimpleTypeList(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF9D4", Offset = "0x15EF9D4", Length = "0xA4")]
	[Token(Token = "0x60018B7")]
	private static void InitSimpleTypeRestriction(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15EF638", Offset = "0x15EF638", Length = "0xA4")]
	[Token(Token = "0x60018B3")]
	private static void InitSimpleTypeUnion(XsdBuilder builder, string value) { }

	[Address(RVA = "0x15ECB7C", Offset = "0x15ECB7C", Length = "0x18")]
	[Token(Token = "0x600187E")]
	internal virtual bool IsContentParsed() { }

	[Address(RVA = "0x15EC524", Offset = "0x15EC524", Length = "0x24")]
	[Token(Token = "0x60018F6")]
	private bool IsSkipableElement(XmlQualifiedName qname) { }

	[Address(RVA = "0x15EDEB4", Offset = "0x15EDEB4", Length = "0x250")]
	[Token(Token = "0x60018FC")]
	private int ParseBlockFinalEnum(string value, string attributeName) { }

	[Address(RVA = "0x15EEC58", Offset = "0x15EEC58", Length = "0x10C")]
	[Token(Token = "0x60018F9")]
	private bool ParseBoolean(string value, string attributeName) { }

	[Address(RVA = "0x15EDC88", Offset = "0x15EDC88", Length = "0xE4")]
	[Token(Token = "0x60018FA")]
	private int ParseEnum(string value, string attributeName, String[] values) { }

	[Address(RVA = "0x15EE8E4", Offset = "0x15EE8E4", Length = "0x184")]
	[Token(Token = "0x60018FB")]
	private XmlQualifiedName ParseQName(string value, string attributeName) { }

	[Address(RVA = "0x15F1BE8", Offset = "0x15F1BE8", Length = "0x4")]
	[Token(Token = "0x60018FD")]
	private static string ParseUriReference(string s) { }

	[Address(RVA = "0x15ECDA8", Offset = "0x15ECDA8", Length = "0xBC")]
	[Token(Token = "0x6001884")]
	private void Pop() { }

	[Address(RVA = "0x15EC630", Offset = "0x15EC630", Length = "0x458")]
	[Token(Token = "0x600187D")]
	internal virtual void ProcessAttribute(string prefix, string name, string ns, string value) { }

	[Address(RVA = "0x15ECB9C", Offset = "0x15ECB9C", Length = "0x58")]
	[Token(Token = "0x6001880")]
	internal virtual void ProcessCData(string value) { }

	[Address(RVA = "0x15EC178", Offset = "0x15EC178", Length = "0x118")]
	[Token(Token = "0x600187C")]
	internal virtual bool ProcessElement(string prefix, string name, string ns) { }

	[Address(RVA = "0x15ECB94", Offset = "0x15ECB94", Length = "0x8")]
	[Token(Token = "0x600187F")]
	internal virtual void ProcessMarkup(XmlNode[] markup) { }

	[Address(RVA = "0x15EC3E8", Offset = "0x15EC3E8", Length = "0x98")]
	[Token(Token = "0x6001883")]
	private void Push() { }

	[Address(RVA = "0x15EC480", Offset = "0x15EC480", Length = "0xA4")]
	[Token(Token = "0x6001903")]
	private void RecordPosition() { }

	[Address(RVA = "0x15F1E80", Offset = "0x15F1E80", Length = "0x140")]
	[Token(Token = "0x60018FE")]
	private void SendValidationEvent(string code, string arg0, string arg1, string arg2) { }

	[Address(RVA = "0x15EC548", Offset = "0x15EC548", Length = "0xE8")]
	[Token(Token = "0x60018FF")]
	private void SendValidationEvent(string code, string msg) { }

	[Address(RVA = "0x15ECA88", Offset = "0x15ECA88", Length = "0xF4")]
	[Token(Token = "0x6001900")]
	private void SendValidationEvent(string code, String[] args, XmlSeverityType severity) { }

	[Address(RVA = "0x15F1FC0", Offset = "0x15F1FC0", Length = "0xD4")]
	[Token(Token = "0x6001901")]
	private void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity) { }

	[Address(RVA = "0x15EF8B8", Offset = "0x15EF8B8", Length = "0x8")]
	[Token(Token = "0x6001902")]
	private void SendValidationEvent(XmlSchemaException e) { }

	[Address(RVA = "0x15ECF9C", Offset = "0x15ECF9C", Length = "0xB08")]
	[Token(Token = "0x6001889")]
	private void SetContainer(State state, object container) { }

	[Address(RVA = "0x15EEF9C", Offset = "0x15EEF9C", Length = "0xC0")]
	[Token(Token = "0x60018F8")]
	private void SetMaxOccurs(XmlSchemaParticle particle, string value) { }

	[Address(RVA = "0x15EF074", Offset = "0x15EF074", Length = "0xC0")]
	[Token(Token = "0x60018F7")]
	private void SetMinOccurs(XmlSchemaParticle particle, string value) { }

	[Address(RVA = "0x15ECBF4", Offset = "0x15ECBF4", Length = "0x178")]
	[Token(Token = "0x6001881")]
	internal virtual void StartChildren() { }

}

