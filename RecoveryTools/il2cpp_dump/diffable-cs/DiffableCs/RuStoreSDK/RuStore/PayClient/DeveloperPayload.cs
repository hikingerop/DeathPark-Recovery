namespace RuStore.PayClient;

[Token(Token = "0x200001B")]
public class DeveloperPayload : BaseValue<String>
{

	[Address(RVA = "0x139FF40", Offset = "0x139FF40", Length = "0x58")]
	[Token(Token = "0x6000041")]
	public DeveloperPayload(string value) { }

}

