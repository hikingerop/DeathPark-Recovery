namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200001C")]
internal static class ProductServiceProvider
{

	[Address(RVA = "0x188040C", Offset = "0x188040C", Length = "0x1C8")]
	[Token(Token = "0x6000054")]
	private static IProductService CreateNewService(IStoreWrapper wrapper) { }

	[Address(RVA = "0x1880090", Offset = "0x1880090", Length = "0x1C")]
	[Token(Token = "0x6000050")]
	public static IProductService GetDefaultProductService() { }

	[Address(RVA = "0x1880194", Offset = "0x1880194", Length = "0x24")]
	[Token(Token = "0x6000051")]
	public static IProductService GetProductService(string storeName) { }

	[Address(RVA = "0x1880170", Offset = "0x1880170", Length = "0x24")]
	[Token(Token = "0x6000052")]
	private static IProductService GetProductServiceInternal(IStoreWrapper storeWrapper) { }

	[Address(RVA = "0x188033C", Offset = "0x188033C", Length = "0xD0")]
	[Token(Token = "0x6000053")]
	private static IProductService LocateExistingService(IStoreWrapper wrapper) { }

}

