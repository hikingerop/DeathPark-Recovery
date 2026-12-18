namespace System.Xml.Serialization;

[AttributeUsage(10624, AllowMultiple = True)]
[Token(Token = "0x200010F")]
public class XmlElementAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400062D")]
	private string dataType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400062E")]
	private string elementName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400062F")]
	private XmlSchemaForm form; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000630")]
	private string ns; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000631")]
	private bool isNullable; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000632")]
	private Type type; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000633")]
	private int order; //Field offset: 0x40

	[Token(Token = "0x17000339")]
	public string DataType
	{
		[Address(RVA = "0x166B1B4", Offset = "0x166B1B4", Length = "0x24")]
		[Token(Token = "0x6000C70")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700033A")]
	public string ElementName
	{
		[Address(RVA = "0x166B1D8", Offset = "0x166B1D8", Length = "0x24")]
		[Token(Token = "0x6000C71")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700033B")]
	public XmlSchemaForm Form
	{
		[Address(RVA = "0x166B1FC", Offset = "0x166B1FC", Length = "0x8")]
		[Token(Token = "0x6000C72")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700033D")]
	public bool IsNullable
	{
		[Address(RVA = "0x166B20C", Offset = "0x166B20C", Length = "0x8")]
		[Token(Token = "0x6000C74")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700033C")]
	public string Namespace
	{
		[Address(RVA = "0x166B204", Offset = "0x166B204", Length = "0x8")]
		[Token(Token = "0x6000C73")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700033E")]
	public int Order
	{
		[Address(RVA = "0x166B214", Offset = "0x166B214", Length = "0x8")]
		[Token(Token = "0x6000C75")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700033F")]
	public Type Type
	{
		[Address(RVA = "0x166B21C", Offset = "0x166B21C", Length = "0x8")]
		[Token(Token = "0x6000C76")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x166B14C", Offset = "0x166B14C", Length = "0x30")]
	[Token(Token = "0x6000C6E")]
	public XmlElementAttribute(string elementName) { }

	[Address(RVA = "0x166B17C", Offset = "0x166B17C", Length = "0x38")]
	[Token(Token = "0x6000C6F")]
	public XmlElementAttribute(string elementName, Type type) { }

	[Address(RVA = "0x166B224", Offset = "0x166B224", Length = "0x148")]
	[Token(Token = "0x6000C77")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x166B1B4", Offset = "0x166B1B4", Length = "0x24")]
	[Token(Token = "0x6000C70")]
	public string get_DataType() { }

	[Address(RVA = "0x166B1D8", Offset = "0x166B1D8", Length = "0x24")]
	[Token(Token = "0x6000C71")]
	public string get_ElementName() { }

	[Address(RVA = "0x166B1FC", Offset = "0x166B1FC", Length = "0x8")]
	[Token(Token = "0x6000C72")]
	public XmlSchemaForm get_Form() { }

	[Address(RVA = "0x166B20C", Offset = "0x166B20C", Length = "0x8")]
	[Token(Token = "0x6000C74")]
	public bool get_IsNullable() { }

	[Address(RVA = "0x166B204", Offset = "0x166B204", Length = "0x8")]
	[Token(Token = "0x6000C73")]
	public string get_Namespace() { }

	[Address(RVA = "0x166B214", Offset = "0x166B214", Length = "0x8")]
	[Token(Token = "0x6000C75")]
	public int get_Order() { }

	[Address(RVA = "0x166B21C", Offset = "0x166B21C", Length = "0x8")]
	[Token(Token = "0x6000C76")]
	public Type get_Type() { }

}

