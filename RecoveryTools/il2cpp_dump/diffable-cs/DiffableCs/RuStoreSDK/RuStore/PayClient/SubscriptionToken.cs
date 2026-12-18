namespace RuStore.PayClient;

[Token(Token = "0x2000044")]
public class SubscriptionToken : BaseValue<String>
{

	[Address(RVA = "0x13A0C8C", Offset = "0x13A0C8C", Length = "0x58")]
	[Token(Token = "0x60000C0")]
	public SubscriptionToken(string value) { }

}

