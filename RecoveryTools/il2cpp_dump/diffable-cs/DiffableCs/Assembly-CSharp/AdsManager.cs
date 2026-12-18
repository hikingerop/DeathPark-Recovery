//Type is in global namespace

[Token(Token = "0x20001A7")]
public abstract class AdsManager : MonoBehaviour
{

	[Address(RVA = "0xE599D4", Offset = "0xE599D4", Length = "0x8")]
	[Token(Token = "0x6000813")]
	protected AdsManager() { }

	[Token(Token = "0x6000811")]
	public abstract bool AppOpenIsLoaded() { }

	[Address(RVA = "0xE598EC", Offset = "0xE598EC", Length = "0xE8")]
	[Token(Token = "0x6000812")]
	protected string GetPlacement() { }

	[Token(Token = "0x600080E")]
	public abstract void HideBanner() { }

	[Token(Token = "0x600080F")]
	public abstract bool InterstitialIsLoaded() { }

	[Token(Token = "0x6000810")]
	public abstract bool RewardedIsLoaded() { }

	[Token(Token = "0x6000809")]
	public abstract void ShowAd(string placement) { }

	[Token(Token = "0x6000808")]
	public abstract void ShowAppOpenAd(string placement) { }

	[Token(Token = "0x600080D")]
	public abstract void ShowBanner() { }

	[Token(Token = "0x600080C")]
	public abstract void ShowRewardedAd(string bonusEventName, string placement) { }

	[Token(Token = "0x600080A")]
	public abstract void StartGhostAd() { }

	[Token(Token = "0x600080B")]
	public abstract void StopGhostAd() { }

}

