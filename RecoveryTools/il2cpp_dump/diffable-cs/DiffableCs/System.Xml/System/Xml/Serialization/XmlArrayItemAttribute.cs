namespace System.Xml.Serialization;

[AttributeUsage(10624, AllowMultiple = True)]
[Token(Token = "0x2000108")]
public class XmlArrayItemAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400060F")]
	private string dataType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000610")]
	private string elementName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000611")]
	private XmlSchemaForm form; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000612")]
	private string ns; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000613")]
	private bool isNullable; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000614")]
	private bool isNullableSpecified; //Field offset: 0x31
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000615")]
	private int nestingLevel; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000616")]
	private Type type; //Field offset: 0x38

	[Token(Token = "0x1700031A")]
	public string DataType
	{
		[Address(RVA = "0x16674D8", Offset = "0x16674D8", Length = "0x24")]
		[Token(Token = "0x6000C3B")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700031B")]
	public string ElementName
	{
		[Address(RVA = "0x16674FC", Offset = "0x16674FC", Length = "0x24")]
		[Token(Token = "0x6000C3C")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700031C")]
	public XmlSchemaForm Form
	{
		[Address(RVA = "0x1667520", Offset = "0x1667520", Length = "0x8")]
		[Token(Token = "0x6000C3D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700031E")]
	public bool IsNullable
	{
		[Address(RVA = "0x1667530", Offset = "0x1667530", Length = "0x8")]
		[Token(Token = "0x6000C3F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700031F")]
	internal bool IsNullableSpecified
	{
		[Address(RVA = "0x1667538", Offset = "0x1667538", Length = "0x8")]
		[Token(Token = "0x6000C40")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700031D")]
	public string Namespace
	{
		[Address(RVA = "0x1667528", Offset = "0x1667528", Length = "0x8")]
		[Token(Token = "0x6000C3E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000321")]
	public int NestingLevel
	{
		[Address(RVA = "0x1667548", Offset = "0x1667548", Length = "0x8")]
		[Token(Token = "0x6000C42")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000320")]
	public Type Type
	{
		[Address(RVA = "0x1667540", Offset = "0x1667540", Length = "0x8")]
		[Token(Token = "0x6000C41")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1667550", Offset = "0x1667550", Length = "0x164")]
	[Token(Token = "0x6000C43")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x16674D8", Offset = "0x16674D8", Length = "0x24")]
	[Token(Token = "0x6000C3B")]
	public string get_DataType() { }

	[Address(RVA = "0x16674FC", Offset = "0x16674FC", Length = "0x24")]
	[Token(Token = "0x6000C3C")]
	public string get_ElementName() { }

	[Address(RVA = "0x1667520", Offset = "0x1667520", Length = "0x8")]
	[Token(Token = "0x6000C3D")]
	public XmlSchemaForm get_Form() { }

	[Address(RVA = "0x1667530", Offset = "0x1667530", Length = "0x8")]
	[Token(Token = "0x6000C3F")]
	public bool get_IsNullable() { }

	[Address(RVA = "0x1667538", Offset = "0x1667538", Length = "0x8")]
	[Token(Token = "0x6000C40")]
	internal bool get_IsNullableSpecified() { }

	[Address(RVA = "0x1667528", Offset = "0x1667528", Length = "0x8")]
	[Token(Token = "0x6000C3E")]
	public string get_Namespace() { }

	[Address(RVA = "0x1667548", Offset = "0x1667548", Length = "0x8")]
	[Token(Token = "0x6000C42")]
	public int get_NestingLevel() { }

	[Address(RVA = "0x1667540", Offset = "0x1667540", Length = "0x8")]
	[Token(Token = "0x6000C41")]
	public Type get_Type() { }

}

