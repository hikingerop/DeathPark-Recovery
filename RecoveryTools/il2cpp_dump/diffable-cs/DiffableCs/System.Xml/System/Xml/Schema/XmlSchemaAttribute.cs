namespace System.Xml.Schema;

[Token(Token = "0x20001FE")]
public class XmlSchemaAttribute : XmlSchemaAnnotated
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000AF6")]
	private string defaultValue; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000AF7")]
	private string fixedValue; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000AF8")]
	private string name; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000AF9")]
	private XmlSchemaForm form; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000AFA")]
	private XmlSchemaUse use; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000AFB")]
	private XmlQualifiedName refName; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000AFC")]
	private XmlQualifiedName typeName; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000AFD")]
	private XmlQualifiedName qualifiedName; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000AFE")]
	private XmlSchemaSimpleType type; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000AFF")]
	private XmlSchemaSimpleType attributeType; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000B00")]
	private SchemaAttDef attDef; //Field offset: 0x98

	[Token(Token = "0x1700057F")]
	internal SchemaAttDef AttDef
	{
		[Address(RVA = "0x15B5EC0", Offset = "0x15B5EC0", Length = "0x8")]
		[Token(Token = "0x600147C")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B5EC8", Offset = "0x15B5EC8", Length = "0x8")]
		[Token(Token = "0x600147D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700057D")]
	[XmlIgnore]
	public XmlSchemaSimpleType AttributeSchemaType
	{
		[Address(RVA = "0x15B5E90", Offset = "0x15B5E90", Length = "0x8")]
		[Token(Token = "0x6001478")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700057E")]
	[XmlIgnore]
	internal XmlSchemaDatatype Datatype
	{
		[Address(RVA = "0x15B5E98", Offset = "0x15B5E98", Length = "0x18")]
		[Token(Token = "0x6001479")]
		internal get { } //Length: 24
	}

	[DefaultValue(null)]
	[Token(Token = "0x17000574")]
	[XmlAttribute("default")]
	public string DefaultValue
	{
		[Address(RVA = "0x15B5CE8", Offset = "0x15B5CE8", Length = "0x8")]
		[Token(Token = "0x6001467")]
		 get { } //Length: 8
		[Address(RVA = "0x15B5CF0", Offset = "0x15B5CF0", Length = "0x8")]
		[Token(Token = "0x6001468")]
		 set { } //Length: 8
	}

	[DefaultValue(null)]
	[Token(Token = "0x17000575")]
	[XmlAttribute("fixed")]
	public string FixedValue
	{
		[Address(RVA = "0x15B5CF8", Offset = "0x15B5CF8", Length = "0x8")]
		[Token(Token = "0x6001469")]
		 get { } //Length: 8
		[Address(RVA = "0x15B5D00", Offset = "0x15B5D00", Length = "0x8")]
		[Token(Token = "0x600146A")]
		 set { } //Length: 8
	}

	[DefaultValue(XmlSchemaForm::None (0))]
	[Token(Token = "0x17000576")]
	[XmlAttribute("form")]
	public XmlSchemaForm Form
	{
		[Address(RVA = "0x15B5D08", Offset = "0x15B5D08", Length = "0x8")]
		[Token(Token = "0x600146B")]
		 get { } //Length: 8
		[Address(RVA = "0x15B5D10", Offset = "0x15B5D10", Length = "0x8")]
		[Token(Token = "0x600146C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000577")]
	[XmlAttribute("name")]
	public string Name
	{
		[Address(RVA = "0x15B5D18", Offset = "0x15B5D18", Length = "0x8")]
		[Token(Token = "0x600146D")]
		 get { } //Length: 8
		[Address(RVA = "0x15B5D20", Offset = "0x15B5D20", Length = "0x8")]
		[Token(Token = "0x600146E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000580")]
	[XmlIgnore]
	internal virtual string NameAttribute
	{
		[Address(RVA = "0x15B5ED0", Offset = "0x15B5ED0", Length = "0x8")]
		[Token(Token = "0x600147E")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B5ED8", Offset = "0x15B5ED8", Length = "0x8")]
		[Token(Token = "0x600147F")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700057C")]
	[XmlIgnore]
	public XmlQualifiedName QualifiedName
	{
		[Address(RVA = "0x15B5E88", Offset = "0x15B5E88", Length = "0x8")]
		[Token(Token = "0x6001477")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000578")]
	[XmlAttribute("ref")]
	public XmlQualifiedName RefName
	{
		[Address(RVA = "0x15B5D28", Offset = "0x15B5D28", Length = "0x8")]
		[Token(Token = "0x600146F")]
		 get { } //Length: 8
		[Address(RVA = "0x15B5D30", Offset = "0x15B5D30", Length = "0x98")]
		[Token(Token = "0x6001470")]
		 set { } //Length: 152
	}

	[Token(Token = "0x1700057A")]
	[XmlElement("simpleType")]
	public XmlSchemaSimpleType SchemaType
	{
		[Address(RVA = "0x15B5E68", Offset = "0x15B5E68", Length = "0x8")]
		[Token(Token = "0x6001473")]
		 get { } //Length: 8
		[Address(RVA = "0x15B5E70", Offset = "0x15B5E70", Length = "0x8")]
		[Token(Token = "0x6001474")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000579")]
	[XmlAttribute("type")]
	public XmlQualifiedName SchemaTypeName
	{
		[Address(RVA = "0x15B5DC8", Offset = "0x15B5DC8", Length = "0x8")]
		[Token(Token = "0x6001471")]
		 get { } //Length: 8
		[Address(RVA = "0x15B5DD0", Offset = "0x15B5DD0", Length = "0x98")]
		[Token(Token = "0x6001472")]
		 set { } //Length: 152
	}

	[DefaultValue(XmlSchemaUse::None (0))]
	[Token(Token = "0x1700057B")]
	[XmlAttribute("use")]
	public XmlSchemaUse Use
	{
		[Address(RVA = "0x15B5E78", Offset = "0x15B5E78", Length = "0x8")]
		[Token(Token = "0x6001475")]
		 get { } //Length: 8
		[Address(RVA = "0x15B5E80", Offset = "0x15B5E80", Length = "0x8")]
		[Token(Token = "0x6001476")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15B5FCC", Offset = "0x15B5FCC", Length = "0x6C")]
	[Token(Token = "0x6001481")]
	public XmlSchemaAttribute() { }

	[Address(RVA = "0x15B5EE0", Offset = "0x15B5EE0", Length = "0xEC")]
	[Token(Token = "0x6001480")]
	internal virtual XmlSchemaObject Clone() { }

	[Address(RVA = "0x15B5EC0", Offset = "0x15B5EC0", Length = "0x8")]
	[Token(Token = "0x600147C")]
	internal SchemaAttDef get_AttDef() { }

	[Address(RVA = "0x15B5E90", Offset = "0x15B5E90", Length = "0x8")]
	[Token(Token = "0x6001478")]
	public XmlSchemaSimpleType get_AttributeSchemaType() { }

	[Address(RVA = "0x15B5E98", Offset = "0x15B5E98", Length = "0x18")]
	[Token(Token = "0x6001479")]
	internal XmlSchemaDatatype get_Datatype() { }

	[Address(RVA = "0x15B5CE8", Offset = "0x15B5CE8", Length = "0x8")]
	[Token(Token = "0x6001467")]
	public string get_DefaultValue() { }

	[Address(RVA = "0x15B5CF8", Offset = "0x15B5CF8", Length = "0x8")]
	[Token(Token = "0x6001469")]
	public string get_FixedValue() { }

	[Address(RVA = "0x15B5D08", Offset = "0x15B5D08", Length = "0x8")]
	[Token(Token = "0x600146B")]
	public XmlSchemaForm get_Form() { }

	[Address(RVA = "0x15B5D18", Offset = "0x15B5D18", Length = "0x8")]
	[Token(Token = "0x600146D")]
	public string get_Name() { }

	[Address(RVA = "0x15B5ED0", Offset = "0x15B5ED0", Length = "0x8")]
	[Token(Token = "0x600147E")]
	internal virtual string get_NameAttribute() { }

	[Address(RVA = "0x15B5E88", Offset = "0x15B5E88", Length = "0x8")]
	[Token(Token = "0x6001477")]
	public XmlQualifiedName get_QualifiedName() { }

	[Address(RVA = "0x15B5D28", Offset = "0x15B5D28", Length = "0x8")]
	[Token(Token = "0x600146F")]
	public XmlQualifiedName get_RefName() { }

	[Address(RVA = "0x15B5E68", Offset = "0x15B5E68", Length = "0x8")]
	[Token(Token = "0x6001473")]
	public XmlSchemaSimpleType get_SchemaType() { }

	[Address(RVA = "0x15B5DC8", Offset = "0x15B5DC8", Length = "0x8")]
	[Token(Token = "0x6001471")]
	public XmlQualifiedName get_SchemaTypeName() { }

	[Address(RVA = "0x15B5E78", Offset = "0x15B5E78", Length = "0x8")]
	[Token(Token = "0x6001475")]
	public XmlSchemaUse get_Use() { }

	[Address(RVA = "0x15B5EC8", Offset = "0x15B5EC8", Length = "0x8")]
	[Token(Token = "0x600147D")]
	internal void set_AttDef(SchemaAttDef value) { }

	[Address(RVA = "0x15B5CF0", Offset = "0x15B5CF0", Length = "0x8")]
	[Token(Token = "0x6001468")]
	public void set_DefaultValue(string value) { }

	[Address(RVA = "0x15B5D00", Offset = "0x15B5D00", Length = "0x8")]
	[Token(Token = "0x600146A")]
	public void set_FixedValue(string value) { }

	[Address(RVA = "0x15B5D10", Offset = "0x15B5D10", Length = "0x8")]
	[Token(Token = "0x600146C")]
	public void set_Form(XmlSchemaForm value) { }

	[Address(RVA = "0x15B5D20", Offset = "0x15B5D20", Length = "0x8")]
	[Token(Token = "0x600146E")]
	public void set_Name(string value) { }

	[Address(RVA = "0x15B5ED8", Offset = "0x15B5ED8", Length = "0x8")]
	[Token(Token = "0x600147F")]
	internal virtual void set_NameAttribute(string value) { }

	[Address(RVA = "0x15B5D30", Offset = "0x15B5D30", Length = "0x98")]
	[Token(Token = "0x6001470")]
	public void set_RefName(XmlQualifiedName value) { }

	[Address(RVA = "0x15B5E70", Offset = "0x15B5E70", Length = "0x8")]
	[Token(Token = "0x6001474")]
	public void set_SchemaType(XmlSchemaSimpleType value) { }

	[Address(RVA = "0x15B5DD0", Offset = "0x15B5DD0", Length = "0x98")]
	[Token(Token = "0x6001472")]
	public void set_SchemaTypeName(XmlQualifiedName value) { }

	[Address(RVA = "0x15B5E80", Offset = "0x15B5E80", Length = "0x8")]
	[Token(Token = "0x6001476")]
	public void set_Use(XmlSchemaUse value) { }

	[Address(RVA = "0x15B5EB8", Offset = "0x15B5EB8", Length = "0x8")]
	[Token(Token = "0x600147B")]
	internal void SetAttributeType(XmlSchemaSimpleType value) { }

	[Address(RVA = "0x15B5EB0", Offset = "0x15B5EB0", Length = "0x8")]
	[Token(Token = "0x600147A")]
	internal void SetQualifiedName(XmlQualifiedName value) { }

}

