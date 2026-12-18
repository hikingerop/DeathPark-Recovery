namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000F5")]
public static class DefaultStoreHelper
{
	[Token(Token = "0x4000221")]
	private static string s_DefaultCustomStoreOverrideName; //Field offset: 0x0

	[Address(RVA = "0x1897B6C", Offset = "0x1897B6C", Length = "0x5C")]
	[Token(Token = "0x6000301")]
	private static DefaultStoreHelper() { }

	[Address(RVA = "0x189799C", Offset = "0x189799C", Length = "0xF4")]
	[Token(Token = "0x60002FF")]
	private static string GetBuiltInDefaultStoreName() { }

	[Address(RVA = "0x1895BE8", Offset = "0x1895BE8", Length = "0xC0")]
	[Token(Token = "0x6000300")]
	internal static AppStore GetDefaultBuiltInAppStore() { }

	[Address(RVA = "0x188FCDC", Offset = "0x188FCDC", Length = "0x98")]
	[Token(Token = "0x60002FE")]
	public static string GetDefaultStoreName() { }

	[Address(RVA = "0x1897930", Offset = "0x1897930", Length = "0x6C")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x60002FD")]
	private static void ResetStaticsOnLoad() { }

}

