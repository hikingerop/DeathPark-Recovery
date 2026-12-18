namespace CAS;

[Token(Token = "0x200000C")]
internal abstract class CASViewBase : IAdView, IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000040")]
	protected CASManagerBase _manager; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000041")]
	protected AdPosition _position; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	[Token(Token = "0x4000042")]
	protected int _positionX; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000043")]
	protected int _positionY; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000044")]
	private CASViewEvent OnLoaded; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000045")]
	private CASViewEventWithError OnFailed; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000046")]
	private CASViewEventWithMeta OnImpression; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000047")]
	private CASViewEvent OnClicked; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000048")]
	private AdSize <size>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000049")]
	private Rect <rectInPixels>k__BackingField; //Field offset: 0x4C

	[Token(Token = "0x14000024")]
	public override event CASViewEvent OnClicked
	{
		[Address(RVA = "0xEC48CC", Offset = "0xEC48CC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600007D")]
		 add { } //Length: 156
		[Address(RVA = "0xEC4968", Offset = "0xEC4968", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600007E")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000022")]
	public override event CASViewEventWithError OnFailed
	{
		[Address(RVA = "0xEC465C", Offset = "0xEC465C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000079")]
		 add { } //Length: 156
		[Address(RVA = "0xEC46F8", Offset = "0xEC46F8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600007A")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000023")]
	public override event CASViewEventWithMeta OnImpression
	{
		[Address(RVA = "0xEC4794", Offset = "0xEC4794", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600007B")]
		 add { } //Length: 156
		[Address(RVA = "0xEC4830", Offset = "0xEC4830", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600007C")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000021")]
	public override event CASViewEvent OnLoaded
	{
		[Address(RVA = "0xEC4524", Offset = "0xEC4524", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000077")]
		 add { } //Length: 156
		[Address(RVA = "0xEC45C0", Offset = "0xEC45C0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000078")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x1700000F")]
	public abstract bool isReady
	{
		[Token(Token = "0x600008E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000009")]
	public override IMediationManager manager
	{
		[Address(RVA = "0xEC4A04", Offset = "0xEC4A04", Length = "0x8")]
		[Token(Token = "0x600007F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public abstract string placement
	{
		[Token(Token = "0x600008C")]
		 get { } //Length: 0
		[Token(Token = "0x600008D")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700000C")]
	public override AdPosition position
	{
		[Address(RVA = "0xEC4A6C", Offset = "0xEC4A6C", Length = "0x8")]
		[Token(Token = "0x6000085")]
		 get { } //Length: 8
		[Address(RVA = "0xEC4A74", Offset = "0xEC4A74", Length = "0x10")]
		[Token(Token = "0x6000086")]
		 set { } //Length: 16
	}

	[Token(Token = "0x1700000B")]
	public override Rect rectInPixels
	{
		[Address(RVA = "0xEC4A1C", Offset = "0xEC4A1C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000082")]
		 get { } //Length: 12
		[Address(RVA = "0xEC4A28", Offset = "0xEC4A28", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000083")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700000D")]
	public abstract int refreshInterval
	{
		[Token(Token = "0x600008A")]
		 get { } //Length: 0
		[Token(Token = "0x600008B")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700000A")]
	public private override AdSize size
	{
		[Address(RVA = "0xEC4A0C", Offset = "0xEC4A0C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000080")]
		 get { } //Length: 8
		[Address(RVA = "0xEC4A14", Offset = "0xEC4A14", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000081")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xEC4A34", Offset = "0xEC4A34", Length = "0x38")]
	[Token(Token = "0x6000084")]
	internal CASViewBase(CASManagerBase manager, AdSize size) { }

	[Address(RVA = "0xEC48CC", Offset = "0xEC48CC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600007D")]
	public override void add_OnClicked(CASViewEvent value) { }

	[Address(RVA = "0xEC465C", Offset = "0xEC465C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000079")]
	public override void add_OnFailed(CASViewEventWithError value) { }

	[Address(RVA = "0xEC4794", Offset = "0xEC4794", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600007B")]
	public override void add_OnImpression(CASViewEventWithMeta value) { }

	[Address(RVA = "0xEC4524", Offset = "0xEC4524", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000077")]
	public override void add_OnLoaded(CASViewEvent value) { }

	[Token(Token = "0x600008F")]
	internal abstract void DestroyNative() { }

	[Address(RVA = "0xEC4DF8", Offset = "0xEC4DF8", Length = "0x14")]
	[Token(Token = "0x6000094")]
	public override void DisableRefresh() { }

	[Address(RVA = "0xEC4DB8", Offset = "0xEC4DB8", Length = "0x40")]
	[Token(Token = "0x6000093")]
	public override void Dispose() { }

	[Token(Token = "0x6000087")]
	internal abstract void Enable() { }

	[Token(Token = "0x600008E")]
	public abstract bool get_isReady() { }

	[Address(RVA = "0xEC4A04", Offset = "0xEC4A04", Length = "0x8")]
	[Token(Token = "0x600007F")]
	public override IMediationManager get_manager() { }

	[Token(Token = "0x600008C")]
	public abstract string get_placement() { }

	[Address(RVA = "0xEC4A6C", Offset = "0xEC4A6C", Length = "0x8")]
	[Token(Token = "0x6000085")]
	public override AdPosition get_position() { }

	[Address(RVA = "0xEC4A1C", Offset = "0xEC4A1C", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000082")]
	public override Rect get_rectInPixels() { }

	[Token(Token = "0x600008A")]
	public abstract int get_refreshInterval() { }

	[Address(RVA = "0xEC4A0C", Offset = "0xEC4A0C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000080")]
	public override AdSize get_size() { }

	[Address(RVA = "0xEC4B08", Offset = "0xEC4B08", Length = "0x2B0")]
	[Token(Token = "0x6000098")]
	public override void HandleCallback(int action, int type, int error, string errorMessage, object impression) { }

	[Address(RVA = "0xEC4E0C", Offset = "0xEC4E0C", Length = "0xBC")]
	[Token(Token = "0x6000097")]
	private bool IsValidPosition(int x, int y, AdPosition position) { }

	[Address(RVA = "0xEC4ACC", Offset = "0xEC4ACC", Length = "0x3C")]
	[Token(Token = "0x6000092")]
	public override void Load() { }

	[Token(Token = "0x6000088")]
	public abstract void LoadNative() { }

	[Address(RVA = "0xEC4968", Offset = "0xEC4968", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600007E")]
	public override void remove_OnClicked(CASViewEvent value) { }

	[Address(RVA = "0xEC46F8", Offset = "0xEC46F8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600007A")]
	public override void remove_OnFailed(CASViewEventWithError value) { }

	[Address(RVA = "0xEC4830", Offset = "0xEC4830", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600007C")]
	public override void remove_OnImpression(CASViewEventWithMeta value) { }

	[Address(RVA = "0xEC45C0", Offset = "0xEC45C0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000078")]
	public override void remove_OnLoaded(CASViewEvent value) { }

	[Token(Token = "0x600008D")]
	public abstract void set_placement(string value) { }

	[Address(RVA = "0xEC4A74", Offset = "0xEC4A74", Length = "0x10")]
	[Token(Token = "0x6000086")]
	public override void set_position(AdPosition value) { }

	[Address(RVA = "0xEC4A28", Offset = "0xEC4A28", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000083")]
	public void set_rectInPixels(Rect value) { }

	[Token(Token = "0x600008B")]
	public abstract void set_refreshInterval(int value) { }

	[Address(RVA = "0xEC4A14", Offset = "0xEC4A14", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000081")]
	private void set_size(AdSize value) { }

	[Token(Token = "0x6000089")]
	public abstract void SetActive(bool active) { }

	[Address(RVA = "0xEC4A84", Offset = "0xEC4A84", Length = "0x48")]
	[Token(Token = "0x6000095")]
	public override void SetPosition(int x, int y, AdPosition position) { }

	[Token(Token = "0x6000090")]
	protected abstract void SetPositionNative(int position, int x, int y) { }

	[Address(RVA = "0xEC4EC8", Offset = "0xEC4EC8", Length = "0x48")]
	[Token(Token = "0x6000096")]
	public override void SetPositionPx(int x, int y, AdPosition position) { }

	[Token(Token = "0x6000091")]
	protected abstract void SetPositionPxNative(int position, int x, int y) { }

}

