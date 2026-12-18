namespace System.Net.Configuration;

[Token(Token = "0x20002DF")]
public sealed class WebRequestModulesSection : ConfigurationSection
{

	[Token(Token = "0x17000414")]
	protected virtual ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x16D677C", Offset = "0x16D677C", Length = "0x38")]
		[Token(Token = "0x6001276")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16D6744", Offset = "0x16D6744", Length = "0x38")]
	[Token(Token = "0x6001275")]
	public WebRequestModulesSection() { }

	[Address(RVA = "0x16D677C", Offset = "0x16D677C", Length = "0x38")]
	[Token(Token = "0x6001276")]
	protected virtual ConfigurationPropertyCollection get_Properties() { }

}

