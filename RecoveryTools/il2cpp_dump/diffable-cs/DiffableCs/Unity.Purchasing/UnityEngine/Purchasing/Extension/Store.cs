namespace UnityEngine.Purchasing.Extension;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200012B")]
public abstract class Store : IStore
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(2)]
	[Token(Token = "0x4000296")]
	protected IStoreProductsCallback ProductsCallback; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Nullable(2)]
	[Token(Token = "0x4000297")]
	protected IStorePurchaseFetchCallback PurchaseFetchCallback; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x4000298")]
	protected IStorePurchaseCallback PurchaseCallback; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Nullable(2)]
	[Token(Token = "0x4000299")]
	protected IStorePurchaseConfirmCallback ConfirmCallback; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Nullable(2)]
	[Token(Token = "0x400029A")]
	protected IStoreCheckEntitlementCallback EntitlementCallback; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Nullable(2)]
	[Token(Token = "0x400029B")]
	protected IStoreConnectCallback ConnectCallback; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Nullable(2)]
	[Token(Token = "0x400029C")]
	protected IOnEntitlementRevokedCallback EntitlementRevokedCallback; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400029D")]
	internal IProductCache ProductCache; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400029E")]
	internal IPurchaseCache PurchaseCache; //Field offset: 0x50

	[Address(RVA = "0x18D56CC", Offset = "0x18D56CC", Length = "0x94")]
	[Token(Token = "0x600039A")]
	protected Store() { }

	[Token(Token = "0x600039B")]
	public abstract void Connect() { }

	[Token(Token = "0x600039C")]
	public abstract void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	[Token(Token = "0x600039D")]
	public abstract void FetchPurchases() { }

	[Token(Token = "0x600039F")]
	public abstract void FinishTransaction(PendingOrder pendingOrder) { }

	[Token(Token = "0x600039E")]
	public abstract void Purchase(ICart cart) { }

	[Address(RVA = "0x18D5788", Offset = "0x18D5788", Length = "0x8")]
	[Token(Token = "0x60003A5")]
	public override void SetEntitlementCheckCallback(IStoreCheckEntitlementCallback entitlementCallback) { }

	[Address(RVA = "0x18D5790", Offset = "0x18D5790", Length = "0x8")]
	[Token(Token = "0x60003A6")]
	public override void SetOnRevokedEntitlementCallback(IOnEntitlementRevokedCallback entitlementRevokedCallback) { }

	[Address(RVA = "0x18D5780", Offset = "0x18D5780", Length = "0x8")]
	[Token(Token = "0x60003A4")]
	public override void SetProductsCallback(IStoreProductsCallback productsCallback) { }

	[Address(RVA = "0x18D5768", Offset = "0x18D5768", Length = "0x8")]
	[Token(Token = "0x60003A1")]
	public override void SetPurchaseCallback(IStorePurchaseCallback purchaseCallback) { }

	[Address(RVA = "0x18D5770", Offset = "0x18D5770", Length = "0x8")]
	[Token(Token = "0x60003A2")]
	public override void SetPurchaseConfirmCallback(IStorePurchaseConfirmCallback confirmCallback) { }

	[Address(RVA = "0x18D5760", Offset = "0x18D5760", Length = "0x8")]
	[Token(Token = "0x60003A0")]
	public override void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchPurchaseCallback) { }

	[Address(RVA = "0x18D5778", Offset = "0x18D5778", Length = "0x8")]
	[Token(Token = "0x60003A3")]
	public override void SetStoreConnectionCallback(IStoreConnectCallback storeConnectCallback) { }

}

