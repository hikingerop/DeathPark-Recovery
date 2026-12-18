namespace CAS.Android;

[Token(Token = "0x200001C")]
internal sealed class CASManagerClient : CASManagerBase, Handler
{
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x4000091")]
	private AndroidJavaObject _managerBridge; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x4000092")]
	private CASCallback _managerCallback; //Field offset: 0x140

	[Address(RVA = "0xEC61F8", Offset = "0xEC61F8", Length = "0x4")]
	[Token(Token = "0x600012F")]
	public CASManagerClient() { }

	[Address(RVA = "0xECA22C", Offset = "0xECA22C", Length = "0x68")]
	[Token(Token = "0x600012D")]
	protected virtual CASViewBase CreateAdView(AdSize size) { }

	[Address(RVA = "0xEC9EB0", Offset = "0xEC9EB0", Length = "0xE4")]
	[Token(Token = "0x6000129")]
	public virtual void DisposeAd(AdType adType) { }

	[Address(RVA = "0xEC9A0C", Offset = "0xEC9A0C", Length = "0xE4")]
	[Token(Token = "0x6000124")]
	public virtual void EnableAd(AdType adType) { }

	[Address(RVA = "0xEC8EB0", Offset = "0xEC8EB0", Length = "0xA98")]
	[Token(Token = "0x6000122")]
	internal virtual void Init(CASInitSettings initSettings) { }

	[Address(RVA = "0xEC9BB4", Offset = "0xEC9BB4", Length = "0x100")]
	[Token(Token = "0x6000126")]
	public virtual bool IsReadyAd(AdType adType) { }

	[Address(RVA = "0xEC9CB4", Offset = "0xEC9CB4", Length = "0xE4")]
	[Token(Token = "0x6000127")]
	protected virtual void LoadAdNetive(AdType adType) { }

	[Address(RVA = "0xECA080", Offset = "0xECA080", Length = "0xE8")]
	[Token(Token = "0x600012B")]
	public virtual void SetAppReturnAdsEnabled(bool enable) { }

	[Address(RVA = "0xEC9948", Offset = "0xEC9948", Length = "0xC4")]
	[Token(Token = "0x6000123")]
	protected virtual void SetLastPageAdContentNative(string json) { }

	[Address(RVA = "0xEC9AF0", Offset = "0xEC9AF0", Length = "0xC4")]
	[Token(Token = "0x6000125")]
	public virtual void SetServerSideVerificationData(string data) { }

	[Address(RVA = "0xEC9D98", Offset = "0xEC9D98", Length = "0x118")]
	[Token(Token = "0x6000128")]
	public virtual void ShowAd(AdType adType, string placement) { }

	[Address(RVA = "0xECA168", Offset = "0xECA168", Length = "0xC4")]
	[Token(Token = "0x600012C")]
	public virtual void SkipNextAppReturnAds() { }

	[Address(RVA = "0xEC9F94", Offset = "0xEC9F94", Length = "0xEC")]
	[Preserve]
	[Token(Token = "0x600012A")]
	public bool TryOpenDebugger() { }

	[Address(RVA = "0xECA440", Offset = "0xECA440", Length = "0xBC")]
	[Token(Token = "0x600012E")]
	public virtual AdMetaData WrapImpression(AdType adType, object impression) { }

}

