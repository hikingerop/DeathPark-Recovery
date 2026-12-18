namespace RuStore.PayClient;

[Token(Token = "0x2000013")]
public class AmountLabel : BaseValue<String>
{

	[Address(RVA = "0x139F8C8", Offset = "0x139F8C8", Length = "0x58")]
	[Token(Token = "0x600002F")]
	public AmountLabel(string value) { }

}

