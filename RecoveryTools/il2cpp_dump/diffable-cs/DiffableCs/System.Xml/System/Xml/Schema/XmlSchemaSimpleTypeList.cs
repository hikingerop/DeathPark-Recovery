namespace System.Xml.Schema;

[Token(Token = "0x2000244")]
public class XmlSchemaSimpleTypeList : XmlSchemaSimpleTypeContent
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BE1")]
	private XmlQualifiedName itemTypeName; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000BE2")]
	private XmlSchemaSimpleType itemType; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000BE3")]
	private XmlSchemaSimpleType baseItemType; //Field offset: 0x60

	[Token(Token = "0x17000650")]
	[XmlIgnore]
	public XmlSchemaSimpleType BaseItemType
	{
		[Address(RVA = "0x15C50C0", Offset = "0x15C50C0", Length = "0x8")]
		[Token(Token = "0x6001691")]
		 get { } //Length: 8
		[Address(RVA = "0x15C50C8", Offset = "0x15C50C8", Length = "0x8")]
		[Token(Token = "0x6001692")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700064F")]
	[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
	public XmlSchemaSimpleType ItemType
	{
		[Address(RVA = "0x15C50B0", Offset = "0x15C50B0", Length = "0x8")]
		[Token(Token = "0x600168F")]
		 get { } //Length: 8
		[Address(RVA = "0x15C50B8", Offset = "0x15C50B8", Length = "0x8")]
		[Token(Token = "0x6001690")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700064E")]
	[XmlAttribute("itemType")]
	public XmlQualifiedName ItemTypeName
	{
		[Address(RVA = "0x15C5010", Offset = "0x15C5010", Length = "0x8")]
		[Token(Token = "0x600168D")]
		 get { } //Length: 8
		[Address(RVA = "0x15C5018", Offset = "0x15C5018", Length = "0x98")]
		[Token(Token = "0x600168E")]
		 set { } //Length: 152
	}

	[Address(RVA = "0x15C5190", Offset = "0x15C5190", Length = "0x68")]
	[Token(Token = "0x6001694")]
	public XmlSchemaSimpleTypeList() { }

	[Address(RVA = "0x15C50D0", Offset = "0x15C50D0", Length = "0xC0")]
	[Token(Token = "0x6001693")]
	internal virtual XmlSchemaObject Clone() { }

	[Address(RVA = "0x15C50C0", Offset = "0x15C50C0", Length = "0x8")]
	[Token(Token = "0x6001691")]
	public XmlSchemaSimpleType get_BaseItemType() { }

	[Address(RVA = "0x15C50B0", Offset = "0x15C50B0", Length = "0x8")]
	[Token(Token = "0x600168F")]
	public XmlSchemaSimpleType get_ItemType() { }

	[Address(RVA = "0x15C5010", Offset = "0x15C5010", Length = "0x8")]
	[Token(Token = "0x600168D")]
	public XmlQualifiedName get_ItemTypeName() { }

	[Address(RVA = "0x15C50C8", Offset = "0x15C50C8", Length = "0x8")]
	[Token(Token = "0x6001692")]
	public void set_BaseItemType(XmlSchemaSimpleType value) { }

	[Address(RVA = "0x15C50B8", Offset = "0x15C50B8", Length = "0x8")]
	[Token(Token = "0x6001690")]
	public void set_ItemType(XmlSchemaSimpleType value) { }

	[Address(RVA = "0x15C5018", Offset = "0x15C5018", Length = "0x98")]
	[Token(Token = "0x600168E")]
	public void set_ItemTypeName(XmlQualifiedName value) { }

}

