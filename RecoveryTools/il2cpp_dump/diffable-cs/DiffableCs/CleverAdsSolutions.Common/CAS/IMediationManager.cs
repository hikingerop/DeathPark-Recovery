namespace CAS;

[Token(Token = "0x200001B")]
[WikiPage("https://docs.page/cleveradssolutions/docs/Unity/Initialize-SDK")]
public interface IMediationManager
{

	[Token(Token = "0x14000018")]
	public event Action OnAppOpenAdClicked
	{
		[CompilerGenerated]
		[Token(Token = "0x6000063")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000064")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000019")]
	public event Action OnAppOpenAdClosed
	{
		[CompilerGenerated]
		[Token(Token = "0x6000065")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000066")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000015")]
	public event CASEventWithAdError OnAppOpenAdFailedToLoad
	{
		[CompilerGenerated]
		[Token(Token = "0x600005D")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x600005E")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000017")]
	public event CASEventWithError OnAppOpenAdFailedToShow
	{
		[CompilerGenerated]
		[Token(Token = "0x6000061")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000062")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000016")]
	public event CASEventWithMeta OnAppOpenAdImpression
	{
		[CompilerGenerated]
		[Token(Token = "0x600005F")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000060")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000014")]
	public event Action OnAppOpenAdLoaded
	{
		[CompilerGenerated]
		[Token(Token = "0x600005B")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x600005C")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400001D")]
	public event Action OnAppReturnAdClicked
	{
		[CompilerGenerated]
		[Token(Token = "0x6000072")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000073")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400001E")]
	public event Action OnAppReturnAdClosed
	{
		[CompilerGenerated]
		[Token(Token = "0x6000074")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000075")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400001C")]
	public event CASEventWithError OnAppReturnAdFailedToShow
	{
		[CompilerGenerated]
		[Token(Token = "0x6000070")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000071")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400001B")]
	public event CASEventWithMeta OnAppReturnAdImpression
	{
		[CompilerGenerated]
		[Token(Token = "0x600006E")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x600006F")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400001A")]
	public event Action OnAppReturnAdShown
	{
		[CompilerGenerated]
		[Token(Token = "0x600006C")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x600006D")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400000A")]
	public event Action OnInterstitialAdClicked
	{
		[CompilerGenerated]
		[Token(Token = "0x6000047")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000048")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400000B")]
	public event Action OnInterstitialAdClosed
	{
		[CompilerGenerated]
		[Token(Token = "0x6000049")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x600004A")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000006")]
	public event CASEventWithAdError OnInterstitialAdFailedToLoad
	{
		[CompilerGenerated]
		[Token(Token = "0x600003F")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000040")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000009")]
	public event CASEventWithError OnInterstitialAdFailedToShow
	{
		[CompilerGenerated]
		[Token(Token = "0x6000045")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000046")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000008")]
	public event CASEventWithMeta OnInterstitialAdImpression
	{
		[CompilerGenerated]
		[Token(Token = "0x6000043")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000044")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000005")]
	public event Action OnInterstitialAdLoaded
	{
		[CompilerGenerated]
		[Token(Token = "0x600003D")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x600003E")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000007")]
	public event Action OnInterstitialAdShown
	{
		[CompilerGenerated]
		[Token(Token = "0x6000041")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000042")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000011")]
	public event Action OnRewardedAdClicked
	{
		[CompilerGenerated]
		[Token(Token = "0x6000055")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000056")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000013")]
	public event Action OnRewardedAdClosed
	{
		[CompilerGenerated]
		[Token(Token = "0x6000059")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x600005A")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000012")]
	public event Action OnRewardedAdCompleted
	{
		[CompilerGenerated]
		[Token(Token = "0x6000057")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000058")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400000D")]
	public event CASEventWithAdError OnRewardedAdFailedToLoad
	{
		[CompilerGenerated]
		[Token(Token = "0x600004D")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x600004E")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000010")]
	public event CASEventWithError OnRewardedAdFailedToShow
	{
		[CompilerGenerated]
		[Token(Token = "0x6000053")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000054")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400000F")]
	public event CASEventWithMeta OnRewardedAdImpression
	{
		[CompilerGenerated]
		[Token(Token = "0x6000051")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000052")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400000C")]
	public event Action OnRewardedAdLoaded
	{
		[CompilerGenerated]
		[Token(Token = "0x600004B")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x600004C")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400000E")]
	public event Action OnRewardedAdShown
	{
		[CompilerGenerated]
		[Token(Token = "0x600004F")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000050")]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x6000063")]
	public void add_OnAppOpenAdClicked(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000065")]
	public void add_OnAppOpenAdClosed(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x600005D")]
	public void add_OnAppOpenAdFailedToLoad(CASEventWithAdError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000061")]
	public void add_OnAppOpenAdFailedToShow(CASEventWithError value) { }

	[CompilerGenerated]
	[Token(Token = "0x600005F")]
	public void add_OnAppOpenAdImpression(CASEventWithMeta value) { }

	[CompilerGenerated]
	[Token(Token = "0x600005B")]
	public void add_OnAppOpenAdLoaded(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000072")]
	public void add_OnAppReturnAdClicked(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000074")]
	public void add_OnAppReturnAdClosed(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000070")]
	public void add_OnAppReturnAdFailedToShow(CASEventWithError value) { }

	[CompilerGenerated]
	[Token(Token = "0x600006E")]
	public void add_OnAppReturnAdImpression(CASEventWithMeta value) { }

	[CompilerGenerated]
	[Token(Token = "0x600006C")]
	public void add_OnAppReturnAdShown(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000047")]
	public void add_OnInterstitialAdClicked(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000049")]
	public void add_OnInterstitialAdClosed(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x600003F")]
	public void add_OnInterstitialAdFailedToLoad(CASEventWithAdError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000045")]
	public void add_OnInterstitialAdFailedToShow(CASEventWithError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000043")]
	public void add_OnInterstitialAdImpression(CASEventWithMeta value) { }

	[CompilerGenerated]
	[Token(Token = "0x600003D")]
	public void add_OnInterstitialAdLoaded(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000041")]
	public void add_OnInterstitialAdShown(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000055")]
	public void add_OnRewardedAdClicked(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000059")]
	public void add_OnRewardedAdClosed(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000057")]
	public void add_OnRewardedAdCompleted(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x600004D")]
	public void add_OnRewardedAdFailedToLoad(CASEventWithAdError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000053")]
	public void add_OnRewardedAdFailedToShow(CASEventWithError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000051")]
	public void add_OnRewardedAdImpression(CASEventWithMeta value) { }

	[CompilerGenerated]
	[Token(Token = "0x600004B")]
	public void add_OnRewardedAdLoaded(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x600004F")]
	public void add_OnRewardedAdShown(Action value) { }

	[Token(Token = "0x600006B")]
	public IAdView GetAdView(AdSize size) { }

	[Token(Token = "0x6000068")]
	public bool IsReadyAd(AdType adType) { }

	[Token(Token = "0x6000067")]
	public void LoadAd(AdType adType) { }

	[CompilerGenerated]
	[Token(Token = "0x6000064")]
	public void remove_OnAppOpenAdClicked(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000066")]
	public void remove_OnAppOpenAdClosed(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x600005E")]
	public void remove_OnAppOpenAdFailedToLoad(CASEventWithAdError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000062")]
	public void remove_OnAppOpenAdFailedToShow(CASEventWithError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000060")]
	public void remove_OnAppOpenAdImpression(CASEventWithMeta value) { }

	[CompilerGenerated]
	[Token(Token = "0x600005C")]
	public void remove_OnAppOpenAdLoaded(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000073")]
	public void remove_OnAppReturnAdClicked(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000075")]
	public void remove_OnAppReturnAdClosed(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000071")]
	public void remove_OnAppReturnAdFailedToShow(CASEventWithError value) { }

	[CompilerGenerated]
	[Token(Token = "0x600006F")]
	public void remove_OnAppReturnAdImpression(CASEventWithMeta value) { }

	[CompilerGenerated]
	[Token(Token = "0x600006D")]
	public void remove_OnAppReturnAdShown(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000048")]
	public void remove_OnInterstitialAdClicked(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x600004A")]
	public void remove_OnInterstitialAdClosed(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000040")]
	public void remove_OnInterstitialAdFailedToLoad(CASEventWithAdError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000046")]
	public void remove_OnInterstitialAdFailedToShow(CASEventWithError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000044")]
	public void remove_OnInterstitialAdImpression(CASEventWithMeta value) { }

	[CompilerGenerated]
	[Token(Token = "0x600003E")]
	public void remove_OnInterstitialAdLoaded(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000042")]
	public void remove_OnInterstitialAdShown(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000056")]
	public void remove_OnRewardedAdClicked(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x600005A")]
	public void remove_OnRewardedAdClosed(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000058")]
	public void remove_OnRewardedAdCompleted(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x600004E")]
	public void remove_OnRewardedAdFailedToLoad(CASEventWithAdError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000054")]
	public void remove_OnRewardedAdFailedToShow(CASEventWithError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000052")]
	public void remove_OnRewardedAdImpression(CASEventWithMeta value) { }

	[CompilerGenerated]
	[Token(Token = "0x600004C")]
	public void remove_OnRewardedAdLoaded(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000050")]
	public void remove_OnRewardedAdShown(Action value) { }

	[Token(Token = "0x6000076")]
	public void SetAppReturnAdsEnabled(bool enable) { }

	[Token(Token = "0x6000069")]
	public void ShowAd(AdType adType) { }

	[Token(Token = "0x600006A")]
	public void ShowAd(AdType adType, string placement) { }

}

