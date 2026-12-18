namespace CAS.AdObject;

[AddComponentMenu("CleverAdsSolutions/Banner Ad Object")]
[DisallowMultipleComponent]
[HelpURL("https://docs.page/cleveradssolutions/docs/Unity/Banner-Ad-object")]
[Token(Token = "0x2000020")]
public sealed class BannerAdObject : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x40000A4")]
	private static BannerAdObject <Instance>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000A5")]
	public ManagerIndex managerId; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000A6")]
	private AdPosition adPosition; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	[Token(Token = "0x40000A7")]
	[Tooltip("For greater control over where an AdView is placed on screen. Use Density-independent Pixels (DP).")]
	private Vector2Int adOffset; //Field offset: 0x2C
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	[Token(Token = "0x40000A8")]
	private AdSize adSize; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x40000A9")]
	[Tooltip("An optional placement name for the ad instance that helps categorize and track statistics across different ad placements.")]
	private string placement; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000AA")]
	public UnityEvent OnAdLoaded; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000AB")]
	public CASUEventWithError OnAdFailedToLoad; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000AC")]
	public UnityEvent OnAdShown; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000AD")]
	public UnityEvent OnAdClicked; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000AE")]
	public UnityEvent OnAdHidden; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000AF")]
	public CASUEventWithMeta OnAdImpression; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000B0")]
	private IMediationManager manager; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000B1")]
	private IAdView adView; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40000B2")]
	private bool loadAdOnAwake; //Field offset: 0x80

	[Token(Token = "0x1700004C")]
	public private static BannerAdObject Instance
	{
		[Address(RVA = "0xECE0F4", Offset = "0xECE0F4", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000178")]
		 get { } //Length: 72
		[Address(RVA = "0xECE13C", Offset = "0xECE13C", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x6000179")]
		private set { } //Length: 76
	}

	[Token(Token = "0x1700004D")]
	public Rect rectInPixels
	{
		[Address(RVA = "0xECEA74", Offset = "0xECEA74", Length = "0xB0")]
		[Token(Token = "0x600017E")]
		 get { } //Length: 176
	}

	[Address(RVA = "0xECF620", Offset = "0xECF620", Length = "0x68")]
	[Token(Token = "0x600018D")]
	public BannerAdObject() { }

	[Address(RVA = "0xECF5F8", Offset = "0xECF5F8", Length = "0x28")]
	[Token(Token = "0x600018C")]
	private void AdClicked(IAdView view) { }

	[Address(RVA = "0xECF5A0", Offset = "0xECF5A0", Length = "0x58")]
	[Token(Token = "0x600018B")]
	private void AdImpression(IAdView ad, AdMetaData impression) { }

	[Address(RVA = "0xECF4A8", Offset = "0xECF4A8", Length = "0x54")]
	[Token(Token = "0x6000189")]
	private void AdLoaded(IAdView ad) { }

	[Address(RVA = "0xECF4FC", Offset = "0xECF4FC", Length = "0xA4")]
	[Token(Token = "0x600018A")]
	private void AdLoadFailed(IAdView ad, AdError error) { }

	[Address(RVA = "0xECEB30", Offset = "0xECEB30", Length = "0x4C")]
	[Token(Token = "0x6000181")]
	private void Awake() { }

	[Address(RVA = "0xECF04C", Offset = "0xECF04C", Length = "0x35C")]
	[Token(Token = "0x6000187")]
	private void DetachAdView() { }

	[Address(RVA = "0xECE0F4", Offset = "0xECE0F4", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000178")]
	public static BannerAdObject get_Instance() { }

	[Address(RVA = "0xECEA74", Offset = "0xECEA74", Length = "0xB0")]
	[Token(Token = "0x600017E")]
	public Rect get_rectInPixels() { }

	[Address(RVA = "0xECE9C0", Offset = "0xECE9C0", Length = "0xB4")]
	[Token(Token = "0x600017D")]
	public void LoadAd() { }

	[Address(RVA = "0xECEF10", Offset = "0xECEF10", Length = "0x13C")]
	[Token(Token = "0x6000185")]
	private void OnDestroy() { }

	[Address(RVA = "0xECEE4C", Offset = "0xECEE4C", Length = "0xC4")]
	[Token(Token = "0x6000184")]
	private void OnDisable() { }

	[Address(RVA = "0xECEC90", Offset = "0xECEC90", Length = "0x1BC")]
	[Token(Token = "0x6000183")]
	private void OnEnable() { }

	[Address(RVA = "0xECF3A8", Offset = "0xECF3A8", Length = "0x100")]
	[Token(Token = "0x6000186")]
	private void OnManagerReady(int index, CASManagerBase manager) { }

	[Address(RVA = "0xECE360", Offset = "0xECE360", Length = "0x660")]
	[Token(Token = "0x6000188")]
	private void RefreshLinkWithAdView() { }

	[Address(RVA = "0xECE13C", Offset = "0xECE13C", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x6000179")]
	private static void set_Instance(BannerAdObject value) { }

	[Address(RVA = "0xECE278", Offset = "0xECE278", Length = "0xE0")]
	[Token(Token = "0x600017B")]
	public void SetAdPosition(int x, int y, AdPosition position = 1) { }

	[Address(RVA = "0xECE188", Offset = "0xECE188", Length = "0xF0")]
	[Token(Token = "0x600017A")]
	public void SetAdPosition(AdPosition position) { }

	[Address(RVA = "0xECEB24", Offset = "0xECEB24", Length = "0x4")]
	[Token(Token = "0x600017F")]
	public void SetAdPositionEnumIndex(int enumIndex) { }

	[Address(RVA = "0xECE358", Offset = "0xECE358", Length = "0x8")]
	[Token(Token = "0x600017C")]
	public void SetAdSize(AdSize size) { }

	[Address(RVA = "0xECEB28", Offset = "0xECEB28", Length = "0x8")]
	[Token(Token = "0x6000180")]
	public void SetAdSizeEnumIndex(int enumIndex) { }

	[Address(RVA = "0xECEB7C", Offset = "0xECEB7C", Length = "0x114")]
	[Token(Token = "0x6000182")]
	private void Start() { }

}

