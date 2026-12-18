namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200001D")]
internal class FetchProductsUseCase : IFetchProductsUseCase, IStoreProductsCallback
{
	[CompilerGenerated]
	[Token(Token = "0x200001E")]
	private sealed class <>c__DisplayClass12_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x4000020")]
		public List<ProductDefinition> matchedDefinitions; //Field offset: 0x10

		[Address(RVA = "0x1881144", Offset = "0x1881144", Length = "0x8")]
		[Token(Token = "0x6000060")]
		public <>c__DisplayClass12_0() { }

		[Address(RVA = "0x18812C4", Offset = "0x18812C4", Length = "0x64")]
		[NullableContext(0)]
		[Token(Token = "0x6000061")]
		internal bool <InvokeFailureIfIncomplete>b__0(ProductDefinition def) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200001F")]
	private sealed class <>c__DisplayClass6_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000021")]
		public FetchProductsUseCase <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x4000022")]
		public ProductFetchRequest request; //Field offset: 0x18

		[Address(RVA = "0x1880994", Offset = "0x1880994", Length = "0x8")]
		[Token(Token = "0x6000062")]
		public <>c__DisplayClass6_0() { }

		[Address(RVA = "0x1881328", Offset = "0x1881328", Length = "0xBC")]
		[Token(Token = "0x6000063")]
		internal void <ProcessValidFetchRequest>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000020")]
	private sealed class <>c__DisplayClass9_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000023")]
		public ProductDescription description; //Field offset: 0x10

		[Address(RVA = "0x1881110", Offset = "0x1881110", Length = "0x8")]
		[Token(Token = "0x6000064")]
		public <>c__DisplayClass9_0() { }

		[Address(RVA = "0x18813E4", Offset = "0x18813E4", Length = "0x28")]
		[NullableContext(0)]
		[Token(Token = "0x6000065")]
		internal bool <GetMatchingDefinition>b__0(ProductDefinition definition) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000021")]
	private struct <OnProductsFetchFailed>d__13 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000024")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000025")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x4000026")]
		public FetchProductsUseCase <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(0)]
		[Token(Token = "0x4000027")]
		public ProductFetchFailureDescription failureDescription; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(0)]
		[Token(Token = "0x4000028")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x38

		[Address(RVA = "0x188140C", Offset = "0x188140C", Length = "0x2A8")]
		[Token(Token = "0x6000066")]
		private override void MoveNext() { }

		[Address(RVA = "0x18816B4", Offset = "0x18816B4", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6000067")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001C")]
	private readonly IStore m_Store; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001D")]
	private readonly IRetryService m_RetryService; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x400001E")]
	private ProductFetchRequest m_ActiveRequest; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Nullable(2)]
	[Token(Token = "0x400001F")]
	private IRetryRequest m_ActiveRetryRequest; //Field offset: 0x28

	[Address(RVA = "0x18805D4", Offset = "0x18805D4", Length = "0xC4")]
	[Preserve]
	[Token(Token = "0x6000055")]
	internal FetchProductsUseCase(IStore storeResponsible, IRetryService retryService) { }

	[Address(RVA = "0x1880E88", Offset = "0x1880E88", Length = "0x74")]
	[Token(Token = "0x600005B")]
	private Product CreateMatchedProduct(ProductDefinition definition, ProductDescription description) { }

	[Address(RVA = "0x1880698", Offset = "0x1880698", Length = "0x14C")]
	[Token(Token = "0x6000056")]
	public override void FetchProducts(List<ProductDefinition> productDefinitions, Action<List`1<Product>> fetchSuccessAction, Action<List`1<ProductDefinition>, String> fetchFailureAction, IRetryPolicy retryPolicy) { }

	[Address(RVA = "0x1880D98", Offset = "0x1880D98", Length = "0xF0")]
	[Token(Token = "0x600005A")]
	private ProductDefinition GetMatchingDefinition(ProductDescription description) { }

	[Address(RVA = "0x1880F6C", Offset = "0x1880F6C", Length = "0x1A4")]
	[Token(Token = "0x600005D")]
	private static void InvokeFailureIfIncomplete(ProductFetchRequest request, List<ProductDefinition> matchedDefinitions) { }

	[Address(RVA = "0x1880EFC", Offset = "0x1880EFC", Length = "0x70")]
	[Token(Token = "0x600005C")]
	private static void InvokeSuccessIfFetchedProducts(List<Product> fetchedProducts, Action<List`1<Product>> successCallback) { }

	[Address(RVA = "0x188099C", Offset = "0x188099C", Length = "0x18")]
	[Token(Token = "0x6000058")]
	public override void OnProductsFetched(IReadOnlyList<ProductDescription> products) { }

	[Address(RVA = "0x188114C", Offset = "0x188114C", Length = "0x98")]
	[AsyncStateMachine(typeof(<OnProductsFetchFailed>d__13))]
	[Token(Token = "0x600005E")]
	public override void OnProductsFetchFailed(ProductFetchFailureDescription failureDescription) { }

	[Address(RVA = "0x18809B4", Offset = "0x18809B4", Length = "0x3E4")]
	[Token(Token = "0x6000059")]
	private void ProcessFetchedProductsAndInvokeCallbacks(ProductFetchRequest request, IReadOnlyList<ProductDescription> productsRetrieved) { }

	[Address(RVA = "0x18807E4", Offset = "0x18807E4", Length = "0x1B0")]
	[Token(Token = "0x6000057")]
	private void ProcessValidFetchRequest(ProductFetchRequest request, IRetryPolicy retryPolicy) { }

	[Address(RVA = "0x18811E4", Offset = "0x18811E4", Length = "0xE0")]
	[Token(Token = "0x600005F")]
	private void SendRequestFailureCallback(ProductFetchRequest productFetchRequest, ProductFetchFailureDescription failureDescription) { }

}

