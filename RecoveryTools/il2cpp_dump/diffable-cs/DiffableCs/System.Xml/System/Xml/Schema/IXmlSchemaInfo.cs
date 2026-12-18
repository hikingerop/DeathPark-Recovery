namespace System.Xml.Schema;

[Token(Token = "0x20001C7")]
public interface IXmlSchemaInfo
{

	[Token(Token = "0x170004C6")]
	public bool IsDefault
	{
		[Token(Token = "0x600117A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170004C7")]
	public bool IsNil
	{
		[Token(Token = "0x600117B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170004C8")]
	public XmlSchemaSimpleType MemberType
	{
		[Token(Token = "0x600117C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170004CB")]
	public XmlSchemaAttribute SchemaAttribute
	{
		[Token(Token = "0x600117F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170004CA")]
	public XmlSchemaElement SchemaElement
	{
		[Token(Token = "0x600117E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170004C9")]
	public XmlSchemaType SchemaType
	{
		[Token(Token = "0x600117D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170004C5")]
	public XmlSchemaValidity Validity
	{
		[Token(Token = "0x6001179")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600117A")]
	public bool get_IsDefault() { }

	[Token(Token = "0x600117B")]
	public bool get_IsNil() { }

	[Token(Token = "0x600117C")]
	public XmlSchemaSimpleType get_MemberType() { }

	[Token(Token = "0x600117F")]
	public XmlSchemaAttribute get_SchemaAttribute() { }

	[Token(Token = "0x600117E")]
	public XmlSchemaElement get_SchemaElement() { }

	[Token(Token = "0x600117D")]
	public XmlSchemaType get_SchemaType() { }

	[Token(Token = "0x6001179")]
	public XmlSchemaValidity get_Validity() { }

}

