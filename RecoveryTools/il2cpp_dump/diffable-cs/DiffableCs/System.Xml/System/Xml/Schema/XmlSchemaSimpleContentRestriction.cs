namespace System.Xml.Schema;

[Token(Token = "0x2000241")]
public class XmlSchemaSimpleContentRestriction : XmlSchemaContent
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BDB")]
	private XmlQualifiedName baseTypeName; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000BDC")]
	private XmlSchemaSimpleType baseType; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000BDD")]
	private XmlSchemaObjectCollection facets; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000BDE")]
	private XmlSchemaObjectCollection attributes; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000BDF")]
	private XmlSchemaAnyAttribute anyAttribute; //Field offset: 0x70

	[Token(Token = "0x1700064C")]
	[XmlElement("anyAttribute")]
	public XmlSchemaAnyAttribute AnyAttribute
	{
		[Address(RVA = "0x15C4DC8", Offset = "0x15C4DC8", Length = "0x8")]
		[Token(Token = "0x6001684")]
		 get { } //Length: 8
		[Address(RVA = "0x15C4DD0", Offset = "0x15C4DD0", Length = "0x8")]
		[Token(Token = "0x6001685")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700064B")]
	[XmlElement("attribute", typeof(XmlSchemaAttribute))]
	[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
	public XmlSchemaObjectCollection Attributes
	{
		[Address(RVA = "0x15C4DC0", Offset = "0x15C4DC0", Length = "0x8")]
		[Token(Token = "0x6001683")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000649")]
	[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
	public XmlSchemaSimpleType BaseType
	{
		[Address(RVA = "0x15C4DA8", Offset = "0x15C4DA8", Length = "0x8")]
		[Token(Token = "0x6001680")]
		 get { } //Length: 8
		[Address(RVA = "0x15C4DB0", Offset = "0x15C4DB0", Length = "0x8")]
		[Token(Token = "0x6001681")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000648")]
	[XmlAttribute("base")]
	public XmlQualifiedName BaseTypeName
	{
		[Address(RVA = "0x15C4D08", Offset = "0x15C4D08", Length = "0x8")]
		[Token(Token = "0x600167E")]
		 get { } //Length: 8
		[Address(RVA = "0x15C4D10", Offset = "0x15C4D10", Length = "0x98")]
		[Token(Token = "0x600167F")]
		 set { } //Length: 152
	}

	[Token(Token = "0x1700064A")]
	[XmlElement("minLength", typeof(XmlSchemaMinLengthFacet))]
	[XmlElement("whiteSpace", typeof(XmlSchemaWhiteSpaceFacet))]
	[XmlElement("fractionDigits", typeof(XmlSchemaFractionDigitsFacet))]
	[XmlElement("totalDigits", typeof(XmlSchemaTotalDigitsFacet))]
	[XmlElement("minExclusive", typeof(XmlSchemaMinExclusiveFacet))]
	[XmlElement("minInclusive", typeof(XmlSchemaMinInclusiveFacet))]
	[XmlElement("maxExclusive", typeof(XmlSchemaMaxExclusiveFacet))]
	[XmlElement("maxInclusive", typeof(XmlSchemaMaxInclusiveFacet))]
	[XmlElement("enumeration", typeof(XmlSchemaEnumerationFacet))]
	[XmlElement("length", typeof(XmlSchemaLengthFacet))]
	[XmlElement("pattern", typeof(XmlSchemaPatternFacet))]
	[XmlElement("maxLength", typeof(XmlSchemaMaxLengthFacet))]
	public XmlSchemaObjectCollection Facets
	{
		[Address(RVA = "0x15C4DB8", Offset = "0x15C4DB8", Length = "0x8")]
		[Token(Token = "0x6001682")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15C4DE0", Offset = "0x15C4DE0", Length = "0xAC")]
	[Token(Token = "0x6001687")]
	public XmlSchemaSimpleContentRestriction() { }

	[Address(RVA = "0x15C4DC8", Offset = "0x15C4DC8", Length = "0x8")]
	[Token(Token = "0x6001684")]
	public XmlSchemaAnyAttribute get_AnyAttribute() { }

	[Address(RVA = "0x15C4DC0", Offset = "0x15C4DC0", Length = "0x8")]
	[Token(Token = "0x6001683")]
	public XmlSchemaObjectCollection get_Attributes() { }

	[Address(RVA = "0x15C4DA8", Offset = "0x15C4DA8", Length = "0x8")]
	[Token(Token = "0x6001680")]
	public XmlSchemaSimpleType get_BaseType() { }

	[Address(RVA = "0x15C4D08", Offset = "0x15C4D08", Length = "0x8")]
	[Token(Token = "0x600167E")]
	public XmlQualifiedName get_BaseTypeName() { }

	[Address(RVA = "0x15C4DB8", Offset = "0x15C4DB8", Length = "0x8")]
	[Token(Token = "0x6001682")]
	public XmlSchemaObjectCollection get_Facets() { }

	[Address(RVA = "0x15C4DD0", Offset = "0x15C4DD0", Length = "0x8")]
	[Token(Token = "0x6001685")]
	public void set_AnyAttribute(XmlSchemaAnyAttribute value) { }

	[Address(RVA = "0x15C4DB0", Offset = "0x15C4DB0", Length = "0x8")]
	[Token(Token = "0x6001681")]
	public void set_BaseType(XmlSchemaSimpleType value) { }

	[Address(RVA = "0x15C4D10", Offset = "0x15C4D10", Length = "0x98")]
	[Token(Token = "0x600167F")]
	public void set_BaseTypeName(XmlQualifiedName value) { }

	[Address(RVA = "0x15C4DD8", Offset = "0x15C4DD8", Length = "0x8")]
	[Token(Token = "0x6001686")]
	internal void SetAttributes(XmlSchemaObjectCollection newAttributes) { }

}

