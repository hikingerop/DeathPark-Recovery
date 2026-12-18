namespace System.Xml.Serialization;

[AttributeUsage(10624)]
[Token(Token = "0x2000134")]
public class XmlTextAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006A9")]
	private string dataType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006AA")]
	private Type type; //Field offset: 0x18

	[Token(Token = "0x17000366")]
	public string DataType
	{
		[Address(RVA = "0x168693C", Offset = "0x168693C", Length = "0x24")]
		[Token(Token = "0x6000DA3")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000367")]
	public Type Type
	{
		[Address(RVA = "0x1686960", Offset = "0x1686960", Length = "0x8")]
		[Token(Token = "0x6000DA4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1686934", Offset = "0x1686934", Length = "0x8")]
	[Token(Token = "0x6000DA2")]
	public XmlTextAttribute() { }

	[Address(RVA = "0x1686968", Offset = "0x1686968", Length = "0x90")]
	[Token(Token = "0x6000DA5")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x168693C", Offset = "0x168693C", Length = "0x24")]
	[Token(Token = "0x6000DA3")]
	public string get_DataType() { }

	[Address(RVA = "0x1686960", Offset = "0x1686960", Length = "0x8")]
	[Token(Token = "0x6000DA4")]
	public Type get_Type() { }

}

