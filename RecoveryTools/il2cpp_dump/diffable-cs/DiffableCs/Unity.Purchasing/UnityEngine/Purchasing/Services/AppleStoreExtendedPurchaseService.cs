namespace UnityEngine.Purchasing.Services;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200014E")]
internal class AppleStoreExtendedPurchaseService : PurchaseService, IAppleStoreExtendedPurchaseService
{
	[CompilerGenerated]
	[Token(Token = "0x200014F")]
	private sealed class <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40002C3")]
		public string productId; //Field offset: 0x10

		[Address(RVA = "0x18D6458", Offset = "0x18D6458", Length = "0x8")]
		[Token(Token = "0x60003C1")]
		public <>c__DisplayClass10_0() { }

		[Address(RVA = "0x18D65A8", Offset = "0x18D65A8", Length = "0x34")]
		[NullableContext(0)]
		[Token(Token = "0x60003C2")]
		internal bool <DoesOrderContainAnyRevokedProductIds>b__0(CartItem cartItem) { }

	}

	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40002BB")]
	private readonly IAppReceiptUseCase m_AppReceiptUseCase; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40002BC")]
	private readonly IContinuePromotionalPurchasesUseCase m_ContinuePromotionalPurchasesUseCase; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40002BD")]
	private readonly IPresentCodeRedemptionSheetUseCase m_PresentCodeRedemptionSheetUseCase; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40002BE")]
	private readonly IRestoreTransactionsUseCase m_RestoreTransactionsUseCase; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40002BF")]
	private readonly ISetPromotionalPurchaseInterceptorCallbackUseCase m_SetPromotionalPurchaseInterceptorCallbackUseCase; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40002C0")]
	private readonly ISimulateAskToBuyUseCase m_SimulateAskToBuyUseCase; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40002C1")]
	private readonly IOnEntitlementRevokedUseCase m_OnEntitlementRevokedUseCase; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40002C2")]
	private readonly IRefreshAppReceiptUseCase m_RefreshAppReceiptUseCase; //Field offset: 0xD0

	[Nullable(2)]
	[Token(Token = "0x1700007F")]
	public override string appReceipt
	{
		[Address(RVA = "0x18D6460", Offset = "0x18D6460", Length = "0xA0")]
		[NullableContext(2)]
		[Token(Token = "0x60003BF")]
		 get { } //Length: 160
	}

	[Address(RVA = "0x18D5CC4", Offset = "0x18D5CC4", Length = "0x17C")]
	[Preserve]
	[Token(Token = "0x60003BC")]
	internal AppleStoreExtendedPurchaseService(IAppReceiptUseCase appReceiptUseCase, IContinuePromotionalPurchasesUseCase continuePromotionalPurchasesUseCase, IPresentCodeRedemptionSheetUseCase presentCodeRedemptionSheetUseCase, IRestoreTransactionsUseCase restoreTransactionsUseCase, ISetPromotionalPurchaseInterceptorCallbackUseCase setPromotionalPurchaseInterceptorCallbackUseCase, ISimulateAskToBuyUseCase simulateAskToBuyUseCase, IFetchPurchasesUseCase fetchPurchasesUseCase, IPurchaseUseCase purchaseUseCase, IConfirmOrderUseCase confirmOrderUseCase, ICheckEntitlementUseCase checkEntitlementUseCase, IOnEntitlementRevokedUseCase onEntitlementRevokedUseCase, IStoreWrapper storeWrapper, IAnalyticsClient analyticsClient, IRefreshAppReceiptUseCase refreshAppReceiptUseCase) { }

	[Address(RVA = "0x18D6308", Offset = "0x18D6308", Length = "0x150")]
	[Token(Token = "0x60003BE")]
	private static bool DoesOrderContainAnyRevokedProductIds(string productId, Order order) { }

	[Address(RVA = "0x18D6460", Offset = "0x18D6460", Length = "0xA0")]
	[NullableContext(2)]
	[Token(Token = "0x60003BF")]
	public override string get_appReceipt() { }

	[Address(RVA = "0x18D5E40", Offset = "0x18D5E40", Length = "0x4C8")]
	[Token(Token = "0x60003BD")]
	private void OnEntitlementRevokedUseCaseOnOnEntitlementRevoked(string productId) { }

	[Address(RVA = "0x18D6500", Offset = "0x18D6500", Length = "0xA8")]
	[NullableContext(2)]
	[Token(Token = "0x60003C0")]
	protected virtual void RestoreTransactionsInternal(Action<Boolean, String> callback) { }

}

