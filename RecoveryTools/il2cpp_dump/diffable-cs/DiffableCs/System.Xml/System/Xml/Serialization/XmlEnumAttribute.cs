namespace System.Xml.Serialization;

[AttributeUsage(AttributeTargets::Field (256))]
[Token(Token = "0x2000111")]
public class XmlEnumAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000634")]
	private string name; //Field offset: 0x10

	[Token(Token = "0x17000342")]
	public string Name
	{
		[Address(RVA = "0x166B494", Offset = "0x166B494", Length = "0x8")]
		[Token(Token = "0x6000C7E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x166B46C", Offset = "0x166B46C", Length = "0x28")]
	[Token(Token = "0x6000C7D")]
	public XmlEnumAttribute(string name) { }

	[Address(RVA = "0x1669948", Offset = "0x1669948", Length = "0x7C")]
	[Token(Token = "0x6000C7F")]
	internal void AddKeyHash(StringBuilder sb) { }

	[Address(RVA = "0x166B494", Offset = "0x166B494", Length = "0x8")]
	[Token(Token = "0x6000C7E")]
	public string get_Name() { }

}

