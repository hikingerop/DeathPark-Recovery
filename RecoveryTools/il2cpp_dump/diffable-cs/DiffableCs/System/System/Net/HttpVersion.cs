namespace System.Net;

[Token(Token = "0x20001CE")]
public class HttpVersion
{
	[Token(Token = "0x40006B3")]
	public static readonly Version Unknown; //Field offset: 0x0
	[Token(Token = "0x40006B4")]
	public static readonly Version Version10; //Field offset: 0x8
	[Token(Token = "0x40006B5")]
	public static readonly Version Version11; //Field offset: 0x10
	[Token(Token = "0x40006B6")]
	public static readonly Version Version20; //Field offset: 0x18

	[Address(RVA = "0x174E388", Offset = "0x174E388", Length = "0xF0")]
	[Token(Token = "0x6000BED")]
	private static HttpVersion() { }

}

