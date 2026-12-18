namespace System.Threading.Tasks;

[Token(Token = "0x2000252")]
internal class StandardTaskContinuation : TaskContinuation
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A80")]
	internal readonly Task m_task; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A81")]
	internal readonly TaskContinuationOptions m_options; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A82")]
	private readonly TaskScheduler m_taskScheduler; //Field offset: 0x20

	[Address(RVA = "0x130F17C", Offset = "0x130F17C", Length = "0x120")]
	[Token(Token = "0x6001426")]
	internal StandardTaskContinuation(Task task, TaskContinuationOptions options, TaskScheduler scheduler) { }

	[Address(RVA = "0x1311B2C", Offset = "0x1311B2C", Length = "0x194")]
	[Token(Token = "0x6001427")]
	internal virtual void Run(Task completedTask, bool bCanInlineContinuationTask) { }

}

