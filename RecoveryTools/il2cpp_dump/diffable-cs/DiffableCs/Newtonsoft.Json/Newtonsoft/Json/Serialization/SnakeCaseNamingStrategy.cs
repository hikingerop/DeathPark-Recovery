namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x20000D8")]
public class SnakeCaseNamingStrategy : NamingStrategy
{

	[Address(RVA = "0x13700C4", Offset = "0x13700C4", Length = "0x30")]
	[Token(Token = "0x60005E8")]
	public SnakeCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames) { }

	[Address(RVA = "0x13700F4", Offset = "0x13700F4", Length = "0x40")]
	[Token(Token = "0x60005E9")]
	public SnakeCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames, bool processExtensionDataNames) { }

	[Address(RVA = "0x1370134", Offset = "0x1370134", Length = "0x8")]
	[Token(Token = "0x60005EA")]
	public SnakeCaseNamingStrategy() { }

	[Address(RVA = "0x137013C", Offset = "0x137013C", Length = "0xC")]
	[NullableContext(1)]
	[Token(Token = "0x60005EB")]
	protected virtual string ResolvePropertyName(string name) { }

}

