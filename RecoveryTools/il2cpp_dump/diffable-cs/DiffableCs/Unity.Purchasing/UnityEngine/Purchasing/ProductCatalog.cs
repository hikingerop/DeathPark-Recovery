namespace UnityEngine.Purchasing;

[Token(Token = "0x20000C4")]
public class ProductCatalog
{
	[Token(Token = "0x400019E")]
	private static IProductCatalogImpl instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400019F")]
	public bool enableCodelessAutoInitialization; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x40001A0")]
	private List<ProductCatalogItem> products; //Field offset: 0x18

	[Token(Token = "0x1700004E")]
	public ICollection<ProductCatalogItem> allProducts
	{
		[Address(RVA = "0x1895124", Offset = "0x1895124", Length = "0x8")]
		[Token(Token = "0x6000271")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x189539C", Offset = "0x189539C", Length = "0x84")]
	[Token(Token = "0x6000278")]
	public ProductCatalog() { }

	[Address(RVA = "0x1895268", Offset = "0x1895268", Length = "0x5C")]
	[Token(Token = "0x6000275")]
	public static ProductCatalog Deserialize(string catalogJSON) { }

	[Address(RVA = "0x18952C4", Offset = "0x18952C4", Length = "0x1C")]
	[Token(Token = "0x6000276")]
	public static ProductCatalog FromTextAsset(TextAsset asset) { }

	[Address(RVA = "0x1895124", Offset = "0x1895124", Length = "0x8")]
	[Token(Token = "0x6000271")]
	public ICollection<ProductCatalogItem> get_allProducts() { }

	[Address(RVA = "0x189512C", Offset = "0x189512C", Length = "0xA0")]
	[Token(Token = "0x6000272")]
	internal static void Initialize() { }

	[Address(RVA = "0x18951D4", Offset = "0x18951D4", Length = "0x4C")]
	[Token(Token = "0x6000273")]
	public static void Initialize(IProductCatalogImpl productCatalogImpl) { }

	[Address(RVA = "0x18952E0", Offset = "0x18952E0", Length = "0xBC")]
	[Token(Token = "0x6000277")]
	public static ProductCatalog LoadDefaultCatalog() { }

	[Address(RVA = "0x1895220", Offset = "0x1895220", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000274")]
	private static void ResetStaticsOnLoad() { }

}

