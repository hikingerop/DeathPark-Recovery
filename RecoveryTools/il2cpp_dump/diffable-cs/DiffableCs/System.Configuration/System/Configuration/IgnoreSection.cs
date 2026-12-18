namespace System.Configuration;

[Token(Token = "0x2000009")]
public sealed class IgnoreSection : ConfigurationSection
{

	[Token(Token = "0x17000002")]
	protected private virtual ConfigurationPropertyCollection Properties
	{
		[Address(RVA = "0x13A924C", Offset = "0x13A924C", Length = "0x38")]
		[Token(Token = "0x600000B")]
		private get { } //Length: 56
	}

	[Address(RVA = "0x13A9214", Offset = "0x13A9214", Length = "0x38")]
	[Token(Token = "0x600000A")]
	public IgnoreSection() { }

	[Address(RVA = "0x13A9284", Offset = "0x13A9284", Length = "0x38")]
	[Token(Token = "0x600000C")]
	protected private virtual void DeserializeSection(XmlReader xmlReader) { }

	[Address(RVA = "0x13A924C", Offset = "0x13A924C", Length = "0x38")]
	[Token(Token = "0x600000B")]
	protected private virtual ConfigurationPropertyCollection get_Properties() { }

	[Address(RVA = "0x13A92BC", Offset = "0x13A92BC", Length = "0x38")]
	[Token(Token = "0x600000D")]
	protected private virtual bool IsModified() { }

	[Address(RVA = "0x13A92F4", Offset = "0x13A92F4", Length = "0x38")]
	[Token(Token = "0x600000E")]
	protected private virtual void Reset(ConfigurationElement parentSection) { }

	[Address(RVA = "0x13A932C", Offset = "0x13A932C", Length = "0x38")]
	[Token(Token = "0x600000F")]
	protected private virtual void ResetModified() { }

	[Address(RVA = "0x13A9364", Offset = "0x13A9364", Length = "0x38")]
	[Token(Token = "0x6000010")]
	protected private virtual string SerializeSection(ConfigurationElement parentSection, string name, ConfigurationSaveMode saveMode) { }

}

