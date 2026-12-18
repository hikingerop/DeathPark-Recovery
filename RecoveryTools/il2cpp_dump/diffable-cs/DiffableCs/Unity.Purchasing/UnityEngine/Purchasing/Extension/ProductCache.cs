namespace UnityEngine.Purchasing.Extension;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000128")]
internal class ProductCache : IProductCache, IReadOnlyProductCache
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400028A")]
	private ObservableCollection<Product> m_Products; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400028B")]
	private readonly ReadOnlyObservableCollection<Product> m_ProductsReadOnly; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400028C")]
	private readonly Dictionary<String, Product> <productsById>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400028D")]
	private readonly Dictionary<String, Product> <productsByStoreSpecificId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400028E")]
	private readonly Dictionary<String, String> <storeSpecificProductIds>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x17000079")]
	public override Dictionary<String, Product> productsById
	{
		[Address(RVA = "0x189C810", Offset = "0x189C810", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600037F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700007A")]
	private Dictionary<String, Product> productsByStoreSpecificId
	{
		[Address(RVA = "0x189C818", Offset = "0x189C818", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000380")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x189C820", Offset = "0x189C820", Length = "0x178")]
	[Token(Token = "0x6000381")]
	internal ProductCache() { }

	[Address(RVA = "0x189C998", Offset = "0x189C998", Length = "0x1A8")]
	[Token(Token = "0x6000382")]
	public override void Add(List<Product> products) { }

	[Address(RVA = "0x189CB40", Offset = "0x189CB40", Length = "0xEC")]
	[Token(Token = "0x6000383")]
	public override void Add(Product product) { }

	[Address(RVA = "0x189CC2C", Offset = "0x189CC2C", Length = "0x9C")]
	[NullableContext(2)]
	[Token(Token = "0x6000386")]
	public override Product Find(string productId) { }

	[Address(RVA = "0x189CCD0", Offset = "0x189CCD0", Length = "0x24")]
	[Token(Token = "0x6000385")]
	public override Product FindOrDefault(string productId) { }

	[Address(RVA = "0x189C810", Offset = "0x189C810", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600037F")]
	public override Dictionary<String, Product> get_productsById() { }

	[Address(RVA = "0x189C818", Offset = "0x189C818", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000380")]
	private Dictionary<String, Product> get_productsByStoreSpecificId() { }

	[Address(RVA = "0x189CCC8", Offset = "0x189CCC8", Length = "0x8")]
	[Token(Token = "0x6000384")]
	public override ReadOnlyObservableCollection<Product> GetProducts() { }

	[Address(RVA = "0x189CCF4", Offset = "0x189CCF4", Length = "0x6C")]
	[NullableContext(2)]
	[Token(Token = "0x6000387")]
	private bool HasId(string productId) { }

	[Address(RVA = "0x189CD60", Offset = "0x189CD60", Length = "0x10C")]
	[NullableContext(2)]
	[Token(Token = "0x6000388")]
	private bool HasStoreSpecificId(string productId) { }

}

