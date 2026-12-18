namespace EuphoriaGames.DeathPark.Billing;

[Token(Token = "0x200032F")]
public class BillingPurchaseException : EnumErrorException<PurchaseFailureReason>
{

	[Address(RVA = "0xEB8294", Offset = "0xEB8294", Length = "0x60")]
	[Token(Token = "0x6001122")]
	public BillingPurchaseException(PurchaseFailureReason error) { }

}

