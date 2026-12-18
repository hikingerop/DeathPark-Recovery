namespace System.Net;

[Token(Token = "0x200025F")]
internal class ServicePointScheduler
{
	[CompilerGenerated]
	[Token(Token = "0x2000263")]
	private struct <RunScheduler>d__32 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009EE")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009EF")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009F0")]
		public ServicePointScheduler <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40009F1")]
		private ValueTuple<ConnectionGroup, WebOperation>[] <operationArray>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40009F2")]
		private ValueTuple<ConnectionGroup, WebConnection, Task>[] <idleArray>5__3; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40009F3")]
		private List<Task> <taskList>5__4; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40009F4")]
		private Task<Boolean> <schedulerTask>5__5; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40009F5")]
		private bool <finalCleanup>5__6; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40009F6")]
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x50

		[Address(RVA = "0x178800C", Offset = "0x178800C", Length = "0xA88")]
		[Token(Token = "0x6000FD0")]
		private override void MoveNext() { }

		[Address(RVA = "0x1788A94", Offset = "0x1788A94", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6000FD1")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000264")]
	private struct <WaitAsync>d__46 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009F7")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009F8")]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009F9")]
		public int millisecondTimeout; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40009FA")]
		public Task workerTask; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40009FB")]
		private CancellationTokenSource <cts>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40009FC")]
		private Task <timeoutTask>5__3; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40009FD")]
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x40

		[Address(RVA = "0x1788AFC", Offset = "0x1788AFC", Length = "0x4F0")]
		[Token(Token = "0x6000FD2")]
		private override void MoveNext() { }

		[Address(RVA = "0x1788FEC", Offset = "0x1788FEC", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000FD3")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x2000261")]
	private class AsyncManualResetEvent
	{
		[CompilerGenerated]
		[Token(Token = "0x2000262")]
		private sealed class <>c
		{
			[Token(Token = "0x40009EC")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x40009ED")]
			public static Func<Object, Boolean> <>9__4_0; //Field offset: 0x8

			[Address(RVA = "0x1787EFC", Offset = "0x1787EFC", Length = "0x5C")]
			[Token(Token = "0x6000FCD")]
			private static <>c() { }

			[Address(RVA = "0x1787F58", Offset = "0x1787F58", Length = "0x8")]
			[Token(Token = "0x6000FCE")]
			public <>c() { }

			[Address(RVA = "0x1787F60", Offset = "0x1787F60", Length = "0xAC")]
			[Token(Token = "0x6000FCF")]
			internal bool <Set>b__4_0(object s) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009EB")]
		private TaskCompletionSource<Boolean> m_tcs; //Field offset: 0x10

		[Address(RVA = "0x178597C", Offset = "0x178597C", Length = "0xA0")]
		[Token(Token = "0x6000FCC")]
		public AsyncManualResetEvent(bool state) { }

		[Address(RVA = "0x178639C", Offset = "0x178639C", Length = "0xBC")]
		[Token(Token = "0x6000FCB")]
		public void Reset() { }

		[Address(RVA = "0x1785BE8", Offset = "0x1785BE8", Length = "0x22C")]
		[Token(Token = "0x6000FCA")]
		public void Set() { }

		[Address(RVA = "0x1787EA8", Offset = "0x1787EA8", Length = "0x54")]
		[Token(Token = "0x6000FC9")]
		public Task<Boolean> WaitAsync(int millisecondTimeout) { }

	}

	[Token(Token = "0x2000260")]
	private class ConnectionGroup
	{
		[Token(Token = "0x40009E7")]
		private static int nextId; //Field offset: 0x0
		[CompilerGenerated]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009E5")]
		private readonly ServicePointScheduler <Scheduler>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009E6")]
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009E8")]
		public readonly int ID; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40009E9")]
		private LinkedList<WebConnection> connections; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40009EA")]
		private LinkedList<WebOperation> queue; //Field offset: 0x30

		[Token(Token = "0x1700037D")]
		public ServicePointScheduler Scheduler
		{
			[Address(RVA = "0x17873E8", Offset = "0x17873E8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000FC0")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1785A1C", Offset = "0x1785A1C", Length = "0x108")]
		[Token(Token = "0x6000FC1")]
		public ConnectionGroup(ServicePointScheduler scheduler, string name) { }

		[Address(RVA = "0x1786AA8", Offset = "0x1786AA8", Length = "0x130")]
		[Token(Token = "0x6000FC4")]
		public void Cleanup() { }

		[Address(RVA = "0x1786BD8", Offset = "0x1786BD8", Length = "0x1AC")]
		[Token(Token = "0x6000FC8")]
		public ValueTuple<WebConnection, Boolean> CreateOrReuseConnection(WebOperation operation, bool force) { }

		[Address(RVA = "0x1787268", Offset = "0x1787268", Length = "0x58")]
		[Token(Token = "0x6000FC5")]
		public void EnqueueOperation(WebOperation operation) { }

		[Address(RVA = "0x1787458", Offset = "0x1787458", Length = "0x3E4")]
		[Token(Token = "0x6000FC7")]
		public WebConnection FindIdleConnection(WebOperation operation) { }

		[Address(RVA = "0x17873E8", Offset = "0x17873E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000FC0")]
		public ServicePointScheduler get_Scheduler() { }

		[Address(RVA = "0x1786DBC", Offset = "0x1786DBC", Length = "0x12C")]
		[Token(Token = "0x6000FC6")]
		public WebOperation GetNextOperation() { }

		[Address(RVA = "0x17860AC", Offset = "0x17860AC", Length = "0x74")]
		[Token(Token = "0x6000FC2")]
		public bool IsEmpty() { }

		[Address(RVA = "0x1786908", Offset = "0x1786908", Length = "0x88")]
		[Token(Token = "0x6000FC3")]
		public void RemoveConnection(WebConnection connection) { }

	}

	[Token(Token = "0x40009E3")]
	private static int nextId; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40009D8")]
	private ServicePoint <ServicePoint>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009D9")]
	private int running; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40009DA")]
	private int maxIdleTime; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40009DB")]
	private AsyncManualResetEvent schedulerEvent; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40009DC")]
	private ConnectionGroup defaultGroup; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40009DD")]
	private Dictionary<String, ConnectionGroup> groups; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40009DE")]
	private LinkedList<ValueTuple`2<ConnectionGroup, WebOperation>> operations; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40009DF")]
	private LinkedList<ValueTuple`3<ConnectionGroup, WebConnection, Task>> idleConnections; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40009E0")]
	private int currentConnections; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40009E1")]
	private int connectionLimit; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40009E2")]
	private DateTime idleSince; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40009E4")]
	public readonly int ID; //Field offset: 0x58

	[Token(Token = "0x1700037C")]
	public int MaxIdleTime
	{
		[Address(RVA = "0x1785974", Offset = "0x1785974", Length = "0x8")]
		[Token(Token = "0x6000FAE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700037B")]
	private ServicePoint ServicePoint
	{
		[Address(RVA = "0x1785964", Offset = "0x1785964", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000FAC")]
		private get { } //Length: 8
		[Address(RVA = "0x178596C", Offset = "0x178596C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000FAD")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1783F20", Offset = "0x1783F20", Length = "0x1C8")]
	[Token(Token = "0x6000FAF")]
	public ServicePointScheduler(ServicePoint servicePoint, int connectionLimit, int maxIdleTime) { }

	[Address(RVA = "0x17873E4", Offset = "0x17873E4", Length = "0x4")]
	[CompilerGenerated]
	[Token(Token = "0x6000FBF")]
	private Task <Run>b__31_0() { }

	[Address(RVA = "0x1785EDC", Offset = "0x1785EDC", Length = "0x1D0")]
	[Token(Token = "0x6000FB2")]
	private void Cleanup() { }

	[Address(RVA = "0x1786D84", Offset = "0x1786D84", Length = "0x38")]
	[Token(Token = "0x6000FB5")]
	private void CloseIdleConnection(ConnectionGroup group, WebConnection connection) { }

	[Address(RVA = "0x1787000", Offset = "0x1787000", Length = "0x80")]
	[Token(Token = "0x6000FB9")]
	private void FinalCleanup() { }

	[Address(RVA = "0x1785974", Offset = "0x1785974", Length = "0x8")]
	[Token(Token = "0x6000FAE")]
	public int get_MaxIdleTime() { }

	[Address(RVA = "0x1785964", Offset = "0x1785964", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000FAC")]
	private ServicePoint get_ServicePoint() { }

	[Address(RVA = "0x1787080", Offset = "0x1787080", Length = "0x1E8")]
	[Token(Token = "0x6000FBB")]
	private ConnectionGroup GetConnectionGroup(string name) { }

	[Address(RVA = "0x17872CC", Offset = "0x17872CC", Length = "0x1C")]
	[Token(Token = "0x6000FBD")]
	private void OnConnectionClosed(WebConnection connection) { }

	[Address(RVA = "0x17872C0", Offset = "0x17872C0", Length = "0xC")]
	[Token(Token = "0x6000FBC")]
	private void OnConnectionCreated(WebConnection connection) { }

	[Address(RVA = "0x1786540", Offset = "0x1786540", Length = "0x264")]
	[Token(Token = "0x6000FB4")]
	private bool OperationCompleted(ConnectionGroup group, WebOperation operation) { }

	[Address(RVA = "0x1786990", Offset = "0x1786990", Length = "0x118")]
	[Token(Token = "0x6000FB8")]
	private void RemoveIdleConnection(WebConnection connection) { }

	[Address(RVA = "0x1786EE8", Offset = "0x1786EE8", Length = "0x118")]
	[Token(Token = "0x6000FB7")]
	private void RemoveOperation(WebOperation operation) { }

	[Address(RVA = "0x1785B24", Offset = "0x1785B24", Length = "0xC4")]
	[Token(Token = "0x6000FB0")]
	public void Run() { }

	[Address(RVA = "0x1785E14", Offset = "0x1785E14", Length = "0xC8")]
	[AsyncStateMachine(typeof(<RunScheduler>d__32))]
	[Token(Token = "0x6000FB1")]
	private Task RunScheduler() { }

	[Address(RVA = "0x1786120", Offset = "0x1786120", Length = "0x27C")]
	[Token(Token = "0x6000FB3")]
	private void RunSchedulerIteration() { }

	[Address(RVA = "0x1786458", Offset = "0x1786458", Length = "0xE8")]
	[Token(Token = "0x6000FB6")]
	private bool SchedulerIteration(ConnectionGroup group) { }

	[Address(RVA = "0x1784A18", Offset = "0x1784A18", Length = "0xEC")]
	[Token(Token = "0x6000FBA")]
	public void SendRequest(WebOperation operation, string groupName) { }

	[Address(RVA = "0x178596C", Offset = "0x178596C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000FAD")]
	private void set_ServicePoint(ServicePoint value) { }

	[Address(RVA = "0x17872E8", Offset = "0x17872E8", Length = "0xFC")]
	[AsyncStateMachine(typeof(<WaitAsync>d__46))]
	[Token(Token = "0x6000FBE")]
	public static Task<Boolean> WaitAsync(Task workerTask, int millisecondTimeout) { }

}

