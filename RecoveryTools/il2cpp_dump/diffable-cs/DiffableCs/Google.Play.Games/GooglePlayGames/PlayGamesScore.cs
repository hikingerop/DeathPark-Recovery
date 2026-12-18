namespace GooglePlayGames;

[Token(Token = "0x200001A")]
public class PlayGamesScore : IScore
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400004C")]
	private string mLbId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400004D")]
	private long mValue; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400004E")]
	private ulong mRank; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400004F")]
	private string mPlayerId; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000050")]
	private string mMetadata; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000051")]
	private DateTime mDate; //Field offset: 0x38

	[Token(Token = "0x17000028")]
	public override DateTime date
	{
		[Address(RVA = "0x10D26C0", Offset = "0x10D26C0", Length = "0x8")]
		[Token(Token = "0x60000A8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000029")]
	public override string formattedValue
	{
		[Address(RVA = "0x10D26C8", Offset = "0x10D26C8", Length = "0xC")]
		[Token(Token = "0x60000A9")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000026")]
	public override string leaderboardID
	{
		[Address(RVA = "0x10D26A0", Offset = "0x10D26A0", Length = "0x8")]
		[Token(Token = "0x60000A4")]
		 get { } //Length: 8
		[Address(RVA = "0x10D26A8", Offset = "0x10D26A8", Length = "0x8")]
		[Token(Token = "0x60000A5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002C")]
	public string metaData
	{
		[Address(RVA = "0x10D26E4", Offset = "0x10D26E4", Length = "0x8")]
		[Token(Token = "0x60000AC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002B")]
	public override int rank
	{
		[Address(RVA = "0x10D26DC", Offset = "0x10D26DC", Length = "0x8")]
		[Token(Token = "0x60000AB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002A")]
	public override string userID
	{
		[Address(RVA = "0x10D26D4", Offset = "0x10D26D4", Length = "0x8")]
		[Token(Token = "0x60000AA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000027")]
	public override long value
	{
		[Address(RVA = "0x10D26B0", Offset = "0x10D26B0", Length = "0x8")]
		[Token(Token = "0x60000A6")]
		 get { } //Length: 8
		[Address(RVA = "0x10D26B8", Offset = "0x10D26B8", Length = "0x8")]
		[Token(Token = "0x60000A7")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x10D25D0", Offset = "0x10D25D0", Length = "0x9C")]
	[Token(Token = "0x60000A2")]
	internal PlayGamesScore(DateTime date, string leaderboardId, ulong rank, string playerId, ulong value, string metadata) { }

	[Address(RVA = "0x10D26C0", Offset = "0x10D26C0", Length = "0x8")]
	[Token(Token = "0x60000A8")]
	public override DateTime get_date() { }

	[Address(RVA = "0x10D26C8", Offset = "0x10D26C8", Length = "0xC")]
	[Token(Token = "0x60000A9")]
	public override string get_formattedValue() { }

	[Address(RVA = "0x10D26A0", Offset = "0x10D26A0", Length = "0x8")]
	[Token(Token = "0x60000A4")]
	public override string get_leaderboardID() { }

	[Address(RVA = "0x10D26E4", Offset = "0x10D26E4", Length = "0x8")]
	[Token(Token = "0x60000AC")]
	public string get_metaData() { }

	[Address(RVA = "0x10D26DC", Offset = "0x10D26DC", Length = "0x8")]
	[Token(Token = "0x60000AB")]
	public override int get_rank() { }

	[Address(RVA = "0x10D26D4", Offset = "0x10D26D4", Length = "0x8")]
	[Token(Token = "0x60000AA")]
	public override string get_userID() { }

	[Address(RVA = "0x10D26B0", Offset = "0x10D26B0", Length = "0x8")]
	[Token(Token = "0x60000A6")]
	public override long get_value() { }

	[Address(RVA = "0x10D266C", Offset = "0x10D266C", Length = "0x34")]
	[Token(Token = "0x60000A3")]
	public override void ReportScore(Action<Boolean> callback) { }

	[Address(RVA = "0x10D26A8", Offset = "0x10D26A8", Length = "0x8")]
	[Token(Token = "0x60000A5")]
	public override void set_leaderboardID(string value) { }

	[Address(RVA = "0x10D26B8", Offset = "0x10D26B8", Length = "0x8")]
	[Token(Token = "0x60000A7")]
	public override void set_value(long value) { }

}

