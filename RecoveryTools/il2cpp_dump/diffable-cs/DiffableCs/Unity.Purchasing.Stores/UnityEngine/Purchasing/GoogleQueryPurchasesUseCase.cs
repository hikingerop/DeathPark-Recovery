namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000019")]
internal class GoogleQueryPurchasesUseCase : IGoogleQueryPurchasesUseCase
{
	[CompilerGenerated]
	[Token(Token = "0x200001A")]
	private sealed class <>c
	{
		[Nullable(0)]
		[Token(Token = "0x4000054")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[Token(Token = "0x4000055")]
		public static Func<IEnumerable`1<IGooglePurchase>, IEnumerable`1<IGooglePurchase>> <>9__5_0; //Field offset: 0x8

		[Address(RVA = "0x18AC378", Offset = "0x18AC378", Length = "0x5C")]
		[Token(Token = "0x6000066")]
		private static <>c() { }

		[Address(RVA = "0x18AC3D4", Offset = "0x18AC3D4", Length = "0x8")]
		[Token(Token = "0x6000067")]
		public <>c() { }

		[Address(RVA = "0x18AC3DC", Offset = "0x18AC3DC", Length = "0x8")]
		[NullableContext(0)]
		[Token(Token = "0x6000068")]
		internal IEnumerable<IGooglePurchase> <QueryPurchases>b__5_0(IEnumerable<IGooglePurchase> result) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200001B")]
	private sealed class <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000056")]
		public string purchaseToken; //Field offset: 0x10

		[Address(RVA = "0x18AC3E4", Offset = "0x18AC3E4", Length = "0x8")]
		[Token(Token = "0x6000069")]
		public <>c__DisplayClass10_0() { }

		[Address(RVA = "0x18AC3EC", Offset = "0x18AC3EC", Length = "0xB0")]
		[NullableContext(0)]
		[Token(Token = "0x600006A")]
		internal bool <GetPurchaseByToken>b__0(IGooglePurchase purchase) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200001C")]
	private sealed class <>c__DisplayClass7_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1})]
		[Token(Token = "0x4000057")]
		public TaskCompletionSource<List`1<AndroidJavaObject>> taskCompletion; //Field offset: 0x10

		[Address(RVA = "0x18ABCA4", Offset = "0x18ABCA4", Length = "0x8")]
		[Token(Token = "0x600006B")]
		public <>c__DisplayClass7_0() { }

		[Address(RVA = "0x18AC49C", Offset = "0x18AC49C", Length = "0x624")]
		[NullableContext(0)]
		[Token(Token = "0x600006C")]
		internal void <GetRawPurchasesFromBillingClient>b__0(IGoogleBillingResult billingResult, IEnumerable<AndroidJavaObject> purchases) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200001D")]
	private struct <GetPurchaseByToken>d__10 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000058")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Nullable(0)]
		[Token(Token = "0x4000059")]
		public AsyncTaskMethodBuilder<IGooglePurchase> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x400005A")]
		public string purchaseToken; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x400005B")]
		public GoogleQueryPurchasesUseCase <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(0)]
		[Token(Token = "0x400005C")]
		private <>c__DisplayClass10_0 <>8__1; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x400005D")]
		private TaskAwaiter<List`1<IGooglePurchase>> <>u__1; //Field offset: 0x38

		[Address(RVA = "0x18ACAC0", Offset = "0x18ACAC0", Length = "0x348")]
		[Token(Token = "0x600006D")]
		private override void MoveNext() { }

		[Address(RVA = "0x18ACE08", Offset = "0x18ACE08", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x600006E")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200001E")]
	private struct <PreFetchMissingProductDetails>d__8 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005E")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400005F")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x4000060")]
		public IEnumerable<AndroidJavaObject> purchases; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x4000061")]
		public GoogleQueryPurchasesUseCase <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000062")]
		private TaskAwaiter <>u__1; //Field offset: 0x30

		[Address(RVA = "0x18ACE84", Offset = "0x18ACE84", Length = "0x450")]
		[Token(Token = "0x600006F")]
		private override void MoveNext() { }

		[Address(RVA = "0x18AD2D4", Offset = "0x18AD2D4", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6000070")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200001F")]
	private struct <QueryPurchases>d__5 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000063")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		[Token(Token = "0x4000064")]
		public AsyncTaskMethodBuilder<List`1<IGooglePurchase>> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x4000065")]
		public GoogleQueryPurchasesUseCase <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x4000066")]
		private TaskAwaiter<IEnumerable`1<IGooglePurchase>[]> <>u__1; //Field offset: 0x28

		[Address(RVA = "0x18AD33C", Offset = "0x18AD33C", Length = "0x468")]
		[Token(Token = "0x6000071")]
		private override void MoveNext() { }

		[Address(RVA = "0x18AD7A4", Offset = "0x18AD7A4", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000072")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000020")]
	private struct <QueryPurchasesWithSkuType>d__6 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000067")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		[Token(Token = "0x4000068")]
		public AsyncTaskMethodBuilder<IEnumerable`1<IGooglePurchase>> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x4000069")]
		public GoogleQueryPurchasesUseCase <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x400006A")]
		public string skuType; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x400006B")]
		private List<AndroidJavaObject> <purchaseList>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1})]
		[Token(Token = "0x400006C")]
		private TaskAwaiter<List`1<AndroidJavaObject>> <>u__1; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400006D")]
		private TaskAwaiter <>u__2; //Field offset: 0x40

		[Address(RVA = "0x18AD820", Offset = "0x18AD820", Length = "0x58C")]
		[Token(Token = "0x6000073")]
		private override void MoveNext() { }

		[Address(RVA = "0x18ADDAC", Offset = "0x18ADDAC", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000074")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000050")]
	private readonly IBillingClient m_BillingClient; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000051")]
	private readonly IGooglePurchaseBuilder m_PurchaseBuilder; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000052")]
	private readonly IQueryProductDetailsService m_QueryProductDetailsService; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000053")]
	private readonly IGoogleCachedQueryProductDetailsService m_CachedQueryProductDetailsService; //Field offset: 0x28

	[Address(RVA = "0x18AB8F4", Offset = "0x18AB8F4", Length = "0x40")]
	[Preserve]
	[Token(Token = "0x600005D")]
	internal GoogleQueryPurchasesUseCase(IBillingClient billingClient, IGooglePurchaseBuilder purchaseBuilder, IQueryProductDetailsService queryProductDetailsService, IGoogleCachedQueryProductDetailsService cachedQueryProductDetailsService) { }

	[Address(RVA = "0x18AC2C0", Offset = "0x18AC2C0", Length = "0xB8")]
	[CompilerGenerated]
	[NullableContext(0)]
	[Token(Token = "0x6000065")]
	private bool <PreFetchMissingProductDetails>b__8_0(string sku) { }

	[Address(RVA = "0x18AC124", Offset = "0x18AC124", Length = "0xF4")]
	[AsyncStateMachine(typeof(<GetPurchaseByToken>d__10))]
	[NullableContext(2)]
	[Token(Token = "0x6000063")]
	public override Task<IGooglePurchase> GetPurchaseByToken(string purchaseToken) { }

	[Address(RVA = "0x18ABB18", Offset = "0x18ABB18", Length = "0x18C")]
	[Token(Token = "0x6000060")]
	private Task<List`1<AndroidJavaObject>> GetRawPurchasesFromBillingClient(string skuType) { }

	[Address(RVA = "0x18ABD7C", Offset = "0x18ABD7C", Length = "0x3A8")]
	[Token(Token = "0x6000062")]
	private static IEnumerable<String> GetSkusFromPurchase(AndroidJavaObject purchase) { }

	[Address(RVA = "0x18AC218", Offset = "0x18AC218", Length = "0xA8")]
	[Token(Token = "0x6000064")]
	private static bool IsResultOk(IGoogleBillingResult result) { }

	[Address(RVA = "0x18ABCAC", Offset = "0x18ABCAC", Length = "0xD0")]
	[AsyncStateMachine(typeof(<PreFetchMissingProductDetails>d__8))]
	[Token(Token = "0x6000061")]
	private Task PreFetchMissingProductDetails(IEnumerable<AndroidJavaObject> purchases) { }

	[Address(RVA = "0x18AB934", Offset = "0x18AB934", Length = "0xEC")]
	[AsyncStateMachine(typeof(<QueryPurchases>d__5))]
	[Token(Token = "0x600005E")]
	public override Task<List`1<IGooglePurchase>> QueryPurchases() { }

	[Address(RVA = "0x18ABA20", Offset = "0x18ABA20", Length = "0xF8")]
	[AsyncStateMachine(typeof(<QueryPurchasesWithSkuType>d__6))]
	[Token(Token = "0x600005F")]
	private Task<IEnumerable`1<IGooglePurchase>> QueryPurchasesWithSkuType(string skuType) { }

}

