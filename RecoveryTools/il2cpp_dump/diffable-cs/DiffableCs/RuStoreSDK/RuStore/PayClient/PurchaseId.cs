namespace RuStore.PayClient;

[Token(Token = "0x200002A")]
public class PurchaseId : BaseValue<String>
{

	[Address(RVA = "0x13A04B4", Offset = "0x13A04B4", Length = "0x58")]
	[Token(Token = "0x6000080")]
	public PurchaseId(string value) { }

}

