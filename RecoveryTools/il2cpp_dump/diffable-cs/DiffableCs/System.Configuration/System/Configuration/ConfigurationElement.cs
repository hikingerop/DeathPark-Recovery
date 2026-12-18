namespace System.Configuration;

[DefaultMember("Item")]
[Token(Token = "0x2000002")]
public abstract class ConfigurationElement
{

	[Token(Token = "0x17000001")]
	protected private override ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x13A9050", Offset = "0x13A9050", Length = "0x38")]
		[Token(Token = "0x6000001")]
		private get { } //Length: 56
	}

	[Address(RVA = "0x13A9050", Offset = "0x13A9050", Length = "0x38")]
	[Token(Token = "0x6000001")]
	protected private override ConfigurationPropertyCollection get_Properties() { }

	[Address(RVA = "0x13A9088", Offset = "0x13A9088", Length = "0x38")]
	[Token(Token = "0x6000002")]
	protected private override bool IsModified() { }

	[Address(RVA = "0x13A90C0", Offset = "0x13A90C0", Length = "0x38")]
	[Token(Token = "0x6000003")]
	protected private override void Reset(ConfigurationElement parentElement) { }

	[Address(RVA = "0x13A90F8", Offset = "0x13A90F8", Length = "0x38")]
	[Token(Token = "0x6000004")]
	protected private override void ResetModified() { }

}

