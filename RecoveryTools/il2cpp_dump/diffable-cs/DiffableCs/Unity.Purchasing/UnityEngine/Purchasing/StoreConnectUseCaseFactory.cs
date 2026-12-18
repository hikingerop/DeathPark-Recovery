namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000B0")]
internal class StoreConnectUseCaseFactory
{

	[Address(RVA = "0x18918E0", Offset = "0x18918E0", Length = "0x8")]
	[Token(Token = "0x6000222")]
	public StoreConnectUseCaseFactory() { }

	[Address(RVA = "0x189182C", Offset = "0x189182C", Length = "0xB4")]
	[Token(Token = "0x6000221")]
	private static IRetryPolicy CreateRetryPolicy(string storeName) { }

	[Address(RVA = "0x18916E0", Offset = "0x18916E0", Length = "0x14C")]
	[Token(Token = "0x6000220")]
	public IStoreConnectUseCase CreateUseCase(IStoreWrapper storeWrapper, IRetryService retryService) { }

}

