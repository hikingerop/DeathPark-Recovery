namespace Internal.Cryptography;

[Token(Token = "0x200006B")]
internal static class OidLookup
{
	[CompilerGenerated]
	[Token(Token = "0x200006C")]
	private sealed class <>c
	{
		[Token(Token = "0x4000136")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1436190", Offset = "0x1436190", Length = "0x5C")]
		[Token(Token = "0x600017F")]
		private static <>c() { }

		[Address(RVA = "0x14361EC", Offset = "0x14361EC", Length = "0x8")]
		[Token(Token = "0x6000180")]
		public <>c() { }

		[Address(RVA = "0x14361F4", Offset = "0x14361F4", Length = "0xBC")]
		[Token(Token = "0x6000181")]
		internal string <.cctor>b__10_0(KeyValuePair<String, String> kvp) { }

		[Address(RVA = "0x14362B0", Offset = "0x14362B0", Length = "0xB8")]
		[Token(Token = "0x6000182")]
		internal string <.cctor>b__10_1(KeyValuePair<String, String> kvp) { }

	}

	[Token(Token = "0x4000131")]
	private static readonly ConcurrentDictionary<String, String> s_lateBoundOidToFriendlyName; //Field offset: 0x0
	[Token(Token = "0x4000132")]
	private static readonly ConcurrentDictionary<String, String> s_lateBoundFriendlyNameToOid; //Field offset: 0x8
	[Token(Token = "0x4000133")]
	private static readonly Dictionary<String, String> s_friendlyNameToOid; //Field offset: 0x10
	[Token(Token = "0x4000134")]
	private static readonly Dictionary<String, String> s_oidToFriendlyName; //Field offset: 0x18
	[Token(Token = "0x4000135")]
	private static readonly Dictionary<String, String> s_compatOids; //Field offset: 0x20

	[Address(RVA = "0x14344E0", Offset = "0x14344E0", Length = "0x1CB0")]
	[Token(Token = "0x600017E")]
	private static OidLookup() { }

	[Address(RVA = "0x14341C4", Offset = "0x14341C4", Length = "0x31C")]
	[Token(Token = "0x600017D")]
	private static string NativeFriendlyNameToOid(string friendlyName, OidGroup oidGroup, bool fallBackToAllGroups) { }

	[Address(RVA = "0x1433D00", Offset = "0x1433D00", Length = "0x314")]
	[Token(Token = "0x600017C")]
	private static string NativeOidToFriendlyName(string oid, OidGroup oidGroup, bool fallBackToAllGroups) { }

	[Address(RVA = "0x1433CF8", Offset = "0x1433CF8", Length = "0x8")]
	[Token(Token = "0x600017B")]
	private static bool ShouldUseCache(OidGroup oidGroup) { }

	[Address(RVA = "0x1433B1C", Offset = "0x1433B1C", Length = "0x1DC")]
	[Token(Token = "0x6000179")]
	public static string ToFriendlyName(string oid, OidGroup oidGroup, bool fallBackToAllGroups) { }

	[Address(RVA = "0x1434014", Offset = "0x1434014", Length = "0x1B0")]
	[Token(Token = "0x600017A")]
	public static string ToOid(string friendlyName, OidGroup oidGroup, bool fallBackToAllGroups) { }

}

