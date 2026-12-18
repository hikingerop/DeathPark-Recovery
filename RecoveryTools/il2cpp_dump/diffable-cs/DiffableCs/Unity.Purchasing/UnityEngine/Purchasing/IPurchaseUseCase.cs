namespace UnityEngine.Purchasing;

[Token(Token = "0x2000047")]
internal interface IPurchaseUseCase
{

	[Token(Token = "0x1400000E")]
	public event Action<DeferredOrder> OnPurchaseDefer
	{
		[CompilerGenerated]
		[Token(Token = "0x60000BF")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60000C0")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400000D")]
	public event Action<FailedOrder> OnPurchaseFail
	{
		[CompilerGenerated]
		[Token(Token = "0x60000BD")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60000BE")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x1400000C")]
	public event Action<PendingOrder> OnPurchaseSuccess
	{
		[CompilerGenerated]
		[Token(Token = "0x60000BB")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60000BC")]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x60000BF")]
	public void add_OnPurchaseDefer(Action<DeferredOrder> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000BD")]
	public void add_OnPurchaseFail(Action<FailedOrder> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000BB")]
	public void add_OnPurchaseSuccess(Action<PendingOrder> value) { }

	[Token(Token = "0x60000BA")]
	public void Purchase(ICart cart) { }

	[CompilerGenerated]
	[Token(Token = "0x60000C0")]
	public void remove_OnPurchaseDefer(Action<DeferredOrder> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000BE")]
	public void remove_OnPurchaseFail(Action<FailedOrder> value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000BC")]
	public void remove_OnPurchaseSuccess(Action<PendingOrder> value) { }

}

