namespace GooglePlayGames.BasicApi;

[Token(Token = "0x200007F")]
public interface IPlayGamesClient
{

	[Token(Token = "0x6000271")]
	public void AskForLoadFriendsResolution(Action<UIStatus> callback) { }

	[Token(Token = "0x6000260")]
	public void Authenticate(Action<SignInStatus> callback) { }

	[Token(Token = "0x600027E")]
	public IEventsClient GetEventsClient() { }

	[Token(Token = "0x600027F")]
	public IUserProfile[] GetFriends() { }

	[Token(Token = "0x6000274")]
	public void GetFriendsListVisibility(bool forceReload, Action<FriendsListVisibilityStatus> callback) { }

	[Token(Token = "0x6000272")]
	public LoadFriendsStatus GetLastLoadFriendsStatus() { }

	[Token(Token = "0x6000269")]
	public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) { }

	[Token(Token = "0x600027D")]
	public ISavedGameClient GetSavedGameClient() { }

	[Token(Token = "0x6000267")]
	public string GetUserDisplayName() { }

	[Token(Token = "0x6000265")]
	public string GetUserId() { }

	[Token(Token = "0x6000268")]
	public string GetUserImageUrl() { }

	[Token(Token = "0x600026E")]
	public void IncrementAchievement(string achievementId, int steps, Action<Boolean> successOrFailureCalllback) { }

	[Token(Token = "0x6000262")]
	public bool IsAuthenticated() { }

	[Token(Token = "0x600027A")]
	public int LeaderboardMaxResults() { }

	[Token(Token = "0x600026B")]
	public void LoadAchievements(Action<Achievement[]> callback) { }

	[Token(Token = "0x6000275")]
	public void LoadFriends(int pageSize, bool forceReload, Action<LoadFriendsStatus> callback) { }

	[Token(Token = "0x6000266")]
	public void LoadFriends(Action<Boolean> callback) { }

	[Token(Token = "0x6000276")]
	public void LoadMoreFriends(int pageSize, Action<LoadFriendsStatus> callback) { }

	[Token(Token = "0x6000279")]
	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) { }

	[Token(Token = "0x6000278")]
	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) { }

	[Token(Token = "0x600026A")]
	public void LoadUsers(String[] userIds, Action<IUserProfile[]> callback) { }

	[Token(Token = "0x6000261")]
	public void ManuallyAuthenticate(Action<SignInStatus> callback) { }

	[Token(Token = "0x6000264")]
	public void RequestRecallAccessToken(Action<RecallAccess> callback) { }

	[Token(Token = "0x6000263")]
	public void RequestServerSideAccess(bool forceRefreshToken, Action<String> callback) { }

	[Token(Token = "0x600026D")]
	public void RevealAchievement(string achievementId, Action<Boolean> successOrFailureCalllback) { }

	[Token(Token = "0x600026F")]
	public void SetStepsAtLeast(string achId, int steps, Action<Boolean> callback) { }

	[Token(Token = "0x6000270")]
	public void ShowAchievementsUI(Action<UIStatus> callback) { }

	[Token(Token = "0x6000273")]
	public void ShowCompareProfileWithAlternativeNameHintsUI(string otherUserId, string otherPlayerInGameName, string currentPlayerInGameName, Action<UIStatus> callback) { }

	[Token(Token = "0x6000277")]
	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) { }

	[Token(Token = "0x600027B")]
	public void SubmitScore(string leaderboardId, long score, Action<Boolean> successOrFailureCalllback) { }

	[Token(Token = "0x600027C")]
	public void SubmitScore(string leaderboardId, long score, string metadata, Action<Boolean> successOrFailureCalllback) { }

	[Token(Token = "0x600026C")]
	public void UnlockAchievement(string achievementId, Action<Boolean> successOrFailureCalllback) { }

}

