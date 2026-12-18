namespace GooglePlayGames;

[Token(Token = "0x2000007")]
public class PlayGamesLeaderboard : ILeaderboard
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001E")]
	private string mId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001F")]
	private UserScope mUserScope; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000020")]
	private Range mRange; //Field offset: 0x1C
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000021")]
	private TimeScope mTimeScope; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000022")]
	private String[] mFilteredUserIds; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000023")]
	private bool mLoading; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000024")]
	private IScore mLocalUserScore; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000025")]
	private uint mMaxRange; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000026")]
	private List<PlayGamesScore> mScoreList; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000027")]
	private string mTitle; //Field offset: 0x50

	[Token(Token = "0x1700000F")]
	public override string id
	{
		[Address(RVA = "0x10CCCA8", Offset = "0x10CCCA8", Length = "0x8")]
		[Token(Token = "0x6000025")]
		 get { } //Length: 8
		[Address(RVA = "0x10CCCB0", Offset = "0x10CCCB0", Length = "0x8")]
		[Token(Token = "0x6000026")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public internal override bool loading
	{
		[Address(RVA = "0x10CCC98", Offset = "0x10CCC98", Length = "0x8")]
		[Token(Token = "0x6000023")]
		 get { } //Length: 8
		[Address(RVA = "0x10CCCA0", Offset = "0x10CCCA0", Length = "0x8")]
		[Token(Token = "0x6000024")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000013")]
	public override IScore localUserScore
	{
		[Address(RVA = "0x10CCCE8", Offset = "0x10CCCE8", Length = "0x8")]
		[Token(Token = "0x600002D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public override uint maxRange
	{
		[Address(RVA = "0x10CCCF0", Offset = "0x10CCCF0", Length = "0x8")]
		[Token(Token = "0x600002E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public override Range range
	{
		[Address(RVA = "0x10CCCC8", Offset = "0x10CCCC8", Length = "0x8")]
		[Token(Token = "0x6000029")]
		 get { } //Length: 8
		[Address(RVA = "0x10CCCD0", Offset = "0x10CCCD0", Length = "0x8")]
		[Token(Token = "0x600002A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000017")]
	public int ScoreCount
	{
		[Address(RVA = "0x10CD25C", Offset = "0x10CD25C", Length = "0x48")]
		[Token(Token = "0x6000036")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000015")]
	public override IScore[] scores
	{
		[Address(RVA = "0x10CCCF8", Offset = "0x10CCCF8", Length = "0x98")]
		[Token(Token = "0x600002F")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000012")]
	public override TimeScope timeScope
	{
		[Address(RVA = "0x10CCCD8", Offset = "0x10CCCD8", Length = "0x8")]
		[Token(Token = "0x600002B")]
		 get { } //Length: 8
		[Address(RVA = "0x10CCCE0", Offset = "0x10CCCE0", Length = "0x8")]
		[Token(Token = "0x600002C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	public override string title
	{
		[Address(RVA = "0x10CCD90", Offset = "0x10CCD90", Length = "0x8")]
		[Token(Token = "0x6000030")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public override UserScope userScope
	{
		[Address(RVA = "0x10CCCB8", Offset = "0x10CCCB8", Length = "0x8")]
		[Token(Token = "0x6000027")]
		 get { } //Length: 8
		[Address(RVA = "0x10CCCC0", Offset = "0x10CCCC0", Length = "0x8")]
		[Token(Token = "0x6000028")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x10CC624", Offset = "0x10CC624", Length = "0x88")]
	[Token(Token = "0x6000020")]
	public PlayGamesLeaderboard(string id) { }

	[Address(RVA = "0x10CD104", Offset = "0x10CD104", Length = "0xE0")]
	[Token(Token = "0x6000035")]
	internal int AddScore(PlayGamesScore score) { }

	[Address(RVA = "0x10CCCA8", Offset = "0x10CCCA8", Length = "0x8")]
	[Token(Token = "0x6000025")]
	public override string get_id() { }

	[Address(RVA = "0x10CCC98", Offset = "0x10CCC98", Length = "0x8")]
	[Token(Token = "0x6000023")]
	public override bool get_loading() { }

	[Address(RVA = "0x10CCCE8", Offset = "0x10CCCE8", Length = "0x8")]
	[Token(Token = "0x600002D")]
	public override IScore get_localUserScore() { }

	[Address(RVA = "0x10CCCF0", Offset = "0x10CCCF0", Length = "0x8")]
	[Token(Token = "0x600002E")]
	public override uint get_maxRange() { }

	[Address(RVA = "0x10CCCC8", Offset = "0x10CCCC8", Length = "0x8")]
	[Token(Token = "0x6000029")]
	public override Range get_range() { }

	[Address(RVA = "0x10CD25C", Offset = "0x10CD25C", Length = "0x48")]
	[Token(Token = "0x6000036")]
	public int get_ScoreCount() { }

	[Address(RVA = "0x10CCCF8", Offset = "0x10CCCF8", Length = "0x98")]
	[Token(Token = "0x600002F")]
	public override IScore[] get_scores() { }

	[Address(RVA = "0x10CCCD8", Offset = "0x10CCCD8", Length = "0x8")]
	[Token(Token = "0x600002B")]
	public override TimeScope get_timeScope() { }

	[Address(RVA = "0x10CCD90", Offset = "0x10CCD90", Length = "0x8")]
	[Token(Token = "0x6000030")]
	public override string get_title() { }

	[Address(RVA = "0x10CCCB8", Offset = "0x10CCCB8", Length = "0x8")]
	[Token(Token = "0x6000027")]
	public override UserScope get_userScope() { }

	[Address(RVA = "0x10CD1E4", Offset = "0x10CD1E4", Length = "0x68")]
	[Token(Token = "0x6000037")]
	internal bool HasAllScores() { }

	[Address(RVA = "0x10CC6B4", Offset = "0x10CC6B4", Length = "0x30")]
	[Token(Token = "0x6000022")]
	public override void LoadScores(Action<Boolean> callback) { }

	[Address(RVA = "0x10CCCB0", Offset = "0x10CCCB0", Length = "0x8")]
	[Token(Token = "0x6000026")]
	public override void set_id(string value) { }

	[Address(RVA = "0x10CCCA0", Offset = "0x10CCCA0", Length = "0x8")]
	[Token(Token = "0x6000024")]
	internal void set_loading(bool value) { }

	[Address(RVA = "0x10CCCD0", Offset = "0x10CCCD0", Length = "0x8")]
	[Token(Token = "0x600002A")]
	public override void set_range(Range value) { }

	[Address(RVA = "0x10CCCE0", Offset = "0x10CCCE0", Length = "0x8")]
	[Token(Token = "0x600002C")]
	public override void set_timeScope(TimeScope value) { }

	[Address(RVA = "0x10CCCC0", Offset = "0x10CCCC0", Length = "0x8")]
	[Token(Token = "0x6000028")]
	public override void set_userScope(UserScope value) { }

	[Address(RVA = "0x10CCD98", Offset = "0x10CCD98", Length = "0x1F4")]
	[Token(Token = "0x6000031")]
	internal bool SetFromData(LeaderboardScoreData data) { }

	[Address(RVA = "0x10CD254", Offset = "0x10CD254", Length = "0x8")]
	[Token(Token = "0x6000034")]
	internal void SetLocalUserScore(PlayGamesScore score) { }

	[Address(RVA = "0x10CD0AC", Offset = "0x10CD0AC", Length = "0x8")]
	[Token(Token = "0x6000032")]
	internal void SetMaxRange(ulong val) { }

	[Address(RVA = "0x10CD24C", Offset = "0x10CD24C", Length = "0x8")]
	[Token(Token = "0x6000033")]
	internal void SetTitle(string value) { }

	[Address(RVA = "0x10CC6AC", Offset = "0x10CC6AC", Length = "0x8")]
	[Token(Token = "0x6000021")]
	public override void SetUserFilter(String[] userIDs) { }

}

