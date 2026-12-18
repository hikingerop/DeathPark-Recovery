namespace RuStore.PayClient;

[Token(Token = "0x2000045")]
public class Title : BaseValue<String>
{

	[Address(RVA = "0x13A0CE4", Offset = "0x13A0CE4", Length = "0x58")]
	[Token(Token = "0x60000C1")]
	public Title(string value) { }

}

