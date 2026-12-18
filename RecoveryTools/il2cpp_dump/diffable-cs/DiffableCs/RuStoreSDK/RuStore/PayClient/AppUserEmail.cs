namespace RuStore.PayClient;

[Token(Token = "0x2000015")]
public class AppUserEmail : BaseValue<String>
{

	[Address(RVA = "0x139F920", Offset = "0x139F920", Length = "0x58")]
	[Token(Token = "0x6000030")]
	public AppUserEmail(string value) { }

}

