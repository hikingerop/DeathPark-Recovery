namespace CAS.AdObject;

[AddComponentMenu("CleverAdsSolutions/Interstitial Ad Object")]
[DisallowMultipleComponent]
[HelpURL("https://docs.page/cleveradssolutions/docs/Unity/Interstitial-Ad-object")]
[Token(Token = "0x2000022")]
public sealed class InterstitialAdObject : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000B9")]
	public ManagerIndex managerId; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000BA")]
	[Tooltip("An optional placement name for the ad instance that helps categorize and track statistics across different ad placements.")]
	private string placement; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000BB")]
	public UnityEvent OnAdLoaded; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000BC")]
	public CASUEventWithError OnAdFailedToLoad; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000BD")]
	public CASUEventWithError OnAdFailedToShow; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000BE")]
	public UnityEvent OnAdShown; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000BF")]
	public UnityEvent OnAdClicked; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000C0")]
	public UnityEvent OnAdClosed; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000C1")]
	public CASUEventWithMeta OnAdImpression; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000C2")]
	private IMediationManager manager; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000C3")]
	private bool loadAdOnAwake; //Field offset: 0x70

	[Token(Token = "0x1700004E")]
	public bool isAdReady
	{
		[Address(RVA = "0xECFB48", Offset = "0xECFB48", Length = "0xB4")]
		[Token(Token = "0x6000196")]
		 get { } //Length: 180
	}

	[Address(RVA = "0xED0810", Offset = "0xED0810", Length = "0x8")]
	[Token(Token = "0x600019E")]
	public InterstitialAdObject() { }

	[Address(RVA = "0xED0734", Offset = "0xED0734", Length = "0x74")]
	[Token(Token = "0x600019C")]
	private void AdFailedToLoad(AdError error) { }

	[Address(RVA = "0xED07A8", Offset = "0xED07A8", Length = "0x68")]
	[Token(Token = "0x600019D")]
	private void AdFailedToShow(string error) { }

	[Address(RVA = "0xECFB48", Offset = "0xECFB48", Length = "0xB4")]
	[Token(Token = "0x6000196")]
	public bool get_isAdReady() { }

	[Address(RVA = "0xECFBFC", Offset = "0xECFBFC", Length = "0xB8")]
	[Token(Token = "0x6000197")]
	public void LoadAd() { }

	[Address(RVA = "0xECFF04", Offset = "0xECFF04", Length = "0x49C")]
	[Token(Token = "0x600019A")]
	private void OnDestroy() { }

	[Address(RVA = "0xED03A0", Offset = "0xED03A0", Length = "0x394")]
	[Token(Token = "0x600019B")]
	private void OnManagerReady(int index, CASManagerBase manager) { }

	[Address(RVA = "0xECFCB4", Offset = "0xECFCB4", Length = "0x13C")]
	[Token(Token = "0x6000198")]
	public void Present() { }

	[Address(RVA = "0xECFDF0", Offset = "0xECFDF0", Length = "0x114")]
	[Token(Token = "0x6000199")]
	private void Start() { }

}

