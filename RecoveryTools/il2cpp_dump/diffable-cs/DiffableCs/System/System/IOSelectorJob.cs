namespace System;

[Token(Token = "0x2000091")]
internal class IOSelectorJob : IThreadPoolWorkItem
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400025B")]
	private IOOperation operation; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400025C")]
	private IOAsyncCallback callback; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400025D")]
	private IOAsyncResult state; //Field offset: 0x20

	[Address(RVA = "0x16DE318", Offset = "0x16DE318", Length = "0x3C")]
	[Token(Token = "0x600027D")]
	public IOSelectorJob(IOOperation operation, IOAsyncCallback callback, IOAsyncResult state) { }

	[Address(RVA = "0x16DE37C", Offset = "0x16DE37C", Length = "0x1C")]
	[Token(Token = "0x6000280")]
	public void MarkDisposed() { }

	[Address(RVA = "0x16DE354", Offset = "0x16DE354", Length = "0x24")]
	[Token(Token = "0x600027E")]
	private override void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	[Address(RVA = "0x16DE378", Offset = "0x16DE378", Length = "0x4")]
	[Token(Token = "0x600027F")]
	private override void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

}

