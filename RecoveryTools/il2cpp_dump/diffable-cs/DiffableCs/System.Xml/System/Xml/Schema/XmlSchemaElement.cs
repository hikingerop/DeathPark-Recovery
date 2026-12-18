namespace System.Xml.Schema;

[Token(Token = "0x2000211")]
public class XmlSchemaElement : XmlSchemaParticle
{
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000B48")]
	private bool isAbstract; //Field offset: 0x74
	[FieldOffset(Offset = "0x75")]
	[Token(Token = "0x4000B49")]
	private bool hasAbstractAttribute; //Field offset: 0x75
	[FieldOffset(Offset = "0x76")]
	[Token(Token = "0x4000B4A")]
	private bool isNillable; //Field offset: 0x76
	[FieldOffset(Offset = "0x77")]
	[Token(Token = "0x4000B4B")]
	private bool hasNillableAttribute; //Field offset: 0x77
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000B4C")]
	private bool isLocalTypeDerivationChecked; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000B4D")]
	private XmlSchemaDerivationMethod block; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000B4E")]
	private XmlSchemaDerivationMethod final; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000B4F")]
	private XmlSchemaForm form; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000B50")]
	private string defaultValue; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000B51")]
	private string fixedValue; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000B52")]
	private string name; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000B53")]
	private XmlQualifiedName refName; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000B54")]
	private XmlQualifiedName substitutionGroup; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000B55")]
	private XmlQualifiedName typeName; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000B56")]
	private XmlSchemaType type; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000B57")]
	private XmlQualifiedName qualifiedName; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000B58")]
	private XmlSchemaType elementType; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000B59")]
	private XmlSchemaDerivationMethod blockResolved; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x4000B5A")]
	private XmlSchemaDerivationMethod finalResolved; //Field offset: 0xD4
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000B5B")]
	private XmlSchemaObjectCollection constraints; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000B5C")]
	private SchemaElementDecl elementDecl; //Field offset: 0xE0

