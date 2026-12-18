namespace System.Net.Configuration;

[Token(Token = "0x20002D5")]
public sealed class DefaultProxySection : ConfigurationSection
{

	[Token(Token = "0x1700040B")]
	protected virtual ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x16D631C", Offset = "0x16D631C", Length = "0x38")]
		[Token(Token = "0x6001262")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16D62E4", Offset = "0x16D62E4", Length = "0x38")]
	[Token(Token = "0x6001261")]
	public DefaultProxySection() { }

	[Address(RVA = "0x16D631C", Offset = "0x16D631C", Length = "0x38")]
	[Token(Token = "0x6001262")]
	protected virtual ConfigurationPropertyCollection get_Properties() { }

	[Address(RVA = "0x16D6354", Offset = "0x16D6354", Length = "0x38")]
	[Token(Token = "0x6001263")]
	protected virtual void Reset(ConfigurationElement parentElement) { }

}

