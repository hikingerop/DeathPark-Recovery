namespace CAS;

[Token(Token = "0x2000010")]
public class CASInitSettings : ScriptableObject, IManagerBuilder, IAdsPreset
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400004F")]
	public bool testAdMode; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000050")]
	public String[] managerIds; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000051")]
	public AdFlags allowedAdFlags; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000052")]
	public Audience audienceTagged; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Obsolete("No longer supported")]
	[Token(Token = "0x4000053")]
	public AdSize bannerSize; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	[Token(Token = "0x4000054")]
	private int bannerRefresh; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000055")]
	private int interstitialInterval; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x4000056")]
	private LoadingManagerMode loadingMode; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000057")]
	private bool debugMode; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[SerializeField]
	[Token(Token = "0x4000058")]
	private bool trackLocationEnabled; //Field offset: 0x41
	[FieldOffset(Offset = "0x42")]
	[SerializeField]
	[Token(Token = "0x4000059")]
	private bool interWhenNoRewardedAd; //Field offset: 0x42
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400005A")]
	internal string targetId; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400005B")]
	internal string userID; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400005C")]
	internal Dictionary<String, String> extras; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400005D")]
	internal CASInitCompleteEvent initListener; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400005E")]
	internal ConsentFlow consentFlow; //Field offset: 0x68

	[Token(Token = "0x17000011")]
	public override AdFlags defaultAllowedFormats
	{
		[Address(RVA = "0xEC732C", Offset = "0xEC732C", Length = "0x8")]
		[Token(Token = "0x60000C9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	public override Audience defaultAudienceTagged
	{
		[Address(RVA = "0xEC7334", Offset = "0xEC7334", Length = "0x8")]
		[Token(Token = "0x60000CA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000013")]
	public override int defaultBannerRefresh
	{
		[Address(RVA = "0xEC733C", Offset = "0xEC733C", Length = "0x8")]
		[Token(Token = "0x60000CB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	public override bool defaultDebugModeEnabled
	{
		[Address(RVA = "0xEC7354", Offset = "0xEC7354", Length = "0x8")]
		[Token(Token = "0x60000CE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public override int defaultInterstitialInterval
	{
		[Address(RVA = "0xEC7344", Offset = "0xEC7344", Length = "0x8")]
		[Token(Token = "0x60000CC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public override bool defaultInterstitialWhenNoRewardedAd
	{
		[Address(RVA = "0xEC736C", Offset = "0xEC736C", Length = "0x8")]
		[Token(Token = "0x60000D1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000017")]
	public override bool defaultIOSTrackLocationEnabled
	{
		[Address(RVA = "0xEC735C", Offset = "0xEC735C", Length = "0x8")]
		[Token(Token = "0x60000CF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	public override LoadingManagerMode defaultLoadingMode
	{
		[Address(RVA = "0xEC734C", Offset = "0xEC734C", Length = "0x8")]
		[Token(Token = "0x60000CD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	public override bool defaultLocationCollectionEnabled
	{
		[Address(RVA = "0xEC7364", Offset = "0xEC7364", Length = "0x8")]
		[Token(Token = "0x60000D0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public override int managersCount
	{
		[Address(RVA = "0xEC61E0", Offset = "0xEC61E0", Length = "0x18")]
		[Token(Token = "0x60000D2")]
		 get { } //Length: 24
	}

	[Address(RVA = "0xEC73A4", Offset = "0xEC73A4", Length = "0xA0")]
	[Token(Token = "0x60000D6")]
	public CASInitSettings() { }

	[Address(RVA = "0xEC6F70", Offset = "0xEC6F70", Length = "0x70")]
	[Token(Token = "0x60000BD")]
	public override IMediationManager Build() { }

	[Address(RVA = "0xEC71E8", Offset = "0xEC71E8", Length = "0x54")]
	[Token(Token = "0x60000C5")]
	public override IManagerBuilder ClearMediationExtras() { }

	[Address(RVA = "0xEC732C", Offset = "0xEC732C", Length = "0x8")]
	[Token(Token = "0x60000C9")]
	public override AdFlags get_defaultAllowedFormats() { }

	[Address(RVA = "0xEC7334", Offset = "0xEC7334", Length = "0x8")]
	[Token(Token = "0x60000CA")]
	public override Audience get_defaultAudienceTagged() { }

	[Address(RVA = "0xEC733C", Offset = "0xEC733C", Length = "0x8")]
	[Token(Token = "0x60000CB")]
	public override int get_defaultBannerRefresh() { }

	[Address(RVA = "0xEC7354", Offset = "0xEC7354", Length = "0x8")]
	[Token(Token = "0x60000CE")]
	public override bool get_defaultDebugModeEnabled() { }

	[Address(RVA = "0xEC7344", Offset = "0xEC7344", Length = "0x8")]
	[Token(Token = "0x60000CC")]
	public override int get_defaultInterstitialInterval() { }

	[Address(RVA = "0xEC736C", Offset = "0xEC736C", Length = "0x8")]
	[Token(Token = "0x60000D1")]
	public override bool get_defaultInterstitialWhenNoRewardedAd() { }

	[Address(RVA = "0xEC735C", Offset = "0xEC735C", Length = "0x8")]
	[Token(Token = "0x60000CF")]
	public override bool get_defaultIOSTrackLocationEnabled() { }

	[Address(RVA = "0xEC734C", Offset = "0xEC734C", Length = "0x8")]
	[Token(Token = "0x60000CD")]
	public override LoadingManagerMode get_defaultLoadingMode() { }

	[Address(RVA = "0xEC7364", Offset = "0xEC7364", Length = "0x8")]
	[Token(Token = "0x60000D0")]
	public override bool get_defaultLocationCollectionEnabled() { }

	[Address(RVA = "0xEC61E0", Offset = "0xEC61E0", Length = "0x18")]
	[Token(Token = "0x60000D2")]
	public override int get_managersCount() { }

	[Address(RVA = "0xEC7374", Offset = "0xEC7374", Length = "0x30")]
	[Token(Token = "0x60000D3")]
	public override string GetManagerId(int index) { }

	[Address(RVA = "0xEC61FC", Offset = "0xEC61FC", Length = "0x68")]
	[Token(Token = "0x60000D4")]
	public override int IndexOfManagerId(string id) { }

	[Address(RVA = "0xEC6F6C", Offset = "0xEC6F6C", Length = "0x4")]
	[Token(Token = "0x60000BC")]
	public override IMediationManager Initialize() { }

	[Address(RVA = "0xEC32B8", Offset = "0xEC32B8", Length = "0x6C")]
	[Token(Token = "0x60000D5")]
	public override bool IsTestAdMode() { }

	[Address(RVA = "0xEC7240", Offset = "0xEC7240", Length = "0xE4")]
	[Token(Token = "0x60000C7")]
	public override IManagerBuilder WithCASId(string casId) { }

	[Address(RVA = "0xEC6FE0", Offset = "0xEC6FE0", Length = "0xE0")]
	[Token(Token = "0x60000BF")]
	public override IManagerBuilder WithCASId(int index) { }

	[Address(RVA = "0xEC70C4", Offset = "0xEC70C4", Length = "0x8")]
	[Token(Token = "0x60000C0")]
	public override IManagerBuilder WithCompletionListener(CASInitCompleteEvent listener) { }

	[Address(RVA = "0xEC7128", Offset = "0xEC7128", Length = "0x8")]
	[Token(Token = "0x60000C3")]
	public override IManagerBuilder WithConsentFlow(ConsentFlow flow) { }

	[Address(RVA = "0xEC70CC", Offset = "0xEC70CC", Length = "0x54")]
	[Token(Token = "0x60000C1")]
	public override IManagerBuilder WithEnabledAdTypes(AdFlags[] adTypes) { }

	[Address(RVA = "0xEC723C", Offset = "0xEC723C", Length = "0x4")]
	[Token(Token = "0x60000C6")]
	public override IManagerBuilder WithManagerId(string managerId) { }

	[Address(RVA = "0xEC70C0", Offset = "0xEC70C0", Length = "0x4")]
	[Token(Token = "0x60000BE")]
	public override IManagerBuilder WithManagerIdAtIndex(int index) { }

	[Address(RVA = "0xEC7130", Offset = "0xEC7130", Length = "0xB8")]
	[Token(Token = "0x60000C4")]
	public override IManagerBuilder WithMediationExtras(string key, string value) { }

	[Address(RVA = "0xEC7324", Offset = "0xEC7324", Length = "0x8")]
	[Token(Token = "0x60000C8")]
	public override IManagerBuilder WithTestAdMode(bool test) { }

	[Address(RVA = "0xEC7120", Offset = "0xEC7120", Length = "0x8")]
	[Token(Token = "0x60000C2")]
	public override IManagerBuilder WithUserID(string userID) { }

}

