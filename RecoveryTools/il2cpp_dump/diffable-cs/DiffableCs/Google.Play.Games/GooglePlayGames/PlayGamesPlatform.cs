namespace GooglePlayGames;

[Token(Token = "0x200000C")]
public class PlayGamesPlatform : ISocialPlatform
{
	[CompilerGenerated]
	[Token(Token = "0x200000D")]
	private sealed class <>c__72
	{
		[Token(Token = "0x4000035")]
		public static readonly <>c__72<T> <>9; //Field offset: 0x0
		[Token(Token = "0x4000036")]
		public static Action<T> <>9__72_0; //Field offset: 0x0

		[Address(RVA = "0xF6B2EC", Offset = "0xF6B2EC", Length = "0xD8")]
		[Token(Token = "0x6000087")]
		private static <>c__72`1() { }

		[Address(RVA = "0xF6B3C4", Offset = "0xF6B3C4", Length = "0x8")]
		[Token(Token = "0x6000088")]
		public <>c__72`1() { }

		[Address(RVA = "0xF6B3CC", Offset = "0xF6B3CC", Length = "0x4")]
		[Token(Token = "0x6000089")]
		internal void <ToOnGameThread>b__72_0(T <p0>) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000E")]
	private sealed class <>c__DisplayClass22_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000037")]
		public Action<INearbyConnectionClient> callback; //Field offset: 0x10

		[Address(RVA = "0x10CE9C0", Offset = "0x10CE9C0", Length = "0x8")]
		[Token(Token = "0x600008A")]
		public <>c__DisplayClass22_0() { }

		[Address(RVA = "0x10D1B48", Offset = "0x10D1B48", Length = "0xEC")]
		[Token(Token = "0x600008B")]
		internal void <InitializeNearby>b__0(INearbyConnectionClient client) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000F")]
	private sealed class <>c__DisplayClass26_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000038")]
		public Action<Boolean> callback; //Field offset: 0x10

		[Address(RVA = "0x10CECDC", Offset = "0x10CECDC", Length = "0x8")]
		[Token(Token = "0x600008C")]
		public <>c__DisplayClass26_0() { }

		[Address(RVA = "0x10D1C34", Offset = "0x10D1C34", Length = "0x38")]
		[Token(Token = "0x600008D")]
		internal void <Authenticate>b__0(SignInStatus status) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000010")]
	private sealed class <>c__DisplayClass27_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000039")]
		public Action<Boolean, String> callback; //Field offset: 0x10

		[Address(RVA = "0x10CED9C", Offset = "0x10CED9C", Length = "0x8")]
		[Token(Token = "0x600008E")]
		public <>c__DisplayClass27_0() { }

		[Address(RVA = "0x10D1C6C", Offset = "0x10D1C6C", Length = "0xA0")]
		[Token(Token = "0x600008F")]
		internal void <Authenticate>b__0(SignInStatus status) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000011")]
	private sealed class <>c__DisplayClass37_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400003A")]
		public string achievementID; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400003B")]
		public double progress; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400003C")]
		public PlayGamesPlatform <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400003D")]
		public Action<Boolean> callback; //Field offset: 0x28

		[Address(RVA = "0x10CF640", Offset = "0x10CF640", Length = "0x8")]
		[Token(Token = "0x6000090")]
		public <>c__DisplayClass37_0() { }

		[Address(RVA = "0x10D1D0C", Offset = "0x10D1D0C", Length = "0x480")]
		[Token(Token = "0x6000091")]
		internal void <ReportProgress>b__0(Achievement[] ach) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000012")]
	private sealed class <>c__DisplayClass43_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400003E")]
		public Action<IAchievementDescription[]> callback; //Field offset: 0x10

		[Address(RVA = "0x10CFFCC", Offset = "0x10CFFCC", Length = "0x8")]
		[Token(Token = "0x6000092")]
		public <>c__DisplayClass43_0() { }

