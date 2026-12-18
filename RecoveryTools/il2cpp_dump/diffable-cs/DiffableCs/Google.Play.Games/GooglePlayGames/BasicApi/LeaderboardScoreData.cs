namespace GooglePlayGames.BasicApi;

[Token(Token = "0x2000080")]
public class LeaderboardScoreData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400016C")]
	private string mId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400016D")]
	private ResponseStatus mStatus; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400016E")]
	private ulong mApproxCount; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400016F")]
	private string mTitle; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000170")]
	private IScore mPlayerScore; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000171")]
	private ScorePageToken mPrevPage; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000172")]
	private ScorePageToken mNextPage; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000173")]
	private List<PlayGamesScore> mScores; //Field offset: 0x48

	[Token(Token = "0x17000050")]
	public internal ulong ApproximateCount
	{
		[Address(RVA = "0x10F2254", Offset = "0x10F2254", Length = "0x8")]
		[Token(Token = "0x6000285")]
		 get { } //Length: 8
		[Address(RVA = "0x10F225C", Offset = "0x10F225C", Length = "0x8")]
		[Token(Token = "0x6000286")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000052")]
	public internal string Id
	{
		[Address(RVA = "0x10F2274", Offset = "0x10F2274", Length = "0x8")]
		[Token(Token = "0x6000289")]
		 get { } //Length: 8
		[Address(RVA = "0x10F227C", Offset = "0x10F227C", Length = "0x8")]
		[Token(Token = "0x600028A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000056")]
	public internal ScorePageToken NextPageToken
	{
		[Address(RVA = "0x10F22A4", Offset = "0x10F22A4", Length = "0x8")]
		[Token(Token = "0x6000291")]
		 get { } //Length: 8
		[Address(RVA = "0x10F22AC", Offset = "0x10F22AC", Length = "0x8")]
		[Token(Token = "0x6000292")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000053")]
	public internal IScore PlayerScore
	{
		[Address(RVA = "0x10F2284", Offset = "0x10F2284", Length = "0x8")]
		[Token(Token = "0x600028B")]
		 get { } //Length: 8
		[Address(RVA = "0x10F228C", Offset = "0x10F228C", Length = "0x8")]
		[Token(Token = "0x600028C")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000055")]
	public internal ScorePageToken PrevPageToken
	{
		[Address(RVA = "0x10F2294", Offset = "0x10F2294", Length = "0x8")]
		[Token(Token = "0x600028F")]
		 get { } //Length: 8
		[Address(RVA = "0x10F229C", Offset = "0x10F229C", Length = "0x8")]
		[Token(Token = "0x6000290")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000054")]
	public IScore[] Scores
	{
		[Address(RVA = "0x10CD0B4", Offset = "0x10CD0B4", Length = "0x50")]
		[Token(Token = "0x600028D")]
		 get { } //Length: 80
	}

	[Token(Token = "0x1700004F")]
	public internal ResponseStatus Status
	{
		[Address(RVA = "0x10F2244", Offset = "0x10F2244", Length = "0x8")]
		[Token(Token = "0x6000283")]
		 get { } //Length: 8
		[Address(RVA = "0x10F224C", Offset = "0x10F224C", Length = "0x8")]
		[Token(Token = "0x6000284")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000051")]
	public internal string Title
	{
		[Address(RVA = "0x10F2264", Offset = "0x10F2264", Length = "0x8")]
		[Token(Token = "0x6000287")]
		 get { } //Length: 8
		[Address(RVA = "0x10F226C", Offset = "0x10F226C", Length = "0x8")]
		[Token(Token = "0x6000288")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700004E")]
	public bool Valid
	{
		[Address(RVA = "0x10CCF8C", Offset = "0x10CCF8C", Length = "0x14")]
		[Token(Token = "0x6000282")]
		 get { } //Length: 20
	}

	[Address(RVA = "0x10F21BC", Offset = "0x10F21BC", Length = "0x88")]
	[Token(Token = "0x6000280")]
	internal LeaderboardScoreData(string leaderboardId) { }

	[Address(RVA = "0x10D08C4", Offset = "0x10D08C4", Length = "0x98")]
	[Token(Token = "0x6000281")]
	internal LeaderboardScoreData(string leaderboardId, ResponseStatus status) { }

	[Address(RVA = "0x10DB2F4", Offset = "0x10DB2F4", Length = "0x74")]
	[Token(Token = "0x600028E")]
	internal int AddScore(PlayGamesScore score) { }

	[Address(RVA = "0x10F2254", Offset = "0x10F2254", Length = "0x8")]
	[Token(Token = "0x6000285")]
	public ulong get_ApproximateCount() { }

	[Address(RVA = "0x10F2274", Offset = "0x10F2274", Length = "0x8")]
	[Token(Token = "0x6000289")]
	public string get_Id() { }

	[Address(RVA = "0x10F22A4", Offset = "0x10F22A4", Length = "0x8")]
	[Token(Token = "0x6000291")]
	public ScorePageToken get_NextPageToken() { }

	[Address(RVA = "0x10F2284", Offset = "0x10F2284", Length = "0x8")]
	[Token(Token = "0x600028B")]
	public IScore get_PlayerScore() { }

	[Address(RVA = "0x10F2294", Offset = "0x10F2294", Length = "0x8")]
	[Token(Token = "0x600028F")]
	public ScorePageToken get_PrevPageToken() { }

	[Address(RVA = "0x10CD0B4", Offset = "0x10CD0B4", Length = "0x50")]
	[Token(Token = "0x600028D")]
	public IScore[] get_Scores() { }

	[Address(RVA = "0x10F2244", Offset = "0x10F2244", Length = "0x8")]
	[Token(Token = "0x6000283")]
	public ResponseStatus get_Status() { }

	[Address(RVA = "0x10F2264", Offset = "0x10F2264", Length = "0x8")]
	[Token(Token = "0x6000287")]
	public string get_Title() { }

	[Address(RVA = "0x10CCF8C", Offset = "0x10CCF8C", Length = "0x14")]
	[Token(Token = "0x6000282")]
	public bool get_Valid() { }

	[Address(RVA = "0x10F225C", Offset = "0x10F225C", Length = "0x8")]
	[Token(Token = "0x6000286")]
	internal void set_ApproximateCount(ulong value) { }

	[Address(RVA = "0x10F227C", Offset = "0x10F227C", Length = "0x8")]
	[Token(Token = "0x600028A")]
	internal void set_Id(string value) { }

	[Address(RVA = "0x10F22AC", Offset = "0x10F22AC", Length = "0x8")]
	[Token(Token = "0x6000292")]
	internal void set_NextPageToken(ScorePageToken value) { }

	[Address(RVA = "0x10F228C", Offset = "0x10F228C", Length = "0x8")]
	[Token(Token = "0x600028C")]
	internal void set_PlayerScore(IScore value) { }

	[Address(RVA = "0x10F229C", Offset = "0x10F229C", Length = "0x8")]
	[Token(Token = "0x6000290")]
	internal void set_PrevPageToken(ScorePageToken value) { }

	[Address(RVA = "0x10F224C", Offset = "0x10F224C", Length = "0x8")]
	[Token(Token = "0x6000284")]
	internal void set_Status(ResponseStatus value) { }

	[Address(RVA = "0x10F226C", Offset = "0x10F226C", Length = "0x8")]
	[Token(Token = "0x6000288")]
	internal void set_Title(string value) { }

	[Address(RVA = "0x10F22B4", Offset = "0x10F22B4", Length = "0x184")]
	[Token(Token = "0x6000293")]
	public virtual string ToString() { }

}

