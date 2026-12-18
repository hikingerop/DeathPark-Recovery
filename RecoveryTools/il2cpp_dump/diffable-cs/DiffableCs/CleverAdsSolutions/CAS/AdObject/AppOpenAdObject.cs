namespace CAS.AdObject;

[AddComponentMenu("CleverAdsSolutions/AppOpen Ad Object")]
[DisallowMultipleComponent]
[HelpURL("https://docs.page/cleveradssolutions/docs/Unity/App-Open-Ad-object")]
[Token(Token = "0x200001F")]
public sealed class AppOpenAdObject : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000098")]
	public ManagerIndex managerId; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000099")]
	[Tooltip("An optional placement name for the ad instance that helps categorize and track statistics across different ad placements.")]
	private string placement; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x400009A")]
	private bool autoshow; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400009B")]
	public UnityEvent OnAdLoaded; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400009C")]
	public CASUEventWithError OnAdFailedToLoad; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400009D")]
	public CASUEventWithError OnAdFailedToShow; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400009E")]
	public UnityEvent OnAdShown; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400009F")]
	public UnityEvent OnAdClicked; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000A0")]
	public UnityEvent OnAdClosed; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000A1")]
	public CASUEventWithMeta OnAdImpression; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000A2")]
	private IMediationManager manager; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000A3")]
	private bool loadAdOnAwake; //Field offset: 0x78

	[Address(RVA = "0xECE0EC", Offset = "0xECE0EC", Length = "0x8")]
	[Token(Token = "0x6000177")]
	public AppOpenAdObject() { }

	[Address(RVA = "0xECDF88", Offset = "0xECDF88", Length = "0x74")]
	[Token(Token = "0x6000174")]
	private void AdFailedToLoad(AdError error) { }

	[Address(RVA = "0xECDFFC", Offset = "0xECDFFC", Length = "0x68")]
	[Token(Token = "0x6000175")]
	private void AdFailedToShow(string error) { }

	[Address(RVA = "0xECE064", Offset = "0xECE064", Length = "0x88")]
	[Token(Token = "0x6000176")]
	private void AppForeground() { }

	[Address(RVA = "0xECD338", Offset = "0xECD338", Length = "0xB4")]
	[Token(Token = "0x600016F")]
	public bool IsLoaded() { }

	[Address(RVA = "0xECD280", Offset = "0xECD280", Length = "0xB8")]
	[Token(Token = "0x600016E")]
	public void Load() { }

	[Address(RVA = "0xECD63C", Offset = "0xECD63C", Length = "0x4F4")]
	[Token(Token = "0x6000172")]
	private void OnDestroy() { }

	[Address(RVA = "0xECDB30", Offset = "0xECDB30", Length = "0x458")]
	[Token(Token = "0x6000173")]
	private void OnManagerReady(int index, CASManagerBase manager) { }

	[Address(RVA = "0xECD3EC", Offset = "0xECD3EC", Length = "0x13C")]
	[Token(Token = "0x6000170")]
	public void Show() { }

	[Address(RVA = "0xECD528", Offset = "0xECD528", Length = "0x114")]
	[Token(Token = "0x6000171")]
	private void Start() { }

}

