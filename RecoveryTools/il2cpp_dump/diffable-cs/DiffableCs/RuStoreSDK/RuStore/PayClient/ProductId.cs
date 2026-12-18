namespace RuStore.PayClient;

[Token(Token = "0x2000023")]
public class ProductId : BaseValue<String>
{

	[Address(RVA = "0x13A0174", Offset = "0x13A0174", Length = "0x58")]
	[Token(Token = "0x600005D")]
	public ProductId(string value) { }

}

