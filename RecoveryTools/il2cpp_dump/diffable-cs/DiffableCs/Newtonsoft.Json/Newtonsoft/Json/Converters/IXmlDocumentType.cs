namespace Newtonsoft.Json.Converters;

[NullableContext(2)]
[Token(Token = "0x2000110")]
internal interface IXmlDocumentType : IXmlNode
{

	[Token(Token = "0x17000174")]
	public string InternalSubset
	{
		[Token(Token = "0x6000887")]
		 get { } //Length: 0
	}

	[Nullable(1)]
	[Token(Token = "0x17000171")]
	public string Name
	{
		[NullableContext(1)]
		[Token(Token = "0x6000884")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000173")]
	public string Public
	{
		[Token(Token = "0x6000886")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000172")]
	public string System
	{
		[Token(Token = "0x6000885")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000887")]
	public string get_InternalSubset() { }

	[NullableContext(1)]
	[Token(Token = "0x6000884")]
	public string get_Name() { }

	[Token(Token = "0x6000886")]
	public string get_Public() { }

	[Token(Token = "0x6000885")]
	public string get_System() { }

}

