namespace System.Threading.Tasks;

[Token(Token = "0x2000260")]
internal sealed class ThreadPoolTaskScheduler : TaskScheduler
{
	[CompilerGenerated]
	[Token(Token = "0x2000261")]
	private sealed class <>c
	{
		[Token(Token = "0x4000AA2")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x13145B4", Offset = "0x13145B4", Length = "0x5C")]
		[Token(Token = "0x600147D")]
		private static <>c() { }

		[Address(RVA = "0x1314610", Offset = "0x1314610", Length = "0x8")]
		[Token(Token = "0x600147E")]
		public <>c() { }

		[Address(RVA = "0x1314618", Offset = "0x1314618", Length = "0x84")]
		[Token(Token = "0x600147F")]
		internal void <.cctor>b__10_0(object s) { }

	}

	[Token(Token = "0x4000AA1")]
	private static readonly ParameterizedThreadStart s_longRunningThreadWork; //Field offset: 0x0

	[Token(Token = "0x170001FC")]
	internal virtual bool RequiresAtomicStartTransition
	{
		[Address(RVA = "0x13144E8", Offset = "0x13144E8", Length = "0x8")]
		[Token(Token = "0x600147B")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x13144F0", Offset = "0x13144F0", Length = "0xC4")]
	[Token(Token = "0x600147C")]
	private static ThreadPoolTaskScheduler() { }

	[Address(RVA = "0x1313F58", Offset = "0x1313F58", Length = "0x58")]
	[Token(Token = "0x6001476")]
	internal ThreadPoolTaskScheduler() { }

	[Address(RVA = "0x13144E8", Offset = "0x13144E8", Length = "0x8")]
	[Token(Token = "0x600147B")]
	internal virtual bool get_RequiresAtomicStartTransition() { }

	[Address(RVA = "0x13144D8", Offset = "0x13144D8", Length = "0x10")]
	[Token(Token = "0x600147A")]
	internal virtual void NotifyWorkItemProgress() { }

	[Address(RVA = "0x1314228", Offset = "0x1314228", Length = "0x1CC")]
	[Token(Token = "0x6001477")]
	protected private virtual void QueueTask(Task task) { }

	[Address(RVA = "0x13144D0", Offset = "0x13144D0", Length = "0x8")]
	[Token(Token = "0x6001479")]
	protected private virtual bool TryDequeue(Task task) { }

	[Address(RVA = "0x13143F4", Offset = "0x13143F4", Length = "0xDC")]
	[Token(Token = "0x6001478")]
	protected virtual bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) { }

}

