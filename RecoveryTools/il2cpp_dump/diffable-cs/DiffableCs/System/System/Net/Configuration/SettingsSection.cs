namespace System.Net.Configuration;

[Token(Token = "0x20002DA")]
public sealed class SettingsSection : ConfigurationSection
{

	[Token(Token = "0x1700040F")]
	protected virtual ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x16D654C", Offset = "0x16D654C", Length = "0x38")]
		[Token(Token = "0x600126C")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16D6514", Offset = "0x16D6514", Length = "0x38")]
	[Token(Token = "0x600126B")]
	public SettingsSection() { }

	[Address(RVA = "0x16D654C", Offset = "0x16D654C", Length = "0x38")]
	[Token(Token = "0x600126C")]
	protected virtual ConfigurationPropertyCollection get_Properties() { }

}

