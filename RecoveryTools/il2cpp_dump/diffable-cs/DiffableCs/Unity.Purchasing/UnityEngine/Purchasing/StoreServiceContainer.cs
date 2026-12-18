namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000A9")]
internal class StoreServiceContainer
{
	[Nullable(2)]
	[Token(Token = "0x400010A")]
	private static StoreServiceContainer s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	[Token(Token = "0x400010B")]
	private readonly Dictionary<String, IStoreService> m_InstantiatedServices; //Field offset: 0x10

	[Address(RVA = "0x189012C", Offset = "0x189012C", Length = "0x7C")]
	[Token(Token = "0x6000203")]
	public StoreServiceContainer() { }

	[Address(RVA = "0x18901F0", Offset = "0x18901F0", Length = "0xA0")]
	[Token(Token = "0x6000201")]
	internal IStoreService FindService(string storeName) { }

	[Address(RVA = "0x18900C4", Offset = "0x18900C4", Length = "0x68")]
	[Token(Token = "0x60001FF")]
	internal static StoreServiceContainer Instance() { }

	[Address(RVA = "0x18901A8", Offset = "0x18901A8", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000200")]
	private static void ResetStaticsOnLoad() { }

	[Address(RVA = "0x1890290", Offset = "0x1890290", Length = "0xFC")]
	[Token(Token = "0x6000202")]
	internal void SetService(string storeName, IStoreService service) { }

}

