namespace UnityEngine.Purchasing;

[Token(Token = "0x20000FA")]
internal class JSONSerializer
{

	[Address(RVA = "0x189A390", Offset = "0x189A390", Length = "0xC8")]
	[Token(Token = "0x6000311")]
	private static string BuildPurchaseFailureDescriptionMessage(Dictionary<String, Object> dic) { }

	[Address(RVA = "0x1899F98", Offset = "0x1899F98", Length = "0x3F8")]
	[Token(Token = "0x600030F")]
	public static PurchaseFailureDescription DeserializeFailureReason(string json, IProductCache productCache) { }

	[Address(RVA = "0x1898588", Offset = "0x1898588", Length = "0x4B8")]
	[Token(Token = "0x600030A")]
	public static Dictionary<String, Dictionary`2<String, Object>> DeserializeFetchedPurchases(string json) { }

	[Address(RVA = "0x1898F6C", Offset = "0x1898F6C", Length = "0x2BC")]
	[Token(Token = "0x6000310")]
	private static ProductMetadata DeserializeMetadata(Dictionary<String, Object> data) { }

	[Address(RVA = "0x1898A40", Offset = "0x1898A40", Length = "0x52C")]
	[Token(Token = "0x600030B")]
	public static List<ProductDescription> DeserializeProductDescriptions(string json) { }

	[Address(RVA = "0x1896BB4", Offset = "0x1896BB4", Length = "0x10C")]
	[Token(Token = "0x600030C")]
	public static List<ProductDescription> DeserializeProductDescriptionsFromFetchProductsSk2(string json) { }

	[Address(RVA = "0x1899C20", Offset = "0x1899C20", Length = "0x378")]
	[Token(Token = "0x600030E")]
	public static Dictionary<String, Object> DeserializePurchaseDetails(string purchaseDetailJson) { }

	[Address(RVA = "0x1897D4C", Offset = "0x1897D4C", Length = "0x83C")]
	[Token(Token = "0x6000312")]
	private static Dictionary<String, Object> EncodeProductDef(ProductDefinition product) { }

	[Address(RVA = "0x1897D38", Offset = "0x1897D38", Length = "0x14")]
	[Token(Token = "0x6000308")]
	public static string SerializeProductDef(ProductDefinition product) { }

	[Address(RVA = "0x18972A0", Offset = "0x18972A0", Length = "0x314")]
	[Token(Token = "0x6000309")]
	public static string SerializeProductDefs(IEnumerable<ProductDefinition> products) { }

	[Address(RVA = "0x1899228", Offset = "0x1899228", Length = "0x8C4")]
	[Token(Token = "0x600030D")]
	private static List<ProductDescription> TryDeserializeProductDescriptionsFromFetchProductsSk2(string json) { }

}

