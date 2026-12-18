namespace System.Xml.Schema;

[Token(Token = "0x2000245")]
public class XmlSchemaSimpleTypeRestriction : XmlSchemaSimpleTypeContent
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BE4")]
	private XmlQualifiedName baseTypeName; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000BE5")]
	private XmlSchemaSimpleType baseType; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000BE6")]
	private XmlSchemaObjectCollection facets; //Field offset: 0x60

	[Token(Token = "0x17000652")]
	[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
	public XmlSchemaSimpleType BaseType
	{
		[Address(RVA = "0x15C5298", Offset = "0x15C5298", Length = "0x8")]
		[Token(Token = "0x6001697")]
		 get { } //Length: 8
		[Address(RVA = "0x15C52A0", Offset = "0x15C52A0", Length = "0x8")]
		[Token(Token = "0x6001698")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000651")]
	[XmlAttribute("base")]
	public XmlQualifiedName BaseTypeName
	{
		[Address(RVA = "0x15C51F8", Offset = "0x15C51F8", Length = "0x8")]
		[Token(Token = "0x6001695")]
		 get { } //Length: 8
		[Address(RVA = "0x15C5200", Offset = "0x15C5200", Length = "0x98")]
		[Token(Token = "0x6001696")]
		 set { } //Length: 152
	}

	[Token(Token = "0x17000653")]
	[XmlElement("totalDigits", typeof(XmlSchemaTotalDigitsFacet))]
	[XmlElement("length", typeof(XmlSchemaLengthFacet))]
	[XmlElement("maxInclusive", typeof(XmlSchemaMaxInclusiveFacet))]
	[XmlElement("minLength", typeof(XmlSchemaMinLengthFacet))]
	[XmlElement("maxExclusive", typeof(XmlSchemaMaxExclusiveFacet))]
	[XmlElement("minExclusive", typeof(XmlSchemaMinExclusiveFacet))]
	[XmlElement("enumeration", typeof(XmlSchemaEnumerationFacet))]
	[XmlElement("pattern", typeof(XmlSchemaPatternFacet))]
	[XmlElement("whiteSpace", typeof(XmlSchemaWhiteSpaceFacet))]
	[XmlElement("fractionDigits", typeof(XmlSchemaFractionDigitsFacet))]
	[XmlElement("minInclusive", typeof(XmlSchemaMinInclusiveFacet))]
	[XmlElement("maxLength", typeof(XmlSchemaMaxLengthFacet))]
	public XmlSchemaObjectCollection Facets
	{
		[Address(RVA = "0x15C52A8", Offset = "0x15C52A8", Length = "0x8")]
		[Token(Token = "0x6001699")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15C5370", Offset = "0x15C5370", Length = "0x94")]
	[Token(Token = "0x600169B")]
	public XmlSchemaSimpleTypeRestriction() { }

	[Address(RVA = "0x15C52B0", Offset = "0x15C52B0", Length = "0xC0")]
	[Token(Token = "0x600169A")]
	internal virtual XmlSchemaObject Clone() { }

	[Address(RVA = "0x15C5298", Offset = "0x15C5298", Length = "0x8")]
	[Token(Token = "0x6001697")]
	public XmlSchemaSimpleType get_BaseType() { }

	[Address(RVA = "0x15C51F8", Offset = "0x15C51F8", Length = "0x8")]
	[Token(Token = "0x6001695")]
	public XmlQualifiedName get_BaseTypeName() { }

	[Address(RVA = "0x15C52A8", Offset = "0x15C52A8", Length = "0x8")]
	[Token(Token = "0x6001699")]
	public XmlSchemaObjectCollection get_Facets() { }

	[Address(RVA = "0x15C52A0", Offset = "0x15C52A0", Length = "0x8")]
	[Token(Token = "0x6001698")]
	public void set_BaseType(XmlSchemaSimpleType value) { }

	[Address(RVA = "0x15C5200", Offset = "0x15C5200", Length = "0x98")]
	[Token(Token = "0x6001696")]
	public void set_BaseTypeName(XmlQualifiedName value) { }

}

