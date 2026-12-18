namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x20000B1")]
public class StoreController : IStoreService, IProductService, IPurchaseService
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(1)]
	[Token(Token = "0x400011F")]
	private IStoreService m_StoreService; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Nullable(1)]
	[Token(Token = "0x4000120")]
	private IProductService m_ProductService; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Nullable(1)]
	[Token(Token = "0x4000121")]
	private IPurchaseService m_PurchaseService; //Field offset: 0x20

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x14000029")]
	public override event Action<List`1<Product>> OnProductsFetched
	{
		[Address(RVA = "0x18924B8", Offset = "0x18924B8", Length = "0xAC")]
		[Token(Token = "0x6000235")]
		 add { } //Length: 172
		[Address(RVA = "0x1892564", Offset = "0x1892564", Length = "0xAC")]
		[Token(Token = "0x6000236")]
		 remove { } //Length: 172
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x1400002A")]
	public override event Action<ProductFetchFailed> OnProductsFetchFailed
	{
		[Address(RVA = "0x1892610", Offset = "0x1892610", Length = "0xAC")]
		[Token(Token = "0x6000237")]
		 add { } //Length: 172
		[Address(RVA = "0x18926BC", Offset = "0x18926BC", Length = "0xAC")]
		[Token(Token = "0x6000238")]
		 remove { } //Length: 172
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000024")]
	public override event Action<Order> OnPurchaseConfirmed
	{
		[Address(RVA = "0x1891E00", Offset = "0x1891E00", Length = "0xAC")]
		[Token(Token = "0x600022B")]
		 add { } //Length: 172
		[Address(RVA = "0x1891EAC", Offset = "0x1891EAC", Length = "0xAC")]
		[Token(Token = "0x600022C")]
		 remove { } //Length: 172
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000026")]
	public override event Action<DeferredOrder> OnPurchaseDeferred
	{
		[Address(RVA = "0x18920B0", Offset = "0x18920B0", Length = "0xAC")]
		[Token(Token = "0x600022F")]
		 add { } //Length: 172
		[Address(RVA = "0x189215C", Offset = "0x189215C", Length = "0xAC")]
		[Token(Token = "0x6000230")]
		 remove { } //Length: 172
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000025")]
	public override event Action<FailedOrder> OnPurchaseFailed
	{
		[Address(RVA = "0x1891F58", Offset = "0x1891F58", Length = "0xAC")]
		[Token(Token = "0x600022D")]
		 add { } //Length: 172
		[Address(RVA = "0x1892004", Offset = "0x1892004", Length = "0xAC")]
		[Token(Token = "0x600022E")]
		 remove { } //Length: 172
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000023")]
	public override event Action<PendingOrder> OnPurchasePending
	{
		[Address(RVA = "0x1891CA8", Offset = "0x1891CA8", Length = "0xAC")]
		[Token(Token = "0x6000229")]
		 add { } //Length: 172
		[Address(RVA = "0x1891D54", Offset = "0x1891D54", Length = "0xAC")]
		[Token(Token = "0x600022A")]
		 remove { } //Length: 172
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000027")]
	public override event Action<Orders> OnPurchasesFetched
	{
		[Address(RVA = "0x1892208", Offset = "0x1892208", Length = "0xAC")]
		[Token(Token = "0x6000231")]
		 add { } //Length: 172
		[Address(RVA = "0x18922B4", Offset = "0x18922B4", Length = "0xAC")]
		[Token(Token = "0x6000232")]
		 remove { } //Length: 172
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000028")]
	public override event Action<PurchasesFetchFailureDescription> OnPurchasesFetchFailed
	{
		[Address(RVA = "0x1892360", Offset = "0x1892360", Length = "0xAC")]
		[Token(Token = "0x6000233")]
		 add { } //Length: 172
		[Address(RVA = "0x189240C", Offset = "0x189240C", Length = "0xAC")]
		[Token(Token = "0x6000234")]
		 remove { } //Length: 172
	}

	[Token(Token = "0x14000022")]
	public override event Action OnStoreConnected
	{
		[Address(RVA = "0x1891B50", Offset = "0x1891B50", Length = "0xAC")]
		[Token(Token = "0x6000227")]
		 add { } //Length: 172
		[Address(RVA = "0x1891BFC", Offset = "0x1891BFC", Length = "0xAC")]
		[Token(Token = "0x6000228")]
		 remove { } //Length: 172
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000021")]
	public override event Action<StoreConnectionFailureDescription> OnStoreDisconnected
	{
		[Address(RVA = "0x18919F8", Offset = "0x18919F8", Length = "0xAC")]
		[Token(Token = "0x6000225")]
		 add { } //Length: 172
		[Address(RVA = "0x1891AA4", Offset = "0x1891AA4", Length = "0xAC")]
		[Token(Token = "0x6000226")]
		 remove { } //Length: 172
	}

	[Token(Token = "0x1700004B")]
	private override IAppleStoreExtendedPurchaseService UnityEngine.Purchasing.IPurchaseService.Apple
	{
		[Address(RVA = "0x1891958", Offset = "0x1891958", Length = "0xA0")]
		[Token(Token = "0x6000224")]
		private get { } //Length: 160
	}

	[Address(RVA = "0x18918E8", Offset = "0x18918E8", Length = "0x70")]
	[Token(Token = "0x6000223")]
	public StoreController(string storeName = null) { }

	[Address(RVA = "0x18924B8", Offset = "0x18924B8", Length = "0xAC")]
	[Token(Token = "0x6000235")]
	public override void add_OnProductsFetched(Action<List`1<Product>> value) { }

	[Address(RVA = "0x1892610", Offset = "0x1892610", Length = "0xAC")]
	[Token(Token = "0x6000237")]
	public override void add_OnProductsFetchFailed(Action<ProductFetchFailed> value) { }

	[Address(RVA = "0x1891E00", Offset = "0x1891E00", Length = "0xAC")]
	[Token(Token = "0x600022B")]
	public override void add_OnPurchaseConfirmed(Action<Order> value) { }

	[Address(RVA = "0x18920B0", Offset = "0x18920B0", Length = "0xAC")]
	[Token(Token = "0x600022F")]
	public override void add_OnPurchaseDeferred(Action<DeferredOrder> value) { }

	[Address(RVA = "0x1891F58", Offset = "0x1891F58", Length = "0xAC")]
	[Token(Token = "0x600022D")]
	public override void add_OnPurchaseFailed(Action<FailedOrder> value) { }

	[Address(RVA = "0x1891CA8", Offset = "0x1891CA8", Length = "0xAC")]
	[Token(Token = "0x6000229")]
	public override void add_OnPurchasePending(Action<PendingOrder> value) { }

	[Address(RVA = "0x1892208", Offset = "0x1892208", Length = "0xAC")]
	[Token(Token = "0x6000231")]
	public override void add_OnPurchasesFetched(Action<Orders> value) { }

	[Address(RVA = "0x1892360", Offset = "0x1892360", Length = "0xAC")]
	[Token(Token = "0x6000233")]
	public override void add_OnPurchasesFetchFailed(Action<PurchasesFetchFailureDescription> value) { }

	[Address(RVA = "0x1891B50", Offset = "0x1891B50", Length = "0xAC")]
	[Token(Token = "0x6000227")]
	public override void add_OnStoreConnected(Action value) { }

	[Address(RVA = "0x18919F8", Offset = "0x18919F8", Length = "0xAC")]
	[Token(Token = "0x6000225")]
	public override void add_OnStoreDisconnected(Action<StoreConnectionFailureDescription> value) { }

	[Address(RVA = "0x1892A10", Offset = "0x1892A10", Length = "0xAC")]
	[NullableContext(1)]
	[Token(Token = "0x600023D")]
	public override void ConfirmPurchase(PendingOrder order) { }

	[Address(RVA = "0x1892768", Offset = "0x1892768", Length = "0xA0")]
	[NullableContext(1)]
	[Token(Token = "0x6000239")]
	public override Task Connect() { }

	[Address(RVA = "0x1892808", Offset = "0x1892808", Length = "0xB8")]
	[NullableContext(1)]
	[Token(Token = "0x600023A")]
	public override void FetchProducts(List<ProductDefinition> productDefinitions, IRetryPolicy retryPolicy = null) { }

	[Address(RVA = "0x1892ABC", Offset = "0x1892ABC", Length = "0xA4")]
	[Token(Token = "0x600023E")]
	public override void FetchPurchases() { }

	[Address(RVA = "0x18928C0", Offset = "0x18928C0", Length = "0xA4")]
	[NullableContext(1)]
	[Token(Token = "0x600023B")]
	public override ReadOnlyObservableCollection<Product> GetProducts() { }

	[Address(RVA = "0x1892C0C", Offset = "0x1892C0C", Length = "0xA4")]
	[NullableContext(1)]
	[Token(Token = "0x6000240")]
	public override ReadOnlyObservableCollection<Order> GetPurchases() { }

	[Address(RVA = "0x1892964", Offset = "0x1892964", Length = "0xAC")]
	[NullableContext(1)]
	[Token(Token = "0x600023C")]
	public override void PurchaseProduct(Product product) { }

	[Address(RVA = "0x1892564", Offset = "0x1892564", Length = "0xAC")]
	[Token(Token = "0x6000236")]
	public override void remove_OnProductsFetched(Action<List`1<Product>> value) { }

	[Address(RVA = "0x18926BC", Offset = "0x18926BC", Length = "0xAC")]
	[Token(Token = "0x6000238")]
	public override void remove_OnProductsFetchFailed(Action<ProductFetchFailed> value) { }

	[Address(RVA = "0x1891EAC", Offset = "0x1891EAC", Length = "0xAC")]
	[Token(Token = "0x600022C")]
	public override void remove_OnPurchaseConfirmed(Action<Order> value) { }

	[Address(RVA = "0x189215C", Offset = "0x189215C", Length = "0xAC")]
	[Token(Token = "0x6000230")]
	public override void remove_OnPurchaseDeferred(Action<DeferredOrder> value) { }

	[Address(RVA = "0x1892004", Offset = "0x1892004", Length = "0xAC")]
	[Token(Token = "0x600022E")]
	public override void remove_OnPurchaseFailed(Action<FailedOrder> value) { }

	[Address(RVA = "0x1891D54", Offset = "0x1891D54", Length = "0xAC")]
	[Token(Token = "0x600022A")]
	public override void remove_OnPurchasePending(Action<PendingOrder> value) { }

	[Address(RVA = "0x18922B4", Offset = "0x18922B4", Length = "0xAC")]
	[Token(Token = "0x6000232")]
	public override void remove_OnPurchasesFetched(Action<Orders> value) { }

	[Address(RVA = "0x189240C", Offset = "0x189240C", Length = "0xAC")]
	[Token(Token = "0x6000234")]
	public override void remove_OnPurchasesFetchFailed(Action<PurchasesFetchFailureDescription> value) { }

	[Address(RVA = "0x1891BFC", Offset = "0x1891BFC", Length = "0xAC")]
	[Token(Token = "0x6000228")]
	public override void remove_OnStoreConnected(Action value) { }

	[Address(RVA = "0x1891AA4", Offset = "0x1891AA4", Length = "0xAC")]
	[Token(Token = "0x6000226")]
	public override void remove_OnStoreDisconnected(Action<StoreConnectionFailureDescription> value) { }

	[Address(RVA = "0x1892B60", Offset = "0x1892B60", Length = "0xAC")]
	[Token(Token = "0x600023F")]
	public override void RestoreTransactions(Action<Boolean, String> callback) { }

	[Address(RVA = "0x1891958", Offset = "0x1891958", Length = "0xA0")]
	[Token(Token = "0x6000224")]
	private override IAppleStoreExtendedPurchaseService UnityEngine.Purchasing.IPurchaseService.get_Apple() { }

}

