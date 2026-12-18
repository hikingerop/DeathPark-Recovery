namespace UnityEngine.Purchasing;

[Token(Token = "0x2000074")]
internal class PurchaseServiceFactoryManager : IPurchaseServiceFactoryManager, IPurchaseServiceFactoryManagerInjectionPoint
{
	[Token(Token = "0x40000BA")]
	private static PurchaseServiceFactoryManager s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000BB")]
	private IPurchaseServiceFactory m_Factory; //Field offset: 0x10

	[Address(RVA = "0x188BEBC", Offset = "0x188BEBC", Length = "0x8")]
	[Token(Token = "0x600016F")]
	public PurchaseServiceFactoryManager() { }

	[Address(RVA = "0x188BF14", Offset = "0x188BF14", Length = "0x8")]
	[Token(Token = "0x600016E")]
	public override IPurchaseServiceFactory GetServiceFactory() { }

	[Address(RVA = "0x188BD28", Offset = "0x188BD28", Length = "0x78")]
	[Token(Token = "0x600016B")]
	internal static PurchaseServiceFactoryManager Instance() { }

	[Address(RVA = "0x188BEC4", Offset = "0x188BEC4", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x600016C")]
	private static void ResetStaticsOnLoad() { }

	[Address(RVA = "0x188BF0C", Offset = "0x188BF0C", Length = "0x8")]
	[Token(Token = "0x600016D")]
	public override void SetServiceFactory(IPurchaseServiceFactory serviceFactory) { }

}

