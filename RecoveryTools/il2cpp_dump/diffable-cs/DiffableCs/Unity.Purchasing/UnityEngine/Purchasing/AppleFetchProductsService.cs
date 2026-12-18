namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
[Token(Token = "0x20000DB")]
internal class AppleFetchProductsService : IAppleFetchProductsService
{
	[CompilerGenerated]
	[Token(Token = "0x20000DC")]
	private sealed class <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40001E2")]
		public AppleFetchProductsService <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x40001E3")]
		public IReadOnlyCollection<ProductDefinition> products; //Field offset: 0x18

		[Address(RVA = "0x189696C", Offset = "0x189696C", Length = "0x8")]
		[Token(Token = "0x60002D8")]
		public <>c__DisplayClass8_0() { }

		[Address(RVA = "0x1896E50", Offset = "0x1896E50", Length = "0x1C")]
		[Token(Token = "0x60002D9")]
		internal Task<List`1<ProductDescription>> <FetchProducts>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000DD")]
	private struct <ExecuteFetchProductsRequest>d__10 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001E4")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		[Token(Token = "0x40001E5")]
		public AsyncTaskMethodBuilder<List`1<ProductDescription>> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x40001E6")]
		public AppleFetchProductsService <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x40001E7")]
		public IReadOnlyCollection<ProductDefinition> products; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x40001E8")]
		private TaskAwaiter<List`1<ProductDescription>> <>u__1; //Field offset: 0x30

		[Address(RVA = "0x1896E6C", Offset = "0x1896E6C", Length = "0x434")]
		[Token(Token = "0x60002DA")]
		private override void MoveNext() { }

		[Address(RVA = "0x18975B4", Offset = "0x18975B4", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60002DB")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Nullable(2)]
	[Token(Token = "0x40001DE")]
	private INativeAppleStore m_NativeStore; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Nullable(2)]
	[Token(Token = "0x40001DF")]
	private string <LastRequestProductsJson>k__BackingField; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001E0")]
	private readonly TaskQueue queue; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x40001E1")]
	private TaskCompletionSource<List`1<ProductDescription>> m_CurrentRequestCompletionSource; //Field offset: 0x28

	[Nullable(2)]
	[Token(Token = "0x1700006B")]
	private string LastRequestProductsJson
	{
		[Address(RVA = "0x189687C", Offset = "0x189687C", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x60002D0")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1896DF0", Offset = "0x1896DF0", Length = "0x60")]
	[Token(Token = "0x60002D7")]
	public AppleFetchProductsService() { }

	[Address(RVA = "0x18969CC", Offset = "0x18969CC", Length = "0xF8")]
	[AsyncStateMachine(typeof(<ExecuteFetchProductsRequest>d__10))]
	[Token(Token = "0x60002D4")]
	private Task<List`1<ProductDescription>> ExecuteFetchProductsRequest(IReadOnlyCollection<ProductDefinition> products) { }

	[Address(RVA = "0x189688C", Offset = "0x189688C", Length = "0xE0")]
	[Token(Token = "0x60002D2")]
	public override Task<List`1<ProductDescription>> FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	[Address(RVA = "0x1896CC0", Offset = "0x1896CC0", Length = "0x100")]
	[Token(Token = "0x60002D6")]
	public override void OnProductDetailsRetrieveFailed(string errorMessage) { }

	[Address(RVA = "0x1896AC4", Offset = "0x1896AC4", Length = "0xE8")]
	[Token(Token = "0x60002D5")]
	public override void OnProductsFetched(string json) { }

	[Address(RVA = "0x189687C", Offset = "0x189687C", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x60002D0")]
	private void set_LastRequestProductsJson(string value) { }

	[Address(RVA = "0x1896884", Offset = "0x1896884", Length = "0x8")]
	[Token(Token = "0x60002D1")]
	public override void SetNativeStore(INativeAppleStore nativeStore) { }

	[Address(RVA = "0x1896974", Offset = "0x1896974", Length = "0x58")]
	[Token(Token = "0x60002D3")]
	private void ValidateThatRequestIsPossible() { }

}

