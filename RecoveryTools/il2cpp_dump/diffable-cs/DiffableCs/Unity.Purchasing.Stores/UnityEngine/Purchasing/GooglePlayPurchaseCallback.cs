namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000042")]
internal class GooglePlayPurchaseCallback : IGooglePurchaseCallback
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(2)]
	[Token(Token = "0x40000DA")]
	private IProductCache m_ProductCache; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Nullable(2)]
	[Token(Token = "0x40000DB")]
	private IStorePurchaseCallback m_PurchaseCallback; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x40000DC")]
	private IStorePurchaseFetchCallback m_PurchaseFetchCallback; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Nullable(2)]
	[Token(Token = "0x40000DD")]
	private IGooglePlayChangeSubscriptionCallback m_ChangeSubscriptionCallback; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000DE")]
	private readonly IGooglePurchaseConverter m_GooglePurchaseConverter; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000DF")]
	private readonly IUtil m_Util; //Field offset: 0x38

	[Address(RVA = "0x18B3A1C", Offset = "0x18B3A1C", Length = "0x2C")]
	[Preserve]
	[Token(Token = "0x60000E1")]
	internal GooglePlayPurchaseCallback(IGooglePurchaseConverter googlePurchaseConverter, IUtil util) { }

	[Address(RVA = "0x18B3FB0", Offset = "0x18B3FB0", Length = "0xB0")]
	[Token(Token = "0x60000EA")]
	public override void NotifyDeferredProrationUpgradeDowngradeSubscription(string sku) { }

	[Address(RVA = "0x18B3E1C", Offset = "0x18B3E1C", Length = "0x194")]
	[Token(Token = "0x60000E9")]
	public override void NotifyDeferredPurchase(IGooglePurchase purchase) { }

	[Address(RVA = "0x18B4060", Offset = "0x18B4060", Length = "0xB4")]
	[Token(Token = "0x60000EB")]
	public override void NotifyUpgradeDowngradeSubscription(string sku) { }

	[Address(RVA = "0x18B3B2C", Offset = "0x18B3B2C", Length = "0x20C")]
	[Token(Token = "0x60000E7")]
	private void OnOrderPurchaseSuccessful(Order order) { }

	[Address(RVA = "0x18B3D38", Offset = "0x18B3D38", Length = "0xE4")]
	[Token(Token = "0x60000E8")]
	public override void OnPurchaseFailed(PurchaseFailureDescription purchaseFailureDescription) { }

	[Address(RVA = "0x18B3A68", Offset = "0x18B3A68", Length = "0xC4")]
	[Token(Token = "0x60000E6")]
	public override void OnPurchaseSuccessful(IGooglePurchase purchase) { }

	[Address(RVA = "0x18B3A60", Offset = "0x18B3A60", Length = "0x8")]
	[Token(Token = "0x60000E5")]
	public override void SetChangeSubscriptionCallback(IGooglePlayChangeSubscriptionCallback changeSubscriptionCallback) { }

	[Address(RVA = "0x18B3A48", Offset = "0x18B3A48", Length = "0x8")]
	[Token(Token = "0x60000E2")]
	public override void SetProductCache(IProductCache productCache) { }

	[Address(RVA = "0x18B3A50", Offset = "0x18B3A50", Length = "0x8")]
	[Token(Token = "0x60000E3")]
	public override void SetPurchaseCallback(IStorePurchaseCallback purchaseCallback) { }

	[Address(RVA = "0x18B3A58", Offset = "0x18B3A58", Length = "0x8")]
	[Token(Token = "0x60000E4")]
	public override void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchCallback) { }

}

