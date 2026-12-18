namespace System.Xml.Serialization;

[AttributeUsage(10624, AllowMultiple = False)]
[Token(Token = "0x200010D")]
public class XmlChoiceIdentifierAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400062B")]
	private string memberName; //Field offset: 0x10

	[Token(Token = "0x17000338")]
	public string MemberName
	{
		[Address(RVA = "0x1669F2C", Offset = "0x1669F2C", Length = "0x24")]
		[Token(Token = "0x6000C66")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x1669A7C", Offset = "0x1669A7C", Length = "0x7C")]
	[Token(Token = "0x6000C67")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x1669F2C", Offset = "0x1669F2C", Length = "0x24")]
	[Token(Token = "0x6000C66")]
	public string get_MemberName() { }

}

