namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000063")]
internal class JsonStore : InternalStore, IUnityCallback
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400013F")]
	protected ICartValidator m_CartValidator; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000140")]
	protected string m_StoreName; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Nullable(2)]
	[Token(Token = "0x4000141")]
	private INativeStore m_Store; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000142")]
	protected readonly ILogger Logger; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Nullable(2)]
	[Token(Token = "0x4000143")]
	private PurchaseFailureDescription LastPurchaseFailureDescription; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000144")]
	private StoreSpecificPurchaseErrorCode m_LastPurchaseErrorCode; //Field offset: 0x88

	[Address(RVA = "0x18B7EB4", Offset = "0x18B7EB4", Length = "0x44")]
	[Token(Token = "0x6000193")]
	internal JsonStore(ICartValidator cartValidator, ILogger logger, string storeName) { }

	[Address(RVA = "0x18BFCD0", Offset = "0x18BFCD0", Length = "0xA8")]
	[Token(Token = "0x600019C")]
	public virtual void Connect() { }

	[Address(RVA = "0x18BF310", Offset = "0x18BF310", Length = "0x278")]
	[Token(Token = "0x6000197")]
	internal List<Order> CreateOrdersFromFetchedPurchases(List<ProductDescription> productDescriptions) { }

	[Address(RVA = "0x18BF0D4", Offset = "0x18BF0D4", Length = "0xC4")]
	[Token(Token = "0x6000194")]
	public virtual void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	[Address(RVA = "0x18BF198", Offset = "0x18BF198", Length = "0xAC")]
	[Token(Token = "0x6000195")]
	public virtual void FetchPurchases() { }

	[Address(RVA = "0x18BC634", Offset = "0x18BC634", Length = "0xAC")]
	[Token(Token = "0x60001A2")]
	protected Product FindProductById(string productId) { }

	[Address(RVA = "0x18B8580", Offset = "0x18B8580", Length = "0xDC")]
	[Token(Token = "0x600019B")]
	protected override void FinishTransaction(ProductDefinition productDefinition, string transactionId) { }

	[Address(RVA = "0x18BF9E8", Offset = "0x18BF9E8", Length = "0x2E8")]
	[Token(Token = "0x600019A")]
	public virtual void FinishTransaction(PendingOrder pendingOrder) { }

	[Address(RVA = "0x18BF68C", Offset = "0x18BF68C", Length = "0x104")]
	[Token(Token = "0x60001A1")]
	protected ConfirmedOrder GenerateConfirmedOrder(string id, string receipt, string transactionID) { }

	[Address(RVA = "0x18BFEFC", Offset = "0x18BFEFC", Length = "0x104")]
	[Token(Token = "0x600019F")]
	protected DeferredOrder GenerateDeferredOrder(string id, string receipt, string transactionID) { }

	[Address(RVA = "0x18BF588", Offset = "0x18BF588", Length = "0x104")]
	[Token(Token = "0x60001A0")]
	protected PendingOrder GeneratePendingOrder(string id, string receipt, string transactionID) { }

	[Address(RVA = "0x18C0248", Offset = "0x18C0248", Length = "0xFC")]
	[Token(Token = "0x60001A5")]
	public override void OnPurchaseDeferred(string productDetails) { }

	[Address(RVA = "0x18BDD1C", Offset = "0x18BDD1C", Length = "0x104")]
	[Token(Token = "0x60001A4")]
	public void OnPurchaseFailed(PurchaseFailureDescription failure, string json = null) { }

	[Address(RVA = "0x18BB8F4", Offset = "0x18BB8F4", Length = "0x2C4")]
	[Token(Token = "0x60001A3")]
	public override void OnPurchaseFailed(string json) { }

	[Address(RVA = "0x18BF244", Offset = "0x18BF244", Length = "0xCC")]
	[Token(Token = "0x6000196")]
	public override void OnPurchasesFetched(string json) { }

	[Address(RVA = "0x18BFE20", Offset = "0x18BFE20", Length = "0xDC")]
	[Token(Token = "0x600019E")]
	public override void OnPurchaseSucceeded(string id, string receipt, string transactionID) { }

	[Address(RVA = "0x18BFD78", Offset = "0x18BFD78", Length = "0xA8")]
	[Token(Token = "0x600019D")]
	public override void OnStoreConnectionSucceeded() { }

	[Address(RVA = "0x18C0000", Offset = "0x18C0000", Length = "0x248")]
	[NullableContext(2)]
	[Token(Token = "0x60001A6")]
	private static StoreSpecificPurchaseErrorCode ParseStoreSpecificPurchaseErrorCode(string json) { }

	[Address(RVA = "0x18BF790", Offset = "0x18BF790", Length = "0x180")]
	[Token(Token = "0x6000198")]
	public virtual void Purchase(ICart cart) { }

	[Address(RVA = "0x18BF910", Offset = "0x18BF910", Length = "0xD8")]
	[Token(Token = "0x6000199")]
	protected override void Purchase(ProductDefinition productDefinition, string developerPayload) { }

	[Address(RVA = "0x18BF0CC", Offset = "0x18BF0CC", Length = "0x8")]
	[Token(Token = "0x6000192")]
	public void SetNativeStore(INativeStore native) { }

}

