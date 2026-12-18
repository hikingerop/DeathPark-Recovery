namespace RuStore.PayClient;

[Token(Token = "0x200001F")]
public class OrderId : BaseValue<String>
{

	[Address(RVA = "0x139FFF0", Offset = "0x139FFF0", Length = "0x58")]
	[Token(Token = "0x6000050")]
	public OrderId(string value) { }

}

