namespace System.Xml.Serialization;

[AttributeUsage(10624, AllowMultiple = False)]
[Token(Token = "0x2000107")]
public class XmlArrayAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400060A")]
	private string elementName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400060B")]
	private XmlSchemaForm form; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400060C")]
	private bool isNullable; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400060D")]
	private string ns; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400060E")]
	private int order; //Field offset: 0x28

	[Token(Token = "0x17000315")]
	public string ElementName
	{
		[Address(RVA = "0x1667374", Offset = "0x1667374", Length = "0x24")]
		[Token(Token = "0x6000C35")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000316")]
	public XmlSchemaForm Form
	{
		[Address(RVA = "0x1667398", Offset = "0x1667398", Length = "0x8")]
		[Token(Token = "0x6000C36")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000317")]
	public bool IsNullable
	{
		[Address(RVA = "0x16673A0", Offset = "0x16673A0", Length = "0x8")]
		[Token(Token = "0x6000C37")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000318")]
	public string Namespace
	{
		[Address(RVA = "0x16673A8", Offset = "0x16673A8", Length = "0x8")]
		[Token(Token = "0x6000C38")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000319")]
	public int Order
	{
		[Address(RVA = "0x16673B0", Offset = "0x16673B0", Length = "0x8")]
		[Token(Token = "0x6000C39")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16673B8", Offset = "0x16673B8", Length = "0x120")]
	[Token(Token = "0x6000C3A")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x1667374", Offset = "0x1667374", Length = "0x24")]
	[Token(Token = "0x6000C35")]
	public string get_ElementName() { }

	[Address(RVA = "0x1667398", Offset = "0x1667398", Length = "0x8")]
	[Token(Token = "0x6000C36")]
	public XmlSchemaForm get_Form() { }

	[Address(RVA = "0x16673A0", Offset = "0x16673A0", Length = "0x8")]
	[Token(Token = "0x6000C37")]
	public bool get_IsNullable() { }

	[Address(RVA = "0x16673A8", Offset = "0x16673A8", Length = "0x8")]
	[Token(Token = "0x6000C38")]
	public string get_Namespace() { }

	[Address(RVA = "0x16673B0", Offset = "0x16673B0", Length = "0x8")]
	[Token(Token = "0x6000C39")]
	public int get_Order() { }

}