	[DefaultValue(XmlSchemaDerivationMethod::None (256))]
	[Token(Token = "0x170005C9")]
	[XmlAttribute("block")]
	public XmlSchemaDerivationMethod Block
	{
		[Address(RVA = "0x15B9940", Offset = "0x15B9940", Length = "0x8")]
		[Token(Token = "0x6001526")]
		 get { } //Length: 8
		[Address(RVA = "0x15B9948", Offset = "0x15B9948", Length = "0x8")]
		[Token(Token = "0x6001527")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005D9")]
	[XmlIgnore]
	public XmlSchemaDerivationMethod BlockResolved
	{
		[Address(RVA = "0x15B9C2C", Offset = "0x15B9C2C", Length = "0x8")]
		[Token(Token = "0x6001541")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005D6")]
	[XmlElement("key", typeof(XmlSchemaKey))]
	[XmlElement("keyref", typeof(XmlSchemaKeyref))]
	[XmlElement("unique", typeof(XmlSchemaUnique))]
	public XmlSchemaObjectCollection Constraints
	{
		[Address(RVA = "0x15B9BB8", Offset = "0x15B9BB8", Length = "0x64")]
		[Token(Token = "0x600153E")]
		 get { } //Length: 100
	}

	[DefaultValue(null)]
	[Token(Token = "0x170005CA")]
	[XmlAttribute("default")]
	public string DefaultValue
	{
		[Address(RVA = "0x15B9950", Offset = "0x15B9950", Length = "0x8")]
		[Token(Token = "0x6001528")]
		 get { } //Length: 8
		[Address(RVA = "0x15B9958", Offset = "0x15B9958", Length = "0x8")]
		[Token(Token = "0x6001529")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005DD")]
	internal SchemaElementDecl ElementDecl
	{
		[Address(RVA = "0x15B9C90", Offset = "0x15B9C90", Length = "0x8")]
		[Token(Token = "0x600154A")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B9C98", Offset = "0x15B9C98", Length = "0x8")]
		[Token(Token = "0x600154B")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170005D8")]
	[XmlIgnore]
	public XmlSchemaType ElementSchemaType
	{
		[Address(RVA = "0x15B9C24", Offset = "0x15B9C24", Length = "0x8")]
		[Token(Token = "0x6001540")]
		 get { } //Length: 8
	}

	[DefaultValue(XmlSchemaDerivationMethod::None (256))]
	[Token(Token = "0x170005CB")]
	[XmlAttribute("final")]
	public XmlSchemaDerivationMethod Final
	{
		[Address(RVA = "0x15B9960", Offset = "0x15B9960", Length = "0x8")]
		[Token(Token = "0x600152A")]
		 get { } //Length: 8
		[Address(RVA = "0x15B9968", Offset = "0x15B9968", Length = "0x8")]
		[Token(Token = "0x600152B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005DA")]
	[XmlIgnore]
	public XmlSchemaDerivationMethod FinalResolved
	{
		[Address(RVA = "0x15B9C34", Offset = "0x15B9C34", Length = "0x8")]
		[Token(Token = "0x6001542")]
		 get { } //Length: 8
	}

	[DefaultValue(null)]
	[Token(Token = "0x170005CC")]
	[XmlAttribute("fixed")]
	public string FixedValue
	{
		[Address(RVA = "0x15B9970", Offset = "0x15B9970", Length = "0x8")]
		[Token(Token = "0x600152C")]
		 get { } //Length: 8
		[Address(RVA = "0x15B9978", Offset = "0x15B9978", Length = "0x8")]
		[Token(Token = "0x600152D")]
		 set { } //Length: 8
	}

	[DefaultValue(XmlSchemaForm::None (0))]
	[Token(Token = "0x170005CD")]
	[XmlAttribute("form")]
	public XmlSchemaForm Form
	{
		[Address(RVA = "0x15B9980", Offset = "0x15B9980", Length = "0x8")]
		[Token(Token = "0x600152E")]
		 get { } //Length: 8
		[Address(RVA = "0x15B9988", Offset = "0x15B9988", Length = "0x8")]
		[Token(Token = "0x600152F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005D1")]
	[XmlIgnore]
	internal bool HasAbstractAttribute
	{
		[Address(RVA = "0x15B99C0", Offset = "0x15B99C0", Length = "0x8")]
		[Token(Token = "0x6001535")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005DB")]
	internal bool HasConstraints
	{
		[Address(RVA = "0x15B9C5C", Offset = "0x15B9C5C", Length = "0x24")]
		[Token(Token = "0x6001547")]
		internal get { } //Length: 36
	}

	[Token(Token = "0x170005D0")]
	[XmlIgnore]
	internal bool HasNillableAttribute
	{
		[Address(RVA = "0x15B99B8", Offset = "0x15B99B8", Length = "0x8")]
		[Token(Token = "0x6001534")]
		internal get { } //Length: 8
	}

	[DefaultValue(False)]
	[Token(Token = "0x170005C8")]
	[XmlAttribute("abstract")]
	public bool IsAbstract
	{
		[Address(RVA = "0x15B9928", Offset = "0x15B9928", Length = "0x8")]
		[Token(Token = "0x6001524")]
		 get { } //Length: 8
		[Address(RVA = "0x15B9930", Offset = "0x15B9930", Length = "0x10")]
		[Token(Token = "0x6001525")]
		 set { } //Length: 16
	}

	[Token(Token = "0x170005DC")]
	internal bool IsLocalTypeDerivationChecked
	{
		[Address(RVA = "0x15B9C80", Offset = "0x15B9C80", Length = "0x8")]
		[Token(Token = "0x6001548")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B9C88", Offset = "0x15B9C88", Length = "0x8")]
		[Token(Token = "0x6001549")]
		internal set { } //Length: 8
	}

	[DefaultValue(False)]
	[Token(Token = "0x170005CF")]
	[XmlAttribute("nillable")]
	public bool IsNillable
	{
		[Address(RVA = "0x15B99A0", Offset = "0x15B99A0", Length = "0x8")]
		[Token(Token = "0x6001532")]
		 get { } //Length: 8
		[Address(RVA = "0x15B99A8", Offset = "0x15B99A8", Length = "0x10")]
		[Token(Token = "0x6001533")]
		 set { } //Length: 16
	}

	[DefaultValue(null)]
	[Token(Token = "0x170005CE")]
	[XmlAttribute("name")]
	public string Name
	{
		[Address(RVA = "0x15B9990", Offset = "0x15B9990", Length = "0x8")]
		[Token(Token = "0x6001530")]
		 get { } //Length: 8
		[Address(RVA = "0x15B9998", Offset = "0x15B9998", Length = "0x8")]
		[Token(Token = "0x6001531")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005DE")]
	[XmlIgnore]
	internal virtual string NameAttribute
	{
		[Address(RVA = "0x15B9CA0", Offset = "0x15B9CA0", Length = "0x8")]
		[Token(Token = "0x600154C")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B9CA8", Offset = "0x15B9CA8", Length = "0x8")]
		[Token(Token = "0x600154D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170005DF")]
	[XmlIgnore]
	internal virtual string NameString
	{
		[Address(RVA = "0x15B9CB0", Offset = "0x15B9CB0", Length = "0x1C")]
		[Token(Token = "0x600154E")]
		internal get { } //Length: 28
	}

	[Token(Token = "0x170005D7")]
	[XmlIgnore]
	public XmlQualifiedName QualifiedName
	{
		[Address(RVA = "0x15B9C1C", Offset = "0x15B9C1C", Length = "0x8")]
		[Token(Token = "0x600153F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005D2")]
	[XmlAttribute("ref")]
	public XmlQualifiedName RefName
	{
		[Address(RVA = "0x15B99C8", Offset = "0x15B99C8", Length = "0x8")]
		[Token(Token = "0x6001536")]
		 get { } //Length: 8
		[Address(RVA = "0x15B99D0", Offset = "0x15B99D0", Length = "0x98")]
		[Token(Token = "0x6001537")]
		 set { } //Length: 152
	}

	[Token(Token = "0x170005D5")]
	[XmlElement("complexType", typeof(XmlSchemaComplexType))]
	[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
	public XmlSchemaType SchemaType
	{
		[Address(RVA = "0x15B9BA8", Offset = "0x15B9BA8", Length = "0x8")]
		[Token(Token = "0x600153C")]
		 get { } //Length: 8
		[Address(RVA = "0x15B9BB0", Offset = "0x15B9BB0", Length = "0x8")]
		[Token(Token = "0x600153D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005D4")]
	[XmlAttribute("type")]
	public XmlQualifiedName SchemaTypeName
	{
		[Address(RVA = "0x15B9B08", Offset = "0x15B9B08", Length = "0x8")]
		[Token(Token = "0x600153A")]
		 get { } //Length: 8
		[Address(RVA = "0x15B9B10", Offset = "0x15B9B10", Length = "0x98")]
		[Token(Token = "0x600153B")]
		 set { } //Length: 152
	}

	[Token(Token = "0x170005D3")]
	[XmlAttribute("substitutionGroup")]
	public XmlQualifiedName SubstitutionGroup
	{
		[Address(RVA = "0x15B9A68", Offset = "0x15B9A68", Length = "0x8")]
		[Token(Token = "0x6001538")]
		 get { } //Length: 8
		[Address(RVA = "0x15B9A70", Offset = "0x15B9A70", Length = "0x98")]
		[Token(Token = "0x6001539")]
		 set { } //Length: 152
	}

	[Address(RVA = "0x15B9CD4", Offset = "0x15B9CD4", Length = "0x9C")]
	[Token(Token = "0x6001551")]
	public XmlSchemaElement() { }

	[Address(RVA = "0x15B9CCC", Offset = "0x15B9CCC", Length = "0x8")]
	[Token(Token = "0x600154F")]
	internal virtual XmlSchemaObject Clone() { }

	[Address(RVA = "0x15B49C4", Offset = "0x15B49C4", Length = "0x1EC")]
	[Token(Token = "0x6001550")]
	internal XmlSchemaObject Clone(XmlSchema parentSchema) { }

	[Address(RVA = "0x15B9940", Offset = "0x15B9940", Length = "0x8")]
	[Token(Token = "0x6001526")]
	public XmlSchemaDerivationMethod get_Block() { }

	[Address(RVA = "0x15B9C2C", Offset = "0x15B9C2C", Length = "0x8")]
	[Token(Token = "0x6001541")]
	public XmlSchemaDerivationMethod get_BlockResolved() { }

	[Address(RVA = "0x15B9BB8", Offset = "0x15B9BB8", Length = "0x64")]
	[Token(Token = "0x600153E")]
	public XmlSchemaObjectCollection get_Constraints() { }

	[Address(RVA = "0x15B9950", Offset = "0x15B9950", Length = "0x8")]
	[Token(Token = "0x6001528")]
	public string get_DefaultValue() { }

	[Address(RVA = "0x15B9C90", Offset = "0x15B9C90", Length = "0x8")]
	[Token(Token = "0x600154A")]
	internal SchemaElementDecl get_ElementDecl() { }

	[Address(RVA = "0x15B9C24", Offset = "0x15B9C24", Length = "0x8")]
	[Token(Token = "0x6001540")]
	public XmlSchemaType get_ElementSchemaType() { }

	[Address(RVA = "0x15B9960", Offset = "0x15B9960", Length = "0x8")]
	[Token(Token = "0x600152A")]
	public XmlSchemaDerivationMethod get_Final() { }

	[Address(RVA = "0x15B9C34", Offset = "0x15B9C34", Length = "0x8")]
	[Token(Token = "0x6001542")]
	public XmlSchemaDerivationMethod get_FinalResolved() { }

	[Address(RVA = "0x15B9970", Offset = "0x15B9970", Length = "0x8")]
	[Token(Token = "0x600152C")]
	public string get_FixedValue() { }

	[Address(RVA = "0x15B9980", Offset = "0x15B9980", Length = "0x8")]
	[Token(Token = "0x600152E")]
	public XmlSchemaForm get_Form() { }

	[Address(RVA = "0x15B99C0", Offset = "0x15B99C0", Length = "0x8")]
	[Token(Token = "0x6001535")]
	internal bool get_HasAbstractAttribute() { }

	[Address(RVA = "0x15B9C5C", Offset = "0x15B9C5C", Length = "0x24")]
	[Token(Token = "0x6001547")]
	internal bool get_HasConstraints() { }

	[Address(RVA = "0x15B99B8", Offset = "0x15B99B8", Length = "0x8")]
	[Token(Token = "0x6001534")]
	internal bool get_HasNillableAttribute() { }

	[Address(RVA = "0x15B9928", Offset = "0x15B9928", Length = "0x8")]
	[Token(Token = "0x6001524")]
	public bool get_IsAbstract() { }

	[Address(RVA = "0x15B9C80", Offset = "0x15B9C80", Length = "0x8")]
	[Token(Token = "0x6001548")]
	internal bool get_IsLocalTypeDerivationChecked() { }

	[Address(RVA = "0x15B99A0", Offset = "0x15B99A0", Length = "0x8")]
	[Token(Token = "0x6001532")]
	public bool get_IsNillable() { }

	[Address(RVA = "0x15B9990", Offset = "0x15B9990", Length = "0x8")]
	[Token(Token = "0x6001530")]
	public string get_Name() { }

	[Address(RVA = "0x15B9CA0", Offset = "0x15B9CA0", Length = "0x8")]
	[Token(Token = "0x600154C")]
	internal virtual string get_NameAttribute() { }

	[Address(RVA = "0x15B9CB0", Offset = "0x15B9CB0", Length = "0x1C")]
	[Token(Token = "0x600154E")]
	internal virtual string get_NameString() { }

	[Address(RVA = "0x15B9C1C", Offset = "0x15B9C1C", Length = "0x8")]
	[Token(Token = "0x600153F")]
	public XmlQualifiedName get_QualifiedName() { }

	[Address(RVA = "0x15B99C8", Offset = "0x15B99C8", Length = "0x8")]
	[Token(Token = "0x6001536")]
	public XmlQualifiedName get_RefName() { }

	[Address(RVA = "0x15B9BA8", Offset = "0x15B9BA8", Length = "0x8")]
	[Token(Token = "0x600153C")]
	public XmlSchemaType get_SchemaType() { }

	[Address(RVA = "0x15B9B08", Offset = "0x15B9B08", Length = "0x8")]
	[Token(Token = "0x600153A")]
	public XmlQualifiedName get_SchemaTypeName() { }

	[Address(RVA = "0x15B9A68", Offset = "0x15B9A68", Length = "0x8")]
	[Token(Token = "0x6001538")]
	public XmlQualifiedName get_SubstitutionGroup() { }

	[Address(RVA = "0x15B9948", Offset = "0x15B9948", Length = "0x8")]
	[Token(Token = "0x6001527")]
	public void set_Block(XmlSchemaDerivationMethod value) { }

	[Address(RVA = "0x15B9958", Offset = "0x15B9958", Length = "0x8")]
	[Token(Token = "0x6001529")]
	public void set_DefaultValue(string value) { }

	[Address(RVA = "0x15B9C98", Offset = "0x15B9C98", Length = "0x8")]
	[Token(Token = "0x600154B")]
	internal void set_ElementDecl(SchemaElementDecl value) { }

	[Address(RVA = "0x15B9968", Offset = "0x15B9968", Length = "0x8")]
	[Token(Token = "0x600152B")]
	public void set_Final(XmlSchemaDerivationMethod value) { }

	[Address(RVA = "0x15B9978", Offset = "0x15B9978", Length = "0x8")]
	[Token(Token = "0x600152D")]
	public void set_FixedValue(string value) { }

	[Address(RVA = "0x15B9988", Offset = "0x15B9988", Length = "0x8")]
	[Token(Token = "0x600152F")]
	public void set_Form(XmlSchemaForm value) { }

	[Address(RVA = "0x15B9930", Offset = "0x15B9930", Length = "0x10")]
	[Token(Token = "0x6001525")]
	public void set_IsAbstract(bool value) { }

	[Address(RVA = "0x15B9C88", Offset = "0x15B9C88", Length = "0x8")]
	[Token(Token = "0x6001549")]
	internal void set_IsLocalTypeDerivationChecked(bool value) { }

	[Address(RVA = "0x15B99A8", Offset = "0x15B99A8", Length = "0x10")]
	[Token(Token = "0x6001533")]
	public void set_IsNillable(bool value) { }

	[Address(RVA = "0x15B9998", Offset = "0x15B9998", Length = "0x8")]
	[Token(Token = "0x6001531")]
	public void set_Name(string value) { }

	[Address(RVA = "0x15B9CA8", Offset = "0x15B9CA8", Length = "0x8")]
	[Token(Token = "0x600154D")]
	internal virtual void set_NameAttribute(string value) { }

	[Address(RVA = "0x15B99D0", Offset = "0x15B99D0", Length = "0x98")]
	[Token(Token = "0x6001537")]
	public void set_RefName(XmlQualifiedName value) { }

	[Address(RVA = "0x15B9BB0", Offset = "0x15B9BB0", Length = "0x8")]
	[Token(Token = "0x600153D")]
	public void set_SchemaType(XmlSchemaType value) { }

	[Address(RVA = "0x15B9B10", Offset = "0x15B9B10", Length = "0x98")]
	[Token(Token = "0x600153B")]
	public void set_SchemaTypeName(XmlQualifiedName value) { }

	[Address(RVA = "0x15B9A70", Offset = "0x15B9A70", Length = "0x98")]
	[Token(Token = "0x6001539")]
	public void set_SubstitutionGroup(XmlQualifiedName value) { }

	[Address(RVA = "0x15B9C4C", Offset = "0x15B9C4C", Length = "0x8")]
	[Token(Token = "0x6001545")]
	internal void SetBlockResolved(XmlSchemaDerivationMethod value) { }

	[Address(RVA = "0x15B9C44", Offset = "0x15B9C44", Length = "0x8")]
	[Token(Token = "0x6001544")]
	internal void SetElementType(XmlSchemaType value) { }

	[Address(RVA = "0x15B9C54", Offset = "0x15B9C54", Length = "0x8")]
	[Token(Token = "0x6001546")]
	internal void SetFinalResolved(XmlSchemaDerivationMethod value) { }

	[Address(RVA = "0x15B9C3C", Offset = "0x15B9C3C", Length = "0x8")]
	[Token(Token = "0x6001543")]
	internal void SetQualifiedName(XmlQualifiedName value) { }

}

