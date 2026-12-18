namespace System.Threading.Tasks;

[DebuggerDisplay("Id = {Id}, Status = {Status}, Method = {DebuggerDisplayMethodDescription}")]
[DebuggerTypeProxy(typeof(SystemThreadingTasks_TaskDebugView))]
[Token(Token = "0x200023C")]
public class Task : IThreadPoolWorkItem, IAsyncResult, IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x2000242")]
	private sealed class <>c
	{
		[Token(Token = "0x4000A52")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000A53")]
		public static Action<Object> <>9__247_0; //Field offset: 0x8
		[Token(Token = "0x4000A54")]
		public static TimerCallback <>9__247_1; //Field offset: 0x10

		[Address(RVA = "0x131165C", Offset = "0x131165C", Length = "0x5C")]
		[Token(Token = "0x6001401")]
		private static <>c() { }

		[Address(RVA = "0x13116B8", Offset = "0x13116B8", Length = "0x8")]
		[Token(Token = "0x6001402")]
		public <>c() { }

		[Address(RVA = "0x1311780", Offset = "0x1311780", Length = "0x64")]
		[Token(Token = "0x6001405")]
		internal ContingentProperties <.cctor>b__271_0() { }

		[Address(RVA = "0x13117E4", Offset = "0x13117E4", Length = "0x20")]
		[Token(Token = "0x6001406")]
		internal bool <.cctor>b__271_1(Task t) { }

		[Address(RVA = "0x1311804", Offset = "0x1311804", Length = "0xC")]
		[Token(Token = "0x6001407")]
		internal bool <.cctor>b__271_2(object tc) { }

		[Address(RVA = "0x13116C0", Offset = "0x13116C0", Length = "0x60")]
		[Token(Token = "0x6001403")]
		internal void <Delay>b__247_0(object state) { }

		[Address(RVA = "0x1311720", Offset = "0x1311720", Length = "0x60")]
		[Token(Token = "0x6001404")]
		internal void <Delay>b__247_1(object state) { }

	}

	[Token(Token = "0x200023D")]
	public class ContingentProperties
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A43")]
		internal ExecutionContext m_capturedContext; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000A44")]
		internal ManualResetEventSlim m_completionEvent; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A45")]
		internal TaskExceptionHolder m_exceptionsHolder; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A46")]
		internal CancellationToken m_cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A47")]
		internal object m_cancellationRegistration; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000A48")]
		internal int m_internalCancellationRequested; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000A49")]
		internal int m_completionCountdown; //Field offset: 0x3C
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000A4A")]
		internal LowLevelListWithIList<Task> m_exceptionalChildren; //Field offset: 0x40

		[Address(RVA = "0x13096A4", Offset = "0x13096A4", Length = "0x24")]
		[Token(Token = "0x60013F3")]
		public ContingentProperties() { }

		[Address(RVA = "0x130C684", Offset = "0x130C684", Length = "0x28")]
		[Token(Token = "0x60013F1")]
		internal void SetCompleted() { }

		[Address(RVA = "0x130C6AC", Offset = "0x130C6AC", Length = "0x128")]
		[Token(Token = "0x60013F2")]
		internal void UnregisterCancellationCallback() { }

	}

	[Token(Token = "0x200023F")]
	private sealed class DelayPromise : Task<VoidTaskResult>
	{
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000A4B")]
		internal readonly CancellationToken Token; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000A4C")]
		internal CancellationTokenRegistration Registration; //Field offset: 0x60
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000A4D")]
		internal Timer Timer; //Field offset: 0x78

		[Address(RVA = "0x130FECC", Offset = "0x130FECC", Length = "0x114")]
		[Token(Token = "0x60013F7")]
		internal DelayPromise(CancellationToken token) { }

		[Address(RVA = "0x1311198", Offset = "0x1311198", Length = "0x164")]
		[Token(Token = "0x60013F8")]
		internal void Complete() { }

	}

	[Token(Token = "0x200023E")]
	private sealed class SetOnInvokeMres : ManualResetEventSlim, ITaskCompletionAction
	{

		[Token(Token = "0x170001ED")]
		public override bool InvokeMayRunArbitraryCode
		{
			[Address(RVA = "0x1311190", Offset = "0x1311190", Length = "0x8")]
			[Token(Token = "0x60013F6")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x130E68C", Offset = "0x130E68C", Length = "0x60")]
		[Token(Token = "0x60013F4")]
		internal SetOnInvokeMres() { }

		[Address(RVA = "0x1311190", Offset = "0x1311190", Length = "0x8")]
		[Token(Token = "0x60013F6")]
		public override bool get_InvokeMayRunArbitraryCode() { }

		[Address(RVA = "0x1311188", Offset = "0x1311188", Length = "0x8")]
		[Token(Token = "0x60013F5")]
		public override void Invoke(Task completingTask) { }

	}

	[Token(Token = "0x2000240")]
	private sealed class WhenAllPromise : Task<VoidTaskResult>, ITaskCompletionAction
	{
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000A4E")]
		private readonly Task[] m_tasks; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000A4F")]
		private int m_count; //Field offset: 0x60

		[Token(Token = "0x170001EF")]
		public override bool InvokeMayRunArbitraryCode
		{
			[Address(RVA = "0x1311654", Offset = "0x1311654", Length = "0x8")]
			[Token(Token = "0x60013FC")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170001EE")]
		internal virtual bool ShouldNotifyDebuggerOfWaitCompletion
		{
			[Address(RVA = "0x13115E0", Offset = "0x13115E0", Length = "0x74")]
			[Token(Token = "0x60013FB")]
			internal get { } //Length: 116
		}

		[Address(RVA = "0x1310258", Offset = "0x1310258", Length = "0x174")]
		[Token(Token = "0x60013F9")]
		internal WhenAllPromise(Task[] tasks) { }

		[Address(RVA = "0x1311654", Offset = "0x1311654", Length = "0x8")]
		[Token(Token = "0x60013FC")]
		public override bool get_InvokeMayRunArbitraryCode() { }

		[Address(RVA = "0x13115E0", Offset = "0x13115E0", Length = "0x74")]
		[Token(Token = "0x60013FB")]
		internal virtual bool get_ShouldNotifyDebuggerOfWaitCompletion() { }

		[Address(RVA = "0x13112FC", Offset = "0x13112FC", Length = "0x2E4")]
		[Token(Token = "0x60013FA")]
		public override void Invoke(Task ignored) { }

	}

	[Token(Token = "0x2000241")]
	private sealed class WhenAllPromise : Task<T[]>, ITaskCompletionAction
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A50")]
		private readonly Task<T>[] m_tasks; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A51")]
		private int m_count; //Field offset: 0x0

		[Token(Token = "0x170001F1")]
		public override bool InvokeMayRunArbitraryCode
		{
			[Address(RVA = "0x10C7130", Offset = "0x10C7130", Length = "0xD78")]
			[Token(Token = "0x6001400")]
			 get { } //Length: 3448
		}

		[Token(Token = "0x170001F0")]
		internal virtual bool ShouldNotifyDebuggerOfWaitCompletion
		{
			[Address(RVA = "0x10C70AC", Offset = "0x10C70AC", Length = "0x84")]
			[Token(Token = "0x60013FF")]
			internal get { } //Length: 132
		}

		[Address(RVA = "0x10C6A88", Offset = "0x10C6A88", Length = "0x1C8")]
		[Token(Token = "0x60013FD")]
		internal WhenAllPromise`1(Task<T>[] tasks) { }

		[Address(RVA = "0x10C7130", Offset = "0x10C7130", Length = "0xD78")]
		[Token(Token = "0x6001400")]
		public override bool get_InvokeMayRunArbitraryCode() { }

		[Address(RVA = "0x10C70AC", Offset = "0x10C70AC", Length = "0x84")]
		[Token(Token = "0x60013FF")]
		internal virtual bool get_ShouldNotifyDebuggerOfWaitCompletion() { }

		[Address(RVA = "0x10C6C50", Offset = "0x10C6C50", Length = "0x45C")]
		[Token(Token = "0x60013FE")]
		public override void Invoke(Task ignored) { }

	}

	[ThreadStatic]
	[Token(Token = "0x4000A39")]
	internal static Task t_currentTask; //Field offset: 0x80000000
	[ThreadStatic]
	[Token(Token = "0x4000A3A")]
	private static StackGuard t_stackGuard; //Field offset: 0x80000008
	[Token(Token = "0x4000A2D")]
	internal static int s_taskIdCounter; //Field offset: 0x0
	[Token(Token = "0x4000A35")]
	private static readonly object s_taskCompletionSentinel; //Field offset: 0x8
	[Token(Token = "0x4000A36")]
	internal static bool s_asyncDebuggingEnabled; //Field offset: 0x10
	[Token(Token = "0x4000A38")]
	private static readonly Action<Object> s_taskCancelCallback; //Field offset: 0x18
	[Token(Token = "0x4000A3B")]
	private static readonly Func<ContingentProperties> s_createContingentProperties; //Field offset: 0x20
	[CompilerGenerated]
	[Token(Token = "0x4000A3C")]
	private static readonly TaskFactory <Factory>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Token(Token = "0x4000A3D")]
	private static readonly Task <CompletedTask>k__BackingField; //Field offset: 0x30
	[Token(Token = "0x4000A3E")]
	private static readonly Predicate<Task> s_IsExceptionObservedByParentPredicate; //Field offset: 0x38
	[Token(Token = "0x4000A3F")]
	private static ContextCallback s_ecCallback; //Field offset: 0x40
	[Token(Token = "0x4000A40")]
	private static readonly Predicate<Object> s_IsTaskContinuationNullPredicate; //Field offset: 0x48
	[Token(Token = "0x4000A41")]
	private static readonly Dictionary<Int32, Task> s_currentActiveTasks; //Field offset: 0x50
	[Token(Token = "0x4000A42")]
	private static readonly object s_activeTasksLock; //Field offset: 0x58
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A2E")]
	private int m_taskId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A2F")]
	internal Delegate m_action; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A30")]
	internal object m_stateObject; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A31")]
	internal TaskScheduler m_taskScheduler; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A32")]
	internal readonly Task m_parent; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A33")]
	internal int m_stateFlags; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A34")]
	private object m_continuationObject; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000A37")]
	internal ContingentProperties m_contingentProperties; //Field offset: 0x48

	[Token(Token = "0x170001E2")]
	public override object AsyncState
	{
		[Address(RVA = "0x130B5F4", Offset = "0x130B5F4", Length = "0x8")]
		[Token(Token = "0x6001393")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001DC")]
	internal CancellationToken CancellationToken
	{
		[Address(RVA = "0x1307B30", Offset = "0x1307B30", Length = "0x24")]
		[Token(Token = "0x600138C")]
		internal get { } //Length: 36
	}

	[Token(Token = "0x170001EA")]
	internal ExecutionContext CapturedContext
	{
		[Address(RVA = "0x130B72C", Offset = "0x130B72C", Length = "0x70")]
		[Token(Token = "0x600139B")]
		internal get { } //Length: 112
		[Address(RVA = "0x1309DC4", Offset = "0x1309DC4", Length = "0x98")]
		[Token(Token = "0x600139C")]
		internal set { } //Length: 152
	}

	[Token(Token = "0x170001E7")]
	internal ManualResetEventSlim CompletedEvent
	{
		[Address(RVA = "0x130B4FC", Offset = "0x130B4FC", Length = "0xF8")]
		[Token(Token = "0x6001398")]
		internal get { } //Length: 248
	}

	[Token(Token = "0x170001E6")]
	public static Task CompletedTask
	{
		[Address(RVA = "0x130B664", Offset = "0x130B664", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6001397")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001E0")]
	public TaskCreationOptions CreationOptions
	{
		[Address(RVA = "0x1309A4C", Offset = "0x1309A4C", Length = "0x14")]
		[Token(Token = "0x6001391")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170001D7")]
	internal static StackGuard CurrentStackGuard
	{
		[Address(RVA = "0x130AFF8", Offset = "0x130AFF8", Length = "0xB0")]
		[Token(Token = "0x6001385")]
		internal get { } //Length: 176
	}

	[Token(Token = "0x170001D8")]
	public AggregateException Exception
	{
		[Address(RVA = "0x130B0B0", Offset = "0x130B0B0", Length = "0x3C")]
		[Token(Token = "0x6001386")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170001E8")]
	internal bool ExceptionRecorded
	{
		[Address(RVA = "0x130B6BC", Offset = "0x130B6BC", Length = "0x54")]
		[Token(Token = "0x6001399")]
		internal get { } //Length: 84
	}

	[Token(Token = "0x170001E4")]
	internal TaskScheduler ExecutingTaskScheduler
	{
		[Address(RVA = "0x130B604", Offset = "0x130B604", Length = "0x8")]
		[Token(Token = "0x6001395")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001E5")]
	public static TaskFactory Factory
	{
		[Address(RVA = "0x130B60C", Offset = "0x130B60C", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6001396")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170001D5")]
	public int Id
	{
		[Address(RVA = "0x13092A8", Offset = "0x13092A8", Length = "0x90")]
		[Token(Token = "0x6001382")]
		 get { } //Length: 144
	}

	[Token(Token = "0x170001D6")]
	internal static Task InternalCurrent
	{
		[Address(RVA = "0x130AF08", Offset = "0x130AF08", Length = "0x58")]
		[Token(Token = "0x6001383")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170001DA")]
	public bool IsCanceled
	{
		[Address(RVA = "0x130B2A8", Offset = "0x130B2A8", Length = "0x20")]
		[Token(Token = "0x6001388")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170001DD")]
	internal bool IsCancellationAcknowledged
	{
		[Address(RVA = "0x130B428", Offset = "0x130B428", Length = "0x18")]
		[Token(Token = "0x600138D")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170001DB")]
	internal bool IsCancellationRequested
	{
		[Address(RVA = "0x130B2C8", Offset = "0x130B2C8", Length = "0x8C")]
		[Token(Token = "0x6001389")]
		internal get { } //Length: 140
	}

	[Token(Token = "0x170001DE")]
	public override bool IsCompleted
	{
		[Address(RVA = "0x1307DB8", Offset = "0x1307DB8", Length = "0x64")]
		[Token(Token = "0x600138E")]
		 get { } //Length: 100
	}

	[Token(Token = "0x170001DF")]
	public bool IsCompletedSuccessfully
	{
		[Address(RVA = "0x130B450", Offset = "0x130B450", Length = "0x28")]
		[Token(Token = "0x6001390")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001EC")]
	internal bool IsDelegateInvoked
	{
		[Address(RVA = "0x130BFF8", Offset = "0x130BFF8", Length = "0x18")]
		[Token(Token = "0x60013A8")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170001EB")]
	internal bool IsExceptionObservedByParent
	{
		[Address(RVA = "0x130BFE0", Offset = "0x130BFE0", Length = "0x18")]
		[Token(Token = "0x60013A7")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170001E9")]
	public bool IsFaulted
	{
		[Address(RVA = "0x130B0EC", Offset = "0x130B0EC", Length = "0x18")]
		[Token(Token = "0x600139A")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170001D4")]
	internal bool IsWaitNotificationEnabled
	{
		[Address(RVA = "0x130AACC", Offset = "0x130AACC", Length = "0x18")]
		[Token(Token = "0x600137C")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170001D2")]
	internal bool IsWaitNotificationEnabledOrNotRanToCompletion
	{
		[Address(RVA = "0x130ABA8", Offset = "0x130ABA8", Length = "0x28")]
		[Token(Token = "0x600137A")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x170001D1")]
	internal TaskCreationOptions Options
	{
		[Address(RVA = "0x1309E9C", Offset = "0x1309E9C", Length = "0x5C")]
		[Token(Token = "0x6001373")]
		internal get { } //Length: 92
	}

	[Token(Token = "0x170001D3")]
	internal override bool ShouldNotifyDebuggerOfWaitCompletion
	{
		[Address(RVA = "0x130ABD0", Offset = "0x130ABD0", Length = "0x18")]
		[Token(Token = "0x600137B")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170001D9")]
	public TaskStatus Status
	{
		[Address(RVA = "0x130B248", Offset = "0x130B248", Length = "0x60")]
		[Token(Token = "0x6001387")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170001E1")]
	private override WaitHandle System.IAsyncResult.AsyncWaitHandle
	{
		[Address(RVA = "0x130B478", Offset = "0x130B478", Length = "0x84")]
		[Token(Token = "0x6001392")]
		private get { } //Length: 132
	}

	[Token(Token = "0x170001E3")]
	private override bool System.IAsyncResult.CompletedSynchronously
	{
		[Address(RVA = "0x130B5FC", Offset = "0x130B5FC", Length = "0x8")]
		[Token(Token = "0x6001394")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x1310E88", Offset = "0x1310E88", Length = "0x2EC")]
	[Token(Token = "0x60013F0")]
	private static Task() { }

	[Address(RVA = "0x1309988", Offset = "0x1309988", Length = "0xC4")]
	[Token(Token = "0x600136C")]
	internal Task(Delegate action, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	[Address(RVA = "0x13095EC", Offset = "0x13095EC", Length = "0xB8")]
	[Token(Token = "0x6001369")]
	internal Task(bool canceled, TaskCreationOptions creationOptions, CancellationToken ct) { }

	[Address(RVA = "0x13096C8", Offset = "0x13096C8", Length = "0x28")]
	[Token(Token = "0x600136A")]
	internal Task() { }

	[Address(RVA = "0x13096F0", Offset = "0x13096F0", Length = "0x120")]
	[Token(Token = "0x600136B")]
	internal Task(object state, TaskCreationOptions creationOptions, bool promiseStyle) { }

	[Address(RVA = "0x130F29C", Offset = "0x130F29C", Length = "0x8")]
	[Token(Token = "0x60013CE")]
	internal void AddCompletionAction(ITaskCompletionAction action) { }

	[Address(RVA = "0x130E6EC", Offset = "0x130E6EC", Length = "0xD4")]
	[Token(Token = "0x60013CF")]
	private void AddCompletionAction(ITaskCompletionAction action, bool addBeforeOthers) { }

	[Address(RVA = "0x130A714", Offset = "0x130A714", Length = "0x8")]
	[Token(Token = "0x60013A0")]
	internal void AddException(object exceptionObject) { }

	[Address(RVA = "0x130B960", Offset = "0x130B960", Length = "0x1A4")]
	[Token(Token = "0x60013A1")]
	internal void AddException(object exceptionObject, bool representsCancellation) { }

	[Address(RVA = "0x130C288", Offset = "0x130C288", Length = "0x3FC")]
	[Token(Token = "0x60013AD")]
	internal void AddExceptionsFromChildren() { }

	[Address(RVA = "0x1309A60", Offset = "0x1309A60", Length = "0x74")]
	[Token(Token = "0x600137F")]
	internal void AddNewChild() { }

	[Address(RVA = "0x130D890", Offset = "0x130D890", Length = "0x94")]
	[Token(Token = "0x60013D1")]
	private bool AddTaskContinuation(object tc, bool addBeforeOthers) { }

	[Address(RVA = "0x130F2A4", Offset = "0x130F2A4", Length = "0x2FC")]
	[Token(Token = "0x60013D0")]
	private bool AddTaskContinuationComplex(object tc, bool addBeforeOthers) { }

	[Address(RVA = "0x1310BC0", Offset = "0x1310BC0", Length = "0x16C")]
	[FriendAccessAllowed]
	[Token(Token = "0x60013EC")]
	internal static bool AddToActiveTasks(Task task) { }

	[Address(RVA = "0x130AB0C", Offset = "0x130AB0C", Length = "0x9C")]
	[Token(Token = "0x6001379")]
	internal static bool AnyTaskRequiresNotifyDebuggerOfWaitCompletion(Task[] tasks) { }

	[Address(RVA = "0x1309AD4", Offset = "0x1309AD4", Length = "0x2F0")]
	[Token(Token = "0x600136E")]
	private void AssignCancellationToken(CancellationToken cancellationToken, Task antecedent, TaskContinuation continuation) { }

	[Address(RVA = "0x130A8CC", Offset = "0x130A8CC", Length = "0xD8")]
	[Token(Token = "0x6001376")]
	internal bool AtomicStateUpdate(int newBits, int illegalBits, ref int oldFlags) { }

	[Address(RVA = "0x130A4F8", Offset = "0x130A4F8", Length = "0xC0")]
	[Token(Token = "0x6001375")]
	internal bool AtomicStateUpdate(int newBits, int illegalBits) { }

	[Address(RVA = "0x130A5F4", Offset = "0x130A5F4", Length = "0x120")]
	[Token(Token = "0x60013C2")]
	internal void CancellationCleanupLogic() { }

	[Address(RVA = "0x1308038", Offset = "0x1308038", Length = "0x30")]
	[Token(Token = "0x60013B5")]
	public ConfiguredTaskAwaitable ConfigureAwait(bool continueOnCapturedContext) { }

	[Address(RVA = "0x130F008", Offset = "0x130F008", Length = "0x14")]
	[Token(Token = "0x60013C8")]
	public Task ContinueWith(Action<Task, Object> continuationAction, object state, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, TaskScheduler scheduler) { }

	[Address(RVA = "0x130EA70", Offset = "0x130EA70", Length = "0x74")]
	[Token(Token = "0x60013C6")]
	public Task ContinueWith(Action<Task> continuationAction) { }

	[Address(RVA = "0x130EB84", Offset = "0x130EB84", Length = "0x154")]
	[Token(Token = "0x60013C7")]
	private Task ContinueWith(Action<Task> continuationAction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }

	[Address(RVA = "0xF54A90", Offset = "0xF54A90", Length = "0x160")]
	[Token(Token = "0x60013CB")]
	private Task<TResult> ContinueWith(Func<Task, TResult> continuationFunction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }

	[Address(RVA = "0x130F01C", Offset = "0x130F01C", Length = "0x160")]
	[Token(Token = "0x60013C9")]
	private Task ContinueWith(Action<Task, Object> continuationAction, object state, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }

	[Address(RVA = "0xF54A10", Offset = "0xF54A10", Length = "0x80")]
	[Token(Token = "0x60013CA")]
	public Task<TResult> ContinueWith(Func<Task, TResult> continuationFunction) { }

	[Address(RVA = "0x130EEAC", Offset = "0x130EEAC", Length = "0x15C")]
	[Token(Token = "0x60013CD")]
	internal void ContinueWithCore(Task continuationTask, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions options) { }

	[Address(RVA = "0xF54BF0", Offset = "0xF54BF0", Length = "0x68")]
	[Token(Token = "0x60013EB")]
	public static Task<TResult> CreateUnwrapPromise(Task outerTask, bool lookForOce) { }

	[Address(RVA = "0x130ECD8", Offset = "0x130ECD8", Length = "0x120")]
	[Token(Token = "0x60013CC")]
	internal static void CreationOptionsFromContinuationOptions(TaskContinuationOptions continuationOptions, out TaskCreationOptions creationOptions, out InternalTaskOptions internalOptions) { }

	[Address(RVA = "0x130F9E0", Offset = "0x130F9E0", Length = "0x11C")]
	[Token(Token = "0x60013E1")]
	public static Task Delay(TimeSpan delay, CancellationToken cancellationToken) { }

	[Address(RVA = "0x130FE74", Offset = "0x130FE74", Length = "0x58")]
	[Token(Token = "0x60013E2")]
	public static Task Delay(int millisecondsDelay) { }

	[Address(RVA = "0x130FAFC", Offset = "0x130FAFC", Length = "0x378")]
	[Token(Token = "0x60013E3")]
	public static Task Delay(int millisecondsDelay, CancellationToken cancellationToken) { }

	[Address(RVA = "0x130B808", Offset = "0x130B808", Length = "0xDC")]
	[Token(Token = "0x600139E")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x130B79C", Offset = "0x130B79C", Length = "0x6C")]
	[Token(Token = "0x600139D")]
	public override void Dispose() { }

	[Address(RVA = "0x130A0B0", Offset = "0x130A0B0", Length = "0x44")]
	[Token(Token = "0x6001380")]
	internal void DisregardChild() { }

	[Address(RVA = "0x1309E5C", Offset = "0x1309E5C", Length = "0x40")]
	[Token(Token = "0x600138A")]
	internal ContingentProperties EnsureContingentPropertiesInitialized(bool needsProtection) { }

	[Address(RVA = "0x130B354", Offset = "0x130B354", Length = "0xD4")]
	[Token(Token = "0x600138B")]
	private ContingentProperties EnsureContingentPropertiesInitializedCore(bool needsProtection) { }

	[Address(RVA = "0x130CFDC", Offset = "0x130CFDC", Length = "0xAC")]
	[Token(Token = "0x60013AE")]
	private void Execute() { }

	[Address(RVA = "0x130D198", Offset = "0x130D198", Length = "0x11C")]
	[Token(Token = "0x60013B0")]
	internal bool ExecuteEntry(bool bPreventDoubleExecution) { }

	[Address(RVA = "0x130D2B4", Offset = "0x130D2B4", Length = "0x198")]
	[Token(Token = "0x60013EF")]
	private void ExecuteWithThreadLocal(ref Task currentTaskSlot) { }

	[Address(RVA = "0x130D44C", Offset = "0x130D44C", Length = "0x78")]
	[Token(Token = "0x60013B1")]
	private static void ExecutionContextCallback(object obj) { }

	[Address(RVA = "0x130A71C", Offset = "0x130A71C", Length = "0x1A8")]
	[Token(Token = "0x60013A9")]
	internal void Finish(bool bUserDelegateExecuted) { }

	[Address(RVA = "0x130C9DC", Offset = "0x130C9DC", Length = "0x600")]
	[Token(Token = "0x60013C4")]
	internal void FinishContinuations() { }

	[Address(RVA = "0x130C7D4", Offset = "0x130C7D4", Length = "0x50")]
	[Token(Token = "0x60013AB")]
	internal void FinishStageThree() { }

	[Address(RVA = "0x130C010", Offset = "0x130C010", Length = "0x278")]
	[Token(Token = "0x60013AA")]
	internal void FinishStageTwo() { }

	[Address(RVA = "0x1308B64", Offset = "0x1308B64", Length = "0x54")]
	[Token(Token = "0x60013D7")]
	public static Task FromCanceled(CancellationToken cancellationToken) { }

	[Address(RVA = "0xF54C58", Offset = "0xF54C58", Length = "0x64")]
	[Token(Token = "0x60013D9")]
	public static Task<TResult> FromCanceled(CancellationToken cancellationToken) { }

	[Address(RVA = "0x130F5A0", Offset = "0x130F5A0", Length = "0xE0")]
	[Token(Token = "0x60013D6")]
	internal static Task FromCancellation(CancellationToken cancellationToken) { }

	[Address(RVA = "0xF54CBC", Offset = "0xF54CBC", Length = "0x1A0")]
	[Token(Token = "0x60013D8")]
	internal static Task<TResult> FromCancellation(CancellationToken cancellationToken) { }

	[Address(RVA = "0xF54E5C", Offset = "0xF54E5C", Length = "0xB8")]
	[Token(Token = "0x60013DA")]
	internal static Task<TResult> FromCancellation(OperationCanceledException exception) { }

	[Address(RVA = "0x130873C", Offset = "0x130873C", Length = "0x6C")]
	[Token(Token = "0x60013D4")]
	public static Task FromException(Exception exception) { }

	[Address(RVA = "0xF54F14", Offset = "0xF54F14", Length = "0xB4")]
	[Token(Token = "0x60013D5")]
	public static Task<TResult> FromException(Exception exception) { }

	[Address(RVA = "0xF54FC8", Offset = "0xF54FC8", Length = "0x114")]
	[Token(Token = "0x60013D3")]
	public static Task<TResult> FromResult(TResult result) { }

	[Address(RVA = "0x130B5F4", Offset = "0x130B5F4", Length = "0x8")]
	[Token(Token = "0x6001393")]
	public override object get_AsyncState() { }

	[Address(RVA = "0x1307B30", Offset = "0x1307B30", Length = "0x24")]
	[Token(Token = "0x600138C")]
	internal CancellationToken get_CancellationToken() { }

	[Address(RVA = "0x130B72C", Offset = "0x130B72C", Length = "0x70")]
	[Token(Token = "0x600139B")]
	internal ExecutionContext get_CapturedContext() { }

	[Address(RVA = "0x130B4FC", Offset = "0x130B4FC", Length = "0xF8")]
	[Token(Token = "0x6001398")]
	internal ManualResetEventSlim get_CompletedEvent() { }

	[Address(RVA = "0x130B664", Offset = "0x130B664", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6001397")]
	public static Task get_CompletedTask() { }

	[Address(RVA = "0x1309A4C", Offset = "0x1309A4C", Length = "0x14")]
	[Token(Token = "0x6001391")]
	public TaskCreationOptions get_CreationOptions() { }

	[Address(RVA = "0x130AFF8", Offset = "0x130AFF8", Length = "0xB0")]
	[Token(Token = "0x6001385")]
	internal static StackGuard get_CurrentStackGuard() { }

	[Address(RVA = "0x130B0B0", Offset = "0x130B0B0", Length = "0x3C")]
	[Token(Token = "0x6001386")]
	public AggregateException get_Exception() { }

	[Address(RVA = "0x130B6BC", Offset = "0x130B6BC", Length = "0x54")]
	[Token(Token = "0x6001399")]
	internal bool get_ExceptionRecorded() { }

	[Address(RVA = "0x130B604", Offset = "0x130B604", Length = "0x8")]
	[Token(Token = "0x6001395")]
	internal TaskScheduler get_ExecutingTaskScheduler() { }

	[Address(RVA = "0x130B60C", Offset = "0x130B60C", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6001396")]
	public static TaskFactory get_Factory() { }

	[Address(RVA = "0x13092A8", Offset = "0x13092A8", Length = "0x90")]
	[Token(Token = "0x6001382")]
	public int get_Id() { }

	[Address(RVA = "0x130AF08", Offset = "0x130AF08", Length = "0x58")]
	[Token(Token = "0x6001383")]
	internal static Task get_InternalCurrent() { }

	[Address(RVA = "0x130B2A8", Offset = "0x130B2A8", Length = "0x20")]
	[Token(Token = "0x6001388")]
	public bool get_IsCanceled() { }

	[Address(RVA = "0x130B428", Offset = "0x130B428", Length = "0x18")]
	[Token(Token = "0x600138D")]
	internal bool get_IsCancellationAcknowledged() { }

	[Address(RVA = "0x130B2C8", Offset = "0x130B2C8", Length = "0x8C")]
	[Token(Token = "0x6001389")]
	internal bool get_IsCancellationRequested() { }

	[Address(RVA = "0x1307DB8", Offset = "0x1307DB8", Length = "0x64")]
	[Token(Token = "0x600138E")]
	public override bool get_IsCompleted() { }

	[Address(RVA = "0x130B450", Offset = "0x130B450", Length = "0x28")]
	[Token(Token = "0x6001390")]
	public bool get_IsCompletedSuccessfully() { }

	[Address(RVA = "0x130BFF8", Offset = "0x130BFF8", Length = "0x18")]
	[Token(Token = "0x60013A8")]
	internal bool get_IsDelegateInvoked() { }

	[Address(RVA = "0x130BFE0", Offset = "0x130BFE0", Length = "0x18")]
	[Token(Token = "0x60013A7")]
	internal bool get_IsExceptionObservedByParent() { }

	[Address(RVA = "0x130B0EC", Offset = "0x130B0EC", Length = "0x18")]
	[Token(Token = "0x600139A")]
	public bool get_IsFaulted() { }

	[Address(RVA = "0x130AACC", Offset = "0x130AACC", Length = "0x18")]
	[Token(Token = "0x600137C")]
	internal bool get_IsWaitNotificationEnabled() { }

	[Address(RVA = "0x130ABA8", Offset = "0x130ABA8", Length = "0x28")]
	[Token(Token = "0x600137A")]
	internal bool get_IsWaitNotificationEnabledOrNotRanToCompletion() { }

	[Address(RVA = "0x1309E9C", Offset = "0x1309E9C", Length = "0x5C")]
	[Token(Token = "0x6001373")]
	internal TaskCreationOptions get_Options() { }

	[Address(RVA = "0x130ABD0", Offset = "0x130ABD0", Length = "0x18")]
	[Token(Token = "0x600137B")]
	internal override bool get_ShouldNotifyDebuggerOfWaitCompletion() { }

	[Address(RVA = "0x130B248", Offset = "0x130B248", Length = "0x60")]
	[Token(Token = "0x6001387")]
	public TaskStatus get_Status() { }

	[Address(RVA = "0x130802C", Offset = "0x130802C", Length = "0x4")]
	[Token(Token = "0x60013B4")]
	public TaskAwaiter GetAwaiter() { }

	[Address(RVA = "0x130BE98", Offset = "0x130BE98", Length = "0x30")]
	[Token(Token = "0x60013A4")]
	internal ExceptionDispatchInfo GetCancellationExceptionDispatchInfo() { }

	[Address(RVA = "0x130BCEC", Offset = "0x130BCEC", Length = "0x120")]
	[Token(Token = "0x60013A3")]
	internal ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos() { }

	[Address(RVA = "0x130B104", Offset = "0x130B104", Length = "0x144")]
	[Token(Token = "0x60013A2")]
	private AggregateException GetExceptions(bool includeTaskCanceledExceptions) { }

	[Address(RVA = "0x130D088", Offset = "0x130D088", Length = "0x108")]
	[Token(Token = "0x60013B3")]
	private void HandleException(Exception unhandledException) { }

	[Address(RVA = "0x130D4C4", Offset = "0x130D4C4", Length = "0xB4")]
	[Token(Token = "0x60013B2")]
	internal override void InnerInvoke() { }

	[Address(RVA = "0x1309EF8", Offset = "0x1309EF8", Length = "0x1B8")]
	[Token(Token = "0x60013BE")]
	internal bool InternalCancel(bool bCancelNonExecutingOnly) { }

	[Address(RVA = "0x130AF60", Offset = "0x130AF60", Length = "0x98")]
	[Token(Token = "0x6001384")]
	internal static Task InternalCurrentIfAttached(TaskCreationOptions creationOptions) { }

	[Address(RVA = "0x130ABF4", Offset = "0x130ABF4", Length = "0x108")]
	[Token(Token = "0x6001381")]
	internal static Task InternalStartNew(Task creatingTask, Delegate action, object state, CancellationToken cancellationToken, TaskScheduler scheduler, TaskCreationOptions options, InternalTaskOptions internalOptions) { }

	[Address(RVA = "0x130DB0C", Offset = "0x130DB0C", Length = "0x5A8")]
	[Token(Token = "0x60013BB")]
	internal bool InternalWait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	[Address(RVA = "0xF550DC", Offset = "0xF550DC", Length = "0x114")]
	[Token(Token = "0x60013E8")]
	private static Task<TResult[]> InternalWhenAll(Task<TResult>[] tasks) { }

	[Address(RVA = "0x131018C", Offset = "0x131018C", Length = "0xCC")]
	[Token(Token = "0x60013E5")]
	private static Task InternalWhenAll(Task[] tasks) { }

	[Address(RVA = "0x130B440", Offset = "0x130B440", Length = "0x10")]
	[Token(Token = "0x600138F")]
	private static bool IsCompletedMethod(int flags) { }

	[Address(RVA = "0x130EA1C", Offset = "0x130EA1C", Length = "0x54")]
	[Token(Token = "0x60013C5")]
	private void LogFinishCompletionNotification() { }

	[Address(RVA = "0x1310E78", Offset = "0x1310E78", Length = "0x4")]
	[Token(Token = "0x60013EE")]
	public override void MarkAborted(ThreadAbortException e) { }

	[Address(RVA = "0x130ABE8", Offset = "0x130ABE8", Length = "0xC")]
	[Token(Token = "0x600137E")]
	internal bool MarkStarted() { }

	[Address(RVA = "0x130AAE4", Offset = "0x130AAE4", Length = "0x28")]
	[Token(Token = "0x600137D")]
	private void NotifyDebuggerOfWaitCompletion() { }

	[Address(RVA = "0x130AA7C", Offset = "0x130AA7C", Length = "0x50")]
	[Token(Token = "0x6001378")]
	internal bool NotifyDebuggerOfWaitCompletionIfNecessary() { }

	[Address(RVA = "0x130A8C4", Offset = "0x130A8C4", Length = "0x8")]
	[Token(Token = "0x6001374")]
	internal static TaskCreationOptions OptionsMethod(int flags) { }

	[Address(RVA = "0x130C824", Offset = "0x130C824", Length = "0x1B8")]
	[Token(Token = "0x60013AC")]
	internal void ProcessChildCompletion(Task childTask) { }

	[Address(RVA = "0x130A5B8", Offset = "0x130A5B8", Length = "0x3C")]
	[Token(Token = "0x60013C1")]
	internal void RecordInternalCancellationRequest(CancellationToken tokenToRecord, object cancellationException) { }

	[Address(RVA = "0x130E7C0", Offset = "0x130E7C0", Length = "0x48")]
	[Token(Token = "0x60013BF")]
	internal void RecordInternalCancellationRequest() { }

	[Address(RVA = "0x130E808", Offset = "0x130E808", Length = "0x8C")]
	[Token(Token = "0x60013C0")]
	internal void RecordInternalCancellationRequest(CancellationToken tokenToRecord) { }

	[Address(RVA = "0x130A2B0", Offset = "0x130A2B0", Length = "0x248")]
	[Token(Token = "0x60013D2")]
	internal void RemoveContinuation(object continuationObject) { }

	[Address(RVA = "0x1310D2C", Offset = "0x1310D2C", Length = "0x14C")]
	[FriendAccessAllowed]
	[Token(Token = "0x60013ED")]
	internal static void RemoveFromActiveTasks(int taskId) { }

	[Address(RVA = "0xF552A8", Offset = "0xF552A8", Length = "0x68")]
	[Token(Token = "0x60013DF")]
	public static Task<TResult> Run(Func<Task`1<TResult>> function) { }

	[Address(RVA = "0xF55310", Offset = "0xF55310", Length = "0x220")]
	[Token(Token = "0x60013E0")]
	public static Task<TResult> Run(Func<Task`1<TResult>> function, CancellationToken cancellationToken) { }

	[Address(RVA = "0x130F750", Offset = "0x130F750", Length = "0x58")]
	[Token(Token = "0x60013DD")]
	public static Task Run(Func<Task> function) { }

	[Address(RVA = "0xF551F0", Offset = "0xF551F0", Length = "0xB8")]
	[Token(Token = "0x60013DC")]
	public static Task<TResult> Run(Func<TResult> function) { }

	[Address(RVA = "0x130F680", Offset = "0x130F680", Length = "0xD0")]
	[Token(Token = "0x60013DB")]
	public static Task Run(Action action) { }

	[Address(RVA = "0x130F7A8", Offset = "0x130F7A8", Length = "0x238")]
	[Token(Token = "0x60013DE")]
	public static Task Run(Func<Task> function, CancellationToken cancellationToken) { }

	[Address(RVA = "0x130ACFC", Offset = "0x130ACFC", Length = "0x20C")]
	[Token(Token = "0x600139F")]
	internal void ScheduleAndStart(bool needsProtection) { }

	[Address(RVA = "0x1309DC4", Offset = "0x1309DC4", Length = "0x98")]
	[Token(Token = "0x600139C")]
	internal void set_CapturedContext(ExecutionContext value) { }

	[Address(RVA = "0x130D578", Offset = "0x130D578", Length = "0x2C")]
	[Token(Token = "0x60013C3")]
	private void SetCancellationAcknowledged() { }

	[Address(RVA = "0x130D5A4", Offset = "0x130D5A4", Length = "0x1F0")]
	[Token(Token = "0x60013B6")]
	internal void SetContinuationForAwait(Action continuationAction, bool continueOnCapturedContext, bool flowExecutionContext) { }

	[Address(RVA = "0x130A9A4", Offset = "0x130A9A4", Length = "0xD8")]
	[Token(Token = "0x6001377")]
	internal void SetNotificationForWaitCompletion(bool enabled) { }

	[Address(RVA = "0x130E3FC", Offset = "0x130E3FC", Length = "0x1B8")]
	[Token(Token = "0x60013BC")]
	private bool SpinThenBlockingWait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	[Address(RVA = "0x130E5B4", Offset = "0x130E5B4", Length = "0xD8")]
	[Token(Token = "0x60013BD")]
	private bool SpinWait(int millisecondsTimeout) { }

	[Address(RVA = "0x130B478", Offset = "0x130B478", Length = "0x84")]
	[Token(Token = "0x6001392")]
	private override WaitHandle System.IAsyncResult.get_AsyncWaitHandle() { }

	[Address(RVA = "0x130B5FC", Offset = "0x130B5FC", Length = "0x8")]
	[Token(Token = "0x6001394")]
	private override bool System.IAsyncResult.get_CompletedSynchronously() { }

	[Address(RVA = "0x130D190", Offset = "0x130D190", Length = "0x8")]
	[Token(Token = "0x60013AF")]
	private override void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	[Address(RVA = "0x130A0F4", Offset = "0x130A0F4", Length = "0x1BC")]
	[Token(Token = "0x600136F")]
	private static void TaskCancelCallback(object o) { }

	[Address(RVA = "0x1309810", Offset = "0x1309810", Length = "0x178")]
	[Token(Token = "0x600136D")]
	internal void TaskConstructorCore(Delegate action, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	[Address(RVA = "0x130BEC8", Offset = "0x130BEC8", Length = "0x44")]
	[Token(Token = "0x60013A5")]
	internal void ThrowIfExceptional(bool includeTaskCanceledExceptions) { }

	[Address(RVA = "0x13086E4", Offset = "0x13086E4", Length = "0x58")]
	[Token(Token = "0x6001371")]
	internal bool TrySetCanceled(CancellationToken tokenToRecord, object cancellationException) { }

	[Address(RVA = "0x1308F88", Offset = "0x1308F88", Length = "0x8")]
	[Token(Token = "0x6001370")]
	internal bool TrySetCanceled(CancellationToken tokenToRecord) { }

	[Address(RVA = "0x1308F90", Offset = "0x1308F90", Length = "0x6C")]
	[Token(Token = "0x6001372")]
	internal bool TrySetException(object exceptionObject) { }

	[Address(RVA = "0x130BF0C", Offset = "0x130BF0C", Length = "0xD4")]
	[Token(Token = "0x60013A6")]
	internal void UpdateExceptionObservedStatus() { }

	[Address(RVA = "0x130D9BC", Offset = "0x130D9BC", Length = "0x150")]
	[Token(Token = "0x60013B9")]
	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	[Address(RVA = "0x130D9B0", Offset = "0x130D9B0", Length = "0xC")]
	[Token(Token = "0x60013B8")]
	public void Wait() { }

	[Address(RVA = "0x130FFE0", Offset = "0x130FFE0", Length = "0x1AC")]
	[Token(Token = "0x60013E4")]
	public static Task WhenAll(Task[] tasks) { }

	[Address(RVA = "0xF55530", Offset = "0xF55530", Length = "0x850")]
	[Token(Token = "0x60013E6")]
	public static Task<TResult[]> WhenAll(IEnumerable<Task`1<TResult>> tasks) { }

	[Address(RVA = "0xF55D80", Offset = "0xF55D80", Length = "0x1BC")]
	[Token(Token = "0x60013E7")]
	public static Task<TResult[]> WhenAll(Task<TResult>[] tasks) { }

	[Address(RVA = "0x13103CC", Offset = "0x13103CC", Length = "0x190")]
	[Token(Token = "0x60013E9")]
	public static Task<Task> WhenAny(Task[] tasks) { }

	[Address(RVA = "0x1310794", Offset = "0x1310794", Length = "0x42C")]
	[Token(Token = "0x60013EA")]
	public static Task<Task> WhenAny(IEnumerable<Task> tasks) { }

	[Address(RVA = "0x130E0B4", Offset = "0x130E0B4", Length = "0xD0")]
	[Token(Token = "0x60013BA")]
	private bool WrappedTryRunInline() { }

	[Address(RVA = "0x130D9A8", Offset = "0x130D9A8", Length = "0x8")]
	[Token(Token = "0x60013B7")]
	public static YieldAwaitable Yield() { }

}

