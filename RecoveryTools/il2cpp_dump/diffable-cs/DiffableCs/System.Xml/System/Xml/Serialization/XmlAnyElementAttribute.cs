namespace System.Xml.Serialization;

[AttributeUsage(10624, AllowMultiple = True)]
[Token(Token = "0x2000105")]
public class XmlAnyElementAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000607")]
	private string elementName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000608")]
	private string ns; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000609")]
	private int order; //Field offset: 0x20

	[Token(Token = "0x17000310")]
	public string Name
	{
		[Address(RVA = "0x1666D88", Offset = "0x1666D88", Length = "0x24")]
		[Token(Token = "0x6000C2C")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000311")]
	public string Namespace
	{
		[Address(RVA = "0x1666DAC", Offset = "0x1666DAC", Length = "0x8")]
		[Token(Token = "0x6000C2D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000312")]
	public int Order
	{
		[Address(RVA = "0x1666DB4", Offset = "0x1666DB4", Length = "0x8")]
		[Token(Token = "0x6000C2E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1666D78", Offset = "0x1666D78", Length = "0x10")]
	[Token(Token = "0x6000C2B")]
	public XmlAnyElementAttribute() { }

	[Address(RVA = "0x1666DBC", Offset = "0x1666DBC", Length = "0x90")]
	[Token(Token = "0x6000C2F")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x1666D88", Offset = "0x1666D88", Length = "0x24")]
	[Token(Token = "0x6000C2C")]
	public string get_Name() { }

	[Address(RVA = "0x1666DAC", Offset = "0x1666DAC", Length = "0x8")]
	[Token(Token = "0x6000C2D")]
	public string get_Namespace() { }

	[Address(RVA = "0x1666DB4", Offset = "0x1666DB4", Length = "0x8")]
	[Token(Token = "0x6000C2E")]
	public int get_Order() { }

}

