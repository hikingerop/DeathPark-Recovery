namespace System.Threading;

[Token(Token = "0x2000212")]
internal sealed class QueueUserWorkItemCallback : IThreadPoolWorkItem
{
	[Token(Token = "0x40009A0")]
	internal static ContextCallback ccb; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400099D")]
	private WaitCallback callback; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400099E")]
	private ExecutionContext context; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400099F")]
	private object state; //Field offset: 0x20

	[Address(RVA = "0x1303D10", Offset = "0x1303D10", Length = "0x94")]
	[Token(Token = "0x6001273")]
	private static QueueUserWorkItemCallback() { }

	[Address(RVA = "0x1303B04", Offset = "0x1303B04", Length = "0xB8")]
	[Token(Token = "0x600126F")]
	internal QueueUserWorkItemCallback(WaitCallback waitCallback, object stateObj, bool compressStack, ref StackCrawlMark stackMark) { }

	[Address(RVA = "0x1303BBC", Offset = "0x1303BBC", Length = "0xD8")]
	[Token(Token = "0x6001270")]
	private override void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	[Address(RVA = "0x1303C94", Offset = "0x1303C94", Length = "0x4")]
	[Token(Token = "0x6001271")]
	private override void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

	[Address(RVA = "0x1303C98", Offset = "0x1303C98", Length = "0x78")]
	[Token(Token = "0x6001272")]
	private static void WaitCallback_Context(object state) { }

}

