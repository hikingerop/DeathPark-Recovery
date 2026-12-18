namespace System.Xml;

[Token(Token = "0x20000B3")]
public interface IXmlLineInfo
{

	[Token(Token = "0x170002B7")]
	public int LineNumber
	{
		[Token(Token = "0x60009DD")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002B8")]
	public int LinePosition
	{
		[Token(Token = "0x60009DE")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60009DD")]
	public int get_LineNumber() { }

	[Token(Token = "0x60009DE")]
	public int get_LinePosition() { }

	[Token(Token = "0x60009DC")]
	public bool HasLineInfo() { }

}

