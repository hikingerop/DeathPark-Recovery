namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000B2")]
public static class UnityIAPServices
{

	[Address(RVA = "0x1892CB0", Offset = "0x1892CB0", Length = "0x4")]
	[Token(Token = "0x6000241")]
	public static IPurchaseService DefaultPurchase() { }

	[Address(RVA = "0x1892CB4", Offset = "0x1892CB4", Length = "0x58")]
	[Token(Token = "0x6000242")]
	public static StoreController StoreController(string storeName = null) { }

}

