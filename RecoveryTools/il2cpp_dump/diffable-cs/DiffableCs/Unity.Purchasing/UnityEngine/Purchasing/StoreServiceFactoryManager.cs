namespace UnityEngine.Purchasing;

[Token(Token = "0x20000AB")]
internal class StoreServiceFactoryManager : IStoreServiceFactoryManager, IStoreServiceFactoryManagerInjectionPoint
{
	[Token(Token = "0x400010F")]
	private static StoreServiceFactoryManager s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000110")]
	private IStoreServiceFactory m_Factory; //Field offset: 0x10

	[Address(RVA = "0x1890558", Offset = "0x1890558", Length = "0x8")]
	[Token(Token = "0x600020A")]
	public StoreServiceFactoryManager() { }

	[Address(RVA = "0x18905B0", Offset = "0x18905B0", Length = "0x8")]
	[Token(Token = "0x6000209")]
	public override IStoreServiceFactory GetServiceFactory() { }

	[Address(RVA = "0x18903C0", Offset = "0x18903C0", Length = "0x78")]
	[Token(Token = "0x6000206")]
	internal static StoreServiceFactoryManager Instance() { }

	[Address(RVA = "0x1890560", Offset = "0x1890560", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000207")]
	private static void ResetStaticsOnLoad() { }

	[Address(RVA = "0x18905A8", Offset = "0x18905A8", Length = "0x8")]
	[Token(Token = "0x6000208")]
	public override void SetServiceFactory(IStoreServiceFactory serviceFactory) { }

}

