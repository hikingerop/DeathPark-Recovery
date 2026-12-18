namespace System.Threading.Tasks;

[Token(Token = "0x2000257")]
internal class AwaitTaskContinuation : TaskContinuation, IThreadPoolWorkItem
{
	[Token(Token = "0x4000A8C")]
	private static ContextCallback s_invokeActionCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A8A")]
	private readonly ExecutionContext m_capturedContext; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A8B")]
	protected readonly Action m_action; //Field offset: 0x18

	[Token(Token = "0x170001F4")]
	internal static bool IsValidLocationForInlining
	{
		[Address(RVA = "0x13128A0", Offset = "0x13128A0", Length = "0x128")]
		[Token(Token = "0x6001438")]
		internal get { } //Length: 296
	}

	[Address(RVA = "0x1311CC0", Offset = "0x1311CC0", Length = "0x80")]
	[Token(Token = "0x6001435")]
	internal AwaitTaskContinuation(Action action, bool flowExecutionContext) { }

	[Address(RVA = "0x131266C", Offset = "0x131266C", Length = "0x88")]
	[Token(Token = "0x6001436")]
	protected Task CreateTask(Action<Object> action, object state, TaskScheduler scheduler) { }

	[Address(RVA = "0x13128A0", Offset = "0x13128A0", Length = "0x128")]
	[Token(Token = "0x6001438")]
	internal static bool get_IsValidLocationForInlining() { }

	[Address(RVA = "0x1312B58", Offset = "0x1312B58", Length = "0xA0")]
	[Token(Token = "0x600143B")]
	protected static ContextCallback GetInvokeActionCallback() { }

	[Address(RVA = "0x1312AEC", Offset = "0x1312AEC", Length = "0x6C")]
	[Token(Token = "0x600143A")]
	private static void InvokeAction(object state) { }

	[Address(RVA = "0x1312BF8", Offset = "0x1312BF8", Length = "0x4")]
	[Token(Token = "0x6001440")]
	public override void MarkAborted(ThreadAbortException e) { }

	[Address(RVA = "0x1312558", Offset = "0x1312558", Length = "0x114")]
	[Token(Token = "0x6001437")]
	internal virtual void Run(Task ignored, bool canInlineContinuationTask) { }

	[Address(RVA = "0x1311EA4", Offset = "0x1311EA4", Length = "0x190")]
	[Token(Token = "0x600143C")]
	protected void RunCallback(ContextCallback callback, object state, ref Task currentTask) { }

	[Address(RVA = "0x130E894", Offset = "0x130E894", Length = "0x15C")]
	[Token(Token = "0x600143D")]
	internal static void RunOrScheduleAction(Action action, bool allowInlining, ref Task currentTask) { }

	[Address(RVA = "0x13129C8", Offset = "0x13129C8", Length = "0x124")]
	[Token(Token = "0x6001439")]
	private override void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	[Address(RVA = "0x1312848", Offset = "0x1312848", Length = "0x58")]
	[Token(Token = "0x600143F")]
	protected static void ThrowAsyncIfNecessary(Exception exc) { }

	[Address(RVA = "0x130D924", Offset = "0x130D924", Length = "0x84")]
	[Token(Token = "0x600143E")]
	internal static void UnsafeScheduleAction(Action action) { }

}

