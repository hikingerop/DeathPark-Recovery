namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000039")]
internal class QueryProductDetailsService : IQueryProductDetailsService
{
	[CompilerGenerated]
	[Token(Token = "0x200003A")]
	private sealed class <>c
	{
		[Nullable(0)]
		[Token(Token = "0x40000B7")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[Token(Token = "0x40000B8")]
		public static Func<Boolean, Boolean> <>9__10_0; //Field offset: 0x8
		[Nullable(0)]
		[Token(Token = "0x40000B9")]
		public static Func<ProductDefinition, Boolean> <>9__12_0; //Field offset: 0x10
		[Nullable(0)]
		[Token(Token = "0x40000BA")]
		public static Func<ProductDefinition, String> <>9__12_1; //Field offset: 0x18
		[Nullable(0)]
		[Token(Token = "0x40000BB")]
		public static Func<ProductDefinition, Boolean> <>9__13_0; //Field offset: 0x20
		[Nullable(0)]
		[Token(Token = "0x40000BC")]
		public static Func<ProductDefinition, String> <>9__13_1; //Field offset: 0x28

		[Address(RVA = "0x18B21CC", Offset = "0x18B21CC", Length = "0x5C")]
		[Token(Token = "0x60000CC")]
		private static <>c() { }

		[Address(RVA = "0x18B2228", Offset = "0x18B2228", Length = "0x8")]
		[Token(Token = "0x60000CD")]
		public <>c() { }

		[Address(RVA = "0x18B2230", Offset = "0x18B2230", Length = "0x8")]
		[Token(Token = "0x60000CE")]
		internal bool <AreAllProductDetailsCached>b__10_0(bool isCached) { }

		[Address(RVA = "0x18B2238", Offset = "0x18B2238", Length = "0x1C")]
		[NullableContext(0)]
		[Token(Token = "0x60000CF")]
		internal bool <QueryInAppsAsync>b__12_0(ProductDefinition product) { }

		[Address(RVA = "0x18B2254", Offset = "0x18B2254", Length = "0x14")]
		[NullableContext(0)]
		[Token(Token = "0x60000D0")]
		internal string <QueryInAppsAsync>b__12_1(ProductDefinition product) { }

		[Address(RVA = "0x18B2268", Offset = "0x18B2268", Length = "0x1C")]
		[NullableContext(0)]
		[Token(Token = "0x60000D1")]
		internal bool <QuerySubsAsync>b__13_0(ProductDefinition product) { }

		[Address(RVA = "0x18B2284", Offset = "0x18B2284", Length = "0x14")]
		[NullableContext(0)]
		[Token(Token = "0x60000D2")]
		internal string <QuerySubsAsync>b__13_1(ProductDefinition product) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200003B")]
	private sealed class <>c__DisplayClass14_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1, 1})]
		[Token(Token = "0x40000BD")]
		public TaskCompletionSource<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>> taskCompletionSource; //Field offset: 0x10

		[Address(RVA = "0x18B21C4", Offset = "0x18B21C4", Length = "0x8")]
		[Token(Token = "0x60000D3")]
		public <>c__DisplayClass14_0() { }

		[Address(RVA = "0x18B2298", Offset = "0x18B2298", Length = "0xA8")]
		[NullableContext(0)]
		[Token(Token = "0x60000D4")]
		internal void <QueryProductDetails>b__0(IGoogleBillingResult billingResult, List<AndroidJavaObject> productDetails) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200003C")]
	private sealed class <>c__DisplayClass7_0
	{
		[Token(Token = "0x200003D")]
		private struct <<QueryProductDetailsByRawSkus>g__QueryAndCache|0>d : IAsyncStateMachine
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000C0")]
			public int <>1__state; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000C1")]
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[FieldOffset(Offset = "0x20")]
			[Nullable(0)]
			[Token(Token = "0x40000C2")]
			public <>c__DisplayClass7_0 <>4__this; //Field offset: 0x20
			[FieldOffset(Offset = "0x28")]
			[Nullable(0)]
			[Token(Token = "0x40000C3")]
			public string productType; //Field offset: 0x28
			[FieldOffset(Offset = "0x30")]
			[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1, 1})]
			[Token(Token = "0x40000C4")]
			private TaskAwaiter<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>> <>u__1; //Field offset: 0x30

			[Address(RVA = "0x18B2418", Offset = "0x18B2418", Length = "0x384")]
			[Token(Token = "0x60000D7")]
			private override void MoveNext() { }

			[Address(RVA = "0x18B279C", Offset = "0x18B279C", Length = "0x68")]
			[DebuggerHidden]
			[Token(Token = "0x60000D8")]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40000BE")]
		public QueryProductDetailsService <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x40000BF")]
		public List<String> skuList; //Field offset: 0x18

		[Address(RVA = "0x18B2340", Offset = "0x18B2340", Length = "0x8")]
		[Token(Token = "0x60000D5")]
		public <>c__DisplayClass7_0() { }

		[Address(RVA = "0x18B2348", Offset = "0x18B2348", Length = "0xD0")]
		[AsyncStateMachine(typeof(<<QueryProductDetailsByRawSkus>g__QueryAndCache|0>d))]
		[Token(Token = "0x60000D6")]
		internal Task <QueryProductDetailsByRawSkus>g__QueryAndCache|0(string productType) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200003E")]
	private struct <QueryInAppsAndSubsProductDetails>d__8 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000C5")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Nullable(0)]
		[Token(Token = "0x40000C6")]
		public AsyncTaskMethodBuilder<ProductDetailsQueryResponse> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x40000C7")]
		public QueryProductDetailsService <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x40000C8")]
		public IReadOnlyCollection<ProductDefinition> products; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0, 1, 1, 1})]
		[Token(Token = "0x40000C9")]
		private List<Task`1<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>>> <tasks>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(0)]
		[Token(Token = "0x40000CA")]
		private TaskAwaiter<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>[]> <>u__1; //Field offset: 0x38

		[Address(RVA = "0x18B2804", Offset = "0x18B2804", Length = "0x58C")]
		[Token(Token = "0x60000D9")]
		private override void MoveNext() { }

		[Address(RVA = "0x18B2D90", Offset = "0x18B2D90", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60000DA")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200003F")]
	private struct <QueryProductDescriptions>d__5 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000CB")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		[Token(Token = "0x40000CC")]
		public AsyncTaskMethodBuilder<List`1<ProductDescription>> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x40000CD")]
		public QueryProductDetailsService <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x40000CE")]
		public IReadOnlyCollection<ProductDefinition> products; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x40000CF")]
		private TaskAwaiter<List`1<AndroidJavaObject>> <>u__1; //Field offset: 0x30

		[Address(RVA = "0x18B2E0C", Offset = "0x18B2E0C", Length = "0x304")]
		[Token(Token = "0x60000DB")]
		private override void MoveNext() { }

		[Address(RVA = "0x18B3110", Offset = "0x18B3110", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60000DC")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000040")]
	private struct <QueryProductDetails>d__6 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D0")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		[Token(Token = "0x40000D1")]
		public AsyncTaskMethodBuilder<List`1<AndroidJavaObject>> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x40000D2")]
		public QueryProductDetailsService <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x40000D3")]
		public IReadOnlyCollection<ProductDefinition> products; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x40000D4")]
		private TaskAwaiter<ProductDetailsQueryResponse> <>u__1; //Field offset: 0x30

		[Address(RVA = "0x18B318C", Offset = "0x18B318C", Length = "0x41C")]
		[Token(Token = "0x60000DD")]
		private override void MoveNext() { }

		[Address(RVA = "0x18B35A8", Offset = "0x18B35A8", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60000DE")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000041")]
	private struct <QueryProductDetailsByRawSkus>d__7 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D5")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000D6")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x40000D7")]
		public QueryProductDetailsService <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x40000D8")]
		public IEnumerable<String> skus; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000D9")]
		private TaskAwaiter <>u__1; //Field offset: 0x30

		[Address(RVA = "0x18B3624", Offset = "0x18B3624", Length = "0x390")]
		[Token(Token = "0x60000DF")]
		private override void MoveNext() { }

		[Address(RVA = "0x18B39B4", Offset = "0x18B39B4", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x60000E0")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000B4")]
	private readonly IBillingClient m_BillingClient; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000B5")]
	private readonly IGoogleCachedQueryProductDetailsService m_GoogleCachedQueryProductDetailsService; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000B6")]
	private readonly IProductDetailsConverter m_ProductDetailsConverter; //Field offset: 0x20

	[Address(RVA = "0x18B128C", Offset = "0x18B128C", Length = "0x3C")]
	[Preserve]
	[Token(Token = "0x60000C0")]
	internal QueryProductDetailsService(IBillingClient billingClient, IGoogleCachedQueryProductDetailsService googleCachedQueryProductDetailsService, IProductDetailsConverter productDetailsConverter) { }

	[Address(RVA = "0x18B181C", Offset = "0x18B181C", Length = "0x1C8")]
	[Token(Token = "0x60000C7")]
	private bool AreAllProductDetailsCached(IEnumerable<ProductDefinition> products) { }

	[Address(RVA = "0x18B19E4", Offset = "0x18B19E4", Length = "0x18C")]
	[Token(Token = "0x60000C8")]
	private IEnumerable<AndroidJavaObject> GetCachedProductDetails(IEnumerable<ProductDefinition> products) { }

	[Address(RVA = "0x18B1658", Offset = "0x18B1658", Length = "0xF4")]
	[AsyncStateMachine(typeof(<QueryInAppsAndSubsProductDetails>d__8))]
	[Token(Token = "0x60000C5")]
	private Task<ProductDetailsQueryResponse> QueryInAppsAndSubsProductDetails(IReadOnlyCollection<ProductDefinition> products) { }

	[Address(RVA = "0x18B1B70", Offset = "0x18B1B70", Length = "0x1EC")]
	[Token(Token = "0x60000C9")]
	private Task<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>> QueryInAppsAsync(IEnumerable<ProductDefinition> products) { }

	[Address(RVA = "0x18B1398", Offset = "0x18B1398", Length = "0xF8")]
	[AsyncStateMachine(typeof(<QueryProductDescriptions>d__5))]
	[Token(Token = "0x60000C2")]
	public override Task<List`1<ProductDescription>> QueryProductDescriptions(IReadOnlyCollection<ProductDefinition> products) { }

	[Address(RVA = "0x18B12C8", Offset = "0x18B12C8", Length = "0xD0")]
	[Token(Token = "0x60000C1")]
	public override Task<List`1<AndroidJavaObject>> QueryProductDetails(ProductDefinition product) { }

	[Address(RVA = "0x18B1490", Offset = "0x18B1490", Length = "0xF8")]
	[AsyncStateMachine(typeof(<QueryProductDetails>d__6))]
	[Token(Token = "0x60000C3")]
	public override Task<List`1<AndroidJavaObject>> QueryProductDetails(IReadOnlyCollection<ProductDefinition> products) { }

	[Address(RVA = "0x18B1D5C", Offset = "0x18B1D5C", Length = "0x27C")]
	[Token(Token = "0x60000CB")]
	private Task<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>> QueryProductDetails(List<String> productList, string type) { }

	[Address(RVA = "0x18B1588", Offset = "0x18B1588", Length = "0xD0")]
	[AsyncStateMachine(typeof(<QueryProductDetailsByRawSkus>d__7))]
	[Token(Token = "0x60000C4")]
	public override Task QueryProductDetailsByRawSkus(IEnumerable<String> skus) { }

	[Address(RVA = "0x18B1FD8", Offset = "0x18B1FD8", Length = "0x1EC")]
	[Token(Token = "0x60000CA")]
	private Task<ValueTuple`2<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>>> QuerySubsAsync(IEnumerable<ProductDefinition> products) { }

	[Address(RVA = "0x18B174C", Offset = "0x18B174C", Length = "0xD0")]
	[Token(Token = "0x60000C6")]
	private bool ShouldRetryQuery(IEnumerable<ProductDefinition> requestedProducts, IProductDetailsQueryResponse queryResponse) { }

}

