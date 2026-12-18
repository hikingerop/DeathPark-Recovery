namespace Newtonsoft.Json;

[Token(Token = "0x2000013")]
public interface IJsonLineInfo
{

	[Token(Token = "0x17000001")]
	public int LineNumber
	{
		[Token(Token = "0x6000013")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000002")]
	public int LinePosition
	{
		[Token(Token = "0x6000014")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000013")]
	public int get_LineNumber() { }

	[Token(Token = "0x6000014")]
	public int get_LinePosition() { }

	[Token(Token = "0x6000012")]
	public bool HasLineInfo() { }

}

