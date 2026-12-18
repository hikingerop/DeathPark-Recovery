namespace GooglePlayGames.Android;

[Token(Token = "0x2000020")]
public class AndroidClient : IPlayGamesClient
{
	[CompilerGenerated]
	[Token(Token = "0x2000022")]
	private sealed class <>c
	{
		[Token(Token = "0x4000070")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000071")]
		public static Action<Achievement[]> <>9__20_1; //Field offset: 0x8

		[Address(RVA = "0x10DBB14", Offset = "0x10DBB14", Length = "0x5C")]
		[Token(Token = "0x60000FA")]
		private static <>c() { }

		[Address(RVA = "0x10DBB70", Offset = "0x10DBB70", Length = "0x8")]
		[Token(Token = "0x60000FB")]
		public <>c() { }

		[Address(RVA = "0x10DBB78", Offset = "0x10DBB78", Length = "0x4")]
		[Token(Token = "0x60000FC")]
		internal void <SignInOnResult>b__20_1(Achievement[] ignore) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000023")]
	private sealed class <>c__23
	{
		[Token(Token = "0x4000072")]
		public static readonly <>c__23<T> <>9; //Field offset: 0x0
		[Token(Token = "0x4000073")]
		public static Action<T> <>9__23_0; //Field offset: 0x0

		[Address(RVA = "0xF6A8B4", Offset = "0xF6A8B4", Length = "0xD8")]
		[Token(Token = "0x60000FD")]
		private static <>c__23`1() { }

		[Address(RVA = "0xF6A98C", Offset = "0xF6A98C", Length = "0x8")]
		[Token(Token = "0x60000FE")]
		public <>c__23`1() { }

		[Address(RVA = "0xF6A994", Offset = "0xF6A994", Length = "0x4")]
		[Token(Token = "0x60000FF")]
		internal void <AsOnGameThreadCallback>b__23_0(T <p0>) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000024")]
	private sealed class <>c__DisplayClass19_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000074")]
		public AndroidClient <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000075")]
		public Action<SignInStatus> callback; //Field offset: 0x18

		[Address(RVA = "0x10D3DC0", Offset = "0x10D3DC0", Length = "0x8")]
		[Token(Token = "0x6000100")]
		public <>c__DisplayClass19_0() { }

		[Address(RVA = "0x10DBB7C", Offset = "0x10DBB7C", Length = "0x104")]
		[Token(Token = "0x6000101")]
		internal void <Authenticate>b__0(AndroidJavaObject authenticationResult) { }

		[Address(RVA = "0x10DBC80", Offset = "0x10DBC80", Length = "0x16C")]
		[Token(Token = "0x6000102")]
		internal void <Authenticate>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000025")]
	private sealed class <>c__DisplayClass20_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000076")]
		public AndroidClient <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000077")]
		public Action<SignInStatus> callback; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000078")]
		public AndroidJavaObject taskGetPlayer; //Field offset: 0x20

		[Address(RVA = "0x10D47E0", Offset = "0x10D47E0", Length = "0x8")]
		[Token(Token = "0x6000103")]
		public <>c__DisplayClass20_0() { }

		[Address(RVA = "0x10DBDEC", Offset = "0x10DBDEC", Length = "0x848")]
		[Token(Token = "0x6000104")]
		internal void <SignInOnResult>b__0(AndroidJavaObject completeTask) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000026")]
	private sealed class <>c__DisplayClass21_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000079")]
		public Action<String> callback; //Field offset: 0x10

		[Address(RVA = "0x10D4D78", Offset = "0x10D4D78", Length = "0x8")]
		[Token(Token = "0x6000105")]
		public <>c__DisplayClass21_0() { }

		[Address(RVA = "0x10DCCB0", Offset = "0x10DCCB0", Length = "0x20")]
		[Token(Token = "0x6000106")]
		internal void <RequestServerSideAccess>b__0(string authCode) { }

		[Address(RVA = "0x10DCCD0", Offset = "0x10DCCD0", Length = "0x15C")]
		[Token(Token = "0x6000107")]
		internal void <RequestServerSideAccess>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000027")]
	private sealed class <>c__DisplayClass22_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400007A")]
		public Action<RecallAccess> callback; //Field offset: 0x10

		[Address(RVA = "0x10D5150", Offset = "0x10D5150", Length = "0x8")]
		[Token(Token = "0x6000108")]
		public <>c__DisplayClass22_0() { }

		[Address(RVA = "0x10DCE2C", Offset = "0x10DCE2C", Length = "0x134")]
		[Token(Token = "0x6000109")]
		internal void <RequestRecallAccessToken>b__0(AndroidJavaObject recallAccess) { }

		[Address(RVA = "0x10DCF60", Offset = "0x10DCF60", Length = "0x15C")]
		[Token(Token = "0x600010A")]
		internal void <RequestRecallAccessToken>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000028")]
	private sealed class <>c__DisplayClass23_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007B")]
		public Action<T> callback; //Field offset: 0x0

		[Address(RVA = "0xF6D56C", Offset = "0xF6D56C", Length = "0x8")]
		[Token(Token = "0x600010B")]
		public <>c__DisplayClass23_0`1() { }

		[Address(RVA = "0xF6D574", Offset = "0xF6D574", Length = "0x138")]
		[Token(Token = "0x600010C")]
		internal void <AsOnGameThreadCallback>b__1(T result) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000029")]
	private sealed class <>c__DisplayClass24_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400007C")]
		public Action callback; //Field offset: 0x10

		[Address(RVA = "0x10D531C", Offset = "0x10D531C", Length = "0x8")]
		[Token(Token = "0x600010D")]
		public <>c__DisplayClass24_0() { }

		[Address(RVA = "0x10DD0BC", Offset = "0x10DD0BC", Length = "0x20")]
		[Token(Token = "0x600010E")]
		internal void <InvokeCallbackOnGameThread>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200002A")]
	private sealed class <>c__DisplayClass25_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007D")]
		public Action<T> callback; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007E")]
		public T data; //Field offset: 0x0

		[Address(RVA = "0xF6D6AC", Offset = "0xF6D6AC", Length = "0x8")]
		[Token(Token = "0x600010F")]
		public <>c__DisplayClass25_0`1() { }

		[Address(RVA = "0xF6D6B4", Offset = "0xF6D6B4", Length = "0xFC")]
		[Token(Token = "0x6000110")]
		internal void <InvokeCallbackOnGameThread>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200002B")]
	private sealed class <>c__DisplayClass26_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007F")]
		public Action<T1, T2> toInvokeOnGameThread; //Field offset: 0x0

		[Address(RVA = "0xF6D7B0", Offset = "0xF6D7B0", Length = "0x8")]
		[Token(Token = "0x6000111")]
		public <>c__DisplayClass26_0`2() { }

		[Address(RVA = "0xF6D7B8", Offset = "0xF6D7B8", Length = "0x22C")]
		[Token(Token = "0x6000112")]
		internal void <AsOnGameThreadCallback>b__0(T1 result1, T2 result2) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200002C")]
	private sealed class <>c__DisplayClass26_1
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000080")]
		public T1 result1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000081")]
		public T2 result2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000082")]
		public <>c__DisplayClass26_0<T1, T2> CS$<>8__locals1; //Field offset: 0x0

		[Address(RVA = "0xF6D9E4", Offset = "0xF6D9E4", Length = "0x8")]
		[Token(Token = "0x6000113")]
		public <>c__DisplayClass26_1`2() { }

		[Address(RVA = "0xF6D9EC", Offset = "0xF6D9EC", Length = "0x164")]
		[Token(Token = "0x6000114")]
		internal void <AsOnGameThreadCallback>b__1() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200002D")]
	private sealed class <>c__DisplayClass27_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000083")]
		public Action<T1, T2> callback; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000084")]
		public T1 t1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000085")]
		public T2 t2; //Field offset: 0x0

		[Address(RVA = "0xF6DC7C", Offset = "0xF6DC7C", Length = "0x8")]
		[Token(Token = "0x6000115")]
		public <>c__DisplayClass27_0`2() { }

		[Address(RVA = "0xF6DC84", Offset = "0xF6DC84", Length = "0x15C")]
		[Token(Token = "0x6000116")]
		internal void <InvokeCallbackOnGameThread>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200002E")]
	private sealed class <>c__DisplayClass30_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000086")]
		public AndroidClient <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000087")]
		public Action<Boolean> callback; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000088")]
		public int pageSize; //Field offset: 0x20

		[Address(RVA = "0x10D56A4", Offset = "0x10D56A4", Length = "0x8")]
		[Token(Token = "0x6000117")]
		public <>c__DisplayClass30_0() { }

		[Address(RVA = "0x10DD0DC", Offset = "0x10DD0DC", Length = "0x1C8")]
		[Token(Token = "0x6000118")]
		internal void <LoadAllFriends>b__0(LoadFriendsStatus result) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200002F")]
	private sealed class <>c__DisplayClass33_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000089")]
		public AndroidClient <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400008A")]
		public Action<LoadFriendsStatus> callback; //Field offset: 0x18

		[Address(RVA = "0x10D5B8C", Offset = "0x10D5B8C", Length = "0x8")]
		[Token(Token = "0x6000119")]
		public <>c__DisplayClass33_0() { }

		[Address(RVA = "0x10DD2A4", Offset = "0x10DD2A4", Length = "0x3AC")]
		[Token(Token = "0x600011A")]
		internal void <LoadFriendsPaginated>b__0(AndroidJavaObject annotatedData) { }

		[Address(RVA = "0x10DDA0C", Offset = "0x10DDA0C", Length = "0xB8")]
		[Token(Token = "0x600011B")]
		internal void <LoadFriendsPaginated>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000030")]
	private sealed class <>c__DisplayClass33_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400008B")]
		public AndroidJavaObject exception; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400008C")]
		public <>c__DisplayClass33_0 CS$<>8__locals1; //Field offset: 0x18

		[Address(RVA = "0x10DDAC4", Offset = "0x10DDAC4", Length = "0x8")]
		[Token(Token = "0x600011C")]
		public <>c__DisplayClass33_1() { }

		[Address(RVA = "0x10DDD00", Offset = "0x10DDD00", Length = "0x410")]
		[Token(Token = "0x600011D")]
		internal void <LoadFriendsPaginated>b__2(bool resolutionRequired) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000031")]
	private sealed class <>c__DisplayClass36_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400008D")]
		public Action<UIStatus> callback; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400008E")]
		public AndroidClient <>4__this; //Field offset: 0x18

		[Address(RVA = "0x10D6204", Offset = "0x10D6204", Length = "0x8")]
		[Token(Token = "0x600011E")]
		public <>c__DisplayClass36_0() { }

		[Address(RVA = "0x10DE110", Offset = "0x10DE110", Length = "0x88")]
		[Token(Token = "0x600011F")]
		internal void <AskForLoadFriendsResolution>b__0(AndroidJavaObject annotatedData) { }

		[Address(RVA = "0x10DE198", Offset = "0x10DE198", Length = "0xB8")]
		[Token(Token = "0x6000120")]
		internal void <AskForLoadFriendsResolution>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000032")]
	private sealed class <>c__DisplayClass36_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400008F")]
		public AndroidJavaObject exception; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000090")]
		public <>c__DisplayClass36_0 CS$<>8__locals1; //Field offset: 0x18

		[Address(RVA = "0x10DE250", Offset = "0x10DE250", Length = "0x8")]
		[Token(Token = "0x6000121")]
		public <>c__DisplayClass36_1() { }

		[Address(RVA = "0x10DE258", Offset = "0x10DE258", Length = "0x3C4")]
		[Token(Token = "0x6000122")]
		internal void <AskForLoadFriendsResolution>b__2(bool resolutionRequired) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000033")]
	private sealed class <>c__DisplayClass38_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000091")]
		public Action<FriendsListVisibilityStatus> callback; //Field offset: 0x10

		[Address(RVA = "0x10D6EF4", Offset = "0x10D6EF4", Length = "0x8")]
		[Token(Token = "0x6000123")]
		public <>c__DisplayClass38_0() { }

		[Address(RVA = "0x10DE61C", Offset = "0x10DE61C", Length = "0x274")]
		[Token(Token = "0x6000124")]
		internal void <GetFriendsListVisibility>b__0(AndroidJavaObject annotatedData) { }

		[Address(RVA = "0x10DE8A0", Offset = "0x10DE8A0", Length = "0x88")]
		[Token(Token = "0x6000125")]
		internal void <GetFriendsListVisibility>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000034")]
	private sealed class <>c__DisplayClass43_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000092")]
		public Action<CommonStatusCodes, PlayerStats> callback; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000093")]
		public AndroidClient <>4__this; //Field offset: 0x18

		[Address(RVA = "0x10D7354", Offset = "0x10D7354", Length = "0x8")]
		[Token(Token = "0x6000126")]
		public <>c__DisplayClass43_0() { }

		[Address(RVA = "0x10DE928", Offset = "0x10DE928", Length = "0x8B0")]
		[Token(Token = "0x6000127")]
		internal void <GetPlayerStats>b__0(AndroidJavaObject annotatedData) { }

		[Address(RVA = "0x10DF268", Offset = "0x10DF268", Length = "0x1EC")]
		[Token(Token = "0x6000128")]
		internal void <GetPlayerStats>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000035")]
	private sealed class <>c__DisplayClass44_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000094")]
		public String[] userIds; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000095")]
		public Action<IUserProfile[]> callback; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000096")]
		public IUserProfile[] users; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000097")]
		public int count; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000098")]
		public object countLock; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000099")]
		public int resultCount; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400009A")]
		public Action<AndroidJavaObject> <>9__0; //Field offset: 0x40

		[Address(RVA = "0x10D79C8", Offset = "0x10D79C8", Length = "0x8")]
		[Token(Token = "0x6000129")]
		public <>c__DisplayClass44_0() { }

		[Address(RVA = "0x10DF454", Offset = "0x10DF454", Length = "0x42C")]
		[Token(Token = "0x600012A")]
		internal void <LoadUsers>b__0(AndroidJavaObject annotatedData) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000036")]
	private sealed class <>c__DisplayClass44_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400009B")]
		public int i; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400009C")]
		public <>c__DisplayClass44_0 CS$<>8__locals1; //Field offset: 0x18

		[Address(RVA = "0x10D79D0", Offset = "0x10D79D0", Length = "0x8")]
		[Token(Token = "0x600012B")]
		public <>c__DisplayClass44_1() { }

		[Address(RVA = "0x10DF880", Offset = "0x10DF880", Length = "0x298")]
		[Token(Token = "0x600012C")]
		internal void <LoadUsers>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000037")]
	private sealed class <>c__DisplayClass45_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400009D")]
		public Action<Achievement[]> callback; //Field offset: 0x10

		[Address(RVA = "0x10D7D68", Offset = "0x10D7D68", Length = "0x8")]
		[Token(Token = "0x600012D")]
		public <>c__DisplayClass45_0() { }

		[Address(RVA = "0x10DFB18", Offset = "0x10DFB18", Length = "0xD28")]
		[Token(Token = "0x600012E")]
		internal void <LoadAchievements>b__0(AndroidJavaObject annotatedData) { }

		[Address(RVA = "0x10E095C", Offset = "0x10E095C", Length = "0x1BC")]
		[Token(Token = "0x600012F")]
		internal void <LoadAchievements>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000038")]
	private sealed class <>c__DisplayClass53_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400009E")]
		public Action<LeaderboardScoreData> callback; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400009F")]
		public AndroidClient <>4__this; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000A0")]
		public string leaderboardId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000A1")]
		public LeaderboardCollection collection; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000A2")]
		public LeaderboardTimeSpan timeSpan; //Field offset: 0x2C

		[Address(RVA = "0x10D9B34", Offset = "0x10D9B34", Length = "0x8")]
		[Token(Token = "0x6000130")]
		public <>c__DisplayClass53_0() { }

		[Address(RVA = "0x10E0B18", Offset = "0x10E0B18", Length = "0x390")]
		[Token(Token = "0x6000131")]
		internal void <LoadScores>b__0(AndroidJavaObject annotatedData) { }

		[Address(RVA = "0x10E0EA8", Offset = "0x10E0EA8", Length = "0x248")]
		[Token(Token = "0x6000132")]
		internal void <LoadScores>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000039")]
	private sealed class <>c__DisplayClass53_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000A3")]
		public AndroidJavaObject exception; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000A4")]
		public <>c__DisplayClass53_0 CS$<>8__locals1; //Field offset: 0x18

		[Address(RVA = "0x10E10F0", Offset = "0x10E10F0", Length = "0x8")]
		[Token(Token = "0x6000133")]
		public <>c__DisplayClass53_1() { }

		[Address(RVA = "0x10E10F8", Offset = "0x10E10F8", Length = "0x1A0")]
		[Token(Token = "0x6000134")]
		internal void <LoadScores>b__2(bool resolutionRequired) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200003A")]
	private sealed class <>c__DisplayClass54_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000A5")]
		public Action<LeaderboardScoreData> callback; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000A6")]
		public AndroidClient <>4__this; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000A7")]
		public ScorePageToken token; //Field offset: 0x20

		[Address(RVA = "0x10DA0B8", Offset = "0x10DA0B8", Length = "0x8")]
		[Token(Token = "0x6000135")]
		public <>c__DisplayClass54_0() { }

		[Address(RVA = "0x10E1298", Offset = "0x10E1298", Length = "0x3A0")]
		[Token(Token = "0x6000136")]
		internal void <LoadMoreScores>b__0(AndroidJavaObject annotatedData) { }

		[Address(RVA = "0x10E1638", Offset = "0x10E1638", Length = "0x250")]
		[Token(Token = "0x6000137")]
		internal void <LoadMoreScores>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200003B")]
	private sealed class <>c__DisplayClass54_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000A8")]
		public AndroidJavaObject exception; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000A9")]
		public <>c__DisplayClass54_0 CS$<>8__locals1; //Field offset: 0x18

		[Address(RVA = "0x10E1888", Offset = "0x10E1888", Length = "0x8")]
		[Token(Token = "0x6000138")]
		public <>c__DisplayClass54_1() { }

		[Address(RVA = "0x10E1890", Offset = "0x10E1890", Length = "0x1A8")]
		[Token(Token = "0x6000139")]
		internal void <LoadMoreScores>b__2(bool resolutionRequired) { }

	}

	[Token(Token = "0x2000021")]
	private enum AuthState
	{
		Unauthenticated = 0,
		Authenticated = 1,
	}

	[Token(Token = "0x4000061")]
	private static readonly string PlayGamesSdkClassName; //Field offset: 0x0
	[Token(Token = "0x4000069")]
	private static string TasksClassName; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400005F")]
	private readonly object GameServicesLock; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000060")]
	private readonly object AuthStateLock; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000062")]
	private ISavedGameClient mSavedGameClient; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000063")]
	private IEventsClient mEventsClient; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000064")]
	private Player mUser; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000065")]
	private AuthState mAuthState; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000066")]
	private IUserProfile[] mFriends; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000067")]
	private LoadFriendsStatus mLastLoadFriendsStatus; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000068")]
	private AndroidJavaClass mGamesClass; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400006A")]
	private AndroidJavaObject mFriendsResolutionException; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400006B")]
	private readonly int mLeaderboardMaxResults; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400006C")]
	private readonly int mFriendsMaxResults; //Field offset: 0x64

	[Address(RVA = "0x10DBA88", Offset = "0x10DBA88", Length = "0x8C")]
	[Token(Token = "0x60000F9")]
	private static AndroidClient() { }

	[Address(RVA = "0x10D3170", Offset = "0x10D3170", Length = "0x158")]
	[Token(Token = "0x60000C6")]
	internal AndroidClient() { }

	[Address(RVA = "0x10D5D44", Offset = "0x10D5D44", Length = "0x4C0")]
	[Token(Token = "0x60000DB")]
	public override void AskForLoadFriendsResolution(Action<UIStatus> callback) { }

	[Address(RVA = "0xEF1380", Offset = "0xEF1380", Length = "0x98")]
	[Token(Token = "0x60000D1")]
	private static Action<T1, T2> AsOnGameThreadCallback(Action<T1, T2> toInvokeOnGameThread) { }

	[Address(RVA = "0xEF11E4", Offset = "0xEF11E4", Length = "0x19C")]
	[Token(Token = "0x60000CE")]
	private static Action<T> AsOnGameThreadCallback(Action<T> callback) { }

	[Address(RVA = "0x10D3824", Offset = "0x10D3824", Length = "0xC")]
	[Token(Token = "0x60000C8")]
	public override void Authenticate(Action<SignInStatus> callback) { }

	[Address(RVA = "0x10D3830", Offset = "0x10D3830", Length = "0x584")]
	[Token(Token = "0x60000CA")]
	private void Authenticate(bool isAutoSignIn, Action<SignInStatus> callback) { }

	[Address(RVA = "0x10DA0D8", Offset = "0x10DA0D8", Length = "0x1188")]
	[Token(Token = "0x60000EE")]
	private LeaderboardScoreData CreateLeaderboardScoreData(string leaderboardId, LeaderboardCollection collection, LeaderboardTimeSpan timespan, ResponseStatus status, AndroidJavaObject leaderboardScoresJava) { }

	[Address(RVA = "0x10D7D70", Offset = "0x10D7D70", Length = "0xE8")]
	[Token(Token = "0x60000F3")]
	private AndroidJavaObject getAchievementsClient() { }

	[Address(RVA = "0x10DB9C0", Offset = "0x10DB9C0", Length = "0xC8")]
	[Token(Token = "0x60000F2")]
	public override IEventsClient GetEventsClient() { }

	[Address(RVA = "0x10D6EFC", Offset = "0x10D6EFC", Length = "0x8")]
	[Token(Token = "0x60000DE")]
	public override IUserProfile[] GetFriends() { }

	[Address(RVA = "0x10D6B50", Offset = "0x10D6B50", Length = "0x3A4")]
	[Token(Token = "0x60000DD")]
	public override void GetFriendsListVisibility(bool forceReload, Action<FriendsListVisibilityStatus> callback) { }

	[Address(RVA = "0x10D3DC8", Offset = "0x10D3DC8", Length = "0xE8")]
	[Token(Token = "0x60000F7")]
	private AndroidJavaObject getGamesSignInClient() { }

	[Address(RVA = "0x10D5D3C", Offset = "0x10D5D3C", Length = "0x8")]
	[Token(Token = "0x60000DA")]
	public override LoadFriendsStatus GetLastLoadFriendsStatus() { }

	[Address(RVA = "0x10D9B3C", Offset = "0x10D9B3C", Length = "0xE8")]
	[Token(Token = "0x60000F5")]
	private AndroidJavaObject getLeaderboardsClient() { }

	[Address(RVA = "0x10D47E8", Offset = "0x10D47E8", Length = "0xE8")]
	[Token(Token = "0x60000F4")]
	private AndroidJavaObject getPlayersClient() { }

	[Address(RVA = "0x10D6FC4", Offset = "0x10D6FC4", Length = "0x390")]
	[Token(Token = "0x60000E2")]
	public override void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) { }

	[Address(RVA = "0x10D735C", Offset = "0x10D735C", Length = "0xE8")]
	[Token(Token = "0x60000F6")]
	private AndroidJavaObject getPlayerStatsClient() { }

	[Address(RVA = "0x10D5158", Offset = "0x10D5158", Length = "0xE8")]
	[Token(Token = "0x60000F8")]
	private AndroidJavaObject getRecallClient() { }

	[Address(RVA = "0x10DB8F8", Offset = "0x10DB8F8", Length = "0xC8")]
	[Token(Token = "0x60000F1")]
	public override ISavedGameClient GetSavedGameClient() { }

	[Address(RVA = "0x10D6F44", Offset = "0x10D6F44", Length = "0x40")]
	[Token(Token = "0x60000E0")]
	public override string GetUserDisplayName() { }

	[Address(RVA = "0x10D6F04", Offset = "0x10D6F04", Length = "0x40")]
	[Token(Token = "0x60000DF")]
	public override string GetUserId() { }

	[Address(RVA = "0x10D6F84", Offset = "0x10D6F84", Length = "0x40")]
	[Token(Token = "0x60000E1")]
	public override string GetUserImageUrl() { }

	[Address(RVA = "0x10D82F8", Offset = "0x10D82F8", Length = "0x2A8")]
	[Token(Token = "0x60000E7")]
	public override void IncrementAchievement(string achId, int steps, Action<Boolean> callback) { }

	[Address(RVA = "0x10D3484", Offset = "0x10D3484", Length = "0x204")]
	[Token(Token = "0x60000C7")]
	private static void InitializeSdk() { }

	[Address(RVA = "0x10D5240", Offset = "0x10D5240", Length = "0xDC")]
	[Token(Token = "0x60000CF")]
	private static void InvokeCallbackOnGameThread(Action callback) { }

	[Address(RVA = "0xEF1418", Offset = "0xEF1418", Length = "0x1C8")]
	[Token(Token = "0x60000D0")]
	private static void InvokeCallbackOnGameThread(Action<T> callback, T data) { }

	[Address(RVA = "0xEF15E0", Offset = "0xEF15E0", Length = "0x238")]
	[Token(Token = "0x60000D2")]
	private static void InvokeCallbackOnGameThread(Action<T1, T2> callback, T1 t1, T2 t2) { }

	[Address(RVA = "0x10D5B94", Offset = "0x10D5B94", Length = "0x1A8")]
	[Token(Token = "0x60000D9")]
	private static bool IsApiException(AndroidJavaObject exception) { }

	[Address(RVA = "0x10D54E0", Offset = "0x10D54E0", Length = "0xD0")]
	[Token(Token = "0x60000D3")]
	public override bool IsAuthenticated() { }

	[Address(RVA = "0x10D8CD8", Offset = "0x10D8CD8", Length = "0x8")]
	[Token(Token = "0x60000EA")]
	public override int LeaderboardMaxResults() { }

	[Address(RVA = "0x10D79D8", Offset = "0x10D79D8", Length = "0x390")]
	[Token(Token = "0x60000E4")]
	public override void LoadAchievements(Action<Achievement[]> callback) { }

	[Address(RVA = "0x10D55C8", Offset = "0x10D55C8", Length = "0xDC")]
	[Token(Token = "0x60000D5")]
	private void LoadAllFriends(int pageSize, bool forceReload, bool loadMore, Action<Boolean> callback) { }

	[Address(RVA = "0x10D5B6C", Offset = "0x10D5B6C", Length = "0x10")]
	[Token(Token = "0x60000D6")]
	public override void LoadFriends(int pageSize, bool forceReload, Action<LoadFriendsStatus> callback) { }

	[Address(RVA = "0x10D55B0", Offset = "0x10D55B0", Length = "0x18")]
	[Token(Token = "0x60000D4")]
	public override void LoadFriends(Action<Boolean> callback) { }

	[Address(RVA = "0x10D56AC", Offset = "0x10D56AC", Length = "0x4C0")]
	[Token(Token = "0x60000D8")]
	private void LoadFriendsPaginated(int pageSize, bool isLoadMore, bool forceReload, Action<LoadFriendsStatus> callback) { }

	[Address(RVA = "0x10D5B7C", Offset = "0x10D5B7C", Length = "0x10")]
	[Token(Token = "0x60000D7")]
	public override void LoadMoreFriends(int pageSize, Action<LoadFriendsStatus> callback) { }

	[Address(RVA = "0x10D9C48", Offset = "0x10D9C48", Length = "0x470")]
	[Token(Token = "0x60000ED")]
	public override void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) { }

	[Address(RVA = "0x10D9640", Offset = "0x10D9640", Length = "0x4F4")]
	[Token(Token = "0x60000EC")]
	public override void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) { }

	[Address(RVA = "0x10D7444", Offset = "0x10D7444", Length = "0x584")]
	[Token(Token = "0x60000E3")]
	public override void LoadUsers(String[] userIds, Action<IUserProfile[]> callback) { }

	[Address(RVA = "0x10D3DB4", Offset = "0x10D3DB4", Length = "0xC")]
	[Token(Token = "0x60000C9")]
	public override void ManuallyAuthenticate(Action<SignInStatus> callback) { }

	[Address(RVA = "0x10D4D80", Offset = "0x10D4D80", Length = "0x3D0")]
	[Token(Token = "0x60000CD")]
	public override void RequestRecallAccessToken(Action<RecallAccess> callback) { }

	[Address(RVA = "0x10D48D0", Offset = "0x10D48D0", Length = "0x4A8")]
	[Token(Token = "0x60000CC")]
	public override void RequestServerSideAccess(bool forceRefreshToken, Action<String> callback) { }

	[Address(RVA = "0x10D80A8", Offset = "0x10D80A8", Length = "0x250")]
	[Token(Token = "0x60000E6")]
	public override void RevealAchievement(string achId, Action<Boolean> callback) { }

	[Address(RVA = "0x10D85A0", Offset = "0x10D85A0", Length = "0x2A8")]
	[Token(Token = "0x60000E8")]
	public override void SetStepsAtLeast(string achId, int steps, Action<Boolean> callback) { }

	[Address(RVA = "0x10D8848", Offset = "0x10D8848", Length = "0xD0")]
	[Token(Token = "0x60000E9")]
	public override void ShowAchievementsUI(Action<UIStatus> callback) { }

	[Address(RVA = "0x10D661C", Offset = "0x10D661C", Length = "0x9C")]
	[Token(Token = "0x60000DC")]
	public override void ShowCompareProfileWithAlternativeNameHintsUI(string playerId, string otherPlayerInGameName, string currentPlayerInGameName, Action<UIStatus> callback) { }

	[Address(RVA = "0x10D8CE0", Offset = "0x10D8CE0", Length = "0x128")]
	[Token(Token = "0x60000EB")]
	public override void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) { }

	[Address(RVA = "0x10D4034", Offset = "0x10D4034", Length = "0x7AC")]
	[Token(Token = "0x60000CB")]
	private void SignInOnResult(bool isAuthenticated, Action<SignInStatus> callback) { }

	[Address(RVA = "0x10DB368", Offset = "0x10DB368", Length = "0x2A4")]
	[Token(Token = "0x60000EF")]
	public override void SubmitScore(string leaderboardId, long score, Action<Boolean> callback) { }

	[Address(RVA = "0x10DB60C", Offset = "0x10DB60C", Length = "0x2EC")]
	[Token(Token = "0x60000F0")]
	public override void SubmitScore(string leaderboardId, long score, string metadata, Action<Boolean> callback) { }

	[Address(RVA = "0x10D7E58", Offset = "0x10D7E58", Length = "0x250")]
	[Token(Token = "0x60000E5")]
	public override void UnlockAchievement(string achId, Action<Boolean> callback) { }

}

