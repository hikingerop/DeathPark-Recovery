namespace System.Net.Configuration;

[Token(Token = "0x20002DE")]
public sealed class WebProxyScriptElement : ConfigurationElement
{

	[Token(Token = "0x17000413")]
	protected virtual ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x16D670C", Offset = "0x16D670C", Length = "0x38")]
		[Token(Token = "0x6001274")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16D66D4", Offset = "0x16D66D4", Length = "0x38")]
	[Token(Token = "0x6001273")]
	public WebProxyScriptElement() { }

	[Address(RVA = "0x16D670C", Offset = "0x16D670C", Length = "0x38")]
	[Token(Token = "0x6001274")]
	protected virtual ConfigurationPropertyCollection get_Properties() { }

}

