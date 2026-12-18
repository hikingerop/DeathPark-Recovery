namespace Newtonsoft.Json.Converters;

[NullableContext(2)]
[Token(Token = "0x200010F")]
internal interface IXmlDeclaration : IXmlNode
{

	[Token(Token = "0x1700016F")]
	public string Encoding
	{
		[Token(Token = "0x6000882")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000170")]
	public string Standalone
	{
		[Token(Token = "0x6000883")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700016E")]
	public string Version
	{
		[Token(Token = "0x6000881")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000882")]
	public string get_Encoding() { }

	[Token(Token = "0x6000883")]
	public string get_Standalone() { }

	[Token(Token = "0x6000881")]
	public string get_Version() { }

}

