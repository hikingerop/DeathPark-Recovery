namespace System.Threading.Tasks;

[DebuggerDisplay("Id={Id}")]
[DebuggerTypeProxy(typeof(SystemThreadingTasks_TaskSchedulerDebugView))]
[Token(Token = "0x200025B")]
public abstract class TaskScheduler
{
	[Token(Token = "0x200025C")]
	public sealed class SystemThreadingTasks_TaskSchedulerDebugView
	{

	}

	[Token(Token = "0x4000A97")]
	private static readonly TaskScheduler s_defaultTaskScheduler; //Field offset: 0x0
	[Token(Token = "0x4000A98")]
	internal static int s_taskSchedulerIdCounter; //Field offset: 0x8
	[Token(Token = "0x4000A9A")]
	private static EventHandler<UnobservedTaskExceptionEventArgs> _unobservedTaskException; //Field offset: 0x10
	[Token(Token = "0x4000A9B")]
	private static readonly Lock _unobservedTaskExceptionLockObject; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A99")]
	private int m_taskSchedulerId; //Field offset: 0x10

	[Token(Token = "0x170001F9")]
	public static TaskScheduler Current
	{
		[Address(RVA = "0x130EAE4", Offset = "0x130EAE4", Length = "0xA0")]
		[Token(Token = "0x6001467")]
		 get { } //Length: 160
	}

	[Token(Token = "0x170001F8")]
	public static TaskScheduler Default
	{
		[Address(RVA = "0x1313CE4", Offset = "0x1313CE4", Length = "0x58")]
		[Token(Token = "0x6001466")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001FB")]
	public int Id
	{
		[Address(RVA = "0x130E368", Offset = "0x130E368", Length = "0x94")]
		[Token(Token = "0x600146A")]
		 get { } //Length: 148
	}

	[Token(Token = "0x170001FA")]
	internal static TaskScheduler InternalCurrent
	{
		[Address(RVA = "0x130D7C0", Offset = "0x130D7C0", Length = "0xA4")]
		[Token(Token = "0x6001468")]
		internal get { } //Length: 164
	}

	[Token(Token = "0x170001F7")]
	internal override bool RequiresAtomicStartTransition
	{
		[Address(RVA = "0x1313CD4", Offset = "0x1313CD4", Length = "0x8")]
		[Token(Token = "0x6001464")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1313EB0", Offset = "0x1313EB0", Length = "0xA8")]
	[Token(Token = "0x600146D")]
	private static TaskScheduler() { }

	[Address(RVA = "0x1313CDC", Offset = "0x1313CDC", Length = "0x8")]
	[Token(Token = "0x6001465")]
	protected TaskScheduler() { }

	[Address(RVA = "0x1313D3C", Offset = "0x1313D3C", Length = "0x50")]
	[Token(Token = "0x6001469")]
	public static TaskScheduler FromCurrentSynchronizationContext() { }

	[Address(RVA = "0x130EAE4", Offset = "0x130EAE4", Length = "0xA0")]
	[Token(Token = "0x6001467")]
	public static TaskScheduler get_Current() { }

	[Address(RVA = "0x1313CE4", Offset = "0x1313CE4", Length = "0x58")]
	[Token(Token = "0x6001466")]
	public static TaskScheduler get_Default() { }

	[Address(RVA = "0x130E368", Offset = "0x130E368", Length = "0x94")]
	[Token(Token = "0x600146A")]
	public int get_Id() { }

	[Address(RVA = "0x130D7C0", Offset = "0x130D7C0", Length = "0xA4")]
	[Token(Token = "0x6001468")]
	internal static TaskScheduler get_InternalCurrent() { }

	[Address(RVA = "0x1313CD4", Offset = "0x1313CD4", Length = "0x8")]
	[Token(Token = "0x6001464")]
	internal override bool get_RequiresAtomicStartTransition() { }

	[Address(RVA = "0x1313CD0", Offset = "0x1313CD0", Length = "0x4")]
	[Token(Token = "0x6001463")]
	internal override void NotifyWorkItemProgress() { }

	[Address(RVA = "0x1312E64", Offset = "0x1312E64", Length = "0x134")]
	[Token(Token = "0x600146C")]
	internal static void PublishUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs ueea) { }

	[Token(Token = "0x600145F")]
	protected private abstract void QueueTask(Task task) { }

	[Address(RVA = "0x1313CC8", Offset = "0x1313CC8", Length = "0x8")]
	[Token(Token = "0x6001462")]
	protected private override bool TryDequeue(Task task) { }

	[Address(RVA = "0x1313E40", Offset = "0x1313E40", Length = "0x70")]
	[Token(Token = "0x600146B")]
	protected bool TryExecuteTask(Task task) { }

	[Token(Token = "0x6001460")]
	protected abstract bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) { }

	[Address(RVA = "0x130E184", Offset = "0x130E184", Length = "0x1E4")]
	[Token(Token = "0x6001461")]
	internal bool TryRunInline(Task task, bool taskWasPreviouslyQueued) { }

}

