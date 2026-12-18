namespace System.Net.Configuration;

[Token(Token = "0x20002DC")]
public sealed class ServicePointManagerElement : ConfigurationElement
{

	[Token(Token = "0x17000411")]
	protected virtual ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x16D662C", Offset = "0x16D662C", Length = "0x38")]
		[Token(Token = "0x6001270")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16D65F4", Offset = "0x16D65F4", Length = "0x38")]
	[Token(Token = "0x600126F")]
	public ServicePointManagerElement() { }

	[Address(RVA = "0x16D662C", Offset = "0x16D662C", Length = "0x38")]
	[Token(Token = "0x6001270")]
	protected virtual ConfigurationPropertyCollection get_Properties() { }

}

