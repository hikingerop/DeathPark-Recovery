namespace System.Xml.Serialization;

[AttributeUsage(1052)]
[Token(Token = "0x2000135")]
public class XmlTypeAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006AB")]
	private bool includeInSchema; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006AC")]
	private string ns; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006AD")]
	private string typeName; //Field offset: 0x20

	[Token(Token = "0x17000368")]
	public bool IncludeInSchema
	{
		[Address(RVA = "0x16869F8", Offset = "0x16869F8", Length = "0x8")]
		[Token(Token = "0x6000DA6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000369")]
	public string Namespace
	{
		[Address(RVA = "0x1686A00", Offset = "0x1686A00", Length = "0x8")]
		[Token(Token = "0x6000DA7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700036A")]
	public string TypeName
	{
		[Address(RVA = "0x1686A08", Offset = "0x1686A08", Length = "0x24")]
		[Token(Token = "0x6000DA8")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x1686A2C", Offset = "0x1686A2C", Length = "0xA4")]
	[Token(Token = "0x6000DA9")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x16869F8", Offset = "0x16869F8", Length = "0x8")]
	[Token(Token = "0x6000DA6")]
	public bool get_IncludeInSchema() { }

	[Address(RVA = "0x1686A00", Offset = "0x1686A00", Length = "0x8")]
	[Token(Token = "0x6000DA7")]
	public string get_Namespace() { }

	[Address(RVA = "0x1686A08", Offset = "0x1686A08", Length = "0x24")]
	[Token(Token = "0x6000DA8")]
	public string get_TypeName() { }

}

