namespace EuphoriaGames.DeathPark.Billing;

[Token(Token = "0x2000330")]
public class BillingPurchasePromise : EnumErrorPromise<PendingOrder, PurchaseFailureReason>
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D0A")]
	public readonly Product product; //Field offset: 0x18

	[Address(RVA = "0xEB82F4", Offset = "0xEB82F4", Length = "0x5C")]
	[Token(Token = "0x6001123")]
	public BillingPurchasePromise(Product product) { }

	[Address(RVA = "0xEB8350", Offset = "0xEB8350", Length = "0x94")]
	[Token(Token = "0x6001124")]
	public virtual void Reject(PurchaseFailureReason error) { }

	[Address(RVA = "0xEB83E4", Offset = "0xEB83E4", Length = "0x98")]
	[Token(Token = "0x6001125")]
	public virtual bool TryReject(PurchaseFailureReason error) { }

}

