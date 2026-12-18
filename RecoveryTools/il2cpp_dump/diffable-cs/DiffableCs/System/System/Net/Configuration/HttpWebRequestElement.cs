namespace System.Net.Configuration;

[Token(Token = "0x20002D7")]
public sealed class HttpWebRequestElement : ConfigurationElement
{

	[Token(Token = "0x1700040D")]
	protected virtual ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x16D6434", Offset = "0x16D6434", Length = "0x38")]
		[Token(Token = "0x6001267")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16D63FC", Offset = "0x16D63FC", Length = "0x38")]
	[Token(Token = "0x6001266")]
	public HttpWebRequestElement() { }

	[Address(RVA = "0x16D6434", Offset = "0x16D6434", Length = "0x38")]
	[Token(Token = "0x6001267")]
	protected virtual ConfigurationPropertyCollection get_Properties() { }

}

