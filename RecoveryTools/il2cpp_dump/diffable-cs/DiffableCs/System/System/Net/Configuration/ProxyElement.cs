namespace System.Net.Configuration;

[Token(Token = "0x20002D6")]
public sealed class ProxyElement : ConfigurationElement
{

	[Token(Token = "0x1700040C")]
	protected virtual ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x16D63C4", Offset = "0x16D63C4", Length = "0x38")]
		[Token(Token = "0x6001265")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16D638C", Offset = "0x16D638C", Length = "0x38")]
	[Token(Token = "0x6001264")]
	public ProxyElement() { }

	[Address(RVA = "0x16D63C4", Offset = "0x16D63C4", Length = "0x38")]
	[Token(Token = "0x6001265")]
	protected virtual ConfigurationPropertyCollection get_Properties() { }

}

