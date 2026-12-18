namespace GooglePlayGames.BasicApi.SavedGame;

[Token(Token = "0x200008A")]
public enum SavedGameRequestStatus
{
	Success = 1,
	TimeoutError = -1,
	InternalError = -2,
	AuthenticationError = -3,
	BadInputError = -4,
}

