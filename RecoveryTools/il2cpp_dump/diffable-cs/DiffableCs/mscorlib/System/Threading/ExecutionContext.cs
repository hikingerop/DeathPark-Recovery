namespace System.Threading;

[Token(Token = "0x20001F8")]
public sealed class ExecutionContext : IDisposable, ISerializable
{
	[Flags]
	[Token(Token = "0x20001FB")]
	public enum CaptureOptions
	{
		None = 0,
		IgnoreSyncCtx = 1,
		OptimizeDefaultCase = 2,
	}

	[Token(Token = "0x20001F9")]
	private enum Flags
	{
		None = 0,
		IsNewCapture = 1,
		IsFlowSuppressed = 2,
		IsPreAllocatedDefault = 4,
	}

	[Token(Token = "0x20001FA")]
	public struct Reader
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000961")]
		private ExecutionContext m_ec; //Field offset: 0x0

		[Token(Token = "0x170001A8")]
		public bool IsFlowSuppressed
		{
			[Address(RVA = "0x12FF7B0", Offset = "0x12FF7B0", Length = "0x1C")]
			[Token(Token = "0x60011CE")]
			 get { } //Length: 28
		}

		[Token(Token = "0x170001A7")]
		public bool IsNull
		{
			[Address(RVA = "0x12FEDBC", Offset = "0x12FEDBC", Length = "0x10")]
			[Token(Token = "0x60011CC")]
			 get { } //Length: 16
		}

		[Token(Token = "0x170001AB")]
		public Reader LogicalCallContext
		{
			[Address(RVA = "0x12FF504", Offset = "0x12FF504", Length = "0x18")]
			[Token(Token = "0x60011D1")]
			 get { } //Length: 24
		}

		[Token(Token = "0x170001A9")]
		public SynchronizationContext SynchronizationContext
		{
			[Address(RVA = "0x12FF09C", Offset = "0x12FF09C", Length = "0x18")]
			[Token(Token = "0x60011CF")]
			 get { } //Length: 24
		}

		[Token(Token = "0x170001AA")]
		public SynchronizationContext SynchronizationContextNoFlow
		{
			[Address(RVA = "0x12FF0B4", Offset = "0x12FF0B4", Length = "0x18")]
			[Token(Token = "0x60011D0")]
			 get { } //Length: 24
		}

		[Address(RVA = "0x12FF7A0", Offset = "0x12FF7A0", Length = "0x8")]
		[Token(Token = "0x60011CA")]
		public Reader(ExecutionContext ec) { }

		[Address(RVA = "0x12FF7A8", Offset = "0x12FF7A8", Length = "0x8")]
		[Token(Token = "0x60011CB")]
		public ExecutionContext DangerousGetRawExecutionContext() { }

		[Address(RVA = "0x12FF7B0", Offset = "0x12FF7B0", Length = "0x1C")]
		[Token(Token = "0x60011CE")]
		public bool get_IsFlowSuppressed() { }

		[Address(RVA = "0x12FEDBC", Offset = "0x12FEDBC", Length = "0x10")]
		[Token(Token = "0x60011CC")]
		public bool get_IsNull() { }

		[Address(RVA = "0x12FF504", Offset = "0x12FF504", Length = "0x18")]
		[Token(Token = "0x60011D1")]
		public Reader get_LogicalCallContext() { }

		[Address(RVA = "0x12FF09C", Offset = "0x12FF09C", Length = "0x18")]
		[Token(Token = "0x60011CF")]
		public SynchronizationContext get_SynchronizationContext() { }

		[Address(RVA = "0x12FF0B4", Offset = "0x12FF0B4", Length = "0x18")]
		[Token(Token = "0x60011D0")]
		public SynchronizationContext get_SynchronizationContextNoFlow() { }

		[Address(RVA = "0x12FEE34", Offset = "0x12FEE34", Length = "0x28")]
		[Token(Token = "0x60011D2")]
		public bool HasSameLocalValues(ExecutionContext other) { }

