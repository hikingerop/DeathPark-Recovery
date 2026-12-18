namespace UnityEngine.Purchasing.Services;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000150")]
internal class AppleStoreExtendedService : StoreService
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002C4")]
	private readonly ICanMakePaymentsUseCase m_CanMakePaymentsUseCase; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002C5")]
	private readonly IClearAppleTransactionLogsUseCase m_ClearAppleTransactionLogsUseCase; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002C6")]
	private readonly ISetAppAccountTokenUseCase m_SetAppAccountTokenUseCase; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002C7")]
	private readonly IFetchStorefrontUseCase m_FetchStorefrontUseCase; //Field offset: 0x30

	[Address(RVA = "0x18D65DC", Offset = "0x18D65DC", Length = "0x44")]
	[Preserve]
	[Token(Token = "0x60003C3")]
	internal AppleStoreExtendedService(ICanMakePaymentsUseCase canMakePaymentsUseCase, IClearAppleTransactionLogsUseCase clearAppleTransactionLogsUseCase, ISetAppAccountTokenUseCase setAppAccountTokenUseCase, IFetchStorefrontUseCase fetchStorefrontUseCase, IStoreConnectUseCase connectUseCase) { }

}

