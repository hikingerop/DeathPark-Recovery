namespace UnityEngine.Purchasing.Utilities;

[Token(Token = "0x20000FE")]
internal static class UnityUtilContainer
{
	[Nullable(2)]
	[Token(Token = "0x4000245")]
	private static UnityUtil s_UnityUtilInstance; //Field offset: 0x0

	[Address(RVA = "0x189AD64", Offset = "0x189AD64", Length = "0x68")]
	[NullableContext(1)]
	[Token(Token = "0x6000316")]
	internal static UnityUtil Instance() { }

	[Address(RVA = "0x189B028", Offset = "0x189B028", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000317")]
	private static void ResetStaticsOnLoad() { }

}