		[Address(RVA = "0x12FEDCC", Offset = "0x12FEDCC", Length = "0x18")]
		[Token(Token = "0x60011CD")]
		public bool IsDefaultFTContext(bool ignoreSyncCtx) { }

	}

	[Token(Token = "0x400095A")]
	private static readonly ExecutionContext s_dummyDefaultEC; //Field offset: 0x0
	[Token(Token = "0x400095B")]
	internal static readonly ExecutionContext Default; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000953")]
	private SynchronizationContext _syncContext; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000954")]
	private SynchronizationContext _syncContextNoFlow; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000955")]
	private LogicalCallContext _logicalCallContext; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000956")]
	private IllogicalCallContext _illogicalCallContext; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000957")]
	private Flags _flags; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000958")]
	private Dictionary<IAsyncLocal, Object> _localValues; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000959")]
	private List<IAsyncLocal> _localChangeNotifications; //Field offset: 0x40

	[Token(Token = "0x170001A4")]
	internal IllogicalCallContext IllogicalCallContext
	{
		[Address(RVA = "0x12FEA48", Offset = "0x12FEA48", Length = "0x64")]
		[Token(Token = "0x60011B2")]
		internal get { } //Length: 100
		[Address(RVA = "0x12FEAAC", Offset = "0x12FEAAC", Length = "0x8")]
		[Token(Token = "0x60011B3")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170001A1")]
	internal bool isFlowSuppressed
	{
		[Address(RVA = "0x12FE674", Offset = "0x12FE674", Length = "0xC")]
		[Token(Token = "0x60011A9")]
		internal get { } //Length: 12
		[Address(RVA = "0x12FE680", Offset = "0x12FE680", Length = "0x20")]
		[Token(Token = "0x60011AA")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x170001A0")]
	internal bool isNewCapture
	{
		[Address(RVA = "0x12FE650", Offset = "0x12FE650", Length = "0x14")]
		[Token(Token = "0x60011A7")]
		internal get { } //Length: 20
		[Address(RVA = "0x12FE664", Offset = "0x12FE664", Length = "0x10")]
		[Token(Token = "0x60011A8")]
		internal set { } //Length: 16
	}

	[Token(Token = "0x170001A2")]
	internal bool IsPreAllocatedDefault
	{
		[Address(RVA = "0x12FE6A0", Offset = "0x12FE6A0", Length = "0xC")]
		[Token(Token = "0x60011AB")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x170001A3")]
	internal LogicalCallContext LogicalCallContext
	{
		[Address(RVA = "0x12FE9DC", Offset = "0x12FE9DC", Length = "0x64")]
		[Token(Token = "0x60011B0")]
		internal get { } //Length: 100
		[Address(RVA = "0x12FEA40", Offset = "0x12FEA40", Length = "0x8")]
		[Token(Token = "0x60011B1")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170001A5")]
	internal SynchronizationContext SynchronizationContext
	{
		[Address(RVA = "0x12FEAB4", Offset = "0x12FEAB4", Length = "0x8")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x60011B4")]
		internal get { } //Length: 8
		[Address(RVA = "0x12FEABC", Offset = "0x12FEABC", Length = "0x8")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x60011B5")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170001A6")]
	internal SynchronizationContext SynchronizationContextNoFlow
	{
		[Address(RVA = "0x12FEAC4", Offset = "0x12FEAC4", Length = "0x8")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x60011B6")]
		internal get { } //Length: 8
		[Address(RVA = "0x12FEACC", Offset = "0x12FEACC", Length = "0x8")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x60011B7")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x12FF71C", Offset = "0x12FF71C", Length = "0x84")]
	[Token(Token = "0x60011C9")]
	private static ExecutionContext() { }

	[Address(RVA = "0x12FF61C", Offset = "0x12FF61C", Length = "0x100")]
	[Token(Token = "0x60011C7")]
	private ExecutionContext(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12FE6AC", Offset = "0x12FE6AC", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60011AC")]
	internal ExecutionContext() { }

	[Address(RVA = "0x12FE6B4", Offset = "0x12FE6B4", Length = "0x30")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60011AD")]
	internal ExecutionContext(bool isPreAllocatedDefault) { }

	[Address(RVA = "0x12FF334", Offset = "0x12FF334", Length = "0x180")]
	[Token(Token = "0x60011C5")]
	internal static ExecutionContext Capture(ref StackCrawlMark stackMark, CaptureOptions options) { }

	[Address(RVA = "0x12F75E0", Offset = "0x12F75E0", Length = "0x50")]
	[Token(Token = "0x60011C3")]
	public static ExecutionContext Capture() { }

	[Address(RVA = "0x12FF0DC", Offset = "0x12FF0DC", Length = "0x138")]
	[Token(Token = "0x60011C0")]
	public ExecutionContext CreateCopy() { }

	[Address(RVA = "0x12FF214", Offset = "0x12FF214", Length = "0xF0")]
	[Token(Token = "0x60011C1")]
	internal ExecutionContext CreateMutableCopy() { }

	[Address(RVA = "0x12FEAD4", Offset = "0x12FEAD4", Length = "0x4")]
	[Token(Token = "0x60011B8")]
	public override void Dispose() { }

	[Address(RVA = "0x12FEE5C", Offset = "0x12FEE5C", Length = "0x30")]
	[Token(Token = "0x60011BE")]
	private static void EstablishCopyOnWriteScope(Thread currentThread, bool knownNullWindowsIdentity, ref ExecutionContextSwitcher ecsw) { }

	[Address(RVA = "0x12FEFFC", Offset = "0x12FEFFC", Length = "0x84")]
	[Token(Token = "0x60011BD")]
	internal static void EstablishCopyOnWriteScope(ref ExecutionContextSwitcher ecsw) { }

	[Address(RVA = "0x12FF4B4", Offset = "0x12FF4B4", Length = "0x50")]
	[FriendAccessAllowed]
	[Token(Token = "0x60011C4")]
	internal static ExecutionContext FastCapture() { }

	[Address(RVA = "0x12FEA48", Offset = "0x12FEA48", Length = "0x64")]
	[Token(Token = "0x60011B2")]
	internal IllogicalCallContext get_IllogicalCallContext() { }

	[Address(RVA = "0x12FE674", Offset = "0x12FE674", Length = "0xC")]
	[Token(Token = "0x60011A9")]
	internal bool get_isFlowSuppressed() { }

	[Address(RVA = "0x12FE650", Offset = "0x12FE650", Length = "0x14")]
	[Token(Token = "0x60011A7")]
	internal bool get_isNewCapture() { }

	[Address(RVA = "0x12FE6A0", Offset = "0x12FE6A0", Length = "0xC")]
	[Token(Token = "0x60011AB")]
	internal bool get_IsPreAllocatedDefault() { }

	[Address(RVA = "0x12FE9DC", Offset = "0x12FE9DC", Length = "0x64")]
	[Token(Token = "0x60011B0")]
	internal LogicalCallContext get_LogicalCallContext() { }

	[Address(RVA = "0x12FEAB4", Offset = "0x12FEAB4", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60011B4")]
	internal SynchronizationContext get_SynchronizationContext() { }

	[Address(RVA = "0x12FEAC4", Offset = "0x12FEAC4", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60011B6")]
	internal SynchronizationContext get_SynchronizationContextNoFlow() { }

	[Address(RVA = "0x12FF51C", Offset = "0x12FF51C", Length = "0x100")]
	[Token(Token = "0x60011C6")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12FEDE4", Offset = "0x12FEDE4", Length = "0x50")]
	[Token(Token = "0x60011C8")]
	internal bool IsDefaultFTContext(bool ignoreSyncCtx) { }

	[Address(RVA = "0x12FF304", Offset = "0x12FF304", Length = "0x30")]
	[Token(Token = "0x60011C2")]
	public static bool IsFlowSuppressed() { }

	[Address(RVA = "0x12FE0A8", Offset = "0x12FE0A8", Length = "0x5A8")]
	[HandleProcessCorruptedStateExceptions]
	[Token(Token = "0x60011AF")]
	internal static void OnAsyncLocalContextChanged(ExecutionContext previous, ExecutionContext current) { }

	[Address(RVA = "0x12FAF48", Offset = "0x12FAF48", Length = "0xE0")]
	[Token(Token = "0x60011B9")]
	public static void Run(ExecutionContext executionContext, ContextCallback callback, object state) { }

	[Address(RVA = "0x12FEAD8", Offset = "0x12FEAD8", Length = "0x7C")]
	[FriendAccessAllowed]
	[Token(Token = "0x60011BA")]
	internal static void Run(ExecutionContext executionContext, ContextCallback callback, object state, bool preserveSyncCtx) { }

	[Address(RVA = "0x12FEB54", Offset = "0x12FEB54", Length = "0x1F8")]
	[HandleProcessCorruptedStateExceptions]
	[Token(Token = "0x60011BC")]
	internal static void RunInternal(ExecutionContext executionContext, ContextCallback callback, object state, bool preserveSyncCtx) { }

	[Address(RVA = "0x12FED4C", Offset = "0x12FED4C", Length = "0x70")]
	[Token(Token = "0x60011BB")]
	internal static void RunInternal(ExecutionContext executionContext, ContextCallback callback, object state) { }

	[Address(RVA = "0x12FEAAC", Offset = "0x12FEAAC", Length = "0x8")]
	[Token(Token = "0x60011B3")]
	internal void set_IllogicalCallContext(IllogicalCallContext value) { }

	[Address(RVA = "0x12FE680", Offset = "0x12FE680", Length = "0x20")]
	[Token(Token = "0x60011AA")]
	internal void set_isFlowSuppressed(bool value) { }

	[Address(RVA = "0x12FE664", Offset = "0x12FE664", Length = "0x10")]
	[Token(Token = "0x60011A8")]
	internal void set_isNewCapture(bool value) { }

	[Address(RVA = "0x12FEA40", Offset = "0x12FEA40", Length = "0x8")]
	[Token(Token = "0x60011B1")]
	internal void set_LogicalCallContext(LogicalCallContext value) { }

	[Address(RVA = "0x12FEABC", Offset = "0x12FEABC", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60011B5")]
	internal void set_SynchronizationContext(SynchronizationContext value) { }

	[Address(RVA = "0x12FEACC", Offset = "0x12FEACC", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60011B7")]
	internal void set_SynchronizationContextNoFlow(SynchronizationContext value) { }

	[Address(RVA = "0x12FEE8C", Offset = "0x12FEE8C", Length = "0x170")]
	[HandleProcessCorruptedStateExceptions]
	[Token(Token = "0x60011BF")]
	internal static ExecutionContextSwitcher SetExecutionContext(ExecutionContext executionContext, bool preserveSyncCtx) { }

	[Address(RVA = "0x12FE6E4", Offset = "0x12FE6E4", Length = "0x278")]
	[Token(Token = "0x60011AE")]
	internal static void SetLocalValue(IAsyncLocal local, object newValue, bool needChangeNotifications) { }

}

