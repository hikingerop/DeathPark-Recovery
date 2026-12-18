namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000072")]
internal class PurchaseServiceContainer
{
	[Nullable(2)]
	[Token(Token = "0x40000B6")]
	private static PurchaseServiceContainer s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	[Token(Token = "0x40000B7")]
	private readonly Dictionary<String, IPurchaseService> m_InstantiatedServices; //Field offset: 0x10

	[Address(RVA = "0x188BA9C", Offset = "0x188BA9C", Length = "0x7C")]
	[Token(Token = "0x6000168")]
	public PurchaseServiceContainer() { }

	[Address(RVA = "0x188BB60", Offset = "0x188BB60", Length = "0xA0")]
	[Token(Token = "0x6000166")]
	internal IPurchaseService FindService(string storeName) { }

	[Address(RVA = "0x188BA34", Offset = "0x188BA34", Length = "0x68")]
	[Token(Token = "0x6000164")]
	internal static PurchaseServiceContainer Instance() { }

	[Address(RVA = "0x188BB18", Offset = "0x188BB18", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000165")]
	private static void ResetStaticsOnLoad() { }

	[Address(RVA = "0x188BC00", Offset = "0x188BC00", Length = "0xFC")]
	[Token(Token = "0x6000167")]
	internal void SetService(string storeName, IPurchaseService service) { }

}

