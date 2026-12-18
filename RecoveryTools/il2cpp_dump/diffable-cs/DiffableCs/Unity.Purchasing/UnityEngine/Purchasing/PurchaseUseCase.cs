namespace UnityEngine.Purchasing;

[Token(Token = "0x200007E")]
internal class PurchaseUseCase : IPurchaseUseCase, IStorePurchaseCallback
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000C7")]
	private readonly IStore <m_Store>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000C8")]
	private Action<PendingOrder> OnPurchaseSuccess; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000C9")]
	private Action<FailedOrder> OnPurchaseFail; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000CA")]
	private Action<DeferredOrder> OnPurchaseDefer; //Field offset: 0x28

	[Token(Token = "0x14000018")]
	public override event Action<DeferredOrder> OnPurchaseDefer
	{
		[Address(RVA = "0x188DA34", Offset = "0x188DA34", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000195")]
		 add { } //Length: 176
		[Address(RVA = "0x188DAE4", Offset = "0x188DAE4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000196")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000017")]
	public override event Action<FailedOrder> OnPurchaseFail
	{
		[Address(RVA = "0x18826EC", Offset = "0x18826EC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000193")]
		 add { } //Length: 176
		[Address(RVA = "0x188D984", Offset = "0x188D984", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000194")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000016")]
	public override event Action<PendingOrder> OnPurchaseSuccess
	{
		[Address(RVA = "0x188D824", Offset = "0x188D824", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000191")]
		 add { } //Length: 176
		[Address(RVA = "0x188D8D4", Offset = "0x188D8D4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000192")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000034")]
	protected IStore m_Store
	{
		[Address(RVA = "0x188D770", Offset = "0x188D770", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600018E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1882634", Offset = "0x1882634", Length = "0xB8")]
	[Token(Token = "0x600018F")]
	internal PurchaseUseCase(IStore storeResponsible) { }

	[Address(RVA = "0x188DA34", Offset = "0x188DA34", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000195")]
	public override void add_OnPurchaseDefer(Action<DeferredOrder> value) { }

	[Address(RVA = "0x18826EC", Offset = "0x18826EC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000193")]
	public override void add_OnPurchaseFail(Action<FailedOrder> value) { }

	[Address(RVA = "0x188D824", Offset = "0x188D824", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000191")]
	public override void add_OnPurchaseSuccess(Action<PendingOrder> value) { }

	[Address(RVA = "0x188D770", Offset = "0x188D770", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600018E")]
	protected IStore get_m_Store() { }

	[Address(RVA = "0x188DBB0", Offset = "0x188DBB0", Length = "0x1C")]
	[Token(Token = "0x6000199")]
	public override void OnPurchaseDeferred(DeferredOrder deferredOrder) { }

	[Address(RVA = "0x1882E58", Offset = "0x1882E58", Length = "0x1C")]
	[Token(Token = "0x6000198")]
	public override void OnPurchaseFailed(FailedOrder failedOrder) { }

	[Address(RVA = "0x188DB94", Offset = "0x188DB94", Length = "0x1C")]
	[Token(Token = "0x6000197")]
	public override void OnPurchaseSucceeded(PendingOrder order) { }

	[Address(RVA = "0x188D778", Offset = "0x188D778", Length = "0xAC")]
	[Token(Token = "0x6000190")]
	public override void Purchase(ICart cart) { }

	[Address(RVA = "0x188DAE4", Offset = "0x188DAE4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000196")]
	public override void remove_OnPurchaseDefer(Action<DeferredOrder> value) { }

	[Address(RVA = "0x188D984", Offset = "0x188D984", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000194")]
	public override void remove_OnPurchaseFail(Action<FailedOrder> value) { }

	[Address(RVA = "0x188D8D4", Offset = "0x188D8D4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000192")]
	public override void remove_OnPurchaseSuccess(Action<PendingOrder> value) { }

}

