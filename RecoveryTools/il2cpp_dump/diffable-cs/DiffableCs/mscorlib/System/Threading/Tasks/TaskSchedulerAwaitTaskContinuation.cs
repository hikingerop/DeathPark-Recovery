namespace System.Threading.Tasks;

[Token(Token = "0x2000255")]
internal sealed class TaskSchedulerAwaitTaskContinuation : AwaitTaskContinuation
{
	[CompilerGenerated]
	[Token(Token = "0x2000256")]
	private sealed class <>c
	{
		[Token(Token = "0x4000A88")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000A89")]
		public static Action<Object> <>9__2_0; //Field offset: 0x8

		[Address(RVA = "0x13126F4", Offset = "0x13126F4", Length = "0x5C")]
		[Token(Token = "0x6001432")]
		private static <>c() { }

		[Address(RVA = "0x1312750", Offset = "0x1312750", Length = "0x8")]
		[Token(Token = "0x6001433")]
		public <>c() { }

		[Address(RVA = "0x1312758", Offset = "0x1312758", Length = "0xF0")]
		[Token(Token = "0x6001434")]
		internal void <Run>b__2_0(object state) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A87")]
	private readonly TaskScheduler m_scheduler; //Field offset: 0x20

	[Address(RVA = "0x130D864", Offset = "0x130D864", Length = "0x2C")]
	[Token(Token = "0x6001430")]
	internal TaskSchedulerAwaitTaskContinuation(TaskScheduler scheduler, Action action, bool flowExecutionContext) { }

	[Address(RVA = "0x131231C", Offset = "0x131231C", Length = "0x23C")]
	[Token(Token = "0x6001431")]
	internal virtual void Run(Task ignored, bool canInlineContinuationTask) { }

}

