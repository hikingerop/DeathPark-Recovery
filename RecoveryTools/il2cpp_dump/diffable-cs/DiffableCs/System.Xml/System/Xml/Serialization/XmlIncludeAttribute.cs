namespace System.Xml.Serialization;

[AttributeUsage(1100, AllowMultiple = True)]
[Token(Token = "0x2000113")]
public class XmlIncludeAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000635")]
	private Type type; //Field offset: 0x10

	[Token(Token = "0x17000343")]
	public Type Type
	{
		[Address(RVA = "0x166B4A4", Offset = "0x166B4A4", Length = "0x8")]
		[Token(Token = "0x6000C81")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x166B4A4", Offset = "0x166B4A4", Length = "0x8")]
	[Token(Token = "0x6000C81")]
	public Type get_Type() { }

}

