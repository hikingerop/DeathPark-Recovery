namespace System.Xml.XPath;

[Token(Token = "0x20000E8")]
public class XPathException : SystemException
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40005B1")]
	private string res; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40005B2")]
	private String[] args; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40005B3")]
	private string message; //Field offset: 0xA0

	[Token(Token = "0x170002E5")]
	public virtual string Message
	{
		[Address(RVA = "0x165DA48", Offset = "0x165DA48", Length = "0x18")]
		[Token(Token = "0x6000BA6")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x165D248", Offset = "0x165D248", Length = "0x240")]
	[Token(Token = "0x6000B9C")]
	protected XPathException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x165D6A0", Offset = "0x165D6A0", Length = "0x1C")]
	[Token(Token = "0x6000B9E")]
	public XPathException() { }

	[Address(RVA = "0x165D6BC", Offset = "0x165D6BC", Length = "0xC0")]
	[Token(Token = "0x6000B9F")]
	public XPathException(string message, Exception innerException) { }

	[Address(RVA = "0x165D858", Offset = "0x165D858", Length = "0x50")]
	[Token(Token = "0x6000BA3")]
	private XPathException(string res, String[] args) { }

	[Address(RVA = "0x165D77C", Offset = "0x165D77C", Length = "0x5C")]
	[Token(Token = "0x6000BA4")]
	private XPathException(string res, String[] args, Exception inner) { }

	[Address(RVA = "0x165D7D8", Offset = "0x165D7D8", Length = "0x80")]
	[Token(Token = "0x6000BA0")]
	internal static XPathException Create(string res) { }

	[Address(RVA = "0x165D8A8", Offset = "0x165D8A8", Length = "0xC8")]
	[Token(Token = "0x6000BA1")]
	internal static XPathException Create(string res, string arg) { }

	[Address(RVA = "0x165D970", Offset = "0x165D970", Length = "0xD8")]
	[Token(Token = "0x6000BA2")]
	internal static XPathException Create(string res, string arg, string arg2) { }

	[Address(RVA = "0x165D488", Offset = "0x165D488", Length = "0x130")]
	[Token(Token = "0x6000BA5")]
	private static string CreateMessage(string res, String[] args) { }

	[Address(RVA = "0x165DA48", Offset = "0x165DA48", Length = "0x18")]
	[Token(Token = "0x6000BA6")]
	public virtual string get_Message() { }

	[Address(RVA = "0x165D5B8", Offset = "0x165D5B8", Length = "0xE8")]
	[Token(Token = "0x6000B9D")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

