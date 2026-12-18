namespace CAS.Unity;

[Token(Token = "0x2000011")]
internal class CASSettingsClient : IAdsSettings, ITargetingOptions
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400005F")]
	private bool <analyticsCollectionEnabled>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000060")]
	private int <trialAdFreeInterval>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000061")]
	private int <bannerRefreshInterval>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000062")]
	private int <interstitialInterval>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000063")]
	private ConsentStatus <userConsent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000064")]
	private CCPAStatus <userCCPAStatus>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000065")]
	private Audience <taggedAudience>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000066")]
	private bool <isDebugMode>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x4000067")]
	private bool <isMutedAdSounds>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000068")]
	private LoadingManagerMode <loadingMode>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000069")]
	private bool <iOSAppPauseOnBackground>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[FieldOffset(Offset = "0x35")]
	[Token(Token = "0x400006A")]
	private bool <allowInterstitialAdsWhenVideoCostAreLower>k__BackingField; //Field offset: 0x35
	[CompilerGenerated]
	[FieldOffset(Offset = "0x36")]
	[Token(Token = "0x400006B")]
	private bool <trackLocationEnabled>k__BackingField; //Field offset: 0x36
	[CompilerGenerated]
	[FieldOffset(Offset = "0x37")]
	[Token(Token = "0x400006C")]
	private bool <locationCollectionEnabled>k__BackingField; //Field offset: 0x37
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400006D")]
	private bool <isExecuteEventsOnUnityThread>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400006E")]
	private string <userID>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400006F")]
	private Gender <gender>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000070")]
	private int <age>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000071")]
	private string <contentURL>k__BackingField; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000072")]
	public float lastInterImpressionTimestamp; //Field offset: 0x58

	[Token(Token = "0x1700002C")]
	public override int age
	{
		[Address(RVA = "0xEC7554", Offset = "0xEC7554", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F9")]
		 get { } //Length: 8
		[Address(RVA = "0xEC755C", Offset = "0xEC755C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000FA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000026")]
	public override bool allowInterstitialAdsWhenVideoCostAreLower
	{
		[Address(RVA = "0xEC74F4", Offset = "0xEC74F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000ED")]
		 get { } //Length: 8
		[Address(RVA = "0xEC74FC", Offset = "0xEC74FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000EE")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001B")]
	public bool analyticsCollectionEnabled
	{
		[Address(RVA = "0xEC7444", Offset = "0xEC7444", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D7")]
		 get { } //Length: 8
		[Address(RVA = "0xEC744C", Offset = "0xEC744C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001D")]
	public override int bannerRefreshInterval
	{
		[Address(RVA = "0xEC7464", Offset = "0xEC7464", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DB")]
		 get { } //Length: 8
		[Address(RVA = "0xEC746C", Offset = "0xEC746C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002D")]
	public override string contentURL
	{
		[Address(RVA = "0xEC7564", Offset = "0xEC7564", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000FB")]
		 get { } //Length: 8
		[Address(RVA = "0xEC756C", Offset = "0xEC756C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000FC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002B")]
	public override Gender gender
	{
		[Address(RVA = "0xEC7544", Offset = "0xEC7544", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F7")]
		 get { } //Length: 8
		[Address(RVA = "0xEC754C", Offset = "0xEC754C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public override int interstitialInterval
	{
		[Address(RVA = "0xEC7474", Offset = "0xEC7474", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DD")]
		 get { } //Length: 8
		[Address(RVA = "0xEC747C", Offset = "0xEC747C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DE")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000025")]
	public override bool iOSAppPauseOnBackground
	{
		[Address(RVA = "0xEC74E4", Offset = "0xEC74E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000EB")]
		 get { } //Length: 8
		[Address(RVA = "0xEC74EC", Offset = "0xEC74EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000EC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000022")]
	public override bool isDebugMode
	{
		[Address(RVA = "0xEC74B4", Offset = "0xEC74B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E5")]
		 get { } //Length: 8
		[Address(RVA = "0xEC74BC", Offset = "0xEC74BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000029")]
	public override bool isExecuteEventsOnUnityThread
	{
		[Address(RVA = "0xEC7524", Offset = "0xEC7524", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F3")]
		 get { } //Length: 8
		[Address(RVA = "0xEC752C", Offset = "0xEC752C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000023")]
	public override bool isMutedAdSounds
	{
		[Address(RVA = "0xEC74C4", Offset = "0xEC74C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E7")]
		 get { } //Length: 8
		[Address(RVA = "0xEC74CC", Offset = "0xEC74CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000024")]
	public override LoadingManagerMode loadingMode
	{
		[Address(RVA = "0xEC74D4", Offset = "0xEC74D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E9")]
		 get { } //Length: 8
		[Address(RVA = "0xEC74DC", Offset = "0xEC74DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000EA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000028")]
	public override bool locationCollectionEnabled
	{
		[Address(RVA = "0xEC7514", Offset = "0xEC7514", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F1")]
		 get { } //Length: 8
		[Address(RVA = "0xEC751C", Offset = "0xEC751C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000021")]
	public override Audience taggedAudience
	{
		[Address(RVA = "0xEC74A4", Offset = "0xEC74A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E3")]
		 get { } //Length: 8
		[Address(RVA = "0xEC74AC", Offset = "0xEC74AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000027")]
	public override bool trackLocationEnabled
	{
		[Address(RVA = "0xEC7504", Offset = "0xEC7504", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000EF")]
		 get { } //Length: 8
		[Address(RVA = "0xEC750C", Offset = "0xEC750C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001C")]
	public override int trialAdFreeInterval
	{
		[Address(RVA = "0xEC7454", Offset = "0xEC7454", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D9")]
		 get { } //Length: 8
		[Address(RVA = "0xEC745C", Offset = "0xEC745C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000020")]
	public override CCPAStatus userCCPAStatus
	{
		[Address(RVA = "0xEC7494", Offset = "0xEC7494", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E1")]
		 get { } //Length: 8
		[Address(RVA = "0xEC749C", Offset = "0xEC749C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001F")]
	public override ConsentStatus userConsent
	{
		[Address(RVA = "0xEC7484", Offset = "0xEC7484", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DF")]
		 get { } //Length: 8
		[Address(RVA = "0xEC748C", Offset = "0xEC748C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002A")]
	public override string userID
	{
		[Address(RVA = "0xEC7534", Offset = "0xEC7534", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F5")]
		 get { } //Length: 8
		[Address(RVA = "0xEC753C", Offset = "0xEC753C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F6")]
		 set { } //Length: 8
	}

	[Address(RVA = "0xEC5970", Offset = "0xEC5970", Length = "0x28")]
	[Token(Token = "0x60000FD")]
	internal CASSettingsClient() { }

	[Address(RVA = "0xEC7554", Offset = "0xEC7554", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F9")]
	public override int get_age() { }

	[Address(RVA = "0xEC74F4", Offset = "0xEC74F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000ED")]
	public override bool get_allowInterstitialAdsWhenVideoCostAreLower() { }

	[Address(RVA = "0xEC7444", Offset = "0xEC7444", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D7")]
	public bool get_analyticsCollectionEnabled() { }

	[Address(RVA = "0xEC7464", Offset = "0xEC7464", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DB")]
	public override int get_bannerRefreshInterval() { }

	[Address(RVA = "0xEC7564", Offset = "0xEC7564", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000FB")]
	public override string get_contentURL() { }

	[Address(RVA = "0xEC7544", Offset = "0xEC7544", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F7")]
	public override Gender get_gender() { }

	[Address(RVA = "0xEC7474", Offset = "0xEC7474", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DD")]
	public override int get_interstitialInterval() { }

	[Address(RVA = "0xEC74E4", Offset = "0xEC74E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000EB")]
	public override bool get_iOSAppPauseOnBackground() { }

	[Address(RVA = "0xEC74B4", Offset = "0xEC74B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E5")]
	public override bool get_isDebugMode() { }

	[Address(RVA = "0xEC7524", Offset = "0xEC7524", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F3")]
	public override bool get_isExecuteEventsOnUnityThread() { }

	[Address(RVA = "0xEC74C4", Offset = "0xEC74C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E7")]
	public override bool get_isMutedAdSounds() { }

	[Address(RVA = "0xEC74D4", Offset = "0xEC74D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E9")]
	public override LoadingManagerMode get_loadingMode() { }

	[Address(RVA = "0xEC7514", Offset = "0xEC7514", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F1")]
	public override bool get_locationCollectionEnabled() { }

	[Address(RVA = "0xEC74A4", Offset = "0xEC74A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E3")]
	public override Audience get_taggedAudience() { }

	[Address(RVA = "0xEC7504", Offset = "0xEC7504", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000EF")]
	public override bool get_trackLocationEnabled() { }

	[Address(RVA = "0xEC7454", Offset = "0xEC7454", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D9")]
	public override int get_trialAdFreeInterval() { }

	[Address(RVA = "0xEC7494", Offset = "0xEC7494", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E1")]
	public override CCPAStatus get_userCCPAStatus() { }

	[Address(RVA = "0xEC7484", Offset = "0xEC7484", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DF")]
	public override ConsentStatus get_userConsent() { }

	[Address(RVA = "0xEC7534", Offset = "0xEC7534", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F5")]
	public override string get_userID() { }

	[Address(RVA = "0xEC75A0", Offset = "0xEC75A0", Length = "0x8")]
	[Token(Token = "0x6000102")]
	public override ConsentStatus GetAdditionalConsent(int providerId) { }

	[Address(RVA = "0xEC7598", Offset = "0xEC7598", Length = "0x8")]
	[Token(Token = "0x6000101")]
	public override ConsentStatus GetVendorConsent(int vendorId) { }

	[Address(RVA = "0xEC7574", Offset = "0xEC7574", Length = "0x1C")]
	[Token(Token = "0x60000FE")]
	public override void RestartInterstitialInterval() { }

	[Address(RVA = "0xEC755C", Offset = "0xEC755C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000FA")]
	public override void set_age(int value) { }

	[Address(RVA = "0xEC74FC", Offset = "0xEC74FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000EE")]
	public override void set_allowInterstitialAdsWhenVideoCostAreLower(bool value) { }

	[Address(RVA = "0xEC744C", Offset = "0xEC744C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D8")]
	public void set_analyticsCollectionEnabled(bool value) { }

	[Address(RVA = "0xEC746C", Offset = "0xEC746C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DC")]
	public override void set_bannerRefreshInterval(int value) { }

	[Address(RVA = "0xEC756C", Offset = "0xEC756C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000FC")]
	public override void set_contentURL(string value) { }

	[Address(RVA = "0xEC754C", Offset = "0xEC754C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F8")]
	public override void set_gender(Gender value) { }

	[Address(RVA = "0xEC747C", Offset = "0xEC747C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DE")]
	public override void set_interstitialInterval(int value) { }

	[Address(RVA = "0xEC74EC", Offset = "0xEC74EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000EC")]
	public override void set_iOSAppPauseOnBackground(bool value) { }

	[Address(RVA = "0xEC74BC", Offset = "0xEC74BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E6")]
	public override void set_isDebugMode(bool value) { }

	[Address(RVA = "0xEC752C", Offset = "0xEC752C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F4")]
	public override void set_isExecuteEventsOnUnityThread(bool value) { }

	[Address(RVA = "0xEC74CC", Offset = "0xEC74CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E8")]
	public override void set_isMutedAdSounds(bool value) { }

	[Address(RVA = "0xEC74DC", Offset = "0xEC74DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000EA")]
	public override void set_loadingMode(LoadingManagerMode value) { }

	[Address(RVA = "0xEC751C", Offset = "0xEC751C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F2")]
	public override void set_locationCollectionEnabled(bool value) { }

	[Address(RVA = "0xEC74AC", Offset = "0xEC74AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E4")]
	public override void set_taggedAudience(Audience value) { }

	[Address(RVA = "0xEC750C", Offset = "0xEC750C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F0")]
	public override void set_trackLocationEnabled(bool value) { }

	[Address(RVA = "0xEC745C", Offset = "0xEC745C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DA")]
	public override void set_trialAdFreeInterval(int value) { }

	[Address(RVA = "0xEC749C", Offset = "0xEC749C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E2")]
	public override void set_userCCPAStatus(CCPAStatus value) { }

	[Address(RVA = "0xEC748C", Offset = "0xEC748C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E0")]
	public override void set_userConsent(ConsentStatus value) { }

	[Address(RVA = "0xEC753C", Offset = "0xEC753C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000F6")]
	public override void set_userID(string value) { }

	[Address(RVA = "0xEC7594", Offset = "0xEC7594", Length = "0x4")]
	[Token(Token = "0x6000100")]
	public override void SetKeywords(IList<String> keywords) { }

	[Address(RVA = "0xEC7590", Offset = "0xEC7590", Length = "0x4")]
	[Token(Token = "0x60000FF")]
	public override void SetTestDeviceIds(IList<String> testDeviceIds) { }

}

