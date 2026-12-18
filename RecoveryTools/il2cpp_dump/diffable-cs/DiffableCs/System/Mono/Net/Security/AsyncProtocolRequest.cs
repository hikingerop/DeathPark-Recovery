namespace Mono.Net.Security;

[Token(Token = "0x200004A")]
internal abstract class AsyncProtocolRequest
{
	[CompilerGenerated]
	[Token(Token = "0x200004D")]
	private struct <InnerRead>d__25 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B9")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000BA")]
		public AsyncTaskMethodBuilder<Nullable`1<Int32>> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000BB")]
		public AsyncProtocolRequest <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000BC")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000BD")]
		private Nullable<Int32> <totalRead>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000BE")]
		private int <requestedSize>5__3; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000BF")]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x40

		[Address(RVA = "0x142C448", Offset = "0x142C448", Length = "0x494")]
		[Token(Token = "0x60000C7")]
		private override void MoveNext() { }

		[Address(RVA = "0x142C9F0", Offset = "0x142C9F0", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60000C8")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200004C")]
	private struct <ProcessOperation>d__24 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B1")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000B2")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000B3")]
		public CancellationToken cancellationToken; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000B4")]
		public AsyncProtocolRequest <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000B5")]
		private AsyncOperationStatus <status>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000B6")]
		private AsyncOperationStatus <newStatus>5__3; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000B7")]
		private ConfiguredTaskAwaiter<Nullable<Int32>> <>u__1; //Field offset: 0x38
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000B8")]
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x48

		[Address(RVA = "0x142BA50", Offset = "0x142BA50", Length = "0x720")]
		[Token(Token = "0x60000C5")]
		private override void MoveNext() { }

		[Address(RVA = "0x142C3E0", Offset = "0x142C3E0", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x60000C6")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200004B")]
	private struct <StartOperation>d__23 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000AC")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000AD")]
		public AsyncTaskMethodBuilder<AsyncProtocolResult> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000AE")]
		public AsyncProtocolRequest <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000AF")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000B0")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		[Address(RVA = "0x142B5FC", Offset = "0x142B5FC", Length = "0x398")]
		[Token(Token = "0x60000C3")]
		private override void MoveNext() { }

		[Address(RVA = "0x142B9D4", Offset = "0x142B9D4", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60000C4")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000A5")]
	private readonly MobileAuthenticatedStream <Parent>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000A6")]
	private readonly bool <RunSynchronously>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000A7")]
	private int <UserResult>k__BackingField; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000A8")]
	private int Started; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40000A9")]
	private int RequestedSize; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000AA")]
	private int WriteRequested; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000AB")]
	private readonly object locker; //Field offset: 0x30

	[Token(Token = "0x1700001E")]
	public string Name
	{
		[Address(RVA = "0x142B15C", Offset = "0x142B15C", Length = "0x24")]
		[Token(Token = "0x60000B8")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700001C")]
	public MobileAuthenticatedStream Parent
	{
		[Address(RVA = "0x142B14C", Offset = "0x142B14C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001D")]
	public bool RunSynchronously
	{
		[Address(RVA = "0x142B154", Offset = "0x142B154", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001F")]
	public int UserResult
	{
		[Address(RVA = "0x142B180", Offset = "0x142B180", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B9")]
		 get { } //Length: 8
		[Address(RVA = "0x142B188", Offset = "0x142B188", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000BA")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x142B190", Offset = "0x142B190", Length = "0x80")]
	[Token(Token = "0x60000BB")]
	public AsyncProtocolRequest(MobileAuthenticatedStream parent, bool sync) { }

	[Address(RVA = "0x142B15C", Offset = "0x142B15C", Length = "0x24")]
	[Token(Token = "0x60000B8")]
	public string get_Name() { }

	[Address(RVA = "0x142B14C", Offset = "0x142B14C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B6")]
	public MobileAuthenticatedStream get_Parent() { }

	[Address(RVA = "0x142B154", Offset = "0x142B154", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B7")]
	public bool get_RunSynchronously() { }

	[Address(RVA = "0x142B180", Offset = "0x142B180", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B9")]
	public int get_UserResult() { }

	[Address(RVA = "0x142B4AC", Offset = "0x142B4AC", Length = "0xF8")]
	[AsyncStateMachine(typeof(<InnerRead>d__25))]
	[Token(Token = "0x60000C0")]
	private Task<Nullable`1<Int32>> InnerRead(CancellationToken cancellationToken) { }

	[Address(RVA = "0x142B3D8", Offset = "0x142B3D8", Length = "0xD4")]
	[AsyncStateMachine(typeof(<ProcessOperation>d__24))]
	[Token(Token = "0x60000BF")]
	private Task ProcessOperation(CancellationToken cancellationToken) { }

	[Address(RVA = "0x142B210", Offset = "0x142B210", Length = "0xC8")]
	[Token(Token = "0x60000BC")]
	internal void RequestRead(int size) { }

	[Address(RVA = "0x142B2D8", Offset = "0x142B2D8", Length = "0xC")]
	[Token(Token = "0x60000BD")]
	internal void RequestWrite() { }

	[Token(Token = "0x60000C1")]
	protected abstract AsyncOperationStatus Run(AsyncOperationStatus status) { }

	[Address(RVA = "0x142B188", Offset = "0x142B188", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000BA")]
	protected void set_UserResult(int value) { }

	[Address(RVA = "0x142B2E4", Offset = "0x142B2E4", Length = "0xF4")]
	[AsyncStateMachine(typeof(<StartOperation>d__23))]
	[Token(Token = "0x60000BE")]
	internal Task<AsyncProtocolResult> StartOperation(CancellationToken cancellationToken) { }

	[Address(RVA = "0x142B5A4", Offset = "0x142B5A4", Length = "0x58")]
	[Token(Token = "0x60000C2")]
	public virtual string ToString() { }

}

