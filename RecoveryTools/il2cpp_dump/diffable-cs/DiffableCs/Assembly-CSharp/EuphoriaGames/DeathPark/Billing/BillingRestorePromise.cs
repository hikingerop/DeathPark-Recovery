namespace EuphoriaGames.DeathPark.Billing;

[Token(Token = "0x2000331")]
public class BillingRestorePromise : EnumErrorPromise<PurchaseFailureReason>
{

	[Address(RVA = "0xEB847C", Offset = "0xEB847C", Length = "0x48")]
	[Token(Token = "0x6001126")]
	public BillingRestorePromise() { }

}

