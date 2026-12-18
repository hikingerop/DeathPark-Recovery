namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000A7")]
internal class StoreManager : IStoreManagerFactoryInjectionPoint
{
	[Nullable(2)]
	[Token(Token = "0x4000106")]
	private static StoreManager s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Nullable(2)]
	[Token(Token = "0x4000107")]
	private IStoreFactory m_StoreFactory; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	[Token(Token = "0x4000108")]
	private readonly Dictionary<String, IStoreWrapper> m_InstantiatedStores; //Field offset: 0x18

	[Address(RVA = "0x188FC18", Offset = "0x188FC18", Length = "0x7C")]
	[Token(Token = "0x60001F8")]
	public StoreManager() { }

	[Address(RVA = "0x1880114", Offset = "0x1880114", Length = "0x5C")]
	[Token(Token = "0x60001F7")]
	public IStoreWrapper GetDefaultStore() { }

	[Address(RVA = "0x18801B8", Offset = "0x18801B8", Length = "0x184")]
	[Token(Token = "0x60001F6")]
	public override IStoreWrapper GetStore(string name) { }

	[Address(RVA = "0x18800AC", Offset = "0x18800AC", Length = "0x68")]
	[Token(Token = "0x60001F4")]
	public static StoreManager Instance() { }

	[Address(RVA = "0x188FC94", Offset = "0x188FC94", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x60001F5")]
	private static void ResetStaticsOnLoad() { }

	[Address(RVA = "0x188FC10", Offset = "0x188FC10", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x60001F3")]
	public override void SetStoreFactory(IStoreFactory storeFactory) { }

}

