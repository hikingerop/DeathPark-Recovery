namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000069")]
internal class StoreFactory : IStoreFactory
{
	[Nullable(2)]
	[Token(Token = "0x4000149")]
	private static StoreFactory s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400014A")]
	private readonly IUtil m_Util; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400014B")]
	private readonly ILogger m_Logger; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400014C")]
	private readonly INativeStoreProvider m_NativeStoreProvider; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400014D")]
	public readonly ITelemetryMetricsInstanceWrapper TelemetryMetricsInstanceWrapper; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400014E")]
	public readonly ITelemetryDiagnosticsInstanceWrapper TelemetryDiagnosticsInstanceWrapper; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1, 1})]
	[Token(Token = "0x400014F")]
	private readonly Dictionary<String, Func`1<IStoreWrapper>> m_StoreInstantiationByName; //Field offset: 0x38

	[Address(RVA = "0x18C2D18", Offset = "0x18C2D18", Length = "0xB4")]
	[Token(Token = "0x60001BB")]
	internal StoreFactory(IUtil util, ILogger logger, INativeStoreProvider nativeStoreProvider, ITelemetryDiagnosticsInstanceWrapper telemetryDiagnosticsInstanceWrapper, ITelemetryMetricsInstanceWrapper telemetryMetricsInstanceWrapper) { }

	[Address(RVA = "0x18C451C", Offset = "0x18C451C", Length = "0x7F4")]
	[Token(Token = "0x60001D1")]
	private void AddGooglePlayStoreServiceAars(IDependencyInjectionService di) { }

	[Address(RVA = "0x18C3EB4", Offset = "0x18C3EB4", Length = "0x668")]
	[Token(Token = "0x60001D0")]
	private static void AddGooglePlayStoreServices(IDependencyInjectionService di) { }

	[Address(RVA = "0x18C37B4", Offset = "0x18C37B4", Length = "0x1B8")]
	[Token(Token = "0x60001C7")]
	private void AddMetricizedAppleStoreDependencies(IDependencyInjectionService di) { }

	[Address(RVA = "0x18C333C", Offset = "0x18C333C", Length = "0x218")]
	[Token(Token = "0x60001C3")]
	private void AddTelemetryDependencies(IDependencyInjectionService di) { }

	[Address(RVA = "0x18C322C", Offset = "0x18C322C", Length = "0x110")]
	[Token(Token = "0x60001C2")]
	private void AddUtilsDependencies(IDependencyInjectionService di) { }

	[Address(RVA = "0x18C3B24", Offset = "0x18C3B24", Length = "0x8C")]
	[Token(Token = "0x60001C8")]
	private static ITransactionLog BuildTransactionLog() { }

	[Address(RVA = "0x18C396C", Offset = "0x18C396C", Length = "0xB8")]
	[Token(Token = "0x60001C9")]
	private void CreateAndAssignNativeAppleStore(AppleStoreImpl store) { }

	[Address(RVA = "0x18C31BC", Offset = "0x18C31BC", Length = "0x70")]
	[Token(Token = "0x60001C1")]
	private IDependencyInjectionService CreateBaseDiService() { }

	[Address(RVA = "0x18C3C40", Offset = "0x18C3C40", Length = "0xD0")]
	[Token(Token = "0x60001CB")]
	private FakeStore CreateFakeStoreByUIMode(FakeStoreUIMode useFakeStoreUIMode) { }

	[Address(RVA = "0x18C3028", Offset = "0x18C3028", Length = "0x194")]
	[Token(Token = "0x60001C0")]
	public override IStoreWrapper CreateStore(string storeName) { }

	[Address(RVA = "0x18C3A24", Offset = "0x18C3A24", Length = "0x100")]
	[Token(Token = "0x60001CD")]
	private static IStoreWrapper CreateStoreWrapper(string storeName, IDependencyInjectionService di) { }

	[Address(RVA = "0x18C14F8", Offset = "0x18C14F8", Length = "0x190")]
	[Token(Token = "0x60001BC")]
	internal static StoreFactory Instance() { }

	[Address(RVA = "0x18C35BC", Offset = "0x18C35BC", Length = "0x190")]
	[Token(Token = "0x60001C6")]
	private IStoreWrapper InstantiateAppleAppStore(string storeName, string storeDisplayName) { }

	[Address(RVA = "0x18C3554", Offset = "0x18C3554", Length = "0x68")]
	[Token(Token = "0x60001C4")]
	private IStoreWrapper InstantiateAppleStore() { }

	[Address(RVA = "0x18C3BB0", Offset = "0x18C3BB0", Length = "0x90")]
	[Token(Token = "0x60001CA")]
	private IStoreWrapper InstantiateFakeStore() { }

	[Address(RVA = "0x18C3E4C", Offset = "0x18C3E4C", Length = "0x68")]
	[Token(Token = "0x60001CC")]
	private IStoreWrapper InstantiateGooglePlayStore() { }

	[Address(RVA = "0x18C374C", Offset = "0x18C374C", Length = "0x68")]
	[Token(Token = "0x60001C5")]
	private IStoreWrapper InstantiateMacAppStore() { }

	[Address(RVA = "0x18C4D10", Offset = "0x18C4D10", Length = "0x154")]
	[Token(Token = "0x60001CE")]
	private void LinkGooglePlayStoreDependencies(IDependencyInjectionService di) { }

	[Address(RVA = "0x18C4E64", Offset = "0x18C4E64", Length = "0x548")]
	[Token(Token = "0x60001CF")]
	private static void LinkProductCache(IDependencyInjectionService di) { }

	[Address(RVA = "0x18C2DCC", Offset = "0x18C2DCC", Length = "0x1AC")]
	[Token(Token = "0x60001BE")]
	private void RegisterBaseStores() { }

	[Address(RVA = "0x18C2FC0", Offset = "0x18C2FC0", Length = "0x68")]
	[Token(Token = "0x60001BF")]
	public override void RegisterStore(string storeName, Func<IStoreWrapper> function) { }

	[Address(RVA = "0x18C2F78", Offset = "0x18C2F78", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x60001BD")]
	private static void ResetStaticsOnLoad() { }

}

