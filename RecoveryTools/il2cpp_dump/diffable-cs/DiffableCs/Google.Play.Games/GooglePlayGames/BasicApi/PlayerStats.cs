namespace GooglePlayGames.BasicApi;

[Token(Token = "0x2000083")]
public class PlayerStats
{
	[Token(Token = "0x4000174")]
	private static float UNSET_VALUE; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000175")]
	private bool mValid; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000176")]
	private int mNumberOfPurchases; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000177")]
	private float mAvgSessionLength; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000178")]
	private int mDaysSinceLastPlayed; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000179")]
	private int mNumberOfSessions; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400017A")]
	private float mSessPercentile; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400017B")]
	private float mSpendPercentile; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400017C")]
	private float mSpendProbability; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400017D")]
	private float mChurnProbability; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400017E")]
	private float mHighSpenderProbability; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400017F")]
	private float mTotalSpendNext28Days; //Field offset: 0x38

	[Token(Token = "0x17000059")]
	public float AvgSessionLength
	{
		[Address(RVA = "0x10F2448", Offset = "0x10F2448", Length = "0x8")]
		[Token(Token = "0x600029A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005F")]
	public float ChurnProbability
	{
		[Address(RVA = "0x10F2478", Offset = "0x10F2478", Length = "0x8")]
		[Token(Token = "0x60002A0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005A")]
	public int DaysSinceLastPlayed
	{
		[Address(RVA = "0x10F2450", Offset = "0x10F2450", Length = "0x8")]
		[Token(Token = "0x600029B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000060")]
	public float HighSpenderProbability
	{
		[Address(RVA = "0x10F2480", Offset = "0x10F2480", Length = "0x8")]
		[Token(Token = "0x60002A1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000058")]
	public int NumberOfPurchases
	{
		[Address(RVA = "0x10F2440", Offset = "0x10F2440", Length = "0x8")]
		[Token(Token = "0x6000299")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005B")]
	public int NumberOfSessions
	{
		[Address(RVA = "0x10F2458", Offset = "0x10F2458", Length = "0x8")]
		[Token(Token = "0x600029C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005C")]
	public float SessPercentile
	{
		[Address(RVA = "0x10F2460", Offset = "0x10F2460", Length = "0x8")]
		[Token(Token = "0x600029D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005D")]
	public float SpendPercentile
	{
		[Address(RVA = "0x10F2468", Offset = "0x10F2468", Length = "0x8")]
		[Token(Token = "0x600029E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005E")]
	public float SpendProbability
	{
		[Address(RVA = "0x10F2470", Offset = "0x10F2470", Length = "0x8")]
		[Token(Token = "0x600029F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000061")]
	public float TotalSpendNext28Days
	{
		[Address(RVA = "0x10F2488", Offset = "0x10F2488", Length = "0x8")]
		[Token(Token = "0x60002A2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000057")]
	public bool Valid
	{
		[Address(RVA = "0x10F2438", Offset = "0x10F2438", Length = "0x8")]
		[Token(Token = "0x6000298")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10F28B0", Offset = "0x10F28B0", Length = "0x4C")]
	[Token(Token = "0x60002AC")]
	private static PlayerStats() { }

	[Address(RVA = "0x10DF1D8", Offset = "0x10DF1D8", Length = "0x90")]
	[Token(Token = "0x6000296")]
	public PlayerStats(int numberOfPurchases, float avgSessionLength, int daysSinceLastPlayed, int numberOfSessions, float sessPercentile, float spendPercentile, float spendProbability, float churnProbability, float highSpenderProbability, float totalSpendNext28Days) { }

	[Address(RVA = "0x10CF2E4", Offset = "0x10CF2E4", Length = "0x1C")]
	[Token(Token = "0x6000297")]
	public PlayerStats() { }

	[Address(RVA = "0x10F2448", Offset = "0x10F2448", Length = "0x8")]
	[Token(Token = "0x600029A")]
	public float get_AvgSessionLength() { }

	[Address(RVA = "0x10F2478", Offset = "0x10F2478", Length = "0x8")]
	[Token(Token = "0x60002A0")]
	public float get_ChurnProbability() { }

	[Address(RVA = "0x10F2450", Offset = "0x10F2450", Length = "0x8")]
	[Token(Token = "0x600029B")]
	public int get_DaysSinceLastPlayed() { }

	[Address(RVA = "0x10F2480", Offset = "0x10F2480", Length = "0x8")]
	[Token(Token = "0x60002A1")]
	public float get_HighSpenderProbability() { }

	[Address(RVA = "0x10F2440", Offset = "0x10F2440", Length = "0x8")]
	[Token(Token = "0x6000299")]
	public int get_NumberOfPurchases() { }

	[Address(RVA = "0x10F2458", Offset = "0x10F2458", Length = "0x8")]
	[Token(Token = "0x600029C")]
	public int get_NumberOfSessions() { }

	[Address(RVA = "0x10F2460", Offset = "0x10F2460", Length = "0x8")]
	[Token(Token = "0x600029D")]
	public float get_SessPercentile() { }

	[Address(RVA = "0x10F2468", Offset = "0x10F2468", Length = "0x8")]
	[Token(Token = "0x600029E")]
	public float get_SpendPercentile() { }

	[Address(RVA = "0x10F2470", Offset = "0x10F2470", Length = "0x8")]
	[Token(Token = "0x600029F")]
	public float get_SpendProbability() { }

	[Address(RVA = "0x10F2488", Offset = "0x10F2488", Length = "0x8")]
	[Token(Token = "0x60002A2")]
	public float get_TotalSpendNext28Days() { }

	[Address(RVA = "0x10F2438", Offset = "0x10F2438", Length = "0x8")]
	[Token(Token = "0x6000298")]
	public bool get_Valid() { }

	[Address(RVA = "0x10F2510", Offset = "0x10F2510", Length = "0x70")]
	[Token(Token = "0x60002A4")]
	public bool HasAvgSessionLength() { }

	[Address(RVA = "0x10F2760", Offset = "0x10F2760", Length = "0x70")]
	[Token(Token = "0x60002A9")]
	public bool HasChurnProbability() { }

	[Address(RVA = "0x10F2580", Offset = "0x10F2580", Length = "0x80")]
	[Token(Token = "0x60002A5")]
	public bool HasDaysSinceLastPlayed() { }

	[Address(RVA = "0x10F27D0", Offset = "0x10F27D0", Length = "0x70")]
	[Token(Token = "0x60002AA")]
	public bool HasHighSpenderProbability() { }

	[Address(RVA = "0x10F2490", Offset = "0x10F2490", Length = "0x80")]
	[Token(Token = "0x60002A3")]
	public bool HasNumberOfPurchases() { }

	[Address(RVA = "0x10F2600", Offset = "0x10F2600", Length = "0x80")]
	[Token(Token = "0x60002A6")]
	public bool HasNumberOfSessions() { }

	[Address(RVA = "0x10F2680", Offset = "0x10F2680", Length = "0x70")]
	[Token(Token = "0x60002A7")]
	public bool HasSessPercentile() { }

	[Address(RVA = "0x10F26F0", Offset = "0x10F26F0", Length = "0x70")]
	[Token(Token = "0x60002A8")]
	public bool HasSpendPercentile() { }

	[Address(RVA = "0x10F2840", Offset = "0x10F2840", Length = "0x70")]
	[Token(Token = "0x60002AB")]
	public bool HasTotalSpendNext28Days() { }

}

