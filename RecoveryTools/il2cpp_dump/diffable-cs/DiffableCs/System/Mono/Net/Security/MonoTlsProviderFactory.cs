namespace Mono.Net.Security;

[Token(Token = "0x2000060")]
internal static class MonoTlsProviderFactory
{
	[Token(Token = "0x4000112")]
	private static object locker; //Field offset: 0x0
	[Token(Token = "0x4000113")]
	private static bool initialized; //Field offset: 0x8
	[Token(Token = "0x4000114")]
	private static MobileTlsProvider defaultProvider; //Field offset: 0x10
	[Token(Token = "0x4000115")]
	private static Dictionary<String, Tuple`2<Guid, String>> providerRegistration; //Field offset: 0x18
	[Token(Token = "0x4000116")]
	private static Dictionary<Guid, MobileTlsProvider> providerCache; //Field offset: 0x20
	[Token(Token = "0x4000117")]
	internal static readonly Guid UnityTlsId; //Field offset: 0x28
	[Token(Token = "0x4000118")]
	internal static readonly Guid AppleTlsId; //Field offset: 0x38
	[Token(Token = "0x4000119")]
	internal static readonly Guid BtlsId; //Field offset: 0x48

	[Address(RVA = "0x1432418", Offset = "0x1432418", Length = "0x130")]
	[Token(Token = "0x600015B")]
	private static MonoTlsProviderFactory() { }

	[Address(RVA = "0x1431A58", Offset = "0x1431A58", Length = "0x188")]
	[Token(Token = "0x6000159")]
	private static MobileTlsProvider CreateDefaultProviderImpl() { }

	[Address(RVA = "0x14323CC", Offset = "0x14323CC", Length = "0x4C")]
	[Token(Token = "0x600015A")]
	internal static MobileTlsProvider GetProvider() { }

	[Address(RVA = "0x142D740", Offset = "0x142D740", Length = "0x120")]
	[Token(Token = "0x6000153")]
	internal static MobileTlsProvider GetProviderInternal() { }

	[Address(RVA = "0x14314B4", Offset = "0x14314B4", Length = "0x3AC")]
	[Token(Token = "0x6000154")]
	internal static void InitializeInternal() { }

	[Address(RVA = "0x1431860", Offset = "0x1431860", Length = "0x1F8")]
	[Token(Token = "0x6000156")]
	private static void InitializeProviderRegistration() { }

	[Address(RVA = "0x1431BE0", Offset = "0x1431BE0", Length = "0x650")]
	[Token(Token = "0x6000155")]
	private static MobileTlsProvider LookupProvider(string name, bool throwOnError) { }

	[Address(RVA = "0x143237C", Offset = "0x143237C", Length = "0x50")]
	[Token(Token = "0x6000158")]
	private static void PopulateProviders() { }

	[Address(RVA = "0x1432230", Offset = "0x1432230", Length = "0x14C")]
	[Token(Token = "0x6000157")]
	private static void PopulateUnityProviders() { }

}

