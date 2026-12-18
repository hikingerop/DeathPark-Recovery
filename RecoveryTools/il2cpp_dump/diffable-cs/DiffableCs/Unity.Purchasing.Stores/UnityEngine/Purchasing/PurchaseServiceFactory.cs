namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000068")]
internal class PurchaseServiceFactory : IPurchaseServiceFactory
{
	[Nullable(2)]
	[Token(Token = "0x4000147")]
	private static PurchaseServiceFactory s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1, 1, 1})]
	[Token(Token = "0x4000148")]
	private readonly Dictionary<String, Func`2<IStoreWrapper, IPurchaseService>> m_PurchaseServiceInstantiationByName; //Field offset: 0x10

	[Address(RVA = "0x18C17A0", Offset = "0x18C17A0", Length = "0x1BC")]
	[Token(Token = "0x60001B4")]
	private PurchaseServiceFactory() { }

	[Address(RVA = "0x18C236C", Offset = "0x18C236C", Length = "0xB4")]
	[Token(Token = "0x60001B8")]
	private static void AddAnalyticsDependencies(IDependencyInjectionService di) { }

	[Address(RVA = "0x18C1CE4", Offset = "0x18C1CE4", Length = "0x688")]
	[Token(Token = "0x60001B7")]
	private static void AddPurchaseServiceDependencies(IStoreWrapper store, IDependencyInjectionService di) { }

	[Address(RVA = "0x18C19A4", Offset = "0x18C19A4", Length = "0x1D4")]
	[Token(Token = "0x60001B5")]
	public override IPurchaseService Create(IStoreWrapper store) { }

	[Address(RVA = "0x18C2718", Offset = "0x18C2718", Length = "0x600")]
	[Token(Token = "0x60001BA")]
	private static AppleStoreExtendedPurchaseService CreateApplePurchaseService(IStoreWrapper store) { }

	[Address(RVA = "0x18C1B78", Offset = "0x18C1B78", Length = "0x16C")]
	[Token(Token = "0x60001B6")]
	private static PurchaseService CreateDefaultPurchaseService(IStoreWrapper store) { }

	[Address(RVA = "0x18C2420", Offset = "0x18C2420", Length = "0x2F8")]
	[Token(Token = "0x60001B9")]
	private static GooglePlayStoreExtendedPurchaseService CreateGooglePurchaseService(IStoreWrapper store) { }

	[Address(RVA = "0x18C1738", Offset = "0x18C1738", Length = "0x68")]
	[Token(Token = "0x60001B2")]
	internal static PurchaseServiceFactory Instance() { }

	[Address(RVA = "0x18C195C", Offset = "0x18C195C", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x60001B3")]
	private static void ResetStaticsOnLoad() { }

}

