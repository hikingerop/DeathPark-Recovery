namespace RuStore.PayClient;

[Token(Token = "0x2000021")]
public class Price : BaseValue<Int32>
{

	[Address(RVA = "0x13A0048", Offset = "0x13A0048", Length = "0x60")]
	[Token(Token = "0x6000051")]
	public Price(int value) { }

}

