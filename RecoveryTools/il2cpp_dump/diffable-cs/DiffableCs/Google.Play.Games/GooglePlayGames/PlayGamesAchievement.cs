namespace GooglePlayGames;

[Token(Token = "0x2000006")]
internal class PlayGamesAchievement : IAchievement, IAchievementDescription
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400000E")]
	private readonly ReportProgress mProgressCallback; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000F")]
	private string mId; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000010")]
	private bool mIsIncremental; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000011")]
	private int mCurrentSteps; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000012")]
	private int mTotalSteps; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000013")]
	private double mPercentComplete; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000014")]
	private bool mCompleted; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000015")]
	private bool mHidden; //Field offset: 0x39
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000016")]
	private DateTime mLastModifiedTime; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000017")]
	private string mTitle; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000018")]
	private string mRevealedImageUrl; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000019")]
	private string mUnlockedImageUrl; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400001A")]
	private UnityWebRequest mImageFetcher; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400001B")]
	private Texture2D mImage; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400001C")]
	private string mDescription; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400001D")]
	private ulong mPoints; //Field offset: 0x78

	[Token(Token = "0x1700000B")]
	public override string achievedDescription
	{
		[Address(RVA = "0x10CC60C", Offset = "0x10CC60C", Length = "0x8")]
		[Token(Token = "0x600001D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000006")]
	public override bool completed
	{
		[Address(RVA = "0x10CC5E8", Offset = "0x10CC5E8", Length = "0x8")]
		[Token(Token = "0x6000018")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000003")]
	public int currentSteps
	{
		[Address(RVA = "0x10CC5C8", Offset = "0x10CC5C8", Length = "0x8")]
		[Token(Token = "0x6000014")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000007")]
	public override bool hidden
	{
		[Address(RVA = "0x10CC5F0", Offset = "0x10CC5F0", Length = "0x8")]
		[Token(Token = "0x6000019")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000001")]
	public override string id
	{
		[Address(RVA = "0x10CC5B0", Offset = "0x10CC5B0", Length = "0x8")]
		[Token(Token = "0x6000011")]
		 get { } //Length: 8
		[Address(RVA = "0x10CC5B8", Offset = "0x10CC5B8", Length = "0x8")]
		[Token(Token = "0x6000012")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000A")]
	public override Texture2D image
	{
		[Address(RVA = "0x10CC608", Offset = "0x10CC608", Length = "0x4")]
		[Token(Token = "0x600001C")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000002")]
	public bool isIncremental
	{
		[Address(RVA = "0x10CC5C0", Offset = "0x10CC5C0", Length = "0x8")]
		[Token(Token = "0x6000013")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000008")]
	public override DateTime lastReportedDate
	{
		[Address(RVA = "0x10CC5F8", Offset = "0x10CC5F8", Length = "0x8")]
		[Token(Token = "0x600001A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	public override double percentCompleted
	{
		[Address(RVA = "0x10CC5D8", Offset = "0x10CC5D8", Length = "0x8")]
		[Token(Token = "0x6000016")]
		 get { } //Length: 8
		[Address(RVA = "0x10CC5E0", Offset = "0x10CC5E0", Length = "0x8")]
		[Token(Token = "0x6000017")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public override int points
	{
		[Address(RVA = "0x10CC61C", Offset = "0x10CC61C", Length = "0x8")]
		[Token(Token = "0x600001F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	public override string title
	{
		[Address(RVA = "0x10CC600", Offset = "0x10CC600", Length = "0x8")]
		[Token(Token = "0x600001B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000004")]
	public int totalSteps
	{
		[Address(RVA = "0x10CC5D0", Offset = "0x10CC5D0", Length = "0x8")]
		[Token(Token = "0x6000015")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public override string unachievedDescription
	{
		[Address(RVA = "0x10CC614", Offset = "0x10CC614", Length = "0x8")]
		[Token(Token = "0x600001E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10CC13C", Offset = "0x10CC13C", Length = "0x78")]
	[Token(Token = "0x600000C")]
	internal PlayGamesAchievement() { }

	[Address(RVA = "0x10CC288", Offset = "0x10CC288", Length = "0x90")]
	[Token(Token = "0x600000D")]
	internal PlayGamesAchievement(ReportProgress progressCallback) { }

	[Address(RVA = "0x10CC318", Offset = "0x10CC318", Length = "0xC8")]
	[Token(Token = "0x600000E")]
	internal PlayGamesAchievement(Achievement ach) { }

	[Address(RVA = "0x10CC60C", Offset = "0x10CC60C", Length = "0x8")]
	[Token(Token = "0x600001D")]
	public override string get_achievedDescription() { }

	[Address(RVA = "0x10CC5E8", Offset = "0x10CC5E8", Length = "0x8")]
	[Token(Token = "0x6000018")]
	public override bool get_completed() { }

	[Address(RVA = "0x10CC5C8", Offset = "0x10CC5C8", Length = "0x8")]
	[Token(Token = "0x6000014")]
	public int get_currentSteps() { }

	[Address(RVA = "0x10CC5F0", Offset = "0x10CC5F0", Length = "0x8")]
	[Token(Token = "0x6000019")]
	public override bool get_hidden() { }

	[Address(RVA = "0x10CC5B0", Offset = "0x10CC5B0", Length = "0x8")]
	[Token(Token = "0x6000011")]
	public override string get_id() { }

	[Address(RVA = "0x10CC608", Offset = "0x10CC608", Length = "0x4")]
	[Token(Token = "0x600001C")]
	public override Texture2D get_image() { }

	[Address(RVA = "0x10CC5C0", Offset = "0x10CC5C0", Length = "0x8")]
	[Token(Token = "0x6000013")]
	public bool get_isIncremental() { }

	[Address(RVA = "0x10CC5F8", Offset = "0x10CC5F8", Length = "0x8")]
	[Token(Token = "0x600001A")]
	public override DateTime get_lastReportedDate() { }

	[Address(RVA = "0x10CC5D8", Offset = "0x10CC5D8", Length = "0x8")]
	[Token(Token = "0x6000016")]
	public override double get_percentCompleted() { }

	[Address(RVA = "0x10CC61C", Offset = "0x10CC61C", Length = "0x8")]
	[Token(Token = "0x600001F")]
	public override int get_points() { }

	[Address(RVA = "0x10CC600", Offset = "0x10CC600", Length = "0x8")]
	[Token(Token = "0x600001B")]
	public override string get_title() { }

	[Address(RVA = "0x10CC5D0", Offset = "0x10CC5D0", Length = "0x8")]
	[Token(Token = "0x6000015")]
	public int get_totalSteps() { }

	[Address(RVA = "0x10CC614", Offset = "0x10CC614", Length = "0x8")]
	[Token(Token = "0x600001E")]
	public override string get_unachievedDescription() { }

	[Address(RVA = "0x10CC498", Offset = "0x10CC498", Length = "0x118")]
	[Token(Token = "0x6000010")]
	private Texture2D LoadImage() { }

	[Address(RVA = "0x10CC468", Offset = "0x10CC468", Length = "0x30")]
	[Token(Token = "0x600000F")]
	public override void ReportProgress(Action<Boolean> callback) { }

	[Address(RVA = "0x10CC5B8", Offset = "0x10CC5B8", Length = "0x8")]
	[Token(Token = "0x6000012")]
	public override void set_id(string value) { }

	[Address(RVA = "0x10CC5E0", Offset = "0x10CC5E0", Length = "0x8")]
	[Token(Token = "0x6000017")]
	public override void set_percentCompleted(double value) { }

}

