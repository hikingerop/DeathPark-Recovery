namespace System.Xml.Schema;

[Token(Token = "0x2000249")]
public class XmlSchemaType : XmlSchemaAnnotated
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BED")]
	private string name; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000BEE")]
	private XmlSchemaDerivationMethod final; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000BEF")]
	private XmlSchemaDerivationMethod derivedBy; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000BF0")]
	private XmlSchemaType baseSchemaType; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000BF1")]
	private XmlSchemaDatatype datatype; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000BF2")]
	private XmlSchemaDerivationMethod finalResolved; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000BF3")]
	private SchemaElementDecl elementDecl; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000BF4")]
	private XmlQualifiedName qname; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000BF5")]
	private XmlSchemaType redefined; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000BF6")]
	private XmlSchemaContentType contentType; //Field offset: 0x90

	[Token(Token = "0x1700065E")]
	[XmlIgnore]
	public XmlSchemaType BaseXmlSchemaType
	{
		[Address(RVA = "0x15C5AB8", Offset = "0x15C5AB8", Length = "0x8")]
		[Token(Token = "0x60016B2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000660")]
	[XmlIgnore]
	public XmlSchemaDatatype Datatype
	{
		[Address(RVA = "0x15C5AC8", Offset = "0x15C5AC8", Length = "0x8")]
		[Token(Token = "0x60016B4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700065F")]
	[XmlIgnore]
	public XmlSchemaDerivationMethod DerivedBy
	{
		[Address(RVA = "0x15C5AC0", Offset = "0x15C5AC0", Length = "0x8")]
		[Token(Token = "0x60016B3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000665")]
	internal SchemaElementDecl ElementDecl
	{
		[Address(RVA = "0x15C5C54", Offset = "0x15C5C54", Length = "0x18")]
		[Token(Token = "0x60016BF")]
		internal get { } //Length: 24
		[Address(RVA = "0x15C5C6C", Offset = "0x15C5C6C", Length = "0x24")]
		[Token(Token = "0x60016C0")]
		internal set { } //Length: 36
	}

	[DefaultValue(XmlSchemaDerivationMethod::None (256))]
	[Token(Token = "0x1700065B")]
	[XmlAttribute("final")]
	public XmlSchemaDerivationMethod Final
	{
		[Address(RVA = "0x15C5AA0", Offset = "0x15C5AA0", Length = "0x8")]
		[Token(Token = "0x60016AE")]
		 get { } //Length: 8
		[Address(RVA = "0x15C5AA8", Offset = "0x15C5AA8", Length = "0x8")]
		[Token(Token = "0x60016AF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700065D")]
	[XmlIgnore]
	public XmlSchemaDerivationMethod FinalResolved
	{
		[Address(RVA = "0x15C5AB0", Offset = "0x15C5AB0", Length = "0x8")]
		[Token(Token = "0x60016B1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000661")]
	[XmlIgnore]
	public override bool IsMixed
	{
		[Address(RVA = "0x15C5AD0", Offset = "0x15C5AD0", Length = "0x8")]
		[Token(Token = "0x60016B5")]
		 get { } //Length: 8
		[Address(RVA = "0x15C5AD8", Offset = "0x15C5AD8", Length = "0x4")]
		[Token(Token = "0x60016B6")]
		 set { } //Length: 4
	}

	[Token(Token = "0x1700065A")]
	[XmlAttribute("name")]
	public string Name
	{
		[Address(RVA = "0x15C5A90", Offset = "0x15C5A90", Length = "0x8")]
		[Token(Token = "0x60016AC")]
		 get { } //Length: 8
		[Address(RVA = "0x15C5A98", Offset = "0x15C5A98", Length = "0x8")]
		[Token(Token = "0x60016AD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000667")]
	[XmlIgnore]
	internal virtual string NameAttribute
	{
		[Address(RVA = "0x15C5F38", Offset = "0x15C5F38", Length = "0x8")]
		[Token(Token = "0x60016C6")]
		internal get { } //Length: 8
		[Address(RVA = "0x15C5F40", Offset = "0x15C5F40", Length = "0x8")]
		[Token(Token = "0x60016C7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700065C")]
	[XmlIgnore]
	public XmlQualifiedName QualifiedName
	{
		[Address(RVA = "0x15C49C0", Offset = "0x15C49C0", Length = "0x18")]
		[Token(Token = "0x60016B0")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000666")]
	[XmlIgnore]
	internal XmlSchemaType Redefined
	{
		[Address(RVA = "0x15C5C90", Offset = "0x15C5C90", Length = "0x8")]
		[Token(Token = "0x60016C1")]
		internal get { } //Length: 8
		[Address(RVA = "0x15C5C98", Offset = "0x15C5C98", Length = "0x8")]
		[Token(Token = "0x60016C2")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000664")]
	internal XmlSchemaContentType SchemaContentType
	{
		[Address(RVA = "0x15C5C08", Offset = "0x15C5C08", Length = "0x8")]
		[Token(Token = "0x60016B9")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000662")]
	[XmlIgnore]
	public XmlTypeCode TypeCode
	{
		[Address(RVA = "0x15C5ADC", Offset = "0x15C5ADC", Length = "0xB4")]
		[Token(Token = "0x60016B7")]
		 get { } //Length: 180
	}

	[Token(Token = "0x17000663")]
	[XmlIgnore]
	internal XmlValueConverter ValueConverter
	{
		[Address(RVA = "0x15C5B90", Offset = "0x15C5B90", Length = "0x78")]
		[Token(Token = "0x60016B8")]
		internal get { } //Length: 120
	}

	[Address(RVA = "0x15C4E90", Offset = "0x15C4E90", Length = "0x74")]
	[Token(Token = "0x60016C8")]
	public XmlSchemaType() { }

	[Address(RVA = "0x15C5AB8", Offset = "0x15C5AB8", Length = "0x8")]
	[Token(Token = "0x60016B2")]
	public XmlSchemaType get_BaseXmlSchemaType() { }

	[Address(RVA = "0x15C5AC8", Offset = "0x15C5AC8", Length = "0x8")]
	[Token(Token = "0x60016B4")]
	public XmlSchemaDatatype get_Datatype() { }

	[Address(RVA = "0x15C5AC0", Offset = "0x15C5AC0", Length = "0x8")]
	[Token(Token = "0x60016B3")]
	public XmlSchemaDerivationMethod get_DerivedBy() { }

	[Address(RVA = "0x15C5C54", Offset = "0x15C5C54", Length = "0x18")]
	[Token(Token = "0x60016BF")]
	internal SchemaElementDecl get_ElementDecl() { }

	[Address(RVA = "0x15C5AA0", Offset = "0x15C5AA0", Length = "0x8")]
	[Token(Token = "0x60016AE")]
	public XmlSchemaDerivationMethod get_Final() { }

	[Address(RVA = "0x15C5AB0", Offset = "0x15C5AB0", Length = "0x8")]
	[Token(Token = "0x60016B1")]
	public XmlSchemaDerivationMethod get_FinalResolved() { }

	[Address(RVA = "0x15C5AD0", Offset = "0x15C5AD0", Length = "0x8")]
	[Token(Token = "0x60016B5")]
	public override bool get_IsMixed() { }

	[Address(RVA = "0x15C5A90", Offset = "0x15C5A90", Length = "0x8")]
	[Token(Token = "0x60016AC")]
	public string get_Name() { }

	[Address(RVA = "0x15C5F38", Offset = "0x15C5F38", Length = "0x8")]
	[Token(Token = "0x60016C6")]
	internal virtual string get_NameAttribute() { }

	[Address(RVA = "0x15C49C0", Offset = "0x15C49C0", Length = "0x18")]
	[Token(Token = "0x60016B0")]
	public XmlQualifiedName get_QualifiedName() { }

	[Address(RVA = "0x15C5C90", Offset = "0x15C5C90", Length = "0x8")]
	[Token(Token = "0x60016C1")]
	internal XmlSchemaType get_Redefined() { }

	[Address(RVA = "0x15C5C08", Offset = "0x15C5C08", Length = "0x8")]
	[Token(Token = "0x60016B9")]
	internal XmlSchemaContentType get_SchemaContentType() { }

	[Address(RVA = "0x15C5ADC", Offset = "0x15C5ADC", Length = "0xB4")]
	[Token(Token = "0x60016B7")]
	public XmlTypeCode get_TypeCode() { }

	[Address(RVA = "0x15C5B90", Offset = "0x15C5B90", Length = "0x78")]
	[Token(Token = "0x60016B8")]
	internal XmlValueConverter get_ValueConverter() { }

	[Address(RVA = "0x15C5848", Offset = "0x15C5848", Length = "0x248")]
	[Token(Token = "0x60016AB")]
	public static XmlSchemaComplexType GetBuiltInComplexType(XmlQualifiedName qualifiedName) { }

	[Address(RVA = "0x15C5718", Offset = "0x15C5718", Length = "0xD8")]
	[Token(Token = "0x60016A9")]
	public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlQualifiedName qualifiedName) { }

	[Address(RVA = "0x15C57F0", Offset = "0x15C57F0", Length = "0x58")]
	[Token(Token = "0x60016AA")]
	public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlTypeCode typeCode) { }

	[Address(RVA = "0x15C5CA8", Offset = "0x15C5CA8", Length = "0x1BC")]
	[Token(Token = "0x60016C4")]
	public static bool IsDerivedFrom(XmlSchemaType derivedType, XmlSchemaType baseType, XmlSchemaDerivationMethod except) { }

	[Address(RVA = "0x15C5E64", Offset = "0x15C5E64", Length = "0xD4")]
	[Token(Token = "0x60016C5")]
	internal static bool IsDerivedFromDatatype(XmlSchemaDatatype derivedDataType, XmlSchemaDatatype baseDataType, XmlSchemaDerivationMethod except) { }

	[Address(RVA = "0x15C5C6C", Offset = "0x15C5C6C", Length = "0x24")]
	[Token(Token = "0x60016C0")]
	internal void set_ElementDecl(SchemaElementDecl value) { }

	[Address(RVA = "0x15C5AA8", Offset = "0x15C5AA8", Length = "0x8")]
	[Token(Token = "0x60016AF")]
	public void set_Final(XmlSchemaDerivationMethod value) { }

	[Address(RVA = "0x15C5AD8", Offset = "0x15C5AD8", Length = "0x4")]
	[Token(Token = "0x60016B6")]
	public override void set_IsMixed(bool value) { }

	[Address(RVA = "0x15C5A98", Offset = "0x15C5A98", Length = "0x8")]
	[Token(Token = "0x60016AD")]
	public void set_Name(string value) { }

	[Address(RVA = "0x15C5F40", Offset = "0x15C5F40", Length = "0x8")]
	[Token(Token = "0x60016C7")]
	internal virtual void set_NameAttribute(string value) { }

	[Address(RVA = "0x15C5C98", Offset = "0x15C5C98", Length = "0x8")]
	[Token(Token = "0x60016C2")]
	internal void set_Redefined(XmlSchemaType value) { }

	[Address(RVA = "0x15C5C3C", Offset = "0x15C5C3C", Length = "0x8")]
	[Token(Token = "0x60016BC")]
	internal void SetBaseSchemaType(XmlSchemaType value) { }

	[Address(RVA = "0x15C5CA0", Offset = "0x15C5CA0", Length = "0x8")]
	[Token(Token = "0x60016C3")]
	internal void SetContentType(XmlSchemaContentType value) { }

	[Address(RVA = "0x15C5C4C", Offset = "0x15C5C4C", Length = "0x8")]
	[Token(Token = "0x60016BE")]
	internal void SetDatatype(XmlSchemaDatatype value) { }

	[Address(RVA = "0x15C5C44", Offset = "0x15C5C44", Length = "0x8")]
	[Token(Token = "0x60016BD")]
	internal void SetDerivedBy(XmlSchemaDerivationMethod value) { }

	[Address(RVA = "0x15C5C34", Offset = "0x15C5C34", Length = "0x8")]
	[Token(Token = "0x60016BB")]
	internal void SetFinalResolved(XmlSchemaDerivationMethod value) { }

	[Address(RVA = "0x15C5C10", Offset = "0x15C5C10", Length = "0x24")]
	[Token(Token = "0x60016BA")]
	internal void SetQualifiedName(XmlQualifiedName value) { }

}

