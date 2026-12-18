namespace System.Xml.Schema;

[Token(Token = "0x20001DA")]
internal sealed class SchemaElementDecl : SchemaDeclBase, IDtdAttributeListInfo
{
	[Token(Token = "0x40008FC")]
	internal static readonly SchemaElementDecl Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40008EE")]
	private Dictionary<XmlQualifiedName, SchemaAttDef> attdefs; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40008EF")]
	private List<IDtdDefaultAttributeInfo> defaultAttdefs; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40008F0")]
	private bool isIdDeclared; //Field offset: 0x70
	[FieldOffset(Offset = "0x71")]
	[Token(Token = "0x40008F1")]
	private bool hasNonCDataAttribute; //Field offset: 0x71
	[FieldOffset(Offset = "0x72")]
	[Token(Token = "0x40008F2")]
	private bool isAbstract; //Field offset: 0x72
	[FieldOffset(Offset = "0x73")]
	[Token(Token = "0x40008F3")]
	private bool isNillable; //Field offset: 0x73
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40008F4")]
	private bool hasRequiredAttribute; //Field offset: 0x74
	[FieldOffset(Offset = "0x75")]
	[Token(Token = "0x40008F5")]
	private bool isNotationDeclared; //Field offset: 0x75
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40008F6")]
	private Dictionary<XmlQualifiedName, XmlQualifiedName> prohibitedAttributes; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40008F7")]
	private ContentValidator contentValidator; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40008F8")]
	private XmlSchemaAnyAttribute anyAttribute; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40008F9")]
	private XmlSchemaDerivationMethod block; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40008FA")]
	private CompiledIdentityConstraint[] constraints; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40008FB")]
	private XmlSchemaElement schemaElement; //Field offset: 0xA0

