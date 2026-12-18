namespace System;

[Token(Token = "0x2000090")]
internal abstract class IOAsyncResult : IAsyncResult
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000256")]
	private AsyncCallback async_callback; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000257")]
	private object async_state; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000258")]
	private ManualResetEvent wait_handle; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000259")]
	private bool completed_synchronously; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x400025A")]
	private bool completed; //Field offset: 0x29

	[Token(Token = "0x1700007F")]
	public AsyncCallback AsyncCallback
	{
		[Address(RVA = "0x16DE100", Offset = "0x16DE100", Length = "0x8")]
		[Token(Token = "0x6000275")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000080")]
	public override object AsyncState
	{
		[Address(RVA = "0x16DE108", Offset = "0x16DE108", Length = "0x8")]
		[Token(Token = "0x6000276")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000081")]
	public override WaitHandle AsyncWaitHandle
	{
		[Address(RVA = "0x16DE110", Offset = "0x16DE110", Length = "0x120")]
		[Token(Token = "0x6000277")]
		 get { } //Length: 288
	}

	[Token(Token = "0x17000082")]
	public override bool CompletedSynchronously
	{
		[Address(RVA = "0x16DE230", Offset = "0x16DE230", Length = "0x8")]
		[Token(Token = "0x6000278")]
		 get { } //Length: 8
		[Address(RVA = "0x16DE238", Offset = "0x16DE238", Length = "0x8")]
		[Token(Token = "0x6000279")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000083")]
	public override bool IsCompleted
	{
		[Address(RVA = "0x16DE240", Offset = "0x16DE240", Length = "0x8")]
		[Token(Token = "0x600027A")]
		 get { } //Length: 8
		[Address(RVA = "0x16DE248", Offset = "0x16DE248", Length = "0xD0")]
		[Token(Token = "0x600027B")]
		 set { } //Length: 208
	}

	[Address(RVA = "0x16DE0AC", Offset = "0x16DE0AC", Length = "0x8")]
	[Token(Token = "0x6000272")]
	protected IOAsyncResult() { }

	[Address(RVA = "0x16DE0D4", Offset = "0x16DE0D4", Length = "0x2C")]
	[Token(Token = "0x6000274")]
	protected IOAsyncResult(AsyncCallback async_callback, object async_state) { }

	[Token(Token = "0x600027C")]
	internal abstract void CompleteDisposed() { }

	[Address(RVA = "0x16DE100", Offset = "0x16DE100", Length = "0x8")]
	[Token(Token = "0x6000275")]
	public AsyncCallback get_AsyncCallback() { }

	[Address(RVA = "0x16DE108", Offset = "0x16DE108", Length = "0x8")]
	[Token(Token = "0x6000276")]
	public override object get_AsyncState() { }

	[Address(RVA = "0x16DE110", Offset = "0x16DE110", Length = "0x120")]
	[Token(Token = "0x6000277")]
	public override WaitHandle get_AsyncWaitHandle() { }

	[Address(RVA = "0x16DE230", Offset = "0x16DE230", Length = "0x8")]
	[Token(Token = "0x6000278")]
	public override bool get_CompletedSynchronously() { }

	[Address(RVA = "0x16DE240", Offset = "0x16DE240", Length = "0x8")]
	[Token(Token = "0x600027A")]
	public override bool get_IsCompleted() { }

	[Address(RVA = "0x16DE0B4", Offset = "0x16DE0B4", Length = "0x20")]
	[Token(Token = "0x6000273")]
	protected void Init(AsyncCallback async_callback, object async_state) { }

	[Address(RVA = "0x16DE238", Offset = "0x16DE238", Length = "0x8")]
	[Token(Token = "0x6000279")]
	protected void set_CompletedSynchronously(bool value) { }

	[Address(RVA = "0x16DE248", Offset = "0x16DE248", Length = "0xD0")]
	[Token(Token = "0x600027B")]
	protected void set_IsCompleted(bool value) { }

}

