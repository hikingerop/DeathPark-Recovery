namespace RuStore.PayClient;

[Token(Token = "0x200001C")]
public class InvoiceId : BaseValue<String>
{

	[Address(RVA = "0x139FF98", Offset = "0x139FF98", Length = "0x58")]
	[Token(Token = "0x6000042")]
	public InvoiceId(string value) { }

}

