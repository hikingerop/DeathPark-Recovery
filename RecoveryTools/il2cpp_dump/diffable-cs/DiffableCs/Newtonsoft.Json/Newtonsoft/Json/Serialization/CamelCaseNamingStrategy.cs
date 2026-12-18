namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x200009A")]
public class CamelCaseNamingStrategy : NamingStrategy
{

	[Address(RVA = "0x134B394", Offset = "0x134B394", Length = "0x30")]
	[Token(Token = "0x60003E9")]
	public CamelCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames) { }

	[Address(RVA = "0x134B3C4", Offset = "0x134B3C4", Length = "0x40")]
	[Token(Token = "0x60003EA")]
	public CamelCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames, bool processExtensionDataNames) { }

	[Address(RVA = "0x1340488", Offset = "0x1340488", Length = "0x8")]
	[Token(Token = "0x60003EB")]
	public CamelCaseNamingStrategy() { }

	[Address(RVA = "0x134B404", Offset = "0x134B404", Length = "0x8")]
	[NullableContext(1)]
	[Token(Token = "0x60003EC")]
	protected virtual string ResolvePropertyName(string name) { }

}