	[Token(Token = "0x17000503")]
	internal XmlSchemaAnyAttribute AnyAttribute
	{
		[Address(RVA = "0x158E4A0", Offset = "0x158E4A0", Length = "0x8")]
		[Token(Token = "0x60012B2")]
		internal get { } //Length: 8
		[Address(RVA = "0x158E4A8", Offset = "0x158E4A8", Length = "0x8")]
		[Token(Token = "0x60012B3")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000507")]
	internal Dictionary<XmlQualifiedName, SchemaAttDef> AttDefs
	{
		[Address(RVA = "0x158E668", Offset = "0x158E668", Length = "0x8")]
		[Token(Token = "0x60012BB")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170004FE")]
	internal XmlSchemaDerivationMethod Block
	{
		[Address(RVA = "0x158E458", Offset = "0x158E458", Length = "0x8")]
		[Token(Token = "0x60012AA")]
		internal get { } //Length: 8
		[Address(RVA = "0x158E460", Offset = "0x158E460", Length = "0x8")]
		[Token(Token = "0x60012AB")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000504")]
	internal CompiledIdentityConstraint[] Constraints
	{
		[Address(RVA = "0x158E4B0", Offset = "0x158E4B0", Length = "0x8")]
		[Token(Token = "0x60012B4")]
		internal get { } //Length: 8
		[Address(RVA = "0x158E4B8", Offset = "0x158E4B8", Length = "0x8")]
		[Token(Token = "0x60012B5")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000502")]
	internal ContentValidator ContentValidator
	{
		[Address(RVA = "0x158E490", Offset = "0x158E490", Length = "0x8")]
		[Token(Token = "0x60012B0")]
		internal get { } //Length: 8
		[Address(RVA = "0x158E498", Offset = "0x158E498", Length = "0x8")]
		[Token(Token = "0x60012B1")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000506")]
	internal IList<IDtdDefaultAttributeInfo> DefaultAttDefs
	{
		[Address(RVA = "0x158E660", Offset = "0x158E660", Length = "0x8")]
		[Token(Token = "0x60012BA")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000500")]
	internal bool HasDefaultAttribute
	{
		[Address(RVA = "0x158E478", Offset = "0x158E478", Length = "0x10")]
		[Token(Token = "0x60012AE")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x170004FB")]
	internal bool HasNonCDataAttribute
	{
		[Address(RVA = "0x158E3C4", Offset = "0x158E3C4", Length = "0x8")]
		[Token(Token = "0x60012A3")]
		internal get { } //Length: 8
		[Address(RVA = "0x158E3CC", Offset = "0x158E3CC", Length = "0x8")]
		[Token(Token = "0x60012A4")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000501")]
	internal bool HasRequiredAttribute
	{
		[Address(RVA = "0x158E488", Offset = "0x158E488", Length = "0x8")]
		[Token(Token = "0x60012AF")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170004FC")]
	internal bool IsAbstract
	{
		[Address(RVA = "0x158E438", Offset = "0x158E438", Length = "0x8")]
		[Token(Token = "0x60012A6")]
		internal get { } //Length: 8
		[Address(RVA = "0x158E440", Offset = "0x158E440", Length = "0x8")]
		[Token(Token = "0x60012A7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004FA")]
	internal bool IsIdDeclared
	{
		[Address(RVA = "0x158E3B4", Offset = "0x158E3B4", Length = "0x8")]
		[Token(Token = "0x60012A1")]
		internal get { } //Length: 8
		[Address(RVA = "0x158E3BC", Offset = "0x158E3BC", Length = "0x8")]
		[Token(Token = "0x60012A2")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004FD")]
	internal bool IsNillable
	{
		[Address(RVA = "0x158E448", Offset = "0x158E448", Length = "0x8")]
		[Token(Token = "0x60012A8")]
		internal get { } //Length: 8
		[Address(RVA = "0x158E450", Offset = "0x158E450", Length = "0x8")]
		[Token(Token = "0x60012A9")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004FF")]
	internal bool IsNotationDeclared
	{
		[Address(RVA = "0x158E468", Offset = "0x158E468", Length = "0x8")]
		[Token(Token = "0x60012AC")]
		internal get { } //Length: 8
		[Address(RVA = "0x158E470", Offset = "0x158E470", Length = "0x8")]
		[Token(Token = "0x60012AD")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000508")]
	internal Dictionary<XmlQualifiedName, XmlQualifiedName> ProhibitedAttributes
	{
		[Address(RVA = "0x158E670", Offset = "0x158E670", Length = "0x8")]
		[Token(Token = "0x60012BC")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000505")]
	internal XmlSchemaElement SchemaElement
	{
		[Address(RVA = "0x158E4C0", Offset = "0x158E4C0", Length = "0x8")]
		[Token(Token = "0x60012B6")]
		internal get { } //Length: 8
		[Address(RVA = "0x158E4C8", Offset = "0x158E4C8", Length = "0x8")]
		[Token(Token = "0x60012B7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004F9")]
	private override bool System.Xml.IDtdAttributeListInfo.HasNonCDataAttributes
	{
		[Address(RVA = "0x158E2F0", Offset = "0x158E2F0", Length = "0x8")]
		[Token(Token = "0x600129E")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x158E980", Offset = "0x158E980", Length = "0x58")]
	[Token(Token = "0x60012BE")]
	private static SchemaElementDecl() { }

	[Address(RVA = "0x158E154", Offset = "0x158E154", Length = "0xD8")]
	[Token(Token = "0x600129C")]
	internal SchemaElementDecl(XmlQualifiedName name, string prefix) { }

	[Address(RVA = "0x158DF8C", Offset = "0x158DF8C", Length = "0xC0")]
	[Token(Token = "0x600129A")]
	internal SchemaElementDecl() { }

	[Address(RVA = "0x158E04C", Offset = "0x158E04C", Length = "0x108")]
	[Token(Token = "0x600129B")]
	internal SchemaElementDecl(XmlSchemaDatatype dtype) { }

	[Address(RVA = "0x158E4D0", Offset = "0x158E4D0", Length = "0x118")]
	[Token(Token = "0x60012B8")]
	internal void AddAttDef(SchemaAttDef attdef) { }

	[Address(RVA = "0x158E678", Offset = "0x158E678", Length = "0x308")]
	[Token(Token = "0x60012BD")]
	internal void CheckAttributes(Hashtable presence, bool standalone) { }

	[Address(RVA = "0x158E3D4", Offset = "0x158E3D4", Length = "0x64")]
	[Token(Token = "0x60012A5")]
	internal SchemaElementDecl Clone() { }

	[Address(RVA = "0x158E22C", Offset = "0x158E22C", Length = "0xC4")]
	[Token(Token = "0x600129D")]
	internal static SchemaElementDecl CreateAnyTypeElementDecl() { }

	[Address(RVA = "0x158E4A0", Offset = "0x158E4A0", Length = "0x8")]
	[Token(Token = "0x60012B2")]
	internal XmlSchemaAnyAttribute get_AnyAttribute() { }

	[Address(RVA = "0x158E668", Offset = "0x158E668", Length = "0x8")]
	[Token(Token = "0x60012BB")]
	internal Dictionary<XmlQualifiedName, SchemaAttDef> get_AttDefs() { }

	[Address(RVA = "0x158E458", Offset = "0x158E458", Length = "0x8")]
	[Token(Token = "0x60012AA")]
	internal XmlSchemaDerivationMethod get_Block() { }

	[Address(RVA = "0x158E4B0", Offset = "0x158E4B0", Length = "0x8")]
	[Token(Token = "0x60012B4")]
	internal CompiledIdentityConstraint[] get_Constraints() { }

	[Address(RVA = "0x158E490", Offset = "0x158E490", Length = "0x8")]
	[Token(Token = "0x60012B0")]
	internal ContentValidator get_ContentValidator() { }

	[Address(RVA = "0x158E660", Offset = "0x158E660", Length = "0x8")]
	[Token(Token = "0x60012BA")]
	internal IList<IDtdDefaultAttributeInfo> get_DefaultAttDefs() { }

	[Address(RVA = "0x158E478", Offset = "0x158E478", Length = "0x10")]
	[Token(Token = "0x60012AE")]
	internal bool get_HasDefaultAttribute() { }

	[Address(RVA = "0x158E3C4", Offset = "0x158E3C4", Length = "0x8")]
	[Token(Token = "0x60012A3")]
	internal bool get_HasNonCDataAttribute() { }

	[Address(RVA = "0x158E488", Offset = "0x158E488", Length = "0x8")]
	[Token(Token = "0x60012AF")]
	internal bool get_HasRequiredAttribute() { }

	[Address(RVA = "0x158E438", Offset = "0x158E438", Length = "0x8")]
	[Token(Token = "0x60012A6")]
	internal bool get_IsAbstract() { }

	[Address(RVA = "0x158E3B4", Offset = "0x158E3B4", Length = "0x8")]
	[Token(Token = "0x60012A1")]
	internal bool get_IsIdDeclared() { }

	[Address(RVA = "0x158E448", Offset = "0x158E448", Length = "0x8")]
	[Token(Token = "0x60012A8")]
	internal bool get_IsNillable() { }

	[Address(RVA = "0x158E468", Offset = "0x158E468", Length = "0x8")]
	[Token(Token = "0x60012AC")]
	internal bool get_IsNotationDeclared() { }

	[Address(RVA = "0x158E670", Offset = "0x158E670", Length = "0x8")]
	[Token(Token = "0x60012BC")]
	internal Dictionary<XmlQualifiedName, XmlQualifiedName> get_ProhibitedAttributes() { }

	[Address(RVA = "0x158E4C0", Offset = "0x158E4C0", Length = "0x8")]
	[Token(Token = "0x60012B6")]
	internal XmlSchemaElement get_SchemaElement() { }

	[Address(RVA = "0x158E5E8", Offset = "0x158E5E8", Length = "0x78")]
	[Token(Token = "0x60012B9")]
	internal SchemaAttDef GetAttDef(XmlQualifiedName qname) { }

	[Address(RVA = "0x158E4A8", Offset = "0x158E4A8", Length = "0x8")]
	[Token(Token = "0x60012B3")]
	internal void set_AnyAttribute(XmlSchemaAnyAttribute value) { }

	[Address(RVA = "0x158E460", Offset = "0x158E460", Length = "0x8")]
	[Token(Token = "0x60012AB")]
	internal void set_Block(XmlSchemaDerivationMethod value) { }

	[Address(RVA = "0x158E4B8", Offset = "0x158E4B8", Length = "0x8")]
	[Token(Token = "0x60012B5")]
	internal void set_Constraints(CompiledIdentityConstraint[] value) { }

	[Address(RVA = "0x158E498", Offset = "0x158E498", Length = "0x8")]
	[Token(Token = "0x60012B1")]
	internal void set_ContentValidator(ContentValidator value) { }

	[Address(RVA = "0x158E3CC", Offset = "0x158E3CC", Length = "0x8")]
	[Token(Token = "0x60012A4")]
	internal void set_HasNonCDataAttribute(bool value) { }

	[Address(RVA = "0x158E440", Offset = "0x158E440", Length = "0x8")]
	[Token(Token = "0x60012A7")]
	internal void set_IsAbstract(bool value) { }

	[Address(RVA = "0x158E3BC", Offset = "0x158E3BC", Length = "0x8")]
	[Token(Token = "0x60012A2")]
	internal void set_IsIdDeclared(bool value) { }

	[Address(RVA = "0x158E450", Offset = "0x158E450", Length = "0x8")]
	[Token(Token = "0x60012A9")]
	internal void set_IsNillable(bool value) { }

	[Address(RVA = "0x158E470", Offset = "0x158E470", Length = "0x8")]
	[Token(Token = "0x60012AD")]
	internal void set_IsNotationDeclared(bool value) { }

	[Address(RVA = "0x158E4C8", Offset = "0x158E4C8", Length = "0x8")]
	[Token(Token = "0x60012B7")]
	internal void set_SchemaElement(XmlSchemaElement value) { }

	[Address(RVA = "0x158E2F0", Offset = "0x158E2F0", Length = "0x8")]
	[Token(Token = "0x600129E")]
	private override bool System.Xml.IDtdAttributeListInfo.get_HasNonCDataAttributes() { }

	[Address(RVA = "0x158E2F8", Offset = "0x158E2F8", Length = "0xB4")]
	[Token(Token = "0x600129F")]
	private override IDtdAttributeInfo System.Xml.IDtdAttributeListInfo.LookupAttribute(string prefix, string localName) { }

	[Address(RVA = "0x158E3AC", Offset = "0x158E3AC", Length = "0x8")]
	[Token(Token = "0x60012A0")]
	private override IEnumerable<IDtdDefaultAttributeInfo> System.Xml.IDtdAttributeListInfo.LookupDefaultAttributes() { }

}

