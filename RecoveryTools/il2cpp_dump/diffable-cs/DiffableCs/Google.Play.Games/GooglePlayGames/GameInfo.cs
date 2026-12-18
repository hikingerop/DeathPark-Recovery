namespace GooglePlayGames;

[Token(Token = "0x2000004")]
public static class GameInfo
{
	[Token(Token = "0x4000006")]
	private const string UnescapedApplicationId = "APP_ID"; //Field offset: 0x0
	[Token(Token = "0x4000007")]
	private const string UnescapedIosClientId = "IOS_CLIENTID"; //Field offset: 0x0
	[Token(Token = "0x4000008")]
	private const string UnescapedWebClientId = "WEB_CLIENTID"; //Field offset: 0x0
	[Token(Token = "0x4000009")]
	private const string UnescapedNearbyServiceId = "NEARBY_SERVICE_ID"; //Field offset: 0x0
	[Token(Token = "0x400000A")]
	public const string ApplicationId = "261528063466"; //Field offset: 0x0
	[Token(Token = "0x400000B")]
	public const string IosClientId = "__IOS_CLIENTID__"; //Field offset: 0x0
	[Token(Token = "0x400000C")]
	public const string WebClientId = ""; //Field offset: 0x0
	[Token(Token = "0x400000D")]
	public const string NearbyConnectionServiceId = ""; //Field offset: 0x0

	[Address(RVA = "0x10CBD70", Offset = "0x10CBD70", Length = "0x94")]
	[Token(Token = "0x6000003")]
	public static bool ApplicationIdInitialized() { }

	[Address(RVA = "0x10CBE50", Offset = "0x10CBE50", Length = "0x94")]
	[Token(Token = "0x6000004")]
	public static bool IosClientIdInitialized() { }

	[Address(RVA = "0x10CBF78", Offset = "0x10CBF78", Length = "0x94")]
	[Token(Token = "0x6000006")]
	public static bool NearbyConnectionsInitialized() { }

	[Address(RVA = "0x10CBE04", Offset = "0x10CBE04", Length = "0x4C")]
	[Token(Token = "0x6000007")]
	private static string ToEscapedToken(string token) { }

	[Address(RVA = "0x10CBEE4", Offset = "0x10CBEE4", Length = "0x94")]
	[Token(Token = "0x6000005")]
	public static bool WebClientIdInitialized() { }

}

