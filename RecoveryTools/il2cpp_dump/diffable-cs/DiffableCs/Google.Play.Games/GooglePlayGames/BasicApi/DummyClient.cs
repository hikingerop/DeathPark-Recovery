namespace GooglePlayGames.BasicApi;

[Token(Token = "0x200007E")]
public class DummyClient : IPlayGamesClient
{

	[Address(RVA = "0x10D3168", Offset = "0x10D3168", Length = "0x8")]
	[Token(Token = "0x600025F")]
	public DummyClient() { }

	[Address(RVA = "0x10F1E1C", Offset = "0x10F1E1C", Length = "0x3C")]
	[Token(Token = "0x600024E")]
	public override void AskForLoadFriendsResolution(Action<UIStatus> callback) { }

	[Address(RVA = "0x10F1A28", Offset = "0x10F1A28", Length = "0x3C")]
	[Token(Token = "0x600023E")]
	public override void Authenticate(Action<SignInStatus> callback) { }

	[Address(RVA = "0x10F2124", Offset = "0x10F2124", Length = "0x14")]
	[Token(Token = "0x600025B")]
	public override IEventsClient GetEventsClient() { }

	[Address(RVA = "0x10F2174", Offset = "0x10F2174", Length = "0x48")]
	[Token(Token = "0x600025D")]
	public override IUserProfile[] GetFriends() { }

	[Address(RVA = "0x10F1F18", Offset = "0x10F1F18", Length = "0x38")]
	[Token(Token = "0x6000253")]
	public override void GetFriendsListVisibility(bool forceReload, Action<FriendsListVisibilityStatus> callback) { }

	[Address(RVA = "0x10F1E58", Offset = "0x10F1E58", Length = "0x14")]
	[Token(Token = "0x600024F")]
	public override LoadFriendsStatus GetLastLoadFriendsStatus() { }

	[Address(RVA = "0x10F1BBC", Offset = "0x10F1BBC", Length = "0x8C")]
	[Token(Token = "0x6000244")]
	public override void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) { }

	[Address(RVA = "0x10F2110", Offset = "0x10F2110", Length = "0x14")]
	[Token(Token = "0x600025A")]
	public override ISavedGameClient GetSavedGameClient() { }

	[Address(RVA = "0x10F1C48", Offset = "0x10F1C48", Length = "0x44")]
	[Token(Token = "0x6000245")]
	public override string GetUserDisplayName() { }

	[Address(RVA = "0x10F1B78", Offset = "0x10F1B78", Length = "0x44")]
	[Token(Token = "0x6000243")]
	public override string GetUserId() { }

	[Address(RVA = "0x10F1C8C", Offset = "0x10F1C8C", Length = "0x14")]
	[Token(Token = "0x6000246")]
	public override string GetUserImageUrl() { }

	[Address(RVA = "0x10F1D70", Offset = "0x10F1D70", Length = "0x38")]
	[Token(Token = "0x600024B")]
	public override void IncrementAchievement(string achId, int steps, Action<Boolean> callback) { }

	[Address(RVA = "0x10F1B04", Offset = "0x10F1B04", Length = "0x14")]
	[Token(Token = "0x6000240")]
	public override bool IsAuthenticated() { }

	[Address(RVA = "0x10F1F8C", Offset = "0x10F1F8C", Length = "0x8")]
	[Token(Token = "0x6000255")]
	public override int LeaderboardMaxResults() { }

	[Address(RVA = "0x10F1CD0", Offset = "0x10F1CD0", Length = "0x30")]
	[Token(Token = "0x6000248")]
	public override void LoadAchievements(Action<Achievement[]> callback) { }

	[Address(RVA = "0x10F1E6C", Offset = "0x10F1E6C", Length = "0x38")]
	[Token(Token = "0x6000250")]
	public override void LoadFriends(int pageSize, bool forceReload, Action<LoadFriendsStatus> callback) { }

	[Address(RVA = "0x10F2138", Offset = "0x10F2138", Length = "0x3C")]
	[Token(Token = "0x600025C")]
	public override void LoadFriends(Action<Boolean> callback) { }

	[Address(RVA = "0x10F1EA4", Offset = "0x10F1EA4", Length = "0x38")]
	[Token(Token = "0x6000251")]
	public override void LoadMoreFriends(int pageSize, Action<LoadFriendsStatus> callback) { }

	[Address(RVA = "0x10F2014", Offset = "0x10F2014", Length = "0x8C")]
	[Token(Token = "0x6000257")]
	public override void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) { }

	[Address(RVA = "0x10F1F94", Offset = "0x10F1F94", Length = "0x80")]
	[Token(Token = "0x6000256")]
	public override void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) { }

	[Address(RVA = "0x10F1CA0", Offset = "0x10F1CA0", Length = "0x30")]
	[Token(Token = "0x6000247")]
	public override void LoadUsers(String[] userIds, Action<IUserProfile[]> callback) { }

	[Address(RVA = "0x10F1A64", Offset = "0x10F1A64", Length = "0x64")]
	[Token(Token = "0x600025E")]
	private static void LogUsage() { }

	[Address(RVA = "0x10F1AC8", Offset = "0x10F1AC8", Length = "0x3C")]
	[Token(Token = "0x600023F")]
	public override void ManuallyAuthenticate(Action<SignInStatus> callback) { }

	[Address(RVA = "0x10F1B48", Offset = "0x10F1B48", Length = "0x30")]
	[Token(Token = "0x6000242")]
	public override void RequestRecallAccessToken(Action<RecallAccess> callback) { }

	[Address(RVA = "0x10F1B18", Offset = "0x10F1B18", Length = "0x30")]
	[Token(Token = "0x6000241")]
	public override void RequestServerSideAccess(bool forceRefreshToken, Action<String> callback) { }

	[Address(RVA = "0x10F1D38", Offset = "0x10F1D38", Length = "0x38")]
	[Token(Token = "0x600024A")]
	public override void RevealAchievement(string achId, Action<Boolean> callback) { }

	[Address(RVA = "0x10F1DA8", Offset = "0x10F1DA8", Length = "0x38")]
	[Token(Token = "0x600024C")]
	public override void SetStepsAtLeast(string achId, int steps, Action<Boolean> callback) { }

	[Address(RVA = "0x10F1DE0", Offset = "0x10F1DE0", Length = "0x3C")]
	[Token(Token = "0x600024D")]
	public override void ShowAchievementsUI(Action<UIStatus> callback) { }

	[Address(RVA = "0x10F1EDC", Offset = "0x10F1EDC", Length = "0x3C")]
	[Token(Token = "0x6000252")]
	public override void ShowCompareProfileWithAlternativeNameHintsUI(string userId, string otherPlayerInGameName, string currentPlayerInGameName, Action<UIStatus> callback) { }

	[Address(RVA = "0x10F1F50", Offset = "0x10F1F50", Length = "0x3C")]
	[Token(Token = "0x6000254")]
	public override void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) { }

	[Address(RVA = "0x10F20A0", Offset = "0x10F20A0", Length = "0x38")]
	[Token(Token = "0x6000258")]
	public override void SubmitScore(string leaderboardId, long score, Action<Boolean> callback) { }

	[Address(RVA = "0x10F20D8", Offset = "0x10F20D8", Length = "0x38")]
	[Token(Token = "0x6000259")]
	public override void SubmitScore(string leaderboardId, long score, string metadata, Action<Boolean> callback) { }

	[Address(RVA = "0x10F1D00", Offset = "0x10F1D00", Length = "0x38")]
	[Token(Token = "0x6000249")]
	public override void UnlockAchievement(string achId, Action<Boolean> callback) { }

}

