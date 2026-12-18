namespace UnityEngine.Purchasing;

[Token(Token = "0x200006E")]
internal class FakeStore : JsonStore, INativeStore
{
	[CompilerGenerated]
	[Token(Token = "0x2000070")]
	private sealed class <>c__DisplayClass13_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400015D")]
		public FakeStore <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400015E")]
		public List<ProductDescription> products; //Field offset: 0x18

		[Address(RVA = "0x18C6E94", Offset = "0x18C6E94", Length = "0x8")]
		[Token(Token = "0x60001EB")]
		public <>c__DisplayClass13_0() { }

		[Address(RVA = "0x18C7D68", Offset = "0x18C7D68", Length = "0x17C")]
		[Token(Token = "0x60001EC")]
		internal void <StoreFetchProducts>g__handleAllowInitializeOrFetchProducts|0(bool allow, ProductFetchFailureReason failureReason) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000071")]
	private sealed class <>c__DisplayClass19_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400015F")]
		public FakeStore <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000160")]
		public ProductDefinition productDefinition; //Field offset: 0x18

		[Address(RVA = "0x18C7AE8", Offset = "0x18C7AE8", Length = "0x8")]
		[Token(Token = "0x60001ED")]
		public <>c__DisplayClass19_0() { }

		[Address(RVA = "0x18C7AF0", Offset = "0x18C7AF0", Length = "0x270")]
		[Token(Token = "0x60001EE")]
		internal void <FakePurchase>g__handleAllowPurchase|0(bool allow, PurchaseFailureReason failureReason) { }

	}

	[Token(Token = "0x200006F")]
	internal enum DialogType
	{
		Purchase = 0,
		FetchProducts = 1,
	}

	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000157")]
	private readonly List<ConfirmedOrder> m_ConfirmedOrders; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000158")]
	private string <unavailableProductId>k__BackingField; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000159")]
	public FakeStoreUIMode UIMode; //Field offset: 0xA0

	[Token(Token = "0x17000005")]
	public string unavailableProductId
	{
		[Address(RVA = "0x18C68E8", Offset = "0x18C68E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001DD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x18C3D94", Offset = "0x18C3D94", Length = "0xB8")]
	[Token(Token = "0x60001DE")]
	public FakeStore(ICartValidator cartValidator, ILogger logger) { }

	[Address(RVA = "0x18C7D64", Offset = "0x18C7D64", Length = "0x4")]
	[CompilerGenerated]
	[DebuggerHidden]
	[NullableContext(1)]
	[Token(Token = "0x60001EA")]
	private void <>n__0(string id, string receipt, string transactionID) { }

	[Address(RVA = "0x18C68F0", Offset = "0x18C68F0", Length = "0x4")]
	[Token(Token = "0x60001DF")]
	public virtual void Connect() { }

	[Address(RVA = "0x18C764C", Offset = "0x18C764C", Length = "0x310")]
	[Token(Token = "0x60001E7")]
	private void FakePurchase(ProductDefinition productDefinition, string developerPayload) { }

	[Address(RVA = "0x18C740C", Offset = "0x18C740C", Length = "0xB0")]
	[Token(Token = "0x60001E3")]
	public override void FetchExistingPurchases() { }

	[Address(RVA = "0x18C68F4", Offset = "0x18C68F4", Length = "0x118")]
	[Token(Token = "0x60001E0")]
	public override void FetchProducts(string json) { }

	[Address(RVA = "0x18C7D60", Offset = "0x18C7D60", Length = "0x4")]
	[Token(Token = "0x60001E8")]
	public override void FinishTransaction(string productJSON, string transactionID) { }

	[Address(RVA = "0x18C68E8", Offset = "0x18C68E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001DD")]
	public string get_unavailableProductId() { }

	[Address(RVA = "0x18C6E9C", Offset = "0x18C6E9C", Length = "0x570")]
	[Token(Token = "0x60001E2")]
	private ProductMetadata GetOrCreateProductMetadata(string productId) { }

	[Address(RVA = "0x18C74D8", Offset = "0x18C74D8", Length = "0x174")]
	[Token(Token = "0x60001E5")]
	private ProductDefinition ParseProductDefinition(string productJSON) { }

	[Address(RVA = "0x18C795C", Offset = "0x18C795C", Length = "0x18C")]
	[Token(Token = "0x60001E6")]
	private ProductType ParseProductType(Dictionary<String, Object> dictionary) { }

	[Address(RVA = "0x18C74BC", Offset = "0x18C74BC", Length = "0x1C")]
	[Token(Token = "0x60001E4")]
	public override void Purchase(string productJson, string optionsJson) { }

	[Address(RVA = "0xF25468", Offset = "0xF25468", Length = "0x8")]
	[Token(Token = "0x60001E9")]
	protected override bool StartUI(object model, DialogType dialogType, Action<Boolean, T> callback) { }

	[Address(RVA = "0x18C6A0C", Offset = "0x18C6A0C", Length = "0x488")]
	[Token(Token = "0x60001E1")]
	public void StoreFetchProducts(ReadOnlyCollection<ProductDefinition> productDefinitions) { }

}

