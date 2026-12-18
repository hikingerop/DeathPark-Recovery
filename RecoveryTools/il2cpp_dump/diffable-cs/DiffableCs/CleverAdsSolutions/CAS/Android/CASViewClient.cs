namespace CAS.Android;

[Token(Token = "0x200001E")]
internal sealed class CASViewClient : CASViewBase, Handler
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000095")]
	private readonly AndroidJavaObject _bridge; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000096")]
	private CASCallback _callback; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000097")]
	private string _placement; //Field offset: 0x70

	[Token(Token = "0x17000049")]
	public virtual bool isReady
	{
		[Address(RVA = "0xECC888", Offset = "0xECC888", Length = "0xEC")]
		[Token(Token = "0x6000162")]
		 get { } //Length: 236
	}

	[Token(Token = "0x1700004B")]
	public virtual string placement
	{
		[Address(RVA = "0xECCB44", Offset = "0xECCB44", Length = "0x8")]
		[Token(Token = "0x6000165")]
		 get { } //Length: 8
		[Address(RVA = "0xECCB4C", Offset = "0xECCB4C", Length = "0xC8")]
		[Token(Token = "0x6000166")]
		 set { } //Length: 200
	}

	[Token(Token = "0x1700004A")]
	public virtual int refreshInterval
	{
		[Address(RVA = "0xECC974", Offset = "0xECC974", Length = "0xEC")]
		[Token(Token = "0x6000163")]
		 get { } //Length: 236
		[Address(RVA = "0xECCA60", Offset = "0xECCA60", Length = "0xE4")]
		[Token(Token = "0x6000164")]
		 set { } //Length: 228
	}

	[Address(RVA = "0xECA294", Offset = "0xECA294", Length = "0x1AC")]
	[Token(Token = "0x6000167")]
	internal CASViewClient(CASManagerBase manager, AdSize size) { }

	[Address(RVA = "0xECCC14", Offset = "0xECCC14", Length = "0xC4")]
	[Token(Token = "0x6000168")]
	internal virtual void DestroyNative() { }

	[Address(RVA = "0xECCCD8", Offset = "0xECCCD8", Length = "0xC4")]
	[Token(Token = "0x6000169")]
	internal virtual void Enable() { }

	[Address(RVA = "0xECC888", Offset = "0xECC888", Length = "0xEC")]
	[Token(Token = "0x6000162")]
	public virtual bool get_isReady() { }

	[Address(RVA = "0xECCB44", Offset = "0xECCB44", Length = "0x8")]
	[Token(Token = "0x6000165")]
	public virtual string get_placement() { }

	[Address(RVA = "0xECC974", Offset = "0xECC974", Length = "0xEC")]
	[Token(Token = "0x6000163")]
	public virtual int get_refreshInterval() { }

	[Address(RVA = "0xECCD9C", Offset = "0xECCD9C", Length = "0xC4")]
	[Token(Token = "0x600016A")]
	public virtual void LoadNative() { }

	[Address(RVA = "0xECCB4C", Offset = "0xECCB4C", Length = "0xC8")]
	[Token(Token = "0x6000166")]
	public virtual void set_placement(string value) { }

	[Address(RVA = "0xECCA60", Offset = "0xECCA60", Length = "0xE4")]
	[Token(Token = "0x6000164")]
	public virtual void set_refreshInterval(int value) { }

	[Address(RVA = "0xECCE60", Offset = "0xECCE60", Length = "0x138")]
	[Token(Token = "0x600016B")]
	public virtual void SetActive(bool active) { }

	[Address(RVA = "0xECCF98", Offset = "0xECCF98", Length = "0x174")]
	[Token(Token = "0x600016C")]
	protected virtual void SetPositionNative(int position, int x, int y) { }

	[Address(RVA = "0xECD10C", Offset = "0xECD10C", Length = "0x174")]
	[Token(Token = "0x600016D")]
	protected virtual void SetPositionPxNative(int position, int x, int y) { }

}

