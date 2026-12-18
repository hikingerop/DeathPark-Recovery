namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x200003F")]
public interface IPurchaseService
{

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000006")]
	public event Action<Order> OnPurchaseConfirmed
	{
		[CompilerGenerated]
		[Token(Token = "0x60000A9")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60000AA")]
		 remove { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000008")]
	public event Action<DeferredOrder> OnPurchaseDeferred
	{
		[CompilerGenerated]
		[Token(Token = "0x60000AD")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60000AE")]
		 remove { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000007")]
	public event Action<FailedOrder> OnPurchaseFailed
	{
		[CompilerGenerated]
		[Token(Token = "0x60000AB")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60000AC")]
		 remove { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000005")]
	public event Action<PendingOrder> OnPurchasePending
	{
		[CompilerGenerated]
		[Token(Token = "0x60000A7")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60000A8")]
		 remove { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000009")]
	public event Action<Orders> OnPurchasesFetched
	{
		[CompilerGenerated]
		[Token(Token = "0x60000AF")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60000B0")]
		 remove { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x1400000A")]
	public event Action<PurchasesFetchFailureDescription> OnPurchasesFetchFailed
	{
		[CompilerGenerated]
		[Token(Token = "0x60000B1")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60000B2")]
		 remove { } //Length: 0
	}

	[Nullable(2)]
	[Token(Token = "0x1700000B")]
	public IAppleStoreExtendedPurchaseService Apple
	{
		[NullableContext(2)]
		[Token(Token = "0x60000A1")]
		 get { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x60000A9")]
	public void add_OnPurchaseConfirmed(Action<Order> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000AD")]
	public void add_OnPurchaseDeferred(Action<DeferredOrder> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000AB")]
	public void add_OnPurchaseFailed(Action<FailedOrder> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000A7")]
	public void add_OnPurchasePending(Action<PendingOrder> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000AF")]
	public void add_OnPurchasesFetched(Action<Orders> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000B1")]
	public void add_OnPurchasesFetchFailed(Action<PurchasesFetchFailureDescription> value) { }

	[Token(Token = "0x60000A3")]
	public void ConfirmPurchase(PendingOrder order) { }

	[Token(Token = "0x60000A4")]
	public void FetchPurchases() { }

	[NullableContext(2)]
	[Token(Token = "0x60000A1")]
	public IAppleStoreExtendedPurchaseService get_Apple() { }

	[Token(Token = "0x60000A6")]
	public ReadOnlyObservableCollection<Order> GetPurchases() { }

	[Token(Token = "0x60000A2")]
	public void PurchaseProduct(Product product) { }

	[CompilerGenerated]
	[Token(Token = "0x60000AA")]
	public void remove_OnPurchaseConfirmed(Action<Order> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000AE")]
	public void remove_OnPurchaseDeferred(Action<DeferredOrder> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000AC")]
	public void remove_OnPurchaseFailed(Action<FailedOrder> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000A8")]
	public void remove_OnPurchasePending(Action<PendingOrder> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000B0")]
	public void remove_OnPurchasesFetched(Action<Orders> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000B2")]
	public void remove_OnPurchasesFetchFailed(Action<PurchasesFetchFailureDescription> value) { }

	[NullableContext(2)]
	[Token(Token = "0x60000A5")]
	public void RestoreTransactions(Action<Boolean, String> callback) { }

}

