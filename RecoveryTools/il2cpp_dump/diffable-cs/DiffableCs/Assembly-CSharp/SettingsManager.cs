//Type is in global namespace

[Token(Token = "0x20001E3")]
public class SettingsManager
{
	[CompilerGenerated]
	[Token(Token = "0x4000799")]
	private static readonly SettingsManager <Instance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400079A")]
	private bool <ImageEffects>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400079B")]
	private QualityType <Quality>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400079C")]
	private DifficultyType <Difficulty>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400079D")]
	private bool <FirstStart>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1D")]
	[Token(Token = "0x400079E")]
	private bool <MusicEnabled>k__BackingField; //Field offset: 0x1D
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1E")]
	[Token(Token = "0x400079F")]
	private bool <SoundEnabled>k__BackingField; //Field offset: 0x1E
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1F")]
	[Token(Token = "0x40007A0")]
	private bool <ClownActive>k__BackingField; //Field offset: 0x1F
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007A1")]
	private float <TimePurchaseWindow>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40007A2")]
	private float <TimeShowLoading>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007A3")]
	private float <TimeShowFollowUsThanks>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007A4")]
	private List<SkinType> <EnemySkins>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40007A5")]
	private PaidSettings <PaidSettings>k__BackingField; //Field offset: 0x38

