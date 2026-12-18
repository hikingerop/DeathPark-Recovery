namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000043")]
internal class GooglePlayStore : InternalStore, IGooglePlayStore, IStore
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000E0")]
	private readonly IGooglePlayStoreConnectionService m_ConnectionService; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000E1")]
	private readonly IGooglePlayStoreFetchProductsService m_FetchProductsService; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000E2")]
	private readonly IGooglePlayStorePurchaseService m_StorePurchaseService; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000E3")]
	private readonly IGooglePlayStoreFetchPurchasesService m_PlayStoreFetchPurchasesService; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40000E4")]
	private readonly IGooglePlayStoreCheckEntitlementService m_CheckEntitlementsService; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40000E5")]
	private readonly IGooglePlayStoreFinishTransactionService m_FinishTransactionService; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40000E6")]
	private readonly IGooglePlayStoreChangeSubscriptionService m_ChangeSubscriptionService; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40000E7")]
	private readonly IGooglePurchaseCallback m_GooglePurchaseCallback; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40000E8")]
	private readonly ICartValidator m_CartValidator; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40000E9")]
	internal IBillingClient m_BillingClient; //Field offset: 0xA8

	[Address(RVA = "0x18B4114", Offset = "0x18B4114", Length = "0x78")]
	[Preserve]
	[Token(Token = "0x60000EC")]
	internal GooglePlayStore(IGooglePlayStoreFetchProductsService fetchProductsService, IGooglePlayStorePurchaseService storePurchaseService, IGooglePlayStoreFetchPurchasesService playStoreFetchPurchasesService, IGooglePlayStoreFinishTransactionService transactionService, IGooglePlayStoreChangeSubscriptionService changeSubscriptionService, IGooglePlayStoreCheckEntitlementService checkEntitlementsService, IGooglePurchaseCallback googlePurchaseCallback, ICartValidator cartValidator, IGooglePlayStoreConnectionService connectionService, IBillingClient billingClient) { }

	[Address(RVA = "0x18B470C", Offset = "0x18B470C", Length = "0xA0")]
	[Token(Token = "0x60000F2")]
	public virtual void Connect() { }

	[Address(RVA = "0x18B418C", Offset = "0x18B418C", Length = "0xA8")]
	[Token(Token = "0x60000ED")]
	public virtual void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	[Address(RVA = "0x18B4234", Offset = "0x18B4234", Length = "0x4")]
	[Token(Token = "0x60000EE")]
	public virtual void FetchPurchases() { }

	[Address(RVA = "0x18B4238", Offset = "0x18B4238", Length = "0xA4")]
	[Token(Token = "0x60000EF")]
	private void FetchPurchasesInternal() { }

	[Address(RVA = "0x18B44AC", Offset = "0x18B44AC", Length = "0x260")]
	[Token(Token = "0x60000F1")]
	public virtual void FinishTransaction(PendingOrder pendingOrder) { }

	[Address(RVA = "0x18B42DC", Offset = "0x18B42DC", Length = "0x1D0")]
	[Token(Token = "0x60000F0")]
	public virtual void Purchase(ICart cart) { }

	[Address(RVA = "0x18B497C", Offset = "0x18B497C", Length = "0xAC")]
	[Token(Token = "0x60000F5")]
	public override void SetChangeSubscriptionCallback(IGooglePlayChangeSubscriptionCallback changeSubscriptionCallback) { }

	[Address(RVA = "0x18B4B80", Offset = "0x18B4B80", Length = "0xA8")]
	[Token(Token = "0x60000F8")]
	public virtual void SetEntitlementCheckCallback(IStoreCheckEntitlementCallback entitlementCallback) { }

	[Address(RVA = "0x18B4AD4", Offset = "0x18B4AD4", Length = "0xAC")]
	[Token(Token = "0x60000F7")]
	public virtual void SetProductsCallback(IStoreProductsCallback productsCallback) { }

	[Address(RVA = "0x18B48D4", Offset = "0x18B48D4", Length = "0xA8")]
	[Token(Token = "0x60000F4")]
	public virtual void SetPurchaseCallback(IStorePurchaseCallback purchaseCallback) { }

	[Address(RVA = "0x18B4A28", Offset = "0x18B4A28", Length = "0xAC")]
	[Token(Token = "0x60000F6")]
	public virtual void SetPurchaseConfirmCallback(IStorePurchaseConfirmCallback confirmCallback) { }

	[Address(RVA = "0x18B47AC", Offset = "0x18B47AC", Length = "0x128")]
	[Token(Token = "0x60000F3")]
	public virtual void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchPurchaseCallback) { }

	[Address(RVA = "0x18B4C28", Offset = "0x18B4C28", Length = "0xAC")]
	[Token(Token = "0x60000F9")]
	public virtual void SetStoreConnectionCallback(IStoreConnectCallback storeConnectCallback) { }

}

