namespace System.IO;

[Token(Token = "0x2000641")]
internal class FileStreamAsyncResult : IAsyncResult
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001908")]
	private object state; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001909")]
	private bool completed; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400190A")]
	private ManualResetEvent wh; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400190B")]
	private AsyncCallback cb; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400190C")]
	private bool completedSynch; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400190D")]
	public int Count; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400190E")]
	public int OriginalCount; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400190F")]
	public int BytesRead; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001910")]
	private AsyncCallback realcb; //Field offset: 0x40

	[Token(Token = "0x17000781")]
	public override object AsyncState
	{
		[Address(RVA = "0x126CFC8", Offset = "0x126CFC8", Length = "0x8")]
		[Token(Token = "0x6002F45")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000783")]
	public override WaitHandle AsyncWaitHandle
	{
		[Address(RVA = "0x126CFD8", Offset = "0x126CFD8", Length = "0x8")]
		[Token(Token = "0x6002F47")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000782")]
	public override bool CompletedSynchronously
	{
		[Address(RVA = "0x126CFD0", Offset = "0x126CFD0", Length = "0x8")]
		[Token(Token = "0x6002F46")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000784")]
	public override bool IsCompleted
	{
		[Address(RVA = "0x126CFE0", Offset = "0x126CFE0", Length = "0x8")]
		[Token(Token = "0x6002F48")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x126CE68", Offset = "0x126CE68", Length = "0xCC")]
	[Token(Token = "0x6002F43")]
	public FileStreamAsyncResult(AsyncCallback cb, object state) { }

	[Address(RVA = "0x126CF34", Offset = "0x126CF34", Length = "0x94")]
	[Token(Token = "0x6002F44")]
	private static void CBWrapper(IAsyncResult ares) { }

	[Address(RVA = "0x126CFC8", Offset = "0x126CFC8", Length = "0x8")]
	[Token(Token = "0x6002F45")]
	public override object get_AsyncState() { }

	[Address(RVA = "0x126CFD8", Offset = "0x126CFD8", Length = "0x8")]
	[Token(Token = "0x6002F47")]
	public override WaitHandle get_AsyncWaitHandle() { }

	[Address(RVA = "0x126CFD0", Offset = "0x126CFD0", Length = "0x8")]
	[Token(Token = "0x6002F46")]
	public override bool get_CompletedSynchronously() { }

	[Address(RVA = "0x126CFE0", Offset = "0x126CFE0", Length = "0x8")]
	[Token(Token = "0x6002F48")]
	public override bool get_IsCompleted() { }

}

