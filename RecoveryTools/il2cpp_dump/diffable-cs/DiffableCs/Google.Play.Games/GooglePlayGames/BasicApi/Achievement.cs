namespace GooglePlayGames.BasicApi;

[Token(Token = "0x2000073")]
public class Achievement
{
	[Token(Token = "0x4000118")]
	private static readonly DateTime UnixEpoch; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000119")]
	private string mId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400011A")]
	private bool mIsIncremental; //Field offset: 0x18
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x400011B")]
	private bool mIsRevealed; //Field offset: 0x19
	[FieldOffset(Offset = "0x1A")]
	[Token(Token = "0x400011C")]
	private bool mIsUnlocked; //Field offset: 0x1A
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400011D")]
	private int mCurrentSteps; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400011E")]
	private int mTotalSteps; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400011F")]
	private string mDescription; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000120")]
	private string mName; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000121")]
	private long mLastModifiedTime; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000122")]
	private ulong mPoints; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000123")]
	private string mRevealedImageUrl; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000124")]
	private string mUnlockedImageUrl; //Field offset: 0x50

	[Token(Token = "0x17000043")]
	public int CurrentSteps
	{
		[Address(RVA = "0x10F18F0", Offset = "0x10F18F0", Length = "0x8")]
		[Token(Token = "0x6000225")]
		 get { } //Length: 8
		[Address(RVA = "0x10F18F8", Offset = "0x10F18F8", Length = "0x8")]
		[Token(Token = "0x6000226")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000048")]
	public string Description
	{
		[Address(RVA = "0x10F1940", Offset = "0x10F1940", Length = "0x8")]
		[Token(Token = "0x600022F")]
		 get { } //Length: 8
		[Address(RVA = "0x10F1948", Offset = "0x10F1948", Length = "0x8")]
		[Token(Token = "0x6000230")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000047")]
	public string Id
	{
		[Address(RVA = "0x10F1930", Offset = "0x10F1930", Length = "0x8")]
		[Token(Token = "0x600022D")]
		 get { } //Length: 8
		[Address(RVA = "0x10F1938", Offset = "0x10F1938", Length = "0x8")]
		[Token(Token = "0x600022E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000042")]
	public bool IsIncremental
	{
		[Address(RVA = "0x10F18E0", Offset = "0x10F18E0", Length = "0x8")]
		[Token(Token = "0x6000223")]
		 get { } //Length: 8
		[Address(RVA = "0x10F18E8", Offset = "0x10F18E8", Length = "0x8")]
		[Token(Token = "0x6000224")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000046")]
	public bool IsRevealed
	{
		[Address(RVA = "0x10F1920", Offset = "0x10F1920", Length = "0x8")]
		[Token(Token = "0x600022B")]
		 get { } //Length: 8
		[Address(RVA = "0x10F1928", Offset = "0x10F1928", Length = "0x8")]
		[Token(Token = "0x600022C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000045")]
	public bool IsUnlocked
	{
		[Address(RVA = "0x10F1910", Offset = "0x10F1910", Length = "0x8")]
		[Token(Token = "0x6000229")]
		 get { } //Length: 8
		[Address(RVA = "0x10F1918", Offset = "0x10F1918", Length = "0x8")]
		[Token(Token = "0x600022A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004A")]
	public DateTime LastModifiedTime
	{
		[Address(RVA = "0x10CC3E0", Offset = "0x10CC3E0", Length = "0x88")]
		[Token(Token = "0x6000233")]
		 get { } //Length: 136
		[Address(RVA = "0x10E0864", Offset = "0x10E0864", Length = "0xF8")]
		[Token(Token = "0x6000234")]
		 set { } //Length: 248
	}

	[Token(Token = "0x17000049")]
	public string Name
	{
		[Address(RVA = "0x10F1950", Offset = "0x10F1950", Length = "0x8")]
		[Token(Token = "0x6000231")]
		 get { } //Length: 8
		[Address(RVA = "0x10F1958", Offset = "0x10F1958", Length = "0x8")]
		[Token(Token = "0x6000232")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004B")]
	public ulong Points
	{
		[Address(RVA = "0x10F1960", Offset = "0x10F1960", Length = "0x8")]
		[Token(Token = "0x6000235")]
		 get { } //Length: 8
		[Address(RVA = "0x10F1968", Offset = "0x10F1968", Length = "0x8")]
		[Token(Token = "0x6000236")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004C")]
	public string RevealedImageUrl
	{
		[Address(RVA = "0x10F1970", Offset = "0x10F1970", Length = "0x8")]
		[Token(Token = "0x6000237")]
		 get { } //Length: 8
		[Address(RVA = "0x10F1978", Offset = "0x10F1978", Length = "0x8")]
		[Token(Token = "0x6000238")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000044")]
	public int TotalSteps
	{
		[Address(RVA = "0x10F1900", Offset = "0x10F1900", Length = "0x8")]
		[Token(Token = "0x6000227")]
		 get { } //Length: 8
		[Address(RVA = "0x10F1908", Offset = "0x10F1908", Length = "0x8")]
		[Token(Token = "0x6000228")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004D")]
	public string UnlockedImageUrl
	{
		[Address(RVA = "0x10F1980", Offset = "0x10F1980", Length = "0x8")]
		[Token(Token = "0x6000239")]
		 get { } //Length: 8
		[Address(RVA = "0x10F1988", Offset = "0x10F1988", Length = "0x8")]
		[Token(Token = "0x600023A")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x10F1990", Offset = "0x10F1990", Length = "0x84")]
	[Token(Token = "0x600023B")]
	private static Achievement() { }

	[Address(RVA = "0x10E0840", Offset = "0x10E0840", Length = "0x24")]
	[Token(Token = "0x6000222")]
	public Achievement() { }

	[Address(RVA = "0x10F18F0", Offset = "0x10F18F0", Length = "0x8")]
	[Token(Token = "0x6000225")]
	public int get_CurrentSteps() { }

	[Address(RVA = "0x10F1940", Offset = "0x10F1940", Length = "0x8")]
	[Token(Token = "0x600022F")]
	public string get_Description() { }

	[Address(RVA = "0x10F1930", Offset = "0x10F1930", Length = "0x8")]
	[Token(Token = "0x600022D")]
	public string get_Id() { }

	[Address(RVA = "0x10F18E0", Offset = "0x10F18E0", Length = "0x8")]
	[Token(Token = "0x6000223")]
	public bool get_IsIncremental() { }

	[Address(RVA = "0x10F1920", Offset = "0x10F1920", Length = "0x8")]
	[Token(Token = "0x600022B")]
	public bool get_IsRevealed() { }

	[Address(RVA = "0x10F1910", Offset = "0x10F1910", Length = "0x8")]
	[Token(Token = "0x6000229")]
	public bool get_IsUnlocked() { }

	[Address(RVA = "0x10CC3E0", Offset = "0x10CC3E0", Length = "0x88")]
	[Token(Token = "0x6000233")]
	public DateTime get_LastModifiedTime() { }

	[Address(RVA = "0x10F1950", Offset = "0x10F1950", Length = "0x8")]
	[Token(Token = "0x6000231")]
	public string get_Name() { }

	[Address(RVA = "0x10F1960", Offset = "0x10F1960", Length = "0x8")]
	[Token(Token = "0x6000235")]
	public ulong get_Points() { }

	[Address(RVA = "0x10F1970", Offset = "0x10F1970", Length = "0x8")]
	[Token(Token = "0x6000237")]
	public string get_RevealedImageUrl() { }

	[Address(RVA = "0x10F1900", Offset = "0x10F1900", Length = "0x8")]
	[Token(Token = "0x6000227")]
	public int get_TotalSteps() { }

	[Address(RVA = "0x10F1980", Offset = "0x10F1980", Length = "0x8")]
	[Token(Token = "0x6000239")]
	public string get_UnlockedImageUrl() { }

	[Address(RVA = "0x10F18F8", Offset = "0x10F18F8", Length = "0x8")]
	[Token(Token = "0x6000226")]
	public void set_CurrentSteps(int value) { }

	[Address(RVA = "0x10F1948", Offset = "0x10F1948", Length = "0x8")]
	[Token(Token = "0x6000230")]
	public void set_Description(string value) { }

	[Address(RVA = "0x10F1938", Offset = "0x10F1938", Length = "0x8")]
	[Token(Token = "0x600022E")]
	public void set_Id(string value) { }

	[Address(RVA = "0x10F18E8", Offset = "0x10F18E8", Length = "0x8")]
	[Token(Token = "0x6000224")]
	public void set_IsIncremental(bool value) { }

	[Address(RVA = "0x10F1928", Offset = "0x10F1928", Length = "0x8")]
	[Token(Token = "0x600022C")]
	public void set_IsRevealed(bool value) { }

	[Address(RVA = "0x10F1918", Offset = "0x10F1918", Length = "0x8")]
	[Token(Token = "0x600022A")]
	public void set_IsUnlocked(bool value) { }

	[Address(RVA = "0x10E0864", Offset = "0x10E0864", Length = "0xF8")]
	[Token(Token = "0x6000234")]
	public void set_LastModifiedTime(DateTime value) { }

	[Address(RVA = "0x10F1958", Offset = "0x10F1958", Length = "0x8")]
	[Token(Token = "0x6000232")]
	public void set_Name(string value) { }

	[Address(RVA = "0x10F1968", Offset = "0x10F1968", Length = "0x8")]
	[Token(Token = "0x6000236")]
	public void set_Points(ulong value) { }

	[Address(RVA = "0x10F1978", Offset = "0x10F1978", Length = "0x8")]
	[Token(Token = "0x6000238")]
	public void set_RevealedImageUrl(string value) { }

	[Address(RVA = "0x10F1908", Offset = "0x10F1908", Length = "0x8")]
	[Token(Token = "0x6000228")]
	public void set_TotalSteps(int value) { }

	[Address(RVA = "0x10F1988", Offset = "0x10F1988", Length = "0x8")]
	[Token(Token = "0x600023A")]
	public void set_UnlockedImageUrl(string value) { }

	[Address(RVA = "0x10F1658", Offset = "0x10F1658", Length = "0x288")]
	[Token(Token = "0x6000221")]
	public virtual string ToString() { }

}

