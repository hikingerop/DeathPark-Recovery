namespace CAS;

[Token(Token = "0x2000010")]
[WikiPage("https://docs.page/cleveradssolutions/docs/Unity/Configuring-SDK")]
public interface IAdsSettings
{

	[Token(Token = "0x1700000C")]
	public bool allowInterstitialAdsWhenVideoCostAreLower
	{
		[Token(Token = "0x6000016")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700000A")]
	public int bannerRefreshInterval
	{
		[Token(Token = "0x6000013")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700000B")]
	public int interstitialInterval
	{
		[Token(Token = "0x6000014")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700000D")]
	public bool isDebugMode
	{
		[Token(Token = "0x6000017")]
		 get { } //Length: 0
		[Token(Token = "0x6000018")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700000E")]
	public LoadingManagerMode loadingMode
	{
		[Token(Token = "0x6000019")]
		 get { } //Length: 0
		[Token(Token = "0x600001A")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000009")]
	public Audience taggedAudience
	{
		[Token(Token = "0x6000012")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6000017")]
	public bool get_isDebugMode() { }

	[Token(Token = "0x6000019")]
	public LoadingManagerMode get_loadingMode() { }

	[Token(Token = "0x6000015")]
	public void RestartInterstitialInterval() { }

	[Token(Token = "0x6000016")]
	public void set_allowInterstitialAdsWhenVideoCostAreLower(bool value) { }

	[Token(Token = "0x6000013")]
	public void set_bannerRefreshInterval(int value) { }

	[Token(Token = "0x6000014")]
	public void set_interstitialInterval(int value) { }

	[Token(Token = "0x6000018")]
	public void set_isDebugMode(bool value) { }

	[Token(Token = "0x600001A")]
	public void set_loadingMode(LoadingManagerMode value) { }

	[Token(Token = "0x6000012")]
	public void set_taggedAudience(Audience value) { }

}

