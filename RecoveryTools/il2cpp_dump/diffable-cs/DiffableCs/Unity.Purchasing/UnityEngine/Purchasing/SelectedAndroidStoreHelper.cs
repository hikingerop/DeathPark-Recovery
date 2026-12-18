namespace UnityEngine.Purchasing;

[Token(Token = "0x20000F6")]
internal static class SelectedAndroidStoreHelper
{
	[Token(Token = "0x4000222")]
	private static readonly string k_BillingModeFileName; //Field offset: 0x0

	[Address(RVA = "0x1897CD0", Offset = "0x1897CD0", Length = "0x60")]
	[Token(Token = "0x6000305")]
	private static SelectedAndroidStoreHelper() { }

	[Address(RVA = "0x1897B14", Offset = "0x1897B14", Length = "0x58")]
	[Token(Token = "0x6000303")]
	internal static AppStore GetSelectedAndroidStore() { }

	[Address(RVA = "0x1897A90", Offset = "0x1897A90", Length = "0x84")]
	[Token(Token = "0x6000302")]
	internal static string GetSelectedAndroidStoreName() { }

	[Address(RVA = "0x1897BC8", Offset = "0x1897BC8", Length = "0x108")]
	[Token(Token = "0x6000304")]
	private static StoreConfiguration LoadStoreConfiguration() { }

}

