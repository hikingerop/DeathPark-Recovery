namespace System.Threading;

[ComVisible(False)]
[DebuggerDisplay("Current Count = {m_currentCount}")]
[Token(Token = "0x20001EA")]
public class SemaphoreSlim : IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x20001EC")]
	private struct <WaitUntilCountOrTimeoutAsync>d__32 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000932")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000933")]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000934")]
		public CancellationToken cancellationToken; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000935")]
		public TaskNode asyncWaiter; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000936")]
		public int millisecondsTimeout; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000937")]
		public SemaphoreSlim <>4__this; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000938")]
		private CancellationTokenSource <cts>5__2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000939")]
		private object <>7__wrap2; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400093A")]
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x50
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400093B")]
		private ConfiguredTaskAwaiter<Boolean> <>u__2; //Field offset: 0x60

		[Address(RVA = "0x12FC650", Offset = "0x12FC650", Length = "0x848")]
		[Token(Token = "0x600117B")]
		private override void MoveNext() { }

		[Address(RVA = "0x12FCE98", Offset = "0x12FCE98", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x600117C")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x20001EB")]
	private sealed class TaskNode : Task<Boolean>, IThreadPoolWorkItem
	{
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000930")]
		internal TaskNode Prev; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000931")]
		internal TaskNode Next; //Field offset: 0x60

		[Address(RVA = "0x12FBEC8", Offset = "0x12FBEC8", Length = "0x48")]
		[Token(Token = "0x6001178")]
		internal TaskNode() { }

		[Address(RVA = "0x12FC5EC", Offset = "0x12FC5EC", Length = "0x60")]
		[Token(Token = "0x6001179")]
		private override void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

		[Address(RVA = "0x12FC64C", Offset = "0x12FC64C", Length = "0x4")]
		[Token(Token = "0x600117A")]
		private override void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

	}

	[Token(Token = "0x400092D")]
	private static readonly Task<Boolean> s_trueTask; //Field offset: 0x0
	[Token(Token = "0x400092E")]
	private static readonly Task<Boolean> s_falseTask; //Field offset: 0x8
	[Token(Token = "0x400092F")]
	private static Action<Object> s_cancellationTokenCanceledEventHandler; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000926")]
	private int m_currentCount; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000927")]
	private readonly int m_maxCount; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000928")]
	private int m_waitCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000929")]
	private object m_lockObj; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400092A")]
	private ManualResetEvent m_waitHandle; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400092B")]
	private TaskNode m_asyncHead; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400092C")]
	private TaskNode m_asyncTail; //Field offset: 0x38

	[Address(RVA = "0x12FC4BC", Offset = "0x12FC4BC", Length = "0x130")]
	[Token(Token = "0x6001177")]
	private static SemaphoreSlim() { }

	[Address(RVA = "0x12FB168", Offset = "0x12FB168", Length = "0x8")]
	[Token(Token = "0x6001165")]
	public SemaphoreSlim(int initialCount) { }

	[Address(RVA = "0x12FB170", Offset = "0x12FB170", Length = "0x184")]
	[Token(Token = "0x6001166")]
	public SemaphoreSlim(int initialCount, int maxCount) { }

	[Address(RVA = "0x12FC3A0", Offset = "0x12FC3A0", Length = "0x11C")]
	[Token(Token = "0x6001174")]
	private static void CancellationTokenCanceledEventHandler(object obj) { }

	[Address(RVA = "0x12FB858", Offset = "0x12FB858", Length = "0x74")]
	[Token(Token = "0x6001175")]
	private void CheckDispose() { }

	[Address(RVA = "0x12FBD30", Offset = "0x12FBD30", Length = "0x84")]
	[Token(Token = "0x600116C")]
	private TaskNode CreateAndAddAsyncWaiter() { }

	[Address(RVA = "0x12FC348", Offset = "0x12FC348", Length = "0x58")]
	[Token(Token = "0x6001173")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x12FC2DC", Offset = "0x12FC2DC", Length = "0x6C")]
	[Token(Token = "0x6001172")]
	public override void Dispose() { }

	[Address(RVA = "0x12FB2F4", Offset = "0x12FB2F4", Length = "0x8")]
	[Token(Token = "0x6001176")]
	private static string GetResourceString(string str) { }

	[Address(RVA = "0x12FC2D0", Offset = "0x12FC2D0", Length = "0xC")]
	[Token(Token = "0x6001171")]
	private static void QueueWaiterTask(TaskNode waiterTask) { }

	[Address(RVA = "0x12FBF84", Offset = "0x12FBF84", Length = "0x8")]
	[Token(Token = "0x600116F")]
	public int Release() { }

	[Address(RVA = "0x12FBF8C", Offset = "0x12FBF8C", Length = "0x2F0")]
	[Token(Token = "0x6001170")]
	public int Release(int releaseCount) { }

	[Address(RVA = "0x12FBF10", Offset = "0x12FBF10", Length = "0x74")]
	[Token(Token = "0x600116D")]
	private bool RemoveAsyncWaiter(TaskNode task) { }

	[Address(RVA = "0x12FB2FC", Offset = "0x12FB2FC", Length = "0xC")]
	[Token(Token = "0x6001167")]
	public void Wait() { }

	[Address(RVA = "0x12FB308", Offset = "0x12FB308", Length = "0x550")]
	[Token(Token = "0x6001168")]
	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	[Address(RVA = "0x12FBD24", Offset = "0x12FBD24", Length = "0xC")]
	[Token(Token = "0x600116A")]
	public Task WaitAsync() { }

	[Address(RVA = "0x12FB8CC", Offset = "0x12FB8CC", Length = "0x334")]
	[Token(Token = "0x600116B")]
	public Task<Boolean> WaitAsync(int millisecondsTimeout, CancellationToken cancellationToken) { }

	[Address(RVA = "0x12FBC00", Offset = "0x12FBC00", Length = "0xC8")]
	[Token(Token = "0x6001169")]
	private bool WaitUntilCountOrTimeout(int millisecondsTimeout, uint startTime, CancellationToken cancellationToken) { }

	[Address(RVA = "0x12FBDB4", Offset = "0x12FBDB4", Length = "0x114")]
	[AsyncStateMachine(typeof(<WaitUntilCountOrTimeoutAsync>d__32))]
	[Token(Token = "0x600116E")]
	private Task<Boolean> WaitUntilCountOrTimeoutAsync(TaskNode asyncWaiter, int millisecondsTimeout, CancellationToken cancellationToken) { }

}

