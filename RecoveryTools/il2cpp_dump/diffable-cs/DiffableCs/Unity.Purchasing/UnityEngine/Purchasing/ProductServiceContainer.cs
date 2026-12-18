namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000019")]
internal class ProductServiceContainer
{
	[Nullable(2)]
	[Token(Token = "0x4000016")]
	private static ProductServiceContainer s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000017")]
	private readonly Dictionary<String, IProductService> m_InstantiatedServices; //Field offset: 0x10

	[Address(RVA = "0x187FC10", Offset = "0x187FC10", Length = "0x7C")]
	[Token(Token = "0x6000048")]
	public ProductServiceContainer() { }

	[Address(RVA = "0x187FCD4", Offset = "0x187FCD4", Length = "0xA0")]
	[Token(Token = "0x6000046")]
	internal IProductService FindService(string storeName) { }

	[Address(RVA = "0x187FBA8", Offset = "0x187FBA8", Length = "0x68")]
	[Token(Token = "0x6000044")]
	internal static ProductServiceContainer Instance() { }

	[Address(RVA = "0x187FC8C", Offset = "0x187FC8C", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000045")]
	private static void ResetStaticsOnLoad() { }

	[Address(RVA = "0x187FD74", Offset = "0x187FD74", Length = "0xFC")]
	[Token(Token = "0x6000047")]
	internal void SetService(string storeName, IProductService service) { }

}

