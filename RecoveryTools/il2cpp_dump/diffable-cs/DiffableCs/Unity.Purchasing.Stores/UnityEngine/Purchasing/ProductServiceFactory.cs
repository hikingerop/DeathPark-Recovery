namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000066")]
internal class ProductServiceFactory : IProductServiceFactory
{
	[Nullable(2)]
	[Token(Token = "0x4000145")]
	private static ProductServiceFactory s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1, 1, 1})]
	[Token(Token = "0x4000146")]
	private readonly Dictionary<String, Func`2<IStoreWrapper, IProductService>> m_ProductServiceInstantiationByName; //Field offset: 0x10

	[Address(RVA = "0x18C0538", Offset = "0x18C0538", Length = "0x15C")]
	[Token(Token = "0x60001AC")]
	private ProductServiceFactory() { }

	[Address(RVA = "0x18C0998", Offset = "0x18C0998", Length = "0x31C")]
	[Token(Token = "0x60001AF")]
	private static void AddProductServiceDependencies(IStoreWrapper store, IDependencyInjectionService di) { }

	[Address(RVA = "0x18C06DC", Offset = "0x18C06DC", Length = "0x1D4")]
	[Token(Token = "0x60001AD")]
	public override IProductService Create(IStoreWrapper store) { }

	[Address(RVA = "0x18C0CB4", Offset = "0x18C0CB4", Length = "0x844")]
	[Token(Token = "0x60001B0")]
	private static AppleStoreExtendedProductService CreateAppleProductService(IStoreWrapper store) { }

	[Address(RVA = "0x18C08B0", Offset = "0x18C08B0", Length = "0xE8")]
	[Token(Token = "0x60001AE")]
	private static ProductService CreateGenericProductService(IStoreWrapper storeWrapper) { }

	[Address(RVA = "0x18C04D0", Offset = "0x18C04D0", Length = "0x68")]
	[Token(Token = "0x60001AA")]
	internal static ProductServiceFactory Instance() { }

	[Address(RVA = "0x18C0694", Offset = "0x18C0694", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x60001AB")]
	private static void ResetStaticsOnLoad() { }

}

