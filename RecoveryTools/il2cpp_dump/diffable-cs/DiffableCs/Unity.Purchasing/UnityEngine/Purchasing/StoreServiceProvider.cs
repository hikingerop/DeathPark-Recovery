namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000AC")]
internal static class StoreServiceProvider
{

	[Address(RVA = "0x18906D4", Offset = "0x18906D4", Length = "0x1EC")]
	[Token(Token = "0x600020F")]
	private static IStoreService CreateNewService(IStoreWrapper wrapper) { }

	[Address(RVA = "0x18905B8", Offset = "0x18905B8", Length = "0x1C")]
	[Token(Token = "0x600020B")]
	public static IStoreService GetDefaultStoreService() { }

	[Address(RVA = "0x18905F8", Offset = "0x18905F8", Length = "0x24")]
	[Token(Token = "0x600020C")]
	public static IStoreService GetStoreService(string storeName) { }

	[Address(RVA = "0x18905D4", Offset = "0x18905D4", Length = "0x24")]
	[Token(Token = "0x600020D")]
	private static IStoreService GetStoreServiceInternal(IStoreWrapper storeWrapper) { }

	[Address(RVA = "0x189061C", Offset = "0x189061C", Length = "0xB8")]
	[Token(Token = "0x600020E")]
	private static IStoreService LocateExistingService(IStoreWrapper wrapper) { }

}