		[Address(RVA = "0x10D2298", Offset = "0x10D2298", Length = "0x128")]
		[Token(Token = "0x6000093")]
		internal void <LoadAchievementDescriptions>b__0(Achievement[] ach) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000013")]
	private sealed class <>c__DisplayClass44_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400003F")]
		public Action<IAchievement[]> callback; //Field offset: 0x10

		[Address(RVA = "0x10D0164", Offset = "0x10D0164", Length = "0x8")]
		[Token(Token = "0x6000094")]
		public <>c__DisplayClass44_0() { }

		[Address(RVA = "0x10D23C0", Offset = "0x10D23C0", Length = "0x128")]
		[Token(Token = "0x6000095")]
		internal void <LoadAchievements>b__0(Achievement[] ach) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000014")]
	private sealed class <>c__DisplayClass48_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000040")]
		public Action<IScore[]> callback; //Field offset: 0x10

		[Address(RVA = "0x10D072C", Offset = "0x10D072C", Length = "0x8")]
		[Token(Token = "0x6000096")]
		public <>c__DisplayClass48_0() { }

		[Address(RVA = "0x10D24E8", Offset = "0x10D24E8", Length = "0x34")]
		[Token(Token = "0x6000097")]
		internal void <LoadScores>b__0(LeaderboardScoreData scoreData) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000015")]
	private sealed class <>c__DisplayClass60_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000041")]
		public PlayGamesPlatform <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000042")]
		public ILeaderboard board; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000043")]
		public Action<Boolean> callback; //Field offset: 0x20

		[Address(RVA = "0x10D0FE0", Offset = "0x10D0FE0", Length = "0x8")]
		[Token(Token = "0x6000098")]
		public <>c__DisplayClass60_0() { }

		[Address(RVA = "0x10D251C", Offset = "0x10D251C", Length = "0x94")]
		[Token(Token = "0x6000099")]
		internal void <LoadScores>b__0(LeaderboardScoreData scoreData) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000016")]
	private sealed class <>c__DisplayClass68_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000044")]
		public PlayGamesPlatform <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000045")]
		public PlayGamesLeaderboard board; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000046")]
		public Action<Boolean> callback; //Field offset: 0x20

		[Address(RVA = "0x10D1B40", Offset = "0x10D1B40", Length = "0x8")]
		[Token(Token = "0x600009A")]
		public <>c__DisplayClass68_0() { }

		[Address(RVA = "0x10D25B0", Offset = "0x10D25B0", Length = "0x20")]
		[Token(Token = "0x600009B")]
		internal void <HandleLoadingScores>b__0(LeaderboardScoreData nextScoreData) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000017")]
	private sealed class <>c__DisplayClass71_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000047")]
		public Action<T> callback; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000048")]
		public T data; //Field offset: 0x0

		[Address(RVA = "0xF70E08", Offset = "0xF70E08", Length = "0x8")]
		[Token(Token = "0x600009C")]
		public <>c__DisplayClass71_0`1() { }

		[Address(RVA = "0xF70E10", Offset = "0xF70E10", Length = "0xFC")]
		[Token(Token = "0x600009D")]
		internal void <InvokeCallbackOnGameThread>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000018")]
	private sealed class <>c__DisplayClass72_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000049")]
		public Action<T> toConvert; //Field offset: 0x0

		[Address(RVA = "0xF70F0C", Offset = "0xF70F0C", Length = "0x8")]
		[Token(Token = "0x600009E")]
		public <>c__DisplayClass72_0`1() { }

		[Address(RVA = "0xF70F14", Offset = "0xF70F14", Length = "0x1B8")]
		[Token(Token = "0x600009F")]
		internal void <ToOnGameThread>b__1(T val) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000019")]
	private sealed class <>c__DisplayClass72_1
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004A")]
		public T val; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004B")]
		public <>c__DisplayClass72_0<T> CS$<>8__locals1; //Field offset: 0x0

