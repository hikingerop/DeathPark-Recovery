namespace CAS;

[Token(Token = "0x200000B")]
internal abstract class CASManagerBase : IMediationManager
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001B")]
	private AdFlags enabledFormats; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001C")]
	private readonly List<CASViewBase> adViews; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001D")]
	private string <managerID>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400001E")]
	private bool <isTestAdMode>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400001F")]
	private CASInitCompleteEvent <initCompleteEvent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000020")]
	private InitialConfiguration <initialConfig>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000021")]
	private Action OnInterstitialAdLoaded; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000022")]
	private CASEventWithAdError OnInterstitialAdFailedToLoad; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000023")]
	private Action OnInterstitialAdShown; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000024")]
	private CASEventWithMeta OnInterstitialAdOpening; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000025")]
	private CASEventWithMeta OnInterstitialAdImpression; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000026")]
	private CASEventWithError OnInterstitialAdFailedToShow; //Field offset: 0x68
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000027")]
	private Action OnInterstitialAdClicked; //Field offset: 0x70
	[CompilerGenerated]
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000028")]
	private Action OnInterstitialAdClosed; //Field offset: 0x78
	[CompilerGenerated]
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000029")]
	private Action OnRewardedAdLoaded; //Field offset: 0x80
	[CompilerGenerated]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400002A")]
	private CASEventWithAdError OnRewardedAdFailedToLoad; //Field offset: 0x88
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400002B")]
	private Action OnRewardedAdShown; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400002C")]
	private CASEventWithMeta OnRewardedAdOpening; //Field offset: 0x98
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400002D")]
	private CASEventWithMeta OnRewardedAdImpression; //Field offset: 0xA0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400002E")]
	private CASEventWithError OnRewardedAdFailedToShow; //Field offset: 0xA8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400002F")]
	private Action OnRewardedAdClicked; //Field offset: 0xB0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000030")]
	private Action OnRewardedAdCompleted; //Field offset: 0xB8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000031")]
	private Action OnRewardedAdClosed; //Field offset: 0xC0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000032")]
	private Action OnAppReturnAdShown; //Field offset: 0xC8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000033")]
	private CASEventWithMeta OnAppReturnAdOpening; //Field offset: 0xD0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000034")]
	private CASEventWithMeta OnAppReturnAdImpression; //Field offset: 0xD8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000035")]
	private CASEventWithError OnAppReturnAdFailedToShow; //Field offset: 0xE0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000036")]
	private Action OnAppReturnAdClicked; //Field offset: 0xE8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000037")]
	private Action OnAppReturnAdClosed; //Field offset: 0xF0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000038")]
	private Action OnAppOpenAdLoaded; //Field offset: 0xF8
	[CompilerGenerated]
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000039")]
	private CASEventWithAdError OnAppOpenAdFailedToLoad; //Field offset: 0x100
	[CompilerGenerated]
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x400003A")]
	private Action OnAppOpenAdShown; //Field offset: 0x108
	[CompilerGenerated]
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x400003B")]
	private CASEventWithMeta OnAppOpenAdImpression; //Field offset: 0x110
	[CompilerGenerated]
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x400003C")]
	private CASEventWithError OnAppOpenAdFailedToShow; //Field offset: 0x118
	[CompilerGenerated]
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x400003D")]
	private Action OnAppOpenAdClicked; //Field offset: 0x120
	[CompilerGenerated]
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x400003E")]
	private Action OnAppOpenAdClosed; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x400003F")]
	private LastPageAdContent _lastPageAdContent; //Field offset: 0x130

	[Token(Token = "0x1400001F")]
	public override event Action OnAppOpenAdClicked
	{
		[Address(RVA = "0xEC2FFC", Offset = "0xEC2FFC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600005B")]
		 add { } //Length: 156
		[Address(RVA = "0xEC3098", Offset = "0xEC3098", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600005C")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000020")]
	public override event Action OnAppOpenAdClosed
	{
		[Address(RVA = "0xEC3134", Offset = "0xEC3134", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600005D")]
		 add { } //Length: 156
		[Address(RVA = "0xEC31D0", Offset = "0xEC31D0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600005E")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1400001B")]
	public override event CASEventWithAdError OnAppOpenAdFailedToLoad
	{
		[Address(RVA = "0xEC2B1C", Offset = "0xEC2B1C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000053")]
		 add { } //Length: 156
		[Address(RVA = "0xEC2BB8", Offset = "0xEC2BB8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000054")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1400001E")]
	public override event CASEventWithError OnAppOpenAdFailedToShow
	{
		[Address(RVA = "0xEC2EC4", Offset = "0xEC2EC4", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000059")]
		 add { } //Length: 156
		[Address(RVA = "0xEC2F60", Offset = "0xEC2F60", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600005A")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1400001D")]
	public override event CASEventWithMeta OnAppOpenAdImpression
	{
		[Address(RVA = "0xEC2D8C", Offset = "0xEC2D8C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000057")]
		 add { } //Length: 156
		[Address(RVA = "0xEC2E28", Offset = "0xEC2E28", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000058")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1400001A")]
	public override event Action OnAppOpenAdLoaded
	{
		[Address(RVA = "0xEC29E4", Offset = "0xEC29E4", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000051")]
		 add { } //Length: 156
		[Address(RVA = "0xEC2A80", Offset = "0xEC2A80", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000052")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1400001C")]
	public override event Action OnAppOpenAdShown
	{
		[Address(RVA = "0xEC2C54", Offset = "0xEC2C54", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000055")]
		 add { } //Length: 156
		[Address(RVA = "0xEC2CF0", Offset = "0xEC2CF0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000056")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000018")]
	public override event Action OnAppReturnAdClicked
	{
		[Address(RVA = "0xEC2774", Offset = "0xEC2774", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600004D")]
		 add { } //Length: 156
		[Address(RVA = "0xEC2810", Offset = "0xEC2810", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600004E")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000019")]
	public override event Action OnAppReturnAdClosed
	{
		[Address(RVA = "0xEC28AC", Offset = "0xEC28AC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600004F")]
		 add { } //Length: 156
		[Address(RVA = "0xEC2948", Offset = "0xEC2948", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000050")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000017")]
	public override event CASEventWithError OnAppReturnAdFailedToShow
	{
		[Address(RVA = "0xEC263C", Offset = "0xEC263C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600004B")]
		 add { } //Length: 156
		[Address(RVA = "0xEC26D8", Offset = "0xEC26D8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600004C")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000016")]
	public override event CASEventWithMeta OnAppReturnAdImpression
	{
		[Address(RVA = "0xEC2504", Offset = "0xEC2504", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000049")]
		 add { } //Length: 156
		[Address(RVA = "0xEC25A0", Offset = "0xEC25A0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600004A")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000015")]
	public override event CASEventWithMeta OnAppReturnAdOpening
	{
		[Address(RVA = "0xEC23CC", Offset = "0xEC23CC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000047")]
		 add { } //Length: 156
		[Address(RVA = "0xEC2468", Offset = "0xEC2468", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000048")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000014")]
	public override event Action OnAppReturnAdShown
	{
		[Address(RVA = "0xEC2294", Offset = "0xEC2294", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000045")]
		 add { } //Length: 156
		[Address(RVA = "0xEC2330", Offset = "0xEC2330", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000046")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000009")]
	public override event Action OnInterstitialAdClicked
	{
		[Address(RVA = "0xEC152C", Offset = "0xEC152C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600002F")]
		 add { } //Length: 156
		[Address(RVA = "0xEC15C8", Offset = "0xEC15C8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000030")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1400000A")]
	public override event Action OnInterstitialAdClosed
	{
		[Address(RVA = "0xEC1664", Offset = "0xEC1664", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000031")]
		 add { } //Length: 156
		[Address(RVA = "0xEC1700", Offset = "0xEC1700", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000032")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000004")]
	public override event CASEventWithAdError OnInterstitialAdFailedToLoad
	{
		[Address(RVA = "0xEC0F14", Offset = "0xEC0F14", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000025")]
		 add { } //Length: 156
		[Address(RVA = "0xEC0FB0", Offset = "0xEC0FB0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000026")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000008")]
	public override event CASEventWithError OnInterstitialAdFailedToShow
	{
		[Address(RVA = "0xEC13F4", Offset = "0xEC13F4", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600002D")]
		 add { } //Length: 156
		[Address(RVA = "0xEC1490", Offset = "0xEC1490", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600002E")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000007")]
	public override event CASEventWithMeta OnInterstitialAdImpression
	{
		[Address(RVA = "0xEC12BC", Offset = "0xEC12BC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600002B")]
		 add { } //Length: 156
		[Address(RVA = "0xEC1358", Offset = "0xEC1358", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600002C")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000003")]
	public override event Action OnInterstitialAdLoaded
	{
		[Address(RVA = "0xEC0DDC", Offset = "0xEC0DDC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000023")]
		 add { } //Length: 156
		[Address(RVA = "0xEC0E78", Offset = "0xEC0E78", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000024")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000006")]
	public override event CASEventWithMeta OnInterstitialAdOpening
	{
		[Address(RVA = "0xEC1184", Offset = "0xEC1184", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000029")]
		 add { } //Length: 156
		[Address(RVA = "0xEC1220", Offset = "0xEC1220", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600002A")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000005")]
	public override event Action OnInterstitialAdShown
	{
		[Address(RVA = "0xEC104C", Offset = "0xEC104C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000027")]
		 add { } //Length: 156
		[Address(RVA = "0xEC10E8", Offset = "0xEC10E8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000028")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000011")]
	public override event Action OnRewardedAdClicked
	{
		[Address(RVA = "0xEC1EEC", Offset = "0xEC1EEC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600003F")]
		 add { } //Length: 156
		[Address(RVA = "0xEC1F88", Offset = "0xEC1F88", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000040")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000013")]
	public override event Action OnRewardedAdClosed
	{
		[Address(RVA = "0xEC215C", Offset = "0xEC215C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000043")]
		 add { } //Length: 156
		[Address(RVA = "0xEC21F8", Offset = "0xEC21F8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000044")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000012")]
	public override event Action OnRewardedAdCompleted
	{
		[Address(RVA = "0xEC2024", Offset = "0xEC2024", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000041")]
		 add { } //Length: 156
		[Address(RVA = "0xEC20C0", Offset = "0xEC20C0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000042")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1400000C")]
	public override event CASEventWithAdError OnRewardedAdFailedToLoad
	{
		[Address(RVA = "0xEC18D4", Offset = "0xEC18D4", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000035")]
		 add { } //Length: 156
		[Address(RVA = "0xEC1970", Offset = "0xEC1970", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000036")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000010")]
	public override event CASEventWithError OnRewardedAdFailedToShow
	{
		[Address(RVA = "0xEC1DB4", Offset = "0xEC1DB4", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600003D")]
		 add { } //Length: 156
		[Address(RVA = "0xEC1E50", Offset = "0xEC1E50", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600003E")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1400000F")]
	public override event CASEventWithMeta OnRewardedAdImpression
	{
		[Address(RVA = "0xEC1C7C", Offset = "0xEC1C7C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600003B")]
		 add { } //Length: 156
		[Address(RVA = "0xEC1D18", Offset = "0xEC1D18", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600003C")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1400000B")]
	public override event Action OnRewardedAdLoaded
	{
		[Address(RVA = "0xEC179C", Offset = "0xEC179C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000033")]
		 add { } //Length: 156
		[Address(RVA = "0xEC1838", Offset = "0xEC1838", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000034")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1400000E")]
	public override event CASEventWithMeta OnRewardedAdOpening
	{
		[Address(RVA = "0xEC1B44", Offset = "0xEC1B44", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000039")]
		 add { } //Length: 156
		[Address(RVA = "0xEC1BE0", Offset = "0xEC1BE0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600003A")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1400000D")]
	public override event Action OnRewardedAdShown
	{
		[Address(RVA = "0xEC1A0C", Offset = "0xEC1A0C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000037")]
		 add { } //Length: 156
		[Address(RVA = "0xEC1AA8", Offset = "0xEC1AA8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000038")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x17000006")]
	public CASInitCompleteEvent initCompleteEvent
	{
		[Address(RVA = "0xEC0DBC", Offset = "0xEC0DBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001F")]
		 get { } //Length: 8
		[Address(RVA = "0xEC0DC4", Offset = "0xEC0DC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000020")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000007")]
	public InitialConfiguration initialConfig
	{
		[Address(RVA = "0xEC0DCC", Offset = "0xEC0DCC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000021")]
		 get { } //Length: 8
		[Address(RVA = "0xEC0DD4", Offset = "0xEC0DD4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000022")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	public private override bool isTestAdMode
	{
		[Address(RVA = "0xEC0DAC", Offset = "0xEC0DAC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001D")]
		 get { } //Length: 8
		[Address(RVA = "0xEC0DB4", Offset = "0xEC0DB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001E")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000008")]
	public override LastPageAdContent lastPageAdContent
	{
		[Address(RVA = "0xEC3324", Offset = "0xEC3324", Length = "0x8")]
		[Token(Token = "0x600006B")]
		 get { } //Length: 8
		[Address(RVA = "0xEC332C", Offset = "0xEC332C", Length = "0x8C")]
		[Token(Token = "0x600006C")]
		 set { } //Length: 140
	}

	[Token(Token = "0x17000004")]
	public private override string managerID
	{
		[Address(RVA = "0xEC0D9C", Offset = "0xEC0D9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001B")]
		 get { } //Length: 8
		[Address(RVA = "0xEC0DA4", Offset = "0xEC0DA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001C")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xEC44A8", Offset = "0xEC44A8", Length = "0x7C")]
	[Token(Token = "0x6000076")]
	protected CASManagerBase() { }

	[Address(RVA = "0xEC2FFC", Offset = "0xEC2FFC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600005B")]
	public override void add_OnAppOpenAdClicked(Action value) { }

	[Address(RVA = "0xEC3134", Offset = "0xEC3134", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600005D")]
	public override void add_OnAppOpenAdClosed(Action value) { }

	[Address(RVA = "0xEC2B1C", Offset = "0xEC2B1C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000053")]
	public override void add_OnAppOpenAdFailedToLoad(CASEventWithAdError value) { }

	[Address(RVA = "0xEC2EC4", Offset = "0xEC2EC4", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000059")]
	public override void add_OnAppOpenAdFailedToShow(CASEventWithError value) { }

	[Address(RVA = "0xEC2D8C", Offset = "0xEC2D8C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000057")]
	public override void add_OnAppOpenAdImpression(CASEventWithMeta value) { }

	[Address(RVA = "0xEC29E4", Offset = "0xEC29E4", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000051")]
	public override void add_OnAppOpenAdLoaded(Action value) { }

	[Address(RVA = "0xEC2C54", Offset = "0xEC2C54", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000055")]
	public override void add_OnAppOpenAdShown(Action value) { }

	[Address(RVA = "0xEC2774", Offset = "0xEC2774", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600004D")]
	public override void add_OnAppReturnAdClicked(Action value) { }

	[Address(RVA = "0xEC28AC", Offset = "0xEC28AC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600004F")]
	public override void add_OnAppReturnAdClosed(Action value) { }

	[Address(RVA = "0xEC263C", Offset = "0xEC263C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600004B")]
	public override void add_OnAppReturnAdFailedToShow(CASEventWithError value) { }

	[Address(RVA = "0xEC2504", Offset = "0xEC2504", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000049")]
	public override void add_OnAppReturnAdImpression(CASEventWithMeta value) { }

	[Address(RVA = "0xEC23CC", Offset = "0xEC23CC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000047")]
	public override void add_OnAppReturnAdOpening(CASEventWithMeta value) { }

	[Address(RVA = "0xEC2294", Offset = "0xEC2294", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000045")]
	public override void add_OnAppReturnAdShown(Action value) { }

	[Address(RVA = "0xEC152C", Offset = "0xEC152C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600002F")]
	public override void add_OnInterstitialAdClicked(Action value) { }

	[Address(RVA = "0xEC1664", Offset = "0xEC1664", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000031")]
	public override void add_OnInterstitialAdClosed(Action value) { }

	[Address(RVA = "0xEC0F14", Offset = "0xEC0F14", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000025")]
	public override void add_OnInterstitialAdFailedToLoad(CASEventWithAdError value) { }

	[Address(RVA = "0xEC13F4", Offset = "0xEC13F4", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600002D")]
	public override void add_OnInterstitialAdFailedToShow(CASEventWithError value) { }

	[Address(RVA = "0xEC12BC", Offset = "0xEC12BC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600002B")]
	public override void add_OnInterstitialAdImpression(CASEventWithMeta value) { }

	[Address(RVA = "0xEC0DDC", Offset = "0xEC0DDC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000023")]
	public override void add_OnInterstitialAdLoaded(Action value) { }

	[Address(RVA = "0xEC1184", Offset = "0xEC1184", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000029")]
	public override void add_OnInterstitialAdOpening(CASEventWithMeta value) { }

	[Address(RVA = "0xEC104C", Offset = "0xEC104C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000027")]
	public override void add_OnInterstitialAdShown(Action value) { }

	[Address(RVA = "0xEC1EEC", Offset = "0xEC1EEC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600003F")]
	public override void add_OnRewardedAdClicked(Action value) { }

	[Address(RVA = "0xEC215C", Offset = "0xEC215C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000043")]
	public override void add_OnRewardedAdClosed(Action value) { }

	[Address(RVA = "0xEC2024", Offset = "0xEC2024", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000041")]
	public override void add_OnRewardedAdCompleted(Action value) { }

	[Address(RVA = "0xEC18D4", Offset = "0xEC18D4", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000035")]
	public override void add_OnRewardedAdFailedToLoad(CASEventWithAdError value) { }

	[Address(RVA = "0xEC1DB4", Offset = "0xEC1DB4", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600003D")]
	public override void add_OnRewardedAdFailedToShow(CASEventWithError value) { }

	[Address(RVA = "0xEC1C7C", Offset = "0xEC1C7C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600003B")]
	public override void add_OnRewardedAdImpression(CASEventWithMeta value) { }

	[Address(RVA = "0xEC179C", Offset = "0xEC179C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000033")]
	public override void add_OnRewardedAdLoaded(Action value) { }

	[Address(RVA = "0xEC1B44", Offset = "0xEC1B44", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000039")]
	public override void add_OnRewardedAdOpening(CASEventWithMeta value) { }

	[Address(RVA = "0xEC1A0C", Offset = "0xEC1A0C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000037")]
	public override void add_OnRewardedAdShown(Action value) { }

	[Token(Token = "0x6000068")]
	protected abstract CASViewBase CreateAdView(AdSize size) { }

	[Token(Token = "0x6000064")]
	public abstract void DisposeAd(AdType adType) { }

	[Token(Token = "0x6000060")]
	public abstract void EnableAd(AdType adType) { }

	[Address(RVA = "0xEC0DBC", Offset = "0xEC0DBC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001F")]
	public CASInitCompleteEvent get_initCompleteEvent() { }

	[Address(RVA = "0xEC0DCC", Offset = "0xEC0DCC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000021")]
	public InitialConfiguration get_initialConfig() { }

	[Address(RVA = "0xEC0DAC", Offset = "0xEC0DAC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001D")]
	public override bool get_isTestAdMode() { }

	[Address(RVA = "0xEC3324", Offset = "0xEC3324", Length = "0x8")]
	[Token(Token = "0x600006B")]
	public override LastPageAdContent get_lastPageAdContent() { }

	[Address(RVA = "0xEC0D9C", Offset = "0xEC0D9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001B")]
	public override string get_managerID() { }

	[Address(RVA = "0xEC3D38", Offset = "0xEC3D38", Length = "0x1EC")]
	[Token(Token = "0x6000072")]
	public override IAdView GetAdView(AdSize size) { }

	[Address(RVA = "0xEC36C0", Offset = "0xEC36C0", Length = "0x664")]
	[Token(Token = "0x6000075")]
	public override void HandleCallback(int action, int type, int error, string errorMessage, object impression) { }

	[Address(RVA = "0xEC326C", Offset = "0xEC326C", Length = "0x4C")]
	[Token(Token = "0x600006A")]
	internal override void Init(CASInitSettings initSettings) { }

	[Address(RVA = "0xEC33B8", Offset = "0xEC33B8", Length = "0x10")]
	[Token(Token = "0x600006D")]
	public override bool IsEnabledAd(AdType adType) { }

	[Address(RVA = "0xEC33C8", Offset = "0xEC33C8", Length = "0x10")]
	[Token(Token = "0x600006E")]
	internal bool IsEnabledAdFlag(AdFlags adFlags) { }

	[Token(Token = "0x6000062")]
	public abstract bool IsReadyAd(AdType adType) { }

	[Address(RVA = "0xEC3684", Offset = "0xEC3684", Length = "0x3C")]
	[Token(Token = "0x6000070")]
	public override void LoadAd(AdType adType) { }

	[Token(Token = "0x6000061")]
	protected abstract void LoadAdNetive(AdType adType) { }

	[Address(RVA = "0xEC3F7C", Offset = "0xEC3F7C", Length = "0x258")]
	[Token(Token = "0x6000074")]
	internal void OnInitialized(string error, string countryCode, bool isConsentRequired, bool testMode, int consentFlowStatus) { }

	[Address(RVA = "0xEC3098", Offset = "0xEC3098", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600005C")]
	public override void remove_OnAppOpenAdClicked(Action value) { }

	[Address(RVA = "0xEC31D0", Offset = "0xEC31D0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600005E")]
	public override void remove_OnAppOpenAdClosed(Action value) { }

	[Address(RVA = "0xEC2BB8", Offset = "0xEC2BB8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000054")]
	public override void remove_OnAppOpenAdFailedToLoad(CASEventWithAdError value) { }

	[Address(RVA = "0xEC2F60", Offset = "0xEC2F60", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600005A")]
	public override void remove_OnAppOpenAdFailedToShow(CASEventWithError value) { }

	[Address(RVA = "0xEC2E28", Offset = "0xEC2E28", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000058")]
	public override void remove_OnAppOpenAdImpression(CASEventWithMeta value) { }

	[Address(RVA = "0xEC2A80", Offset = "0xEC2A80", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000052")]
	public override void remove_OnAppOpenAdLoaded(Action value) { }

	[Address(RVA = "0xEC2CF0", Offset = "0xEC2CF0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000056")]
	public override void remove_OnAppOpenAdShown(Action value) { }

	[Address(RVA = "0xEC2810", Offset = "0xEC2810", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600004E")]
	public override void remove_OnAppReturnAdClicked(Action value) { }

	[Address(RVA = "0xEC2948", Offset = "0xEC2948", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000050")]
	public override void remove_OnAppReturnAdClosed(Action value) { }

	[Address(RVA = "0xEC26D8", Offset = "0xEC26D8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600004C")]
	public override void remove_OnAppReturnAdFailedToShow(CASEventWithError value) { }

	[Address(RVA = "0xEC25A0", Offset = "0xEC25A0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600004A")]
	public override void remove_OnAppReturnAdImpression(CASEventWithMeta value) { }

	[Address(RVA = "0xEC2468", Offset = "0xEC2468", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000048")]
	public override void remove_OnAppReturnAdOpening(CASEventWithMeta value) { }

	[Address(RVA = "0xEC2330", Offset = "0xEC2330", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000046")]
	public override void remove_OnAppReturnAdShown(Action value) { }

	[Address(RVA = "0xEC15C8", Offset = "0xEC15C8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000030")]
	public override void remove_OnInterstitialAdClicked(Action value) { }

	[Address(RVA = "0xEC1700", Offset = "0xEC1700", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000032")]
	public override void remove_OnInterstitialAdClosed(Action value) { }

	[Address(RVA = "0xEC0FB0", Offset = "0xEC0FB0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000026")]
	public override void remove_OnInterstitialAdFailedToLoad(CASEventWithAdError value) { }

	[Address(RVA = "0xEC1490", Offset = "0xEC1490", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600002E")]
	public override void remove_OnInterstitialAdFailedToShow(CASEventWithError value) { }

	[Address(RVA = "0xEC1358", Offset = "0xEC1358", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600002C")]
	public override void remove_OnInterstitialAdImpression(CASEventWithMeta value) { }

	[Address(RVA = "0xEC0E78", Offset = "0xEC0E78", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000024")]
	public override void remove_OnInterstitialAdLoaded(Action value) { }

	[Address(RVA = "0xEC1220", Offset = "0xEC1220", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600002A")]
	public override void remove_OnInterstitialAdOpening(CASEventWithMeta value) { }

	[Address(RVA = "0xEC10E8", Offset = "0xEC10E8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000028")]
	public override void remove_OnInterstitialAdShown(Action value) { }

	[Address(RVA = "0xEC1F88", Offset = "0xEC1F88", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000040")]
	public override void remove_OnRewardedAdClicked(Action value) { }

	[Address(RVA = "0xEC21F8", Offset = "0xEC21F8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000044")]
	public override void remove_OnRewardedAdClosed(Action value) { }

	[Address(RVA = "0xEC20C0", Offset = "0xEC20C0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000042")]
	public override void remove_OnRewardedAdCompleted(Action value) { }

	[Address(RVA = "0xEC1970", Offset = "0xEC1970", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000036")]
	public override void remove_OnRewardedAdFailedToLoad(CASEventWithAdError value) { }

	[Address(RVA = "0xEC1E50", Offset = "0xEC1E50", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600003E")]
	public override void remove_OnRewardedAdFailedToShow(CASEventWithError value) { }

	[Address(RVA = "0xEC1D18", Offset = "0xEC1D18", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600003C")]
	public override void remove_OnRewardedAdImpression(CASEventWithMeta value) { }

	[Address(RVA = "0xEC1838", Offset = "0xEC1838", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000034")]
	public override void remove_OnRewardedAdLoaded(Action value) { }

	[Address(RVA = "0xEC1BE0", Offset = "0xEC1BE0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600003A")]
	public override void remove_OnRewardedAdOpening(CASEventWithMeta value) { }

	[Address(RVA = "0xEC1AA8", Offset = "0xEC1AA8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000038")]
	public override void remove_OnRewardedAdShown(Action value) { }

	[Address(RVA = "0xEC3F24", Offset = "0xEC3F24", Length = "0x58")]
	[Token(Token = "0x6000073")]
	public override void RemoveAdViewFromFactory(CASViewBase view) { }

	[Address(RVA = "0xEC0DC4", Offset = "0xEC0DC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000020")]
	public void set_initCompleteEvent(CASInitCompleteEvent value) { }

	[Address(RVA = "0xEC0DD4", Offset = "0xEC0DD4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000022")]
	public void set_initialConfig(InitialConfiguration value) { }

	[Address(RVA = "0xEC0DB4", Offset = "0xEC0DB4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001E")]
	private void set_isTestAdMode(bool value) { }

	[Address(RVA = "0xEC332C", Offset = "0xEC332C", Length = "0x8C")]
	[Token(Token = "0x600006C")]
	public override void set_lastPageAdContent(LastPageAdContent value) { }

	[Address(RVA = "0xEC0DA4", Offset = "0xEC0DA4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001C")]
	private void set_managerID(string value) { }

	[Token(Token = "0x6000065")]
	public abstract void SetAppReturnAdsEnabled(bool enable) { }

	[Address(RVA = "0xEC33D8", Offset = "0xEC33D8", Length = "0x1A4")]
	[Token(Token = "0x600006F")]
	public override void SetEnableAd(AdType adType, bool enabled) { }

	[Token(Token = "0x6000067")]
	protected abstract void SetLastPageAdContentNative(string json) { }

	[Token(Token = "0x600005F")]
	public abstract void SetServerSideVerificationData(string data) { }

	[Token(Token = "0x6000063")]
	public abstract void ShowAd(AdType adType, string placement) { }

	[Address(RVA = "0xEC3D24", Offset = "0xEC3D24", Length = "0x14")]
	[Token(Token = "0x6000071")]
	public override void ShowAd(AdType adType) { }

	[Token(Token = "0x6000066")]
	public abstract void SkipNextAppReturnAds() { }

	[Token(Token = "0x6000069")]
	public abstract AdMetaData WrapImpression(AdType adType, object impression) { }

}

