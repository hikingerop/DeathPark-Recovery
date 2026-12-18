namespace UnityEngine.Purchasing;

[Token(Token = "0x200001B")]
internal class ProductServiceFactoryManager : IProductServiceFactoryManager, IProductServiceFactoryManagerInjectionPoint
{
	[Token(Token = "0x400001A")]
	private static ProductServiceFactoryManager s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001B")]
	private IProductServiceFactory m_Factory; //Field offset: 0x10

	[Address(RVA = "0x1880030", Offset = "0x1880030", Length = "0x8")]
	[Token(Token = "0x600004F")]
	public ProductServiceFactoryManager() { }

	[Address(RVA = "0x1880088", Offset = "0x1880088", Length = "0x8")]
	[Token(Token = "0x600004E")]
	public override IProductServiceFactory GetServiceFactory() { }

	[Address(RVA = "0x187FE9C", Offset = "0x187FE9C", Length = "0x78")]
	[Token(Token = "0x600004B")]
	internal static ProductServiceFactoryManager Instance() { }

	[Address(RVA = "0x1880038", Offset = "0x1880038", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x600004C")]
	private static void ResetStaticsOnLoad() { }

	[Address(RVA = "0x1880080", Offset = "0x1880080", Length = "0x8")]
	[Token(Token = "0x600004D")]
	public override void SetServiceFactory(IProductServiceFactory serviceFactory) { }

}

