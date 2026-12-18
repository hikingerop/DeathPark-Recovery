namespace GooglePlayGames.BasicApi;

[Token(Token = "0x2000082")]
public class PlayerProfile : PlayGamesUserProfile
{

	[Address(RVA = "0x10E4A68", Offset = "0x10E4A68", Length = "0x4C")]
	[Token(Token = "0x6000295")]
	internal PlayerProfile(string displayName, string playerId, string avatarUrl, bool isFriend) { }

}

