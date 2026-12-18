namespace System.Xml.Serialization;

[AttributeUsage(10624)]
[Token(Token = "0x200010A")]
public class XmlAttributeAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000617")]
	private string attributeName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000618")]
	private string dataType; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000619")]
	private Type type; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400061A")]
	private XmlSchemaForm form; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400061B")]
	private string ns; //Field offset: 0x30

	[Token(Token = "0x17000323")]
	public string AttributeName
	{
		[Address(RVA = "0x1667968", Offset = "0x1667968", Length = "0x24")]
		[Token(Token = "0x6000C49")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000324")]
	public string DataType
	{
		[Address(RVA = "0x166798C", Offset = "0x166798C", Length = "0x24")]
		[Token(Token = "0x6000C4A")]
		 get { } //Length: 36
		[Address(RVA = "0x16679B0", Offset = "0x16679B0", Length = "0x8")]
		[Token(Token = "0x6000C4B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000325")]
	public XmlSchemaForm Form
	{
		[Address(RVA = "0x16679B8", Offset = "0x16679B8", Length = "0x8")]
		[Token(Token = "0x6000C4C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000326")]
	public string Namespace
	{
		[Address(RVA = "0x16679C0", Offset = "0x16679C0", Length = "0x8")]
		[Token(Token = "0x6000C4D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1667940", Offset = "0x1667940", Length = "0x28")]
	[Token(Token = "0x6000C48")]
	public XmlAttributeAttribute(string attributeName) { }

	[Address(RVA = "0x16679C8", Offset = "0x16679C8", Length = "0x134")]
	[Token(Token = "0x6000C4E")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x1667968", Offset = "0x1667968", Length = "0x24")]
	[Token(Token = "0x6000C49")]
	public string get_AttributeName() { }

	[Address(RVA = "0x166798C", Offset = "0x166798C", Length = "0x24")]
	[Token(Token = "0x6000C4A")]
	public string get_DataType() { }

	[Address(RVA = "0x16679B8", Offset = "0x16679B8", Length = "0x8")]
	[Token(Token = "0x6000C4C")]
	public XmlSchemaForm get_Form() { }

	[Address(RVA = "0x16679C0", Offset = "0x16679C0", Length = "0x8")]
	[Token(Token = "0x6000C4D")]
	public string get_Namespace() { }

	[Address(RVA = "0x16679B0", Offset = "0x16679B0", Length = "0x8")]
	[Token(Token = "0x6000C4B")]
	public void set_DataType(string value) { }

}

