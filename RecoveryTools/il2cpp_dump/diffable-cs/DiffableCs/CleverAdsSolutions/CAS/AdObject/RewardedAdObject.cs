namespace CAS.AdObject;

[AddComponentMenu("CleverAdsSolutions/Rewarded Ad Object")]
[DisallowMultipleComponent]
[HelpURL("https://docs.page/cleveradssolutions/docs/Unity/Rewarded-Ad-object")]
[Token(Token = "0x2000029")]
public sealed class RewardedAdObject : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000D8")]
	public ManagerIndex managerId; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000D9")]
	[Tooltip("An optional placement name for the ad instance that helps categorize and track statistics across different ad placements.")]
	private string placement; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000DA")]
	public bool restartInterstitialInterval; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000DB")]
	public UnityEvent OnAdLoaded; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000DC")]
	public CASUEventWithError OnAdFailedToLoad; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000DD")]
	public CASUEventWithError OnAdFailedToShow; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000DE")]
	public UnityEvent OnAdShown; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000DF")]
	public UnityEvent OnAdClicked; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000E0")]
	public UnityEvent OnAdClosed; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000E1")]
	public CASUEventWithMeta OnAdImpression; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000E2")]
	public UnityEvent OnReward; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000E3")]
	private IMediationManager manager; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40000E4")]
	private bool loadAdOnAwake; //Field offset: 0x80

	[Token(Token = "0x17000051")]
	public bool isAdReady
	{
		[Address(RVA = "0xED1B7C", Offset = "0xED1B7C", Length = "0xB4")]
		[Token(Token = "0x60001B2")]
		 get { } //Length: 180
	}

	[Address(RVA = "0xED29D8", Offset = "0xED29D8", Length = "0x8")]
	[Token(Token = "0x60001BB")]
	public RewardedAdObject() { }

	[Address(RVA = "0xED2918", Offset = "0xED2918", Length = "0xC0")]
	[Token(Token = "0x60001BA")]
	private void AdClosed() { }

	[Address(RVA = "0xED283C", Offset = "0xED283C", Length = "0x74")]
	[Token(Token = "0x60001B8")]
	private void AdFailedToLoad(AdError error) { }

	[Address(RVA = "0xED28B0", Offset = "0xED28B0", Length = "0x68")]
	[Token(Token = "0x60001B9")]
	private void AdFailedToShow(string error) { }

	[Address(RVA = "0xED1B7C", Offset = "0xED1B7C", Length = "0xB4")]
	[Token(Token = "0x60001B2")]
	public bool get_isAdReady() { }

	[Address(RVA = "0xED1C30", Offset = "0xED1C30", Length = "0xB8")]
	[Token(Token = "0x60001B3")]
	public void LoadAd() { }

	[Address(RVA = "0xED1F38", Offset = "0xED1F38", Length = "0x534")]
	[Token(Token = "0x60001B6")]
	private void OnDestroy() { }

	[Address(RVA = "0xED246C", Offset = "0xED246C", Length = "0x3D0")]
	[Token(Token = "0x60001B7")]
	private void OnManagerReady(int index, CASManagerBase manager) { }

	[Address(RVA = "0xED1CE8", Offset = "0xED1CE8", Length = "0x13C")]
	[Token(Token = "0x60001B4")]
	public void Present() { }

	[Address(RVA = "0xED1E24", Offset = "0xED1E24", Length = "0x114")]
	[Token(Token = "0x60001B5")]
	private void Start() { }

}

