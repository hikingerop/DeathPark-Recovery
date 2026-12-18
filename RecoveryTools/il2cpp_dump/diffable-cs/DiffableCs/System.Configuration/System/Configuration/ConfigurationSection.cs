namespace System.Configuration;

[Token(Token = "0x2000003")]
public abstract class ConfigurationSection : ConfigurationElement
{

	[Address(RVA = "0x13A9130", Offset = "0x13A9130", Length = "0x38")]
	[Token(Token = "0x6000005")]
	protected private override void DeserializeSection(XmlReader reader) { }

	[Address(RVA = "0x13A9168", Offset = "0x13A9168", Length = "0x38")]
	[Token(Token = "0x6000006")]
	protected private virtual bool IsModified() { }

	[Address(RVA = "0x13A91A0", Offset = "0x13A91A0", Length = "0x38")]
	[Token(Token = "0x6000007")]
	protected private virtual void ResetModified() { }

	[Address(RVA = "0x13A91D8", Offset = "0x13A91D8", Length = "0x38")]
	[Token(Token = "0x6000008")]
	protected private override string SerializeSection(ConfigurationElement parentElement, string name, ConfigurationSaveMode saveMode) { }

}

