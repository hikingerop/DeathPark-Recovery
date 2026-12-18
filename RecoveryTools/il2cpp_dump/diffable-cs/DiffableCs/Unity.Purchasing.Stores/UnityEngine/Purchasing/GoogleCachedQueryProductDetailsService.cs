namespace UnityEngine.Purchasing;

[Preserve]
[Token(Token = "0x2000008")]
internal class GoogleCachedQueryProductDetailsService : IGoogleCachedQueryProductDetailsService
{
	[CompilerGenerated]
	[Token(Token = "0x2000009")]
	private sealed class <>c
	{
		[Token(Token = "0x4000005")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000006")]
		public static Func<ProductDefinition, String> <>9__5_0; //Field offset: 0x8

		[Address(RVA = "0x18A5854", Offset = "0x18A5854", Length = "0x5C")]
		[Token(Token = "0x6000015")]
		private static <>c() { }

		[Address(RVA = "0x18A58B0", Offset = "0x18A58B0", Length = "0x8")]
		[Token(Token = "0x6000016")]
		public <>c() { }

		[Address(RVA = "0x18A58B8", Offset = "0x18A58B8", Length = "0x14")]
		[Token(Token = "0x6000017")]
		internal string <GetCachedQueriedProductDetails>b__5_0(ProductDefinition product) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000004")]
	private readonly ConcurrentDictionary<String, AndroidJavaObject> m_CachedQueriedProductDetails; //Field offset: 0x10

	[Address(RVA = "0x18A57D8", Offset = "0x18A57D8", Length = "0x7C")]
	[Token(Token = "0x6000014")]
	public GoogleCachedQueryProductDetailsService() { }

	[Address(RVA = "0x18A5424", Offset = "0x18A5424", Length = "0x3B4")]
	[Token(Token = "0x6000013")]
	public override void AddCachedQueriedProductDetails(IEnumerable<AndroidJavaObject> queriedProducts) { }

	[Address(RVA = "0x18A5410", Offset = "0x18A5410", Length = "0x14")]
	[Token(Token = "0x6000012")]
	public override bool Contains(ProductDefinition products) { }

	[Address(RVA = "0x18A5398", Offset = "0x18A5398", Length = "0x78")]
	[Token(Token = "0x6000011")]
	public override bool ContainsSku(string sku) { }

	[Address(RVA = "0x18A4DB4", Offset = "0x18A4DB4", Length = "0x358")]
	[Token(Token = "0x600000C")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x18A515C", Offset = "0x18A515C", Length = "0x6C")]
	[Token(Token = "0x600000E")]
	private AndroidJavaObject GetCachedQueriedProductDetails(string productId) { }

	[Address(RVA = "0x18A51C8", Offset = "0x18A51C8", Length = "0xA4")]
	[Token(Token = "0x600000F")]
	private IEnumerable<AndroidJavaObject> GetCachedQueriedProductDetails(IEnumerable<String> productIds) { }

	[Address(RVA = "0x18A526C", Offset = "0x18A526C", Length = "0x12C")]
	[Token(Token = "0x6000010")]
	public override IEnumerable<AndroidJavaObject> GetCachedQueriedProductDetails(IEnumerable<ProductDefinition> products) { }

	[Address(RVA = "0x18A510C", Offset = "0x18A510C", Length = "0x50")]
	[Token(Token = "0x600000D")]
	public override IEnumerable<AndroidJavaObject> GetCachedQueriedProducts() { }

}

