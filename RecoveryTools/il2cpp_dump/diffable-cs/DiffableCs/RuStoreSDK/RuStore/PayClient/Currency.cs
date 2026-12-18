namespace RuStore.PayClient;

[Token(Token = "0x2000019")]
public class Currency : BaseValue<String>
{

	[Address(RVA = "0x139FE90", Offset = "0x139FE90", Length = "0x58")]
	[Token(Token = "0x600003F")]
	public Currency(string value) { }

}

