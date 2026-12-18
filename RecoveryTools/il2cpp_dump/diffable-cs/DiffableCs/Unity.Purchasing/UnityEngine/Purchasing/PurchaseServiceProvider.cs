namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000075")]
internal static class PurchaseServiceProvider
{

	[Address(RVA = "0x188C038", Offset = "0x188C038", Length = "0x1B0")]
	[Token(Token = "0x6000174")]
	private static IPurchaseService CreateNewService(IStoreWrapper wrapper) { }

	[Address(RVA = "0x188BF1C", Offset = "0x188BF1C", Length = "0x1C")]
	[Token(Token = "0x6000170")]
	public static IPurchaseService GetDefaultPurchaseService() { }

	[Address(RVA = "0x188BF5C", Offset = "0x188BF5C", Length = "0x24")]
	[Token(Token = "0x6000171")]
	public static IPurchaseService GetPurchaseService(string storeName) { }

	[Address(RVA = "0x188BF38", Offset = "0x188BF38", Length = "0x24")]
	[Token(Token = "0x6000172")]
	private static IPurchaseService GetPurchaseServiceInternal(IStoreWrapper storeWrapper) { }

	[Address(RVA = "0x188BF80", Offset = "0x188BF80", Length = "0xB8")]
	[Token(Token = "0x6000173")]
	private static IPurchaseService LocateExistingService(IStoreWrapper wrapper) { }

}

