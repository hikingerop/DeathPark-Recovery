namespace System.Threading;

[Token(Token = "0x2000204")]
public sealed class Thread : CriticalFinalizerObject
{
	[ThreadStatic]
	[Token(Token = "0x4000975")]
	private static LocalDataStoreHolder s_LocalDataStore; //Field offset: 0x80000000
	[ThreadStatic]
	[Token(Token = "0x4000976")]
	internal static CultureInfo m_CurrentCulture; //Field offset: 0x80000008
	[ThreadStatic]
	[Token(Token = "0x4000977")]
	internal static CultureInfo m_CurrentUICulture; //Field offset: 0x80000010
	[ThreadStatic]
	[Token(Token = "0x400097D")]
	private static Thread current_thread; //Field offset: 0x80000018
	[Token(Token = "0x4000974")]
	private static LocalDataStoreMgr s_LocalDataStoreMgr; //Field offset: 0x0
	[Token(Token = "0x4000978")]
	private static AsyncLocal<CultureInfo> s_asyncLocalCurrentCulture; //Field offset: 0x8
	[Token(Token = "0x4000979")]
	private static AsyncLocal<CultureInfo> s_asyncLocalCurrentUICulture; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400097A")]
	private InternalThread internal_thread; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400097B")]
	private object m_ThreadStartArg; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400097C")]
	private object pending_exception; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400097E")]
	private MulticastDelegate m_Delegate; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400097F")]
	private ExecutionContext m_ExecutionContext; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000980")]
	private bool m_ExecutionContextBelongsToOuterScope; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000981")]
	private IPrincipal principal; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000982")]
	private int principal_version; //Field offset: 0x48

