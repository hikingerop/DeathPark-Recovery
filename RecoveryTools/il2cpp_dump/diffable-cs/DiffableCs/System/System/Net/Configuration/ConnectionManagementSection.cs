namespace System.Net.Configuration;

[Token(Token = "0x20002D4")]
public sealed class ConnectionManagementSection : ConfigurationSection
{

	[Token(Token = "0x1700040A")]
	protected virtual ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x16D62AC", Offset = "0x16D62AC", Length = "0x38")]
		[Token(Token = "0x6001260")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16D6274", Offset = "0x16D6274", Length = "0x38")]
	[Token(Token = "0x600125F")]
	public ConnectionManagementSection() { }

	[Address(RVA = "0x16D62AC", Offset = "0x16D62AC", Length = "0x38")]
	[Token(Token = "0x6001260")]
	protected virtual ConfigurationPropertyCollection get_Properties() { }

}

