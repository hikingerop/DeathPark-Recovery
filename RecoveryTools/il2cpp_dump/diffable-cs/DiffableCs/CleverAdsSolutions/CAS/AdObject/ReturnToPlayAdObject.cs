namespace CAS.AdObject;

[AddComponentMenu("CleverAdsSolutions/Return To Play Ad Object")]
[DisallowMultipleComponent]
[HelpURL("https://docs.page/cleveradssolutions/docs/Unity/Return-To-Play-Ad-Object")]
[Token(Token = "0x2000028")]
public class ReturnToPlayAdObject : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000CE")]
	public ManagerIndex managerId; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000CF")]
	private bool _allowReturnToPlayAd; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000D0")]
	public UnityEvent OnAdLoaded; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000D1")]
	public CASUEventWithError OnAdFailedToLoad; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000D2")]
	public CASUEventWithError OnAdFailedToShow; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000D3")]
	public UnityEvent OnAdShown; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000D4")]
	public UnityEvent OnAdClicked; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000D5")]
	public UnityEvent OnAdClosed; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000D6")]
	public CASUEventWithMeta OnAdImpression; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000D7")]
	private IMediationManager manager; //Field offset: 0x68

	[Token(Token = "0x17000050")]
	public bool allowReturnToPlayAd
	{
		[Address(RVA = "0xED0FDC", Offset = "0xED0FDC", Length = "0x8")]
		[Token(Token = "0x60001AA")]
		 get { } //Length: 8
		[Address(RVA = "0xED0FE4", Offset = "0xED0FE4", Length = "0xC8")]
		[Token(Token = "0x60001AB")]
		 set { } //Length: 200
	}

	[Address(RVA = "0xED1B6C", Offset = "0xED1B6C", Length = "0x10")]
	[Token(Token = "0x60001B1")]
	public ReturnToPlayAdObject() { }

	[Address(RVA = "0xED1A90", Offset = "0xED1A90", Length = "0x74")]
	[Token(Token = "0x60001AF")]
	private void AdFailedToLoad(AdError error) { }

	[Address(RVA = "0xED1B04", Offset = "0xED1B04", Length = "0x68")]
	[Token(Token = "0x60001B0")]
	private void AdFailedToShow(string error) { }

	[Address(RVA = "0xED0FDC", Offset = "0xED0FDC", Length = "0x8")]
	[Token(Token = "0x60001AA")]
	public bool get_allowReturnToPlayAd() { }

	[Address(RVA = "0xED11C0", Offset = "0xED11C0", Length = "0x524")]
	[Token(Token = "0x60001AD")]
	private void OnDestroy() { }

	[Address(RVA = "0xED16E4", Offset = "0xED16E4", Length = "0x3AC")]
	[Token(Token = "0x60001AE")]
	private void OnManagerReady(int index, CASManagerBase manager) { }

	[Address(RVA = "0xED0FE4", Offset = "0xED0FE4", Length = "0xC8")]
	[Token(Token = "0x60001AB")]
	public void set_allowReturnToPlayAd(bool value) { }

	[Address(RVA = "0xED10AC", Offset = "0xED10AC", Length = "0x114")]
	[Token(Token = "0x60001AC")]
	private void Start() { }

}

