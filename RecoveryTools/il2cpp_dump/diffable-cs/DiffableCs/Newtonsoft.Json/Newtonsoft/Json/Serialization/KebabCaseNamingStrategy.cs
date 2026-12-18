namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x20000D2")]
public class KebabCaseNamingStrategy : NamingStrategy
{

	[Address(RVA = "0x136F888", Offset = "0x136F888", Length = "0x30")]
	[Token(Token = "0x60005D0")]
	public KebabCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames) { }

	[Address(RVA = "0x136F8C0", Offset = "0x136F8C0", Length = "0x40")]
	[Token(Token = "0x60005D1")]
	public KebabCaseNamingStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames, bool processExtensionDataNames) { }

	[Address(RVA = "0x136F900", Offset = "0x136F900", Length = "0x8")]
	[Token(Token = "0x60005D2")]
	public KebabCaseNamingStrategy() { }

	[Address(RVA = "0x136F908", Offset = "0x136F908", Length = "0xC")]
	[NullableContext(1)]
	[Token(Token = "0x60005D3")]
	protected virtual string ResolvePropertyName(string name) { }

}