	[Token(Token = "0x170001B3")]
	public static Context CurrentContext
	{
		[Address(RVA = "0x13014A8", Offset = "0x13014A8", Length = "0x8")]
		[Token(Token = "0x6001226")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001B1")]
	public CultureInfo CurrentCulture
	{
		[Address(RVA = "0x130110C", Offset = "0x130110C", Length = "0x2C")]
		[Token(Token = "0x600121F")]
		 get { } //Length: 44
		[Address(RVA = "0x13011E4", Offset = "0x13011E4", Length = "0x1E8")]
		[Token(Token = "0x6001220")]
		 set { } //Length: 488
	}

	[Token(Token = "0x170001B4")]
	public static Thread CurrentThread
	{
		[Address(RVA = "0x12FD90C", Offset = "0x12FD90C", Length = "0x5C")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
		[Token(Token = "0x6001229")]
		 get { } //Length: 92
	}

	[Token(Token = "0x170001B5")]
	internal static int CurrentThreadId
	{
		[Address(RVA = "0x13014CC", Offset = "0x13014CC", Length = "0x24")]
		[Token(Token = "0x600122A")]
		internal get { } //Length: 36
	}

	[Token(Token = "0x170001B0")]
	public CultureInfo CurrentUICulture
	{
		[Address(RVA = "0x1301034", Offset = "0x1301034", Length = "0x2C")]
		[Token(Token = "0x600121D")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170001AF")]
	internal bool ExecutionContextBelongsToCurrentScope
	{
		[Address(RVA = "0x12FF080", Offset = "0x12FF080", Length = "0x10")]
		[Token(Token = "0x6001211")]
		internal get { } //Length: 16
		[Address(RVA = "0x12FF090", Offset = "0x12FF090", Length = "0xC")]
		[Token(Token = "0x6001212")]
		internal set { } //Length: 12
	}

	[Token(Token = "0x170001B2")]
	private InternalThread Internal
	{
		[Address(RVA = "0x1301484", Offset = "0x1301484", Length = "0x24")]
		[Token(Token = "0x6001225")]
		private get { } //Length: 36
	}

	[Token(Token = "0x170001B8")]
	public bool IsBackground
	{
		[Address(RVA = "0x1301530", Offset = "0x1301530", Length = "0x14")]
		[Token(Token = "0x6001230")]
		 get { } //Length: 20
		[Address(RVA = "0x13015B4", Offset = "0x13015B4", Length = "0x5C")]
		[Token(Token = "0x6001231")]
		 set { } //Length: 92
	}

	[Token(Token = "0x170001B6")]
	public bool IsThreadPoolThread
	{
		[Address(RVA = "0x1301500", Offset = "0x1301500", Length = "0x4")]
		[Token(Token = "0x600122E")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170001B7")]
	internal bool IsThreadPoolThreadInternal
	{
		[Address(RVA = "0x1301504", Offset = "0x1301504", Length = "0x2C")]
		[Token(Token = "0x600122F")]
		internal get { } //Length: 44
	}

	[Token(Token = "0x170001BA")]
	public int ManagedThreadId
	{
		[Address(RVA = "0x12FD968", Offset = "0x12FD968", Length = "0x2C")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x6001242")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170001B9")]
	public string Name
	{
		[Address(RVA = "0x130165C", Offset = "0x130165C", Length = "0x24")]
		[Token(Token = "0x6001235")]
		 get { } //Length: 36
		[Address(RVA = "0x1301680", Offset = "0x1301680", Length = "0x34")]
		[Token(Token = "0x6001236")]
		 set { } //Length: 52
	}

	[Address(RVA = "0x1300AB0", Offset = "0x1300AB0", Length = "0x7C")]
	[Token(Token = "0x600120B")]
	public Thread(ThreadStart start) { }

	[Address(RVA = "0x1300C44", Offset = "0x1300C44", Length = "0xE8")]
	[Token(Token = "0x600120C")]
	public Thread(ParameterizedThreadStart start, int maxStackSize) { }

	[Address(RVA = "0x13016B8", Offset = "0x13016B8", Length = "0x28")]
	[Token(Token = "0x6001238")]
	public void Abort() { }

	[Address(RVA = "0x13016B4", Offset = "0x13016B4", Length = "0x4")]
	[Token(Token = "0x6001237")]
	private static void Abort_internal(InternalThread thread, object stateInfo) { }

	[Address(RVA = "0x13009C4", Offset = "0x13009C4", Length = "0xEC")]
	[Token(Token = "0x600120A")]
	private static void AsyncLocalSetCurrentCulture(AsyncLocalValueChangedArgs<CultureInfo> args) { }

	[Address(RVA = "0x12FD000", Offset = "0x12FD000", Length = "0x50")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x6001243")]
	public static void BeginCriticalRegion() { }

	[Address(RVA = "0x1301614", Offset = "0x1301614", Length = "0x4")]
	[Token(Token = "0x600123D")]
	private static void ClrState(InternalThread thread, ThreadState clr) { }

	[Address(RVA = "0x1301480", Offset = "0x1301480", Length = "0x4")]
	[Token(Token = "0x6001224")]
	private void ConstructInternalThread() { }

	[Address(RVA = "0x12FD5EC", Offset = "0x12FD5EC", Length = "0x50")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001244")]
	public static void EndCriticalRegion() { }

	[Address(RVA = "0x13014F8", Offset = "0x13014F8", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x600122D")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x13014A8", Offset = "0x13014A8", Length = "0x8")]
	[Token(Token = "0x6001226")]
	public static Context get_CurrentContext() { }

	[Address(RVA = "0x130110C", Offset = "0x130110C", Length = "0x2C")]
	[Token(Token = "0x600121F")]
	public CultureInfo get_CurrentCulture() { }

	[Address(RVA = "0x12FD90C", Offset = "0x12FD90C", Length = "0x5C")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x6001229")]
	public static Thread get_CurrentThread() { }

	[Address(RVA = "0x13014CC", Offset = "0x13014CC", Length = "0x24")]
	[Token(Token = "0x600122A")]
	internal static int get_CurrentThreadId() { }

	[Address(RVA = "0x1301034", Offset = "0x1301034", Length = "0x2C")]
	[Token(Token = "0x600121D")]
	public CultureInfo get_CurrentUICulture() { }

	[Address(RVA = "0x12FF080", Offset = "0x12FF080", Length = "0x10")]
	[Token(Token = "0x6001211")]
	internal bool get_ExecutionContextBelongsToCurrentScope() { }

	[Address(RVA = "0x1301484", Offset = "0x1301484", Length = "0x24")]
	[Token(Token = "0x6001225")]
	private InternalThread get_Internal() { }

	[Address(RVA = "0x1301530", Offset = "0x1301530", Length = "0x14")]
	[Token(Token = "0x6001230")]
	public bool get_IsBackground() { }

	[Address(RVA = "0x1301500", Offset = "0x1301500", Length = "0x4")]
	[Token(Token = "0x600122E")]
	public bool get_IsThreadPoolThread() { }

	[Address(RVA = "0x1301504", Offset = "0x1301504", Length = "0x2C")]
	[Token(Token = "0x600122F")]
	internal bool get_IsThreadPoolThreadInternal() { }

	[Address(RVA = "0x12FD968", Offset = "0x12FD968", Length = "0x2C")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001242")]
	public int get_ManagedThreadId() { }

	[Address(RVA = "0x130165C", Offset = "0x130165C", Length = "0x24")]
	[Token(Token = "0x6001235")]
	public string get_Name() { }

	[Address(RVA = "0x1301138", Offset = "0x1301138", Length = "0xAC")]
	[Token(Token = "0x6001221")]
	private CultureInfo GetCurrentCultureNoAppX() { }

	[Address(RVA = "0x13014B4", Offset = "0x13014B4", Length = "0x18")]
	[Token(Token = "0x6001228")]
	private static Thread GetCurrentThread() { }

	[Address(RVA = "0x13014B0", Offset = "0x13014B0", Length = "0x4")]
	[Token(Token = "0x6001227")]
	private static void GetCurrentThread_icall(ref Thread thread) { }

	[Address(RVA = "0x1301060", Offset = "0x1301060", Length = "0xAC")]
	[Token(Token = "0x600121E")]
	internal CultureInfo GetCurrentUICultureNoAppX() { }

	[Address(RVA = "0x13014F0", Offset = "0x13014F0", Length = "0x4")]
	[Token(Token = "0x600122B")]
	public static int GetDomainID() { }

	[Address(RVA = "0x12FE090", Offset = "0x12FE090", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001210")]
	internal Reader GetExecutionContextReader() { }

	[Address(RVA = "0x13016EC", Offset = "0x13016EC", Length = "0x4")]
	[ComVisible(False)]
	[Token(Token = "0x6001245")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12FE95C", Offset = "0x12FE95C", Length = "0x80")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x6001213")]
	internal ExecutionContext GetMutableExecutionContext() { }

	[Address(RVA = "0x1301618", Offset = "0x1301618", Length = "0x4")]
	[Token(Token = "0x6001232")]
	private static string GetName_internal(InternalThread thread) { }

	[Address(RVA = "0x1300F4C", Offset = "0x1300F4C", Length = "0xAC")]
	[Token(Token = "0x6001240")]
	private static int GetProcessDefaultStackSize(int maxStackSize) { }

	[Address(RVA = "0x13016E4", Offset = "0x13016E4", Length = "0x4")]
	[Token(Token = "0x600123E")]
	private static ThreadState GetState(InternalThread thread) { }

	[Address(RVA = "0x1300F3C", Offset = "0x1300F3C", Length = "0x4")]
	[Token(Token = "0x6001216")]
	public void Interrupt() { }

	[Address(RVA = "0x1300F40", Offset = "0x1300F40", Length = "0x4")]
	[Token(Token = "0x6001217")]
	private void InterruptInternal() { }

	[Address(RVA = "0x130147C", Offset = "0x130147C", Length = "0x4")]
	[Token(Token = "0x6001223")]
	public static void MemoryBarrier() { }

	[Address(RVA = "0x13013CC", Offset = "0x13013CC", Length = "0xB0")]
	[Token(Token = "0x6001222")]
	private static void nativeInitCultureAccessors() { }

	[Address(RVA = "0x13011E4", Offset = "0x13011E4", Length = "0x1E8")]
	[Token(Token = "0x6001220")]
	public void set_CurrentCulture(CultureInfo value) { }

	[Address(RVA = "0x12FF090", Offset = "0x12FF090", Length = "0xC")]
	[Token(Token = "0x6001212")]
	internal void set_ExecutionContextBelongsToCurrentScope(bool value) { }

	[Address(RVA = "0x13015B4", Offset = "0x13015B4", Length = "0x5C")]
	[Token(Token = "0x6001231")]
	public void set_IsBackground(bool value) { }

	[Address(RVA = "0x1301680", Offset = "0x1301680", Length = "0x34")]
	[Token(Token = "0x6001236")]
	public void set_Name(string value) { }

	[Address(RVA = "0x12FE098", Offset = "0x12FE098", Length = "0x10")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001215")]
	internal void SetExecutionContext(Reader value, bool belongsToCurrentScope) { }

	[Address(RVA = "0x12FF0CC", Offset = "0x12FF0CC", Length = "0x10")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001214")]
	internal void SetExecutionContext(ExecutionContext value, bool belongsToCurrentScope) { }

	[Address(RVA = "0x130161C", Offset = "0x130161C", Length = "0x4")]
	[Token(Token = "0x6001233")]
	private static void SetName_icall(InternalThread thread, Char* name, int nameLength) { }

	[Address(RVA = "0x1301620", Offset = "0x1301620", Length = "0x3C")]
	[Token(Token = "0x6001234")]
	private static void SetName_internal(InternalThread thread, string name) { }

	[Address(RVA = "0x1300FF8", Offset = "0x1300FF8", Length = "0x3C")]
	[Token(Token = "0x6001241")]
	private void SetStart(MulticastDelegate start, int maxStackSize) { }

	[Address(RVA = "0x1300B2C", Offset = "0x1300B2C", Length = "0x118")]
	[Token(Token = "0x600121C")]
	private void SetStartHelper(Delegate start, int maxStackSize) { }

	[Address(RVA = "0x1301610", Offset = "0x1301610", Length = "0x4")]
	[Token(Token = "0x600123C")]
	private static void SetState(InternalThread thread, ThreadState set) { }

	[Address(RVA = "0x12FD890", Offset = "0x12FD890", Length = "0x78")]
	[Token(Token = "0x6001219")]
	public static void Sleep(int millisecondsTimeout) { }

	[Address(RVA = "0x1300F44", Offset = "0x1300F44", Length = "0x4")]
	[Token(Token = "0x6001218")]
	private static void SleepInternal(int millisecondsTimeout) { }

	[Address(RVA = "0x12FD868", Offset = "0x12FD868", Length = "0x28")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x600123A")]
	public static void SpinWait(int iterations) { }

	[Address(RVA = "0x13016E0", Offset = "0x13016E0", Length = "0x4")]
	[Token(Token = "0x6001239")]
	private static void SpinWait_nop() { }

	[Address(RVA = "0x1300D48", Offset = "0x1300D48", Length = "0xBC")]
	[Token(Token = "0x600120F")]
	private void Start(ref StackCrawlMark stackMark) { }

	[Address(RVA = "0x1300E04", Offset = "0x1300E04", Length = "0xD0")]
	[Token(Token = "0x600120E")]
	public void Start(object parameter) { }

	[Address(RVA = "0x1300D2C", Offset = "0x1300D2C", Length = "0x1C")]
	[Token(Token = "0x600120D")]
	public void Start() { }

	[Address(RVA = "0x1300ED4", Offset = "0x1300ED4", Length = "0x68")]
	[Token(Token = "0x600123B")]
	private void StartInternal(object principal, ref StackCrawlMark stackMark) { }

	[Address(RVA = "0x13016E8", Offset = "0x13016E8", Length = "0x4")]
	[Token(Token = "0x600123F")]
	private static int SystemMaxStackStize() { }

	[Address(RVA = "0x13014F4", Offset = "0x13014F4", Length = "0x4")]
	[Token(Token = "0x600122C")]
	private bool Thread_internal(MulticastDelegate start) { }

	[Address(RVA = "0x1301544", Offset = "0x1301544", Length = "0x70")]
	[Token(Token = "0x6001246")]
	private ThreadState ValidateThreadState() { }

	[Address(RVA = "0x12FD908", Offset = "0x12FD908", Length = "0x4")]
	[Token(Token = "0x600121B")]
	public static bool Yield() { }

	[Address(RVA = "0x1300F48", Offset = "0x1300F48", Length = "0x4")]
	[Token(Token = "0x600121A")]
	private static bool YieldInternal() { }

}

