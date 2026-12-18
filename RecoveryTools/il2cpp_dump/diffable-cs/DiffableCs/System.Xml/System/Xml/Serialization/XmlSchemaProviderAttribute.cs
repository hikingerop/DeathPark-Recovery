namespace System.Xml.Serialization;

[AttributeUsage(1036)]
[Token(Token = "0x200011E")]
public sealed class XmlSchemaProviderAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000656")]
	private string _methodName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000657")]
	private bool _isAny; //Field offset: 0x18

	[Token(Token = "0x17000356")]
	public bool IsAny
	{
		[Address(RVA = "0x1672258", Offset = "0x1672258", Length = "0x8")]
		[Token(Token = "0x6000CC2")]
		 get { } //Length: 8
		[Address(RVA = "0x1672260", Offset = "0x1672260", Length = "0x8")]
		[Token(Token = "0x6000CC3")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000355")]
	public string MethodName
	{
		[Address(RVA = "0x1672250", Offset = "0x1672250", Length = "0x8")]
		[Token(Token = "0x6000CC1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1672228", Offset = "0x1672228", Length = "0x28")]
	[Token(Token = "0x6000CC0")]
	public XmlSchemaProviderAttribute(string methodName) { }

	[Address(RVA = "0x1672258", Offset = "0x1672258", Length = "0x8")]
	[Token(Token = "0x6000CC2")]
	public bool get_IsAny() { }

	[Address(RVA = "0x1672250", Offset = "0x1672250", Length = "0x8")]
	[Token(Token = "0x6000CC1")]
	public string get_MethodName() { }

	[Address(RVA = "0x1672260", Offset = "0x1672260", Length = "0x8")]
	[Token(Token = "0x6000CC3")]
	public void set_IsAny(bool value) { }

}

