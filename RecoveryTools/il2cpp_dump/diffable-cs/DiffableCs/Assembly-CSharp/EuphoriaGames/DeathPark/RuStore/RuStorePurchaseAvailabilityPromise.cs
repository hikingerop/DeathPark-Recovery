namespace EuphoriaGames.DeathPark.RuStore;

[Token(Token = "0x2000329")]
public class RuStorePurchaseAvailabilityPromise : RuStorePromise<Boolean>
{

	[Address(RVA = "0xEB7814", Offset = "0xEB7814", Length = "0x48")]
	[Token(Token = "0x6001116")]
	public RuStorePurchaseAvailabilityPromise() { }

	[Address(RVA = "0xEB776C", Offset = "0xEB776C", Length = "0xA8")]
	[Token(Token = "0x6001115")]
	public bool TryResolve(PurchaseAvailabilityResult result) { }

}

