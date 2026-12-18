namespace GooglePlayGames;

[Token(Token = "0x200001E")]
internal class PlayGamesClientFactory
{

	[Address(RVA = "0x10D32C8", Offset = "0x10D32C8", Length = "0x8")]
	[Token(Token = "0x60000C4")]
	public PlayGamesClientFactory() { }

	[Address(RVA = "0x10CE514", Offset = "0x10CE514", Length = "0x114")]
	[Token(Token = "0x60000C3")]
	internal static IPlayGamesClient GetPlatformPlayGamesClient() { }

}