	[Token(Token = "0x1700018B")]
	public bool ClownActive
	{
		[Address(RVA = "0xE6FD2C", Offset = "0xE6FD2C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009C4")]
		 get { } //Length: 8
		[Address(RVA = "0xE6FD34", Offset = "0xE6FD34", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009C5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000198")]
	public SkinType CurrentEnemySkin
	{
		[Address(RVA = "0xE7054C", Offset = "0xE7054C", Length = "0x64")]
		[Token(Token = "0x60009DF")]
		 get { } //Length: 100
		[Address(RVA = "0xE705B0", Offset = "0xE705B0", Length = "0x4C")]
		[Token(Token = "0x60009E0")]
		 set { } //Length: 76
	}

	[Token(Token = "0x17000185")]
	public DifficultyType Difficulty
	{
		[Address(RVA = "0xE6FBEC", Offset = "0xE6FBEC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009B9")]
		 get { } //Length: 8
		[Address(RVA = "0xE6FBF4", Offset = "0xE6FBF4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009BA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000197")]
	public List<SkinType> EnemySkins
	{
		[Address(RVA = "0xE7053C", Offset = "0xE7053C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009DD")]
		 get { } //Length: 8
		[Address(RVA = "0xE70544", Offset = "0xE70544", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009DE")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000186")]
	public bool FirstStart
	{
		[Address(RVA = "0xE6FBFC", Offset = "0xE6FBFC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009BB")]
		 get { } //Length: 8
		[Address(RVA = "0xE6FC04", Offset = "0xE6FC04", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009BC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700018F")]
	public Color FogColor
	{
		[Address(RVA = "0xE6FD6C", Offset = "0xE6FD6C", Length = "0x20")]
		[Token(Token = "0x60009CC")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000192")]
	public bool FollowUsActive
	{
		[Address(RVA = "0xE6FF34", Offset = "0xE6FF34", Length = "0x84")]
		[Token(Token = "0x60009D1")]
		 get { } //Length: 132
		[Address(RVA = "0xE6FFB8", Offset = "0xE6FFB8", Length = "0x84")]
		[Token(Token = "0x60009D2")]
		 set { } //Length: 132
	}

	[Token(Token = "0x17000195")]
	public int GdprResult
	{
		[Address(RVA = "0xE703FC", Offset = "0xE703FC", Length = "0x64")]
		[Token(Token = "0x60009D9")]
		 get { } //Length: 100
		[Address(RVA = "0xE70460", Offset = "0xE70460", Length = "0x4C")]
		[Token(Token = "0x60009DA")]
		 set { } //Length: 76
	}

	[Token(Token = "0x17000196")]
	public bool HintTraining
	{
		[Address(RVA = "0xE704AC", Offset = "0xE704AC", Length = "0x44")]
		[Token(Token = "0x60009DB")]
		 get { } //Length: 68
		[Address(RVA = "0xE704F0", Offset = "0xE704F0", Length = "0x4C")]
		[Token(Token = "0x60009DC")]
		 set { } //Length: 76
	}

	[Token(Token = "0x17000183")]
	public bool ImageEffects
	{
		[Address(RVA = "0xE6FBCC", Offset = "0xE6FBCC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009B5")]
		 get { } //Length: 8
		[Address(RVA = "0xE6FBD4", Offset = "0xE6FBD4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009B6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000182")]
	public static SettingsManager Instance
	{
		[Address(RVA = "0xE6FB74", Offset = "0xE6FB74", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x60009B4")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000190")]
	public int LaunchCount
	{
		[Address(RVA = "0xE6FD8C", Offset = "0xE6FD8C", Length = "0x64")]
		[Token(Token = "0x60009CD")]
		 get { } //Length: 100
		[Address(RVA = "0xE6FDF0", Offset = "0xE6FDF0", Length = "0x4C")]
		[Token(Token = "0x60009CE")]
		 set { } //Length: 76
	}

	[Token(Token = "0x17000189")]
	public bool MusicEnabled
	{
		[Address(RVA = "0xE6FD0C", Offset = "0xE6FD0C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009C0")]
		 get { } //Length: 8
		[Address(RVA = "0xE6FD14", Offset = "0xE6FD14", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009C1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000199")]
	public private PaidSettings PaidSettings
	{
		[Address(RVA = "0xE705FC", Offset = "0xE705FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009E1")]
		 get { } //Length: 8
		[Address(RVA = "0xE70604", Offset = "0xE70604", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009E2")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000184")]
	public QualityType Quality
	{
		[Address(RVA = "0xE6FBDC", Offset = "0xE6FBDC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009B7")]
		 get { } //Length: 8
		[Address(RVA = "0xE6FBE4", Offset = "0xE6FBE4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009B8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000191")]
	public bool RateUsNever
	{
		[Address(RVA = "0xE6FE3C", Offset = "0xE6FE3C", Length = "0x84")]
		[Token(Token = "0x60009CF")]
		 get { } //Length: 132
		[Address(RVA = "0xE6FEC0", Offset = "0xE6FEC0", Length = "0x74")]
		[Token(Token = "0x60009D0")]
		 set { } //Length: 116
	}

	[Token(Token = "0x17000187")]
	public float SensitivityHor
	{
		[Address(RVA = "0xE6FC0C", Offset = "0xE6FC0C", Length = "0x90")]
		[Token(Token = "0x60009BD")]
		 get { } //Length: 144
		[Address(RVA = "0xE6FC9C", Offset = "0xE6FC9C", Length = "0x54")]
		[Token(Token = "0x60009BE")]
		 set { } //Length: 84
	}

	[Token(Token = "0x17000188")]
	public float SensitivityVert
	{
		[Address(RVA = "0xE6FCF0", Offset = "0xE6FCF0", Length = "0x1C")]
		[Token(Token = "0x60009BF")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000194")]
	public bool ShowSpecialOrder
	{
		[Address(RVA = "0xE70144", Offset = "0xE70144", Length = "0x84")]
		[Token(Token = "0x60009D5")]
		 get { } //Length: 132
		[Address(RVA = "0xE701C8", Offset = "0xE701C8", Length = "0x84")]
		[Token(Token = "0x60009D6")]
		 set { } //Length: 132
	}

	[Token(Token = "0x1700018A")]
	public bool SoundEnabled
	{
		[Address(RVA = "0xE6FD1C", Offset = "0xE6FD1C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009C2")]
		 get { } //Length: 8
		[Address(RVA = "0xE6FD24", Offset = "0xE6FD24", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009C3")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700018C")]
	public float TimePurchaseWindow
	{
		[Address(RVA = "0xE6FD3C", Offset = "0xE6FD3C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009C6")]
		 get { } //Length: 8
		[Address(RVA = "0xE6FD44", Offset = "0xE6FD44", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009C7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700018E")]
	public float TimeShowFollowUsThanks
	{
		[Address(RVA = "0xE6FD5C", Offset = "0xE6FD5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009CA")]
		 get { } //Length: 8
		[Address(RVA = "0xE6FD64", Offset = "0xE6FD64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009CB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700018D")]
	public float TimeShowLoading
	{
		[Address(RVA = "0xE6FD4C", Offset = "0xE6FD4C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009C8")]
		 get { } //Length: 8
		[Address(RVA = "0xE6FD54", Offset = "0xE6FD54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009C9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000193")]
	public bool UseGooglePlayGames
	{
		[Address(RVA = "0xE7003C", Offset = "0xE7003C", Length = "0x84")]
		[Token(Token = "0x60009D3")]
		 get { } //Length: 132
		[Address(RVA = "0xE700C0", Offset = "0xE700C0", Length = "0x84")]
		[Token(Token = "0x60009D4")]
		 set { } //Length: 132
	}

	[Address(RVA = "0xE7060C", Offset = "0xE7060C", Length = "0x80")]
	[Token(Token = "0x60009E3")]
	private static SettingsManager() { }

	[Address(RVA = "0xE6FA30", Offset = "0xE6FA30", Length = "0x38")]
	[Token(Token = "0x60009B2")]
	private SettingsManager() { }

	[Address(RVA = "0xE6FD2C", Offset = "0xE6FD2C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009C4")]
	public bool get_ClownActive() { }

	[Address(RVA = "0xE7054C", Offset = "0xE7054C", Length = "0x64")]
	[Token(Token = "0x60009DF")]
	public SkinType get_CurrentEnemySkin() { }

	[Address(RVA = "0xE6FBEC", Offset = "0xE6FBEC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009B9")]
	public DifficultyType get_Difficulty() { }

	[Address(RVA = "0xE7053C", Offset = "0xE7053C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009DD")]
	public List<SkinType> get_EnemySkins() { }

	[Address(RVA = "0xE6FBFC", Offset = "0xE6FBFC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009BB")]
	public bool get_FirstStart() { }

	[Address(RVA = "0xE6FD6C", Offset = "0xE6FD6C", Length = "0x20")]
	[Token(Token = "0x60009CC")]
	public Color get_FogColor() { }

	[Address(RVA = "0xE6FF34", Offset = "0xE6FF34", Length = "0x84")]
	[Token(Token = "0x60009D1")]
	public bool get_FollowUsActive() { }

	[Address(RVA = "0xE703FC", Offset = "0xE703FC", Length = "0x64")]
	[Token(Token = "0x60009D9")]
	public int get_GdprResult() { }

	[Address(RVA = "0xE704AC", Offset = "0xE704AC", Length = "0x44")]
	[Token(Token = "0x60009DB")]
	public bool get_HintTraining() { }

	[Address(RVA = "0xE6FBCC", Offset = "0xE6FBCC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009B5")]
	public bool get_ImageEffects() { }

	[Address(RVA = "0xE6FB74", Offset = "0xE6FB74", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x60009B4")]
	public static SettingsManager get_Instance() { }

	[Address(RVA = "0xE6FD8C", Offset = "0xE6FD8C", Length = "0x64")]
	[Token(Token = "0x60009CD")]
	public int get_LaunchCount() { }

	[Address(RVA = "0xE6FD0C", Offset = "0xE6FD0C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009C0")]
	public bool get_MusicEnabled() { }

	[Address(RVA = "0xE705FC", Offset = "0xE705FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009E1")]
	public PaidSettings get_PaidSettings() { }

	[Address(RVA = "0xE6FBDC", Offset = "0xE6FBDC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009B7")]
	public QualityType get_Quality() { }

	[Address(RVA = "0xE6FE3C", Offset = "0xE6FE3C", Length = "0x84")]
	[Token(Token = "0x60009CF")]
	public bool get_RateUsNever() { }

	[Address(RVA = "0xE6FC0C", Offset = "0xE6FC0C", Length = "0x90")]
	[Token(Token = "0x60009BD")]
	public float get_SensitivityHor() { }

	[Address(RVA = "0xE6FCF0", Offset = "0xE6FCF0", Length = "0x1C")]
	[Token(Token = "0x60009BF")]
	public float get_SensitivityVert() { }

	[Address(RVA = "0xE70144", Offset = "0xE70144", Length = "0x84")]
	[Token(Token = "0x60009D5")]
	public bool get_ShowSpecialOrder() { }

	[Address(RVA = "0xE6FD1C", Offset = "0xE6FD1C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009C2")]
	public bool get_SoundEnabled() { }

	[Address(RVA = "0xE6FD3C", Offset = "0xE6FD3C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009C6")]
	public float get_TimePurchaseWindow() { }

	[Address(RVA = "0xE6FD5C", Offset = "0xE6FD5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009CA")]
	public float get_TimeShowFollowUsThanks() { }

	[Address(RVA = "0xE6FD4C", Offset = "0xE6FD4C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009C8")]
	public float get_TimeShowLoading() { }

	[Address(RVA = "0xE7003C", Offset = "0xE7003C", Length = "0x84")]
	[Token(Token = "0x60009D3")]
	public bool get_UseGooglePlayGames() { }

	[Address(RVA = "0xE7024C", Offset = "0xE7024C", Length = "0xF4")]
	[Token(Token = "0x60009D7")]
	public DateTime GetStartSpecialOffer() { }

	[Address(RVA = "0xE6FA68", Offset = "0xE6FA68", Length = "0x10C")]
	[Token(Token = "0x60009B3")]
	private void Init() { }

	[Address(RVA = "0xE6FD34", Offset = "0xE6FD34", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009C5")]
	public void set_ClownActive(bool value) { }

	[Address(RVA = "0xE705B0", Offset = "0xE705B0", Length = "0x4C")]
	[Token(Token = "0x60009E0")]
	public void set_CurrentEnemySkin(SkinType value) { }

	[Address(RVA = "0xE6FBF4", Offset = "0xE6FBF4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009BA")]
	public void set_Difficulty(DifficultyType value) { }

	[Address(RVA = "0xE70544", Offset = "0xE70544", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009DE")]
	public void set_EnemySkins(List<SkinType> value) { }

	[Address(RVA = "0xE6FC04", Offset = "0xE6FC04", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009BC")]
	public void set_FirstStart(bool value) { }

	[Address(RVA = "0xE6FFB8", Offset = "0xE6FFB8", Length = "0x84")]
	[Token(Token = "0x60009D2")]
	public void set_FollowUsActive(bool value) { }

	[Address(RVA = "0xE70460", Offset = "0xE70460", Length = "0x4C")]
	[Token(Token = "0x60009DA")]
	public void set_GdprResult(int value) { }

	[Address(RVA = "0xE704F0", Offset = "0xE704F0", Length = "0x4C")]
	[Token(Token = "0x60009DC")]
	public void set_HintTraining(bool value) { }

	[Address(RVA = "0xE6FBD4", Offset = "0xE6FBD4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009B6")]
	public void set_ImageEffects(bool value) { }

	[Address(RVA = "0xE6FDF0", Offset = "0xE6FDF0", Length = "0x4C")]
	[Token(Token = "0x60009CE")]
	public void set_LaunchCount(int value) { }

	[Address(RVA = "0xE6FD14", Offset = "0xE6FD14", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009C1")]
	public void set_MusicEnabled(bool value) { }

	[Address(RVA = "0xE70604", Offset = "0xE70604", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009E2")]
	private void set_PaidSettings(PaidSettings value) { }

	[Address(RVA = "0xE6FBE4", Offset = "0xE6FBE4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009B8")]
	public void set_Quality(QualityType value) { }

	[Address(RVA = "0xE6FEC0", Offset = "0xE6FEC0", Length = "0x74")]
	[Token(Token = "0x60009D0")]
	public void set_RateUsNever(bool value) { }

	[Address(RVA = "0xE6FC9C", Offset = "0xE6FC9C", Length = "0x54")]
	[Token(Token = "0x60009BE")]
	public void set_SensitivityHor(float value) { }

	[Address(RVA = "0xE701C8", Offset = "0xE701C8", Length = "0x84")]
	[Token(Token = "0x60009D6")]
	public void set_ShowSpecialOrder(bool value) { }

	[Address(RVA = "0xE6FD24", Offset = "0xE6FD24", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009C3")]
	public void set_SoundEnabled(bool value) { }

	[Address(RVA = "0xE6FD44", Offset = "0xE6FD44", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009C7")]
	public void set_TimePurchaseWindow(float value) { }

	[Address(RVA = "0xE6FD64", Offset = "0xE6FD64", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009CB")]
	public void set_TimeShowFollowUsThanks(float value) { }

	[Address(RVA = "0xE6FD54", Offset = "0xE6FD54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009C9")]
	public void set_TimeShowLoading(float value) { }

	[Address(RVA = "0xE700C0", Offset = "0xE700C0", Length = "0x84")]
	[Token(Token = "0x60009D4")]
	public void set_UseGooglePlayGames(bool value) { }

	[Address(RVA = "0xE70340", Offset = "0xE70340", Length = "0xBC")]
	[Token(Token = "0x60009D8")]
	public void SetStartSpecialOffer(DateTime startTime) { }

}

