namespace System.Xml.Schema;

[Token(Token = "0x200023C")]
public class XmlSchemaRedefine : XmlSchemaExternal
{
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000BBE")]
	private XmlSchemaObjectCollection items; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000BBF")]
	private XmlSchemaObjectTable attributeGroups; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000BC0")]
	private XmlSchemaObjectTable types; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000BC1")]
	private XmlSchemaObjectTable groups; //Field offset: 0x80

	[Token(Token = "0x17000631")]
	[XmlIgnore]
	public XmlSchemaObjectTable AttributeGroups
	{
		[Address(RVA = "0x15BD70C", Offset = "0x15BD70C", Length = "0x8")]
		[Token(Token = "0x6001639")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000633")]
	[XmlIgnore]
	public XmlSchemaObjectTable Groups
	{
		[Address(RVA = "0x15BD71C", Offset = "0x15BD71C", Length = "0x8")]
		[Token(Token = "0x600163B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000630")]
	[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
	[XmlElement("complexType", typeof(XmlSchemaComplexType))]
	[XmlElement("group", typeof(XmlSchemaGroup))]
	[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
	[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroup))]
	public XmlSchemaObjectCollection Items
	{
		[Address(RVA = "0x15BD704", Offset = "0x15BD704", Length = "0x8")]
		[Token(Token = "0x6001638")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000632")]
	[XmlIgnore]
	public XmlSchemaObjectTable SchemaTypes
	{
		[Address(RVA = "0x15BD714", Offset = "0x15BD714", Length = "0x8")]
		[Token(Token = "0x600163A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15BD640", Offset = "0x15BD640", Length = "0xC4")]
	[Token(Token = "0x6001637")]
	public XmlSchemaRedefine() { }

	[Address(RVA = "0x15BD724", Offset = "0x15BD724", Length = "0x18")]
	[Token(Token = "0x600163C")]
	internal virtual void AddAnnotation(XmlSchemaAnnotation annotation) { }

	[Address(RVA = "0x15BD70C", Offset = "0x15BD70C", Length = "0x8")]
	[Token(Token = "0x6001639")]
	public XmlSchemaObjectTable get_AttributeGroups() { }

	[Address(RVA = "0x15BD71C", Offset = "0x15BD71C", Length = "0x8")]
	[Token(Token = "0x600163B")]
	public XmlSchemaObjectTable get_Groups() { }

	[Address(RVA = "0x15BD704", Offset = "0x15BD704", Length = "0x8")]
	[Token(Token = "0x6001638")]
	public XmlSchemaObjectCollection get_Items() { }

	[Address(RVA = "0x15BD714", Offset = "0x15BD714", Length = "0x8")]
	[Token(Token = "0x600163A")]
	public XmlSchemaObjectTable get_SchemaTypes() { }

}