		[Address(RVA = "0xF710CC", Offset = "0xF710CC", Length = "0x8")]
		[Token(Token = "0x60000A0")]
		public <>c__DisplayClass72_1`1() { }

		[Address(RVA = "0xF710D4", Offset = "0xF710D4", Length = "0x104")]
		[Token(Token = "0x60000A1")]
		internal void <ToOnGameThread>b__2() { }

	}

	[Token(Token = "0x400002E")]
	private static PlayGamesPlatform sInstance; //Field offset: 0x0
	[Token(Token = "0x400002F")]
	private static bool sNearbyInitializePending; //Field offset: 0x8
	[Token(Token = "0x4000030")]
	private static INearbyConnectionClient sNearbyConnectionClient; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000031")]
	private PlayGamesLocalUser mLocalUser; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000032")]
	private IPlayGamesClient mClient; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000033")]
	private string mDefaultLbUi; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000034")]
	private Dictionary<String, String> mIdMap; //Field offset: 0x28

	[Token(Token = "0x17000020")]
	public static bool DebugLogEnabled
	{
		[Address(RVA = "0x10CE3FC", Offset = "0x10CE3FC", Length = "0x88")]
		[Token(Token = "0x600004D")]
		 get { } //Length: 136
		[Address(RVA = "0x10CE484", Offset = "0x10CE484", Length = "0x90")]
		[Token(Token = "0x600004E")]
		 set { } //Length: 144
	}

	[Token(Token = "0x17000024")]
	public IEventsClient Events
	{
		[Address(RVA = "0x10CE914", Offset = "0x10CE914", Length = "0xA4")]
		[Token(Token = "0x6000052")]
		 get { } //Length: 164
	}

	[Token(Token = "0x17000021")]
	public static PlayGamesPlatform Instance
	{
		[Address(RVA = "0x10CC1B4", Offset = "0x10CC1B4", Length = "0xD4")]
		[Token(Token = "0x600004F")]
		 get { } //Length: 212
	}

	[Token(Token = "0x17000025")]
	public override ILocalUser localUser
	{
		[Address(RVA = "0x10CE9B8", Offset = "0x10CE9B8", Length = "0x8")]
		[Token(Token = "0x6000053")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000022")]
	public static INearbyConnectionClient Nearby
	{
		[Address(RVA = "0x10CE628", Offset = "0x10CE628", Length = "0x94")]
		[Token(Token = "0x6000050")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000023")]
	public ISavedGameClient SavedGame
	{
		[Address(RVA = "0x10CE870", Offset = "0x10CE870", Length = "0xA4")]
		[Token(Token = "0x6000051")]
		 get { } //Length: 164
	}

	[Address(RVA = "0x10CE21C", Offset = "0x10CE21C", Length = "0xEC")]
	[Token(Token = "0x600004B")]
	internal PlayGamesPlatform(IPlayGamesClient client) { }

	[Address(RVA = "0x10CE308", Offset = "0x10CE308", Length = "0xF4")]
	[Token(Token = "0x600004C")]
	private PlayGamesPlatform() { }

	[Address(RVA = "0x10CEAE0", Offset = "0x10CEAE0", Length = "0xDC")]
	[Token(Token = "0x6000055")]
	public static PlayGamesPlatform Activate() { }

	[Address(RVA = "0x10CEBBC", Offset = "0x10CEBBC", Length = "0x68")]
	[Token(Token = "0x6000056")]
	public void AddIdMapping(string fromId, string toId) { }

	[Address(RVA = "0x10D1434", Offset = "0x10D1434", Length = "0x1A0")]
	[Token(Token = "0x600007E")]
	public void AskForLoadFriendsResolution(Action<UIStatus> callback) { }

	[Address(RVA = "0x10CECE4", Offset = "0x10CECE4", Length = "0xB8")]
	[Token(Token = "0x6000059")]
	public override void Authenticate(ILocalUser unused, Action<Boolean, String> callback) { }

	[Address(RVA = "0x10CEC24", Offset = "0x10CEC24", Length = "0xB8")]
	[Token(Token = "0x6000058")]
	public override void Authenticate(ILocalUser unused, Action<Boolean> callback) { }

	[Address(RVA = "0x10CD42C", Offset = "0x10CD42C", Length = "0xA8")]
	[Token(Token = "0x6000057")]
	public void Authenticate(Action<SignInStatus> callback) { }

	[Address(RVA = "0x10D016C", Offset = "0x10D016C", Length = "0x50")]
	[Token(Token = "0x600006B")]
	public override IAchievement CreateAchievement() { }

	[Address(RVA = "0x10D0AC4", Offset = "0x10D0AC4", Length = "0x5C")]
	[Token(Token = "0x6000071")]
	public override ILeaderboard CreateLeaderboard() { }

	[Address(RVA = "0x10CE3FC", Offset = "0x10CE3FC", Length = "0x88")]
	[Token(Token = "0x600004D")]
	public static bool get_DebugLogEnabled() { }

	[Address(RVA = "0x10CE914", Offset = "0x10CE914", Length = "0xA4")]
	[Token(Token = "0x6000052")]
	public IEventsClient get_Events() { }

	[Address(RVA = "0x10CC1B4", Offset = "0x10CC1B4", Length = "0xD4")]
	[Token(Token = "0x600004F")]
	public static PlayGamesPlatform get_Instance() { }

	[Address(RVA = "0x10CE9B8", Offset = "0x10CE9B8", Length = "0x8")]
	[Token(Token = "0x6000053")]
	public override ILocalUser get_localUser() { }

	[Address(RVA = "0x10CE628", Offset = "0x10CE628", Length = "0x94")]
	[Token(Token = "0x6000050")]
	public static INearbyConnectionClient get_Nearby() { }

	[Address(RVA = "0x10CE870", Offset = "0x10CE870", Length = "0xA4")]
	[Token(Token = "0x6000051")]
	public ISavedGameClient get_SavedGame() { }

	[Address(RVA = "0x10CD6F4", Offset = "0x10CD6F4", Length = "0x118")]
	[Token(Token = "0x6000083")]
	internal IUserProfile[] GetFriends() { }

	[Address(RVA = "0x10D1280", Offset = "0x10D1280", Length = "0x1B4")]
	[Token(Token = "0x600007D")]
	public void GetFriendsListVisibility(bool forceReload, Action<FriendsListVisibilityStatus> callback) { }

	[Address(RVA = "0x10D15D4", Offset = "0x10D15D4", Length = "0x100")]
	[Token(Token = "0x600007F")]
	public LoadFriendsStatus GetLastLoadFriendsStatus() { }

	[Address(RVA = "0x10D0FE8", Offset = "0x10D0FE8", Length = "0xA8")]
	[Token(Token = "0x600007B")]
	public override bool GetLoading(ILeaderboard board) { }

	[Address(RVA = "0x10CDF4C", Offset = "0x10CDF4C", Length = "0x1BC")]
	[Token(Token = "0x6000060")]
	public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) { }

	[Address(RVA = "0x10CD97C", Offset = "0x10CD97C", Length = "0x110")]
	[Token(Token = "0x6000061")]
	public string GetUserDisplayName() { }

	[Address(RVA = "0x10CDA8C", Offset = "0x10CDA8C", Length = "0x114")]
	[Token(Token = "0x600005F")]
	public string GetUserId() { }

	[Address(RVA = "0x10CDBA0", Offset = "0x10CDBA0", Length = "0x100")]
	[Token(Token = "0x6000062")]
	public string GetUserImageUrl() { }

	[Address(RVA = "0x10D1970", Offset = "0x10D1970", Length = "0x1D0")]
	[Token(Token = "0x6000082")]
	internal void HandleLoadingScores(PlayGamesLeaderboard board, LeaderboardScoreData scoreData, Action<Boolean> callback) { }

	[Address(RVA = "0x10CFAAC", Offset = "0x10CFAAC", Length = "0x1C0")]
	[Token(Token = "0x6000067")]
	public void IncrementAchievement(string achievementID, int steps, Action<Boolean> callback) { }

	[Address(RVA = "0x10CE6BC", Offset = "0x10CE6BC", Length = "0x1B4")]
	[Token(Token = "0x6000054")]
	public static void InitializeNearby(Action<INearbyConnectionClient> callback) { }

	[Address(RVA = "0xF4440C", Offset = "0xF4440C", Length = "0x1C8")]
	[Token(Token = "0x6000085")]
	private static void InvokeCallbackOnGameThread(Action<T> callback, T data) { }

	[Address(RVA = "0x10CD820", Offset = "0x10CD820", Length = "0xB0")]
	[Token(Token = "0x600005B")]
	public bool IsAuthenticated() { }

	[Address(RVA = "0x10CFE2C", Offset = "0x10CFE2C", Length = "0x1A0")]
	[Token(Token = "0x6000069")]
	public override void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback) { }

	[Address(RVA = "0x10CFFD4", Offset = "0x10CFFD4", Length = "0x190")]
	[Token(Token = "0x600006A")]
	public override void LoadAchievements(Action<IAchievement[]> callback) { }

	[Address(RVA = "0x10CD5B4", Offset = "0x10CD5B4", Length = "0x12C")]
	[Token(Token = "0x6000079")]
	public override void LoadFriends(ILocalUser user, Action<Boolean> callback) { }

	[Address(RVA = "0x10D16D4", Offset = "0x10D16D4", Length = "0x158")]
	[Token(Token = "0x6000080")]
	public void LoadFriends(int pageSize, bool forceReload, Action<LoadFriendsStatus> callback) { }

	[Address(RVA = "0x10D182C", Offset = "0x10D182C", Length = "0x144")]
	[Token(Token = "0x6000081")]
	public void LoadMoreFriends(int pageSize, Action<LoadFriendsStatus> callback) { }

	[Address(RVA = "0x10D095C", Offset = "0x10D095C", Length = "0x168")]
	[Token(Token = "0x6000070")]
	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) { }

	[Address(RVA = "0x10CC6E4", Offset = "0x10CC6E4", Length = "0x5B4")]
	[Token(Token = "0x600007A")]
	public override void LoadScores(ILeaderboard board, Action<Boolean> callback) { }

	[Address(RVA = "0x10D05D4", Offset = "0x10D05D4", Length = "0x158")]
	[Token(Token = "0x600006E")]
	public override void LoadScores(string leaderboardId, Action<IScore[]> callback) { }

	[Address(RVA = "0x10D0734", Offset = "0x10D0734", Length = "0x190")]
	[Token(Token = "0x600006F")]
	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) { }

	[Address(RVA = "0x10CF198", Offset = "0x10CF198", Length = "0x14C")]
	[Token(Token = "0x600005E")]
	public override void LoadUsers(String[] userIds, Action<IUserProfile[]> callback) { }

	[Address(RVA = "0x10CEDA4", Offset = "0x10CEDA4", Length = "0xAC")]
	[Token(Token = "0x600005A")]
	public void ManuallyAuthenticate(Action<SignInStatus> callback) { }

	[Address(RVA = "0x10CF648", Offset = "0x10CF648", Length = "0x118")]
	[Token(Token = "0x6000084")]
	private string MapId(string id) { }

	[Address(RVA = "0x10CF760", Offset = "0x10CF760", Length = "0x3C")]
	[Token(Token = "0x6000064")]
	internal static int progressToSteps(double progress, int totalSteps) { }

	[Address(RVA = "0x10CF300", Offset = "0x10CF300", Length = "0x340")]
	[Token(Token = "0x6000063")]
	public override void ReportProgress(string achievementID, double progress, Action<Boolean> callback) { }

	[Address(RVA = "0x10D01BC", Offset = "0x10D01BC", Length = "0x1C4")]
	[Token(Token = "0x600006C")]
	public override void ReportScore(long score, string board, Action<Boolean> callback) { }

	[Address(RVA = "0x10D0380", Offset = "0x10D0380", Length = "0x254")]
	[Token(Token = "0x600006D")]
	public void ReportScore(long score, string board, string metadata, Action<Boolean> callback) { }

	[Address(RVA = "0x10CF0BC", Offset = "0x10CF0BC", Length = "0xDC")]
	[Token(Token = "0x600005D")]
	public void RequestRecallAccess(Action<RecallAccess> callback) { }

	[Address(RVA = "0x10CEE50", Offset = "0x10CEE50", Length = "0x160")]
	[Token(Token = "0x600005C")]
	public void RequestServerSideAccess(bool forceRefreshToken, Action<String> callback) { }

	[Address(RVA = "0x10CF79C", Offset = "0x10CF79C", Length = "0x188")]
	[Token(Token = "0x6000065")]
	public void RevealAchievement(string achievementID, Action<Boolean> callback = null) { }

	[Address(RVA = "0x10CE484", Offset = "0x10CE484", Length = "0x90")]
	[Token(Token = "0x600004E")]
	public static void set_DebugLogEnabled(bool value) { }

	[Address(RVA = "0x10D0F34", Offset = "0x10D0F34", Length = "0xAC")]
	[Token(Token = "0x6000078")]
	public void SetDefaultLeaderboardForUI(string lbid) { }

	[Address(RVA = "0x10CFC6C", Offset = "0x10CFC6C", Length = "0x1C0")]
	[Token(Token = "0x6000068")]
	public void SetStepsAtLeast(string achievementID, int steps, Action<Boolean> callback) { }

	[Address(RVA = "0x10D0B28", Offset = "0x10D0B28", Length = "0x170")]
	[Token(Token = "0x6000073")]
	public void ShowAchievementsUI(Action<UIStatus> callback) { }

	[Address(RVA = "0x10D0B20", Offset = "0x10D0B20", Length = "0x8")]
	[Token(Token = "0x6000072")]
	public override void ShowAchievementsUI() { }

	[Address(RVA = "0x10D1090", Offset = "0x10D1090", Length = "0x1F0")]
	[Token(Token = "0x600007C")]
	public void ShowCompareProfileWithAlternativeNameHintsUI(string userId, string otherPlayerInGameName, string currentPlayerInGameName, Action<UIStatus> callback) { }

	[Address(RVA = "0x10D0D58", Offset = "0x10D0D58", Length = "0x1DC")]
	[Token(Token = "0x6000077")]
	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) { }

	[Address(RVA = "0x10D0D20", Offset = "0x10D0D20", Length = "0xC")]
	[Token(Token = "0x6000076")]
	public void ShowLeaderboardUI(string leaderboardId, Action<UIStatus> callback) { }

	[Address(RVA = "0x10D0D2C", Offset = "0x10D0D2C", Length = "0x2C")]
	[Token(Token = "0x6000075")]
	public void ShowLeaderboardUI(string leaderboardId) { }

	[Address(RVA = "0x10D0C98", Offset = "0x10D0C98", Length = "0x88")]
	[Token(Token = "0x6000074")]
	public override void ShowLeaderboardUI() { }

	[Address(RVA = "0xF445D4", Offset = "0xF445D4", Length = "0x19C")]
	[Token(Token = "0x6000086")]
	private static Action<T> ToOnGameThread(Action<T> toConvert) { }

	[Address(RVA = "0x10CF924", Offset = "0x10CF924", Length = "0x188")]
	[Token(Token = "0x6000066")]
	public void UnlockAchievement(string achievementID, Action<Boolean> callback = null) { }

}

