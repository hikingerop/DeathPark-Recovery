namespace GooglePlayGames.BasicApi;

[Token(Token = "0x2000086")]
public class ScorePageToken
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000184")]
	private string mId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000185")]
	private object mInternalObject; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000186")]
	private LeaderboardCollection mCollection; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000187")]
	private LeaderboardTimeSpan mTimespan; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000188")]
	private ScorePageDirection mDirection; //Field offset: 0x28

	[Token(Token = "0x17000063")]
	public LeaderboardCollection Collection
	{
		[Address(RVA = "0x10F2984", Offset = "0x10F2984", Length = "0x8")]
		[Token(Token = "0x60002B1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000065")]
	public ScorePageDirection Direction
	{
		[Address(RVA = "0x10F2994", Offset = "0x10F2994", Length = "0x8")]
		[Token(Token = "0x60002B3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000067")]
	internal object InternalObject
	{
		[Address(RVA = "0x10F29A4", Offset = "0x10F29A4", Length = "0x8")]
		[Token(Token = "0x60002B5")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000066")]
	public string LeaderboardId
	{
		[Address(RVA = "0x10F299C", Offset = "0x10F299C", Length = "0x8")]
		[Token(Token = "0x60002B4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000064")]
	public LeaderboardTimeSpan TimeSpan
	{
		[Address(RVA = "0x10F298C", Offset = "0x10F298C", Length = "0x8")]
		[Token(Token = "0x60002B2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10F2934", Offset = "0x10F2934", Length = "0x50")]
	[Token(Token = "0x60002B0")]
	internal ScorePageToken(object internalObject, string id, LeaderboardCollection collection, LeaderboardTimeSpan timespan, ScorePageDirection direction) { }

	[Address(RVA = "0x10F2984", Offset = "0x10F2984", Length = "0x8")]
	[Token(Token = "0x60002B1")]
	public LeaderboardCollection get_Collection() { }

	[Address(RVA = "0x10F2994", Offset = "0x10F2994", Length = "0x8")]
	[Token(Token = "0x60002B3")]
	public ScorePageDirection get_Direction() { }

	[Address(RVA = "0x10F29A4", Offset = "0x10F29A4", Length = "0x8")]
	[Token(Token = "0x60002B5")]
	internal object get_InternalObject() { }

	[Address(RVA = "0x10F299C", Offset = "0x10F299C", Length = "0x8")]
	[Token(Token = "0x60002B4")]
	public string get_LeaderboardId() { }

	[Address(RVA = "0x10F298C", Offset = "0x10F298C", Length = "0x8")]
	[Token(Token = "0x60002B2")]
	public LeaderboardTimeSpan get_TimeSpan() { }

}

