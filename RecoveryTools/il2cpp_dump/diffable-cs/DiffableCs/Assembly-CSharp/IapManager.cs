//Type is in global namespace

[Token(Token = "0x20001BE")]
public class IapManager : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20001C1")]
	private sealed class <>c
	{
		[Token(Token = "0x400071D")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400071E")]
		public static Func<Product, ProductDefinition> <>9__14_0; //Field offset: 0x8
		[Token(Token = "0x400071F")]
		public static Func<Product, String> <>9__15_0; //Field offset: 0x10
		[Token(Token = "0x4000720")]
		public static OnSuccessPurchase <>9__28_0; //Field offset: 0x18
		[Token(Token = "0x4000721")]
		public static OnSuccessPurchase <>9__28_1; //Field offset: 0x20
		[Token(Token = "0x4000722")]
		public static OnFailedPurchase <>9__28_2; //Field offset: 0x28

		[Address(RVA = "0xE62920", Offset = "0xE62920", Length = "0x5C")]
		[Token(Token = "0x60008C7")]
		private static <>c() { }

		[Address(RVA = "0xE6297C", Offset = "0xE6297C", Length = "0x8")]
		[Token(Token = "0x60008C8")]
		public <>c() { }

		[Address(RVA = "0xE62A9C", Offset = "0xE62A9C", Length = "0x4")]
		[Token(Token = "0x60008CB")]
		internal void <.ctor>b__28_0(Product <p0>) { }

		[Address(RVA = "0xE62AA0", Offset = "0xE62AA0", Length = "0x4")]
		[Token(Token = "0x60008CC")]
		internal void <.ctor>b__28_1(Product <p0>) { }

		[Address(RVA = "0xE62AA4", Offset = "0xE62AA4", Length = "0x4")]
		[Token(Token = "0x60008CD")]
		internal void <.ctor>b__28_2() { }

		[Address(RVA = "0xE62A3C", Offset = "0xE62A3C", Length = "0x60")]
		[Token(Token = "0x60008CA")]
		internal string <InitializeRuStoreBilling>b__15_0(Product p) { }

		[Address(RVA = "0xE62984", Offset = "0xE62984", Length = "0xB8")]
		[Token(Token = "0x60008C9")]
		internal ProductDefinition <InitializeUnityBilling>b__14_0(Product p) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001C2")]
	private struct <BuyProduct>d__21 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000723")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000724")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000725")]
		public Product product; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000726")]
		public IapManager <>4__this; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000727")]
		private TaskAwaiter<IPurchase> <>u__1; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000728")]
		private TaskAwaiter<PendingOrder> <>u__2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000729")]
		private TaskAwaiter <>u__3; //Field offset: 0x48

		[Address(RVA = "0xE62AA8", Offset = "0xE62AA8", Length = "0x8C4")]
		[Token(Token = "0x60008CE")]
		private override void MoveNext() { }

		[Address(RVA = "0xE6336C", Offset = "0xE6336C", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x60008CF")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001C3")]
	private struct <Initialize>d__13 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400072A")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400072B")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400072C")]
		public IapManager <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400072D")]
		private TaskAwaiter <>u__1; //Field offset: 0x30

		[Address(RVA = "0xE63378", Offset = "0xE63378", Length = "0x3EC")]
		[Token(Token = "0x60008D0")]
		private override void MoveNext() { }

		[Address(RVA = "0xE63764", Offset = "0xE63764", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x60008D1")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001C4")]
	private struct <InitializeRuStoreBilling>d__15 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400072E")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400072F")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000730")]
		private TaskAwaiter <>u__1; //Field offset: 0x20

		[Address(RVA = "0xE63770", Offset = "0xE63770", Length = "0x3F8")]
		[Token(Token = "0x60008D2")]
		private override void MoveNext() { }

		[Address(RVA = "0xE63B68", Offset = "0xE63B68", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x60008D3")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001C5")]
	private struct <InitializeUnityBilling>d__14 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000731")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000732")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000733")]
		public IapManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000734")]
		private TaskAwaiter <>u__1; //Field offset: 0x28

		[Address(RVA = "0xE63BD0", Offset = "0xE63BD0", Length = "0x488")]
		[Token(Token = "0x60008D4")]
		private override void MoveNext() { }

		[Address(RVA = "0xE64058", Offset = "0xE64058", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x60008D5")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001C6")]
	private struct <OnUnityPendingOrder>d__22 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000735")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000736")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000737")]
		public PendingOrder order; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000738")]
		public IapManager <>4__this; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000739")]
		private Nullable<Product> <product>5__2; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400073A")]
		private TaskAwaiter <>u__1; //Field offset: 0x40

		[Address(RVA = "0xE640C0", Offset = "0xE640C0", Length = "0x6CC")]
		[Token(Token = "0x60008D6")]
		private override void MoveNext() { }

		[Address(RVA = "0xE6478C", Offset = "0xE6478C", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x60008D7")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001C7")]
	private struct <RestorePurchases>d__26 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400073B")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400073C")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400073D")]
		private TaskAwaiter <>u__1; //Field offset: 0x28

		[Address(RVA = "0xE64798", Offset = "0xE64798", Length = "0x364")]
		[Token(Token = "0x60008D8")]
		private override void MoveNext() { }

		[Address(RVA = "0xE64AFC", Offset = "0xE64AFC", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x60008D9")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x20001C0")]
	internal sealed class OnFailedPurchase : MulticastDelegate
	{

		[Address(RVA = "0xE626F8", Offset = "0xE626F8", Length = "0x88")]
		[Token(Token = "0x60008C3")]
		public OnFailedPurchase(object object, IntPtr method) { }

		[Address(RVA = "0xE628F8", Offset = "0xE628F8", Length = "0x1C")]
		[Token(Token = "0x60008C5")]
		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		[Address(RVA = "0xE62914", Offset = "0xE62914", Length = "0xC")]
		[Token(Token = "0x60008C6")]
		public override void EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0xE628E4", Offset = "0xE628E4", Length = "0x14")]
		[Token(Token = "0x60008C4")]
		public override void Invoke() { }

	}

	[Token(Token = "0x20001BF")]
	internal sealed class OnSuccessPurchase : MulticastDelegate
	{

		[Address(RVA = "0xE6266C", Offset = "0xE6266C", Length = "0x8C")]
		[Token(Token = "0x60008BF")]
		public OnSuccessPurchase(object object, IntPtr method) { }

		[Address(RVA = "0xE62854", Offset = "0xE62854", Length = "0x84")]
		[Token(Token = "0x60008C1")]
		public override IAsyncResult BeginInvoke(Product product, AsyncCallback callback, object object) { }

		[Address(RVA = "0xE628D8", Offset = "0xE628D8", Length = "0xC")]
		[Token(Token = "0x60008C2")]
		public override void EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0xE62840", Offset = "0xE62840", Length = "0x14")]
		[Token(Token = "0x60008C0")]
		public override void Invoke(Product product) { }

	}

	[Token(Token = "0x4000718")]
	private static readonly Logger Logger; //Field offset: 0x0
	[CompilerGenerated]
	[Token(Token = "0x400071C")]
	private static bool <IsPurchaseInProgress>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000719")]
	private OnSuccessPurchase OnPurchaseConsumable; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400071A")]
	private OnSuccessPurchase OnPurchaseNonConsumable; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400071B")]
	private OnFailedPurchase PurchaseFailed; //Field offset: 0x30

	[Token(Token = "0x14000004")]
	public event OnSuccessPurchase OnPurchaseConsumable
	{
		[Address(RVA = "0xE6154C", Offset = "0xE6154C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60008A9")]
		 add { } //Length: 156
		[Address(RVA = "0xE615E8", Offset = "0xE615E8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60008AA")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000005")]
	public event OnSuccessPurchase OnPurchaseNonConsumable
	{
		[Address(RVA = "0xE61684", Offset = "0xE61684", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60008AB")]
		 add { } //Length: 156
		[Address(RVA = "0xE61720", Offset = "0xE61720", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60008AC")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000006")]
	public event OnFailedPurchase PurchaseFailed
	{
		[Address(RVA = "0xE617BC", Offset = "0xE617BC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60008AD")]
		 add { } //Length: 156
		[Address(RVA = "0xE61858", Offset = "0xE61858", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60008AE")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1700016E")]
	public private static bool IsPurchaseInProgress
	{
		[Address(RVA = "0xE61BD8", Offset = "0xE61BD8", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x60008B4")]
		 get { } //Length: 88
		[Address(RVA = "0xE61C30", Offset = "0xE61C30", Length = "0x60")]
		[CompilerGenerated]
		[Token(Token = "0x60008B5")]
		private set { } //Length: 96
	}

	[Address(RVA = "0xE62780", Offset = "0xE62780", Length = "0xC0")]
	[Token(Token = "0x60008BE")]
	private static IapManager() { }

	[Address(RVA = "0xE62490", Offset = "0xE62490", Length = "0x1DC")]
	[Token(Token = "0x60008BD")]
	public IapManager() { }

	[Address(RVA = "0xE6154C", Offset = "0xE6154C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60008A9")]
	public void add_OnPurchaseConsumable(OnSuccessPurchase value) { }

	[Address(RVA = "0xE61684", Offset = "0xE61684", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60008AB")]
	public void add_OnPurchaseNonConsumable(OnSuccessPurchase value) { }

	[Address(RVA = "0xE617BC", Offset = "0xE617BC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60008AD")]
	public void add_PurchaseFailed(OnFailedPurchase value) { }

	[Address(RVA = "0xE61C90", Offset = "0xE61C90", Length = "0xA0")]
	[AsyncStateMachine(typeof(<BuyProduct>d__21))]
	[Token(Token = "0x60008B6")]
	public void BuyProduct(Product product) { }

	[Address(RVA = "0xE620C4", Offset = "0xE620C4", Length = "0xD8")]
	[Token(Token = "0x60008BA")]
	public bool CheckBuyState(Product product) { }

	[Address(RVA = "0xE61BD8", Offset = "0xE61BD8", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x60008B4")]
	public static bool get_IsPurchaseInProgress() { }

	[Address(RVA = "0xE61EA4", Offset = "0xE61EA4", Length = "0x220")]
	[Token(Token = "0x60008B9")]
	public decimal GetProductDecimalPriceFromStore(string productId) { }

	[Address(RVA = "0xE61DCC", Offset = "0xE61DCC", Length = "0xD8")]
	[Token(Token = "0x60008B8")]
	public string GetProductPriceFromStore(string productId) { }

	[Address(RVA = "0xE618F8", Offset = "0xE618F8", Length = "0x90")]
	[AsyncStateMachine(typeof(<Initialize>d__13))]
	[Token(Token = "0x60008B0")]
	private void Initialize() { }

	[Address(RVA = "0xE61A44", Offset = "0xE61A44", Length = "0xB8")]
	[AsyncStateMachine(typeof(<InitializeRuStoreBilling>d__15))]
	[Token(Token = "0x60008B2")]
	private Task InitializeRuStoreBilling() { }

	[Address(RVA = "0xE61988", Offset = "0xE61988", Length = "0xBC")]
	[AsyncStateMachine(typeof(<InitializeUnityBilling>d__14))]
	[Token(Token = "0x60008B1")]
	private Task InitializeUnityBilling() { }

	[Address(RVA = "0xE62220", Offset = "0xE62220", Length = "0x270")]
	[Token(Token = "0x60008BC")]
	private void OnPurchaseSuccess(Product product) { }

	[Address(RVA = "0xE61D30", Offset = "0xE61D30", Length = "0x9C")]
	[AsyncStateMachine(typeof(<OnUnityPendingOrder>d__22))]
	[Token(Token = "0x60008B7")]
	private void OnUnityPendingOrder(PendingOrder order) { }

	[Address(RVA = "0xE615E8", Offset = "0xE615E8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60008AA")]
	public void remove_OnPurchaseConsumable(OnSuccessPurchase value) { }

	[Address(RVA = "0xE61720", Offset = "0xE61720", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60008AC")]
	public void remove_OnPurchaseNonConsumable(OnSuccessPurchase value) { }

	[Address(RVA = "0xE61858", Offset = "0xE61858", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60008AE")]
	public void remove_PurchaseFailed(OnFailedPurchase value) { }

	[Address(RVA = "0xE6219C", Offset = "0xE6219C", Length = "0x84")]
	[AsyncStateMachine(typeof(<RestorePurchases>d__26))]
	[Token(Token = "0x60008BB")]
	public void RestorePurchases() { }

	[Address(RVA = "0xE61C30", Offset = "0xE61C30", Length = "0x60")]
	[CompilerGenerated]
	[Token(Token = "0x60008B5")]
	private static void set_IsPurchaseInProgress(bool value) { }

	[Address(RVA = "0xE618F4", Offset = "0xE618F4", Length = "0x4")]
	[Token(Token = "0x60008AF")]
	private void Start() { }

	[Address(RVA = "0xE61AFC", Offset = "0xE61AFC", Length = "0xDC")]
	[Token(Token = "0x60008B3")]
	private static bool UseRuStore(string productId) { }

}

