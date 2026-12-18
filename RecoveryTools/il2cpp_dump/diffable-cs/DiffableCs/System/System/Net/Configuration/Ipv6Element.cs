namespace System.Net.Configuration;

[Token(Token = "0x20002D8")]
public sealed class Ipv6Element : ConfigurationElement
{

	[Token(Token = "0x1700040E")]
	protected virtual ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x16D64A4", Offset = "0x16D64A4", Length = "0x38")]
		[Token(Token = "0x6001269")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16D646C", Offset = "0x16D646C", Length = "0x38")]
	[Token(Token = "0x6001268")]
	public Ipv6Element() { }

	[Address(RVA = "0x16D64A4", Offset = "0x16D64A4", Length = "0x38")]
	[Token(Token = "0x6001269")]
	protected virtual ConfigurationPropertyCollection get_Properties() { }

}

