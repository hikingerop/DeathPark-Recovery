namespace GooglePlayGames.BasicApi.SavedGame;

[Token(Token = "0x2000089")]
public enum ConflictResolutionStrategy
{
	UseLongestPlaytime = 0,
	UseOriginal = 1,
	UseUnmerged = 2,
	UseManual = 3,
	UseLastKnownGood = 4,
	UseMostRecentlySaved = 5,
}

