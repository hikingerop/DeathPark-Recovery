namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000023")]
internal class GooglePlayStoreExtendedPurchaseService : PurchaseService
{
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000029")]
	private readonly IGooglePlayChangeSubscriptionUseCase m_GooglePlayChangeSubscriptionUseCase; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400002A")]
	private readonly IRestoreTransactionsUseCase m_RestoreTransactionsUseCase; //Field offset: 0xA0

	[Address(RVA = "0x18816C0", Offset = "0x18816C0", Length = "0x100")]
	[Preserve]
	[Token(Token = "0x6000069")]
	internal GooglePlayStoreExtendedPurchaseService(IGooglePlayChangeSubscriptionUseCase googlePlayChangeSubscriptionUseCase, IRestoreTransactionsUseCase restoreTransactionsUseCase, IFetchPurchasesUseCase fetchPurchasesUseCase, IPurchaseUseCase purchaseUseCase, IConfirmOrderUseCase confirmOrderUseCase, ICheckEntitlementUseCase checkEntitlementUseCase, IStoreWrapper storeWrapper, IAnalyticsClient analyticsClient) { }

	[Address(RVA = "0x1881C7C", Offset = "0x1881C7C", Length = "0x110")]
	[Token(Token = "0x600006A")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1881E34", Offset = "0x1881E34", Length = "0x9C")]
	[Token(Token = "0x600006C")]
	private void OnFocusChanged(bool hasFocus) { }

	[Address(RVA = "0x1881D8C", Offset = "0x1881D8C", Length = "0xA8")]
	[NullableContext(2)]
	[Token(Token = "0x600006B")]
	protected virtual void RestoreTransactionsInternal(Action<Boolean, String> callback) { }

}

