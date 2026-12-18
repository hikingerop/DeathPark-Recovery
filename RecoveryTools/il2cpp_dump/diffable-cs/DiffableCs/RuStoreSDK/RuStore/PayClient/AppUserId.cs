namespace RuStore.PayClient;

[Token(Token = "0x2000016")]
public class AppUserId : BaseValue<String>
{

	[Address(RVA = "0x139F978", Offset = "0x139F978", Length = "0x58")]
	[Token(Token = "0x6000031")]
	public AppUserId(string value) { }

}

