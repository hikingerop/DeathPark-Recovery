namespace CAS.Android;

[Token(Token = "0x200001D")]
internal class CASSettingsClient : IAdsSettings, ITargetingOptions
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000093")]
	private readonly AndroidJavaClass settingsBridge; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000094")]
	private bool <analyticsCollectionEnabled>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000046")]
	public override int age
	{
		[Address(RVA = "0xECC098", Offset = "0xECC098", Length = "0xEC")]
		[Token(Token = "0x6000158")]
		 get { } //Length: 236
		[Address(RVA = "0xECC184", Offset = "0xECC184", Length = "0xE4")]
		[Token(Token = "0x6000159")]
		 set { } //Length: 228
	}

	[Token(Token = "0x17000043")]
	public override bool allowInterstitialAdsWhenVideoCostAreLower
	{
		[Address(RVA = "0xECBB44", Offset = "0xECBB44", Length = "0xEC")]
		[Token(Token = "0x6000152")]
		 get { } //Length: 236
		[Address(RVA = "0xECBC30", Offset = "0xECBC30", Length = "0xE8")]
		[Token(Token = "0x6000153")]
		 set { } //Length: 232
	}

	[Token(Token = "0x17000036")]
	public bool analyticsCollectionEnabled
	{
		[Address(RVA = "0xECA4FC", Offset = "0xECA4FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000136")]
		 get { } //Length: 8
		[Address(RVA = "0xECA504", Offset = "0xECA504", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000137")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000038")]
	public override int bannerRefreshInterval
	{
		[Address(RVA = "0xECA6DC", Offset = "0xECA6DC", Length = "0xEC")]
		[Token(Token = "0x600013A")]
		 get { } //Length: 236
		[Address(RVA = "0xECA7C8", Offset = "0xECA7C8", Length = "0xE4")]
		[Token(Token = "0x600013B")]
		 set { } //Length: 228
	}

	[Token(Token = "0x17000047")]
	public override string contentURL
	{
		[Address(RVA = "0xECC268", Offset = "0xECC268", Length = "0xEC")]
		[Token(Token = "0x600015A")]
		 get { } //Length: 236
		[Address(RVA = "0xECC354", Offset = "0xECC354", Length = "0xC4")]
		[Token(Token = "0x600015B")]
		 set { } //Length: 196
	}

	[Token(Token = "0x17000044")]
	public override Gender gender
	{
		[Address(RVA = "0xECBD18", Offset = "0xECBD18", Length = "0xEC")]
		[Token(Token = "0x6000154")]
		 get { } //Length: 236
		[Address(RVA = "0xECBE04", Offset = "0xECBE04", Length = "0xE4")]
		[Token(Token = "0x6000155")]
		 set { } //Length: 228
	}

	[Token(Token = "0x17000039")]
	public override int interstitialInterval
	{
		[Address(RVA = "0xECA8AC", Offset = "0xECA8AC", Length = "0xEC")]
		[Token(Token = "0x600013C")]
		 get { } //Length: 236
		[Address(RVA = "0xECA998", Offset = "0xECA998", Length = "0xE4")]
		[Token(Token = "0x600013D")]
		 set { } //Length: 228
	}

	[Token(Token = "0x17000041")]
	public override bool iOSAppPauseOnBackground
	{
		[Address(RVA = "0xECB95C", Offset = "0xECB95C", Length = "0x8")]
		[Token(Token = "0x600014E")]
		 get { } //Length: 8
		[Address(RVA = "0xECB964", Offset = "0xECB964", Length = "0x4")]
		[Token(Token = "0x600014F")]
		 set { } //Length: 4
	}

	[Token(Token = "0x1700003D")]
	public override bool isDebugMode
	{
		[Address(RVA = "0xECAFEC", Offset = "0xECAFEC", Length = "0xEC")]
		[Token(Token = "0x6000144")]
		 get { } //Length: 236
		[Address(RVA = "0xECB0D8", Offset = "0xECB0D8", Length = "0xE8")]
		[Token(Token = "0x6000145")]
		 set { } //Length: 232
	}

	[Token(Token = "0x17000040")]
	public override bool isExecuteEventsOnUnityThread
	{
		[Address(RVA = "0xECB898", Offset = "0xECB898", Length = "0x60")]
		[Token(Token = "0x600014C")]
		 get { } //Length: 96
		[Address(RVA = "0xECB8F8", Offset = "0xECB8F8", Length = "0x64")]
		[Token(Token = "0x600014D")]
		 set { } //Length: 100
	}

	[Token(Token = "0x1700003E")]
	public override bool isMutedAdSounds
	{
		[Address(RVA = "0xECB1C0", Offset = "0xECB1C0", Length = "0xEC")]
		[Token(Token = "0x6000146")]
		 get { } //Length: 236
		[Address(RVA = "0xECB2AC", Offset = "0xECB2AC", Length = "0xE8")]
		[Token(Token = "0x6000147")]
		 set { } //Length: 232
	}

	[Token(Token = "0x1700003F")]
	public override LoadingManagerMode loadingMode
	{
		[Address(RVA = "0xECB394", Offset = "0xECB394", Length = "0xEC")]
		[Token(Token = "0x6000148")]
		 get { } //Length: 236
		[Address(RVA = "0xECB480", Offset = "0xECB480", Length = "0xE4")]
		[Token(Token = "0x6000149")]
		 set { } //Length: 228
	}

	[Token(Token = "0x17000048")]
	public override bool locationCollectionEnabled
	{
		[Address(RVA = "0xECB96C", Offset = "0xECB96C", Length = "0xEC")]
		[Token(Token = "0x600015C")]
		 get { } //Length: 236
		[Address(RVA = "0xECBA5C", Offset = "0xECBA5C", Length = "0xE8")]
		[Token(Token = "0x600015D")]
		 set { } //Length: 232
	}

	[Token(Token = "0x1700003C")]
	public override Audience taggedAudience
	{
		[Address(RVA = "0xECAE1C", Offset = "0xECAE1C", Length = "0xEC")]
		[Token(Token = "0x6000142")]
		 get { } //Length: 236
		[Address(RVA = "0xECAF08", Offset = "0xECAF08", Length = "0xE4")]
		[Token(Token = "0x6000143")]
		 set { } //Length: 228
	}

	[Token(Token = "0x17000042")]
	public override bool trackLocationEnabled
	{
		[Address(RVA = "0xECB968", Offset = "0xECB968", Length = "0x4")]
		[Token(Token = "0x6000150")]
		 get { } //Length: 4
		[Address(RVA = "0xECBA58", Offset = "0xECBA58", Length = "0x4")]
		[Token(Token = "0x6000151")]
		 set { } //Length: 4
	}

	[Token(Token = "0x17000037")]
	public override int trialAdFreeInterval
	{
		[Address(RVA = "0xECA50C", Offset = "0xECA50C", Length = "0xEC")]
		[Token(Token = "0x6000138")]
		 get { } //Length: 236
		[Address(RVA = "0xECA5F8", Offset = "0xECA5F8", Length = "0xE4")]
		[Token(Token = "0x6000139")]
		 set { } //Length: 228
	}

	[Token(Token = "0x1700003B")]
	public override CCPAStatus userCCPAStatus
	{
		[Address(RVA = "0xECAC4C", Offset = "0xECAC4C", Length = "0xEC")]
		[Token(Token = "0x6000140")]
		 get { } //Length: 236
		[Address(RVA = "0xECAD38", Offset = "0xECAD38", Length = "0xE4")]
		[Token(Token = "0x6000141")]
		 set { } //Length: 228
	}

	[Token(Token = "0x1700003A")]
	public override ConsentStatus userConsent
	{
		[Address(RVA = "0xECAA7C", Offset = "0xECAA7C", Length = "0xEC")]
		[Token(Token = "0x600013E")]
		 get { } //Length: 236
		[Address(RVA = "0xECAB68", Offset = "0xECAB68", Length = "0xE4")]
		[Token(Token = "0x600013F")]
		 set { } //Length: 228
	}

	[Token(Token = "0x17000045")]
	public override string userID
	{
		[Address(RVA = "0xECBEE8", Offset = "0xECBEE8", Length = "0xEC")]
		[Token(Token = "0x6000156")]
		 get { } //Length: 236
		[Address(RVA = "0xECBFD4", Offset = "0xECBFD4", Length = "0xC4")]
		[Token(Token = "0x6000157")]
		 set { } //Length: 196
	}

	[Address(RVA = "0xEC58EC", Offset = "0xEC58EC", Length = "0x84")]
	[Token(Token = "0x6000130")]
	public CASSettingsClient() { }

	[Address(RVA = "0xECC098", Offset = "0xECC098", Length = "0xEC")]
	[Token(Token = "0x6000158")]
	public override int get_age() { }

	[Address(RVA = "0xECBB44", Offset = "0xECBB44", Length = "0xEC")]
	[Token(Token = "0x6000152")]
	public override bool get_allowInterstitialAdsWhenVideoCostAreLower() { }

	[Address(RVA = "0xECA4FC", Offset = "0xECA4FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000136")]
	public bool get_analyticsCollectionEnabled() { }

	[Address(RVA = "0xECA6DC", Offset = "0xECA6DC", Length = "0xEC")]
	[Token(Token = "0x600013A")]
	public override int get_bannerRefreshInterval() { }

	[Address(RVA = "0xECC268", Offset = "0xECC268", Length = "0xEC")]
	[Token(Token = "0x600015A")]
	public override string get_contentURL() { }

	[Address(RVA = "0xECBD18", Offset = "0xECBD18", Length = "0xEC")]
	[Token(Token = "0x6000154")]
	public override Gender get_gender() { }

	[Address(RVA = "0xECA8AC", Offset = "0xECA8AC", Length = "0xEC")]
	[Token(Token = "0x600013C")]
	public override int get_interstitialInterval() { }

	[Address(RVA = "0xECB95C", Offset = "0xECB95C", Length = "0x8")]
	[Token(Token = "0x600014E")]
	public override bool get_iOSAppPauseOnBackground() { }

	[Address(RVA = "0xECAFEC", Offset = "0xECAFEC", Length = "0xEC")]
	[Token(Token = "0x6000144")]
	public override bool get_isDebugMode() { }

	[Address(RVA = "0xECB898", Offset = "0xECB898", Length = "0x60")]
	[Token(Token = "0x600014C")]
	public override bool get_isExecuteEventsOnUnityThread() { }

	[Address(RVA = "0xECB1C0", Offset = "0xECB1C0", Length = "0xEC")]
	[Token(Token = "0x6000146")]
	public override bool get_isMutedAdSounds() { }

	[Address(RVA = "0xECB394", Offset = "0xECB394", Length = "0xEC")]
	[Token(Token = "0x6000148")]
	public override LoadingManagerMode get_loadingMode() { }

	[Address(RVA = "0xECB96C", Offset = "0xECB96C", Length = "0xEC")]
	[Token(Token = "0x600015C")]
	public override bool get_locationCollectionEnabled() { }

	[Address(RVA = "0xECAE1C", Offset = "0xECAE1C", Length = "0xEC")]
	[Token(Token = "0x6000142")]
	public override Audience get_taggedAudience() { }

	[Address(RVA = "0xECB968", Offset = "0xECB968", Length = "0x4")]
	[Token(Token = "0x6000150")]
	public override bool get_trackLocationEnabled() { }

	[Address(RVA = "0xECA50C", Offset = "0xECA50C", Length = "0xEC")]
	[Token(Token = "0x6000138")]
	public override int get_trialAdFreeInterval() { }

	[Address(RVA = "0xECAC4C", Offset = "0xECAC4C", Length = "0xEC")]
	[Token(Token = "0x6000140")]
	public override CCPAStatus get_userCCPAStatus() { }

	[Address(RVA = "0xECAA7C", Offset = "0xECAA7C", Length = "0xEC")]
	[Token(Token = "0x600013E")]
	public override ConsentStatus get_userConsent() { }

	[Address(RVA = "0xECBEE8", Offset = "0xECBEE8", Length = "0xEC")]
	[Token(Token = "0x6000156")]
	public override string get_userID() { }

	[Address(RVA = "0xEC66FC", Offset = "0xEC66FC", Length = "0xEC")]
	[Token(Token = "0x6000134")]
	public string GetActiveMediationPattern() { }

	[Address(RVA = "0xECC788", Offset = "0xECC788", Length = "0x100")]
	[Token(Token = "0x6000161")]
	public override ConsentStatus GetAdditionalConsent(int providerId) { }

	[Address(RVA = "0xEC5BA0", Offset = "0xEC5BA0", Length = "0xEC")]
	[Token(Token = "0x600015F")]
	public float GetDeviceScreenScale() { }

	[Address(RVA = "0xEC5AB4", Offset = "0xEC5AB4", Length = "0xEC")]
	[Token(Token = "0x6000131")]
	public string GetSDKVersion() { }

	[Address(RVA = "0xECC688", Offset = "0xECC688", Length = "0x100")]
	[Token(Token = "0x6000160")]
	public override ConsentStatus GetVendorConsent(int vendorId) { }

	[Address(RVA = "0xEC67E8", Offset = "0xEC67E8", Length = "0x100")]
	[Token(Token = "0x6000135")]
	public bool IsActiveMediationNetwork(AdNetwork net) { }

	[Address(RVA = "0xEC5C8C", Offset = "0xEC5C8C", Length = "0xC4")]
	[Token(Token = "0x6000133")]
	public void ReportCustomRevenue(string json) { }

	[Address(RVA = "0xECB7D4", Offset = "0xECB7D4", Length = "0xC4")]
	[Token(Token = "0x600014B")]
	public override void RestartInterstitialInterval() { }

	[Address(RVA = "0xECC184", Offset = "0xECC184", Length = "0xE4")]
	[Token(Token = "0x6000159")]
	public override void set_age(int value) { }

	[Address(RVA = "0xECBC30", Offset = "0xECBC30", Length = "0xE8")]
	[Token(Token = "0x6000153")]
	public override void set_allowInterstitialAdsWhenVideoCostAreLower(bool value) { }

	[Address(RVA = "0xECA504", Offset = "0xECA504", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000137")]
	public void set_analyticsCollectionEnabled(bool value) { }

	[Address(RVA = "0xECA7C8", Offset = "0xECA7C8", Length = "0xE4")]
	[Token(Token = "0x600013B")]
	public override void set_bannerRefreshInterval(int value) { }

	[Address(RVA = "0xECC354", Offset = "0xECC354", Length = "0xC4")]
	[Token(Token = "0x600015B")]
	public override void set_contentURL(string value) { }

	[Address(RVA = "0xECBE04", Offset = "0xECBE04", Length = "0xE4")]
	[Token(Token = "0x6000155")]
	public override void set_gender(Gender value) { }

	[Address(RVA = "0xECA998", Offset = "0xECA998", Length = "0xE4")]
	[Token(Token = "0x600013D")]
	public override void set_interstitialInterval(int value) { }

	[Address(RVA = "0xECB964", Offset = "0xECB964", Length = "0x4")]
	[Token(Token = "0x600014F")]
	public override void set_iOSAppPauseOnBackground(bool value) { }

	[Address(RVA = "0xECB0D8", Offset = "0xECB0D8", Length = "0xE8")]
	[Token(Token = "0x6000145")]
	public override void set_isDebugMode(bool value) { }

	[Address(RVA = "0xECB8F8", Offset = "0xECB8F8", Length = "0x64")]
	[Token(Token = "0x600014D")]
	public override void set_isExecuteEventsOnUnityThread(bool value) { }

	[Address(RVA = "0xECB2AC", Offset = "0xECB2AC", Length = "0xE8")]
	[Token(Token = "0x6000147")]
	public override void set_isMutedAdSounds(bool value) { }

	[Address(RVA = "0xECB480", Offset = "0xECB480", Length = "0xE4")]
	[Token(Token = "0x6000149")]
	public override void set_loadingMode(LoadingManagerMode value) { }

	[Address(RVA = "0xECBA5C", Offset = "0xECBA5C", Length = "0xE8")]
	[Token(Token = "0x600015D")]
	public override void set_locationCollectionEnabled(bool value) { }

	[Address(RVA = "0xECAF08", Offset = "0xECAF08", Length = "0xE4")]
	[Token(Token = "0x6000143")]
	public override void set_taggedAudience(Audience value) { }

	[Address(RVA = "0xECBA58", Offset = "0xECBA58", Length = "0x4")]
	[Token(Token = "0x6000151")]
	public override void set_trackLocationEnabled(bool value) { }

	[Address(RVA = "0xECA5F8", Offset = "0xECA5F8", Length = "0xE4")]
	[Token(Token = "0x6000139")]
	public override void set_trialAdFreeInterval(int value) { }

	[Address(RVA = "0xECAD38", Offset = "0xECAD38", Length = "0xE4")]
	[Token(Token = "0x6000141")]
	public override void set_userCCPAStatus(CCPAStatus value) { }

	[Address(RVA = "0xECAB68", Offset = "0xECAB68", Length = "0xE4")]
	[Token(Token = "0x600013F")]
	public override void set_userConsent(ConsentStatus value) { }

	[Address(RVA = "0xECBFD4", Offset = "0xECBFD4", Length = "0xC4")]
	[Token(Token = "0x6000157")]
	public override void set_userID(string value) { }

	[Address(RVA = "0xECC418", Offset = "0xECC418", Length = "0x270")]
	[Token(Token = "0x600015E")]
	public override void SetKeywords(IList<String> keywords) { }

	[Address(RVA = "0xECB564", Offset = "0xECB564", Length = "0x270")]
	[Token(Token = "0x600014A")]
	public override void SetTestDeviceIds(IList<String> testDeviceIds) { }

	[Address(RVA = "0xEC6548", Offset = "0xEC6548", Length = "0xC4")]
	[Token(Token = "0x6000132")]
	public void ValidateIntegration() { }

}

