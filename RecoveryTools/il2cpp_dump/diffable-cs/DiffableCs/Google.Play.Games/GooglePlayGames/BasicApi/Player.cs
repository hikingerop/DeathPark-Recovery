namespace GooglePlayGames.BasicApi;

[Token(Token = "0x2000081")]
public class Player : PlayGamesUserProfile
{

	[Address(RVA = "0x10E46E8", Offset = "0x10E46E8", Length = "0x4")]
	[Token(Token = "0x6000294")]
	internal Player(string displayName, string playerId, string avatarUrl) { }

}

