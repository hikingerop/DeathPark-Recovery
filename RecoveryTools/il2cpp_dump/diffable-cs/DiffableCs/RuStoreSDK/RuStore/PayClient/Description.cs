namespace RuStore.PayClient;

[Token(Token = "0x200001A")]
public class Description : BaseValue<String>
{

	[Address(RVA = "0x139FEE8", Offset = "0x139FEE8", Length = "0x58")]
	[Token(Token = "0x6000040")]
	public Description(string value) { }

}

