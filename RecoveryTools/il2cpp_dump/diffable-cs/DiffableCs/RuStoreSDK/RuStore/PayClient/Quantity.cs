namespace RuStore.PayClient;

[Token(Token = "0x200002C")]
public class Quantity : BaseValue<Int32>
{

	[Address(RVA = "0x13A050C", Offset = "0x13A050C", Length = "0x60")]
	[Token(Token = "0x6000081")]
	public Quantity(int value) { }

}

