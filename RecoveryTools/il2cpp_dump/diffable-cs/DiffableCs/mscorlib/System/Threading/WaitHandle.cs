namespace System.Threading;

[ComVisible(True)]
[Token(Token = "0x2000215")]
public abstract class WaitHandle : MarshalByRefObject, IDisposable
{
	[Token(Token = "0x40009A2")]
	public const int WaitTimeout = 258; //Field offset: 0x0
	[Token(Token = "0x40009A3")]
	private const int MAX_WAITHANDLES = 64; //Field offset: 0x0
	[Token(Token = "0x40009A7")]
	private const int WAIT_OBJECT_0 = 0; //Field offset: 0x0
	[Token(Token = "0x40009A8")]
	private const int WAIT_ABANDONED = 128; //Field offset: 0x0
	[Token(Token = "0x40009A9")]
	private const int WAIT_FAILED = 2147483647; //Field offset: 0x0
	[Token(Token = "0x40009AA")]
	private const int ERROR_TOO_MANY_POSTS = 298; //Field offset: 0x0
	[Token(Token = "0x40009AB")]
	private const int ERROR_NOT_OWNED_BY_CALLER = 299; //Field offset: 0x0
	[Token(Token = "0x40009AC")]
	protected static readonly IntPtr InvalidHandle; //Field offset: 0x0
	[Token(Token = "0x40009AD")]
	internal const int MaxWaitHandles = 64; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009A4")]
	private IntPtr waitHandle; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40009A5")]
	internal SafeWaitHandle safeWaitHandle; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40009A6")]
	internal bool hasThreadAffinity; //Field offset: 0x28

	[Obsolete("Use the SafeWaitHandle property instead.")]
	[Token(Token = "0x170001BD")]
	public override IntPtr Handle
	{
		[Address(RVA = "0x1304568", Offset = "0x1304568", Length = "0xE0")]
		[Token(Token = "0x600128A")]
		 set { } //Length: 224
	}

	[Token(Token = "0x170001BE")]
	public SafeWaitHandle SafeWaitHandle
	{
		[Address(RVA = "0x1304648", Offset = "0x1304648", Length = "0xB0")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
		[Token(Token = "0x600128B")]
		 get { } //Length: 176
	}

	[Address(RVA = "0x13055D4", Offset = "0x13055D4", Length = "0x54")]
	[Token(Token = "0x600129C")]
	private static WaitHandle() { }

	[Address(RVA = "0x13044E0", Offset = "0x13044E0", Length = "0x1C")]
	[Token(Token = "0x6001288")]
	protected WaitHandle() { }

	[Address(RVA = "0x13054B0", Offset = "0x13054B0", Length = "0x6C")]
	[Token(Token = "0x6001296")]
	public override void Close() { }

	[Address(RVA = "0x1305564", Offset = "0x1305564", Length = "0x6C")]
	[Token(Token = "0x6001298")]
	public override void Dispose() { }

	[Address(RVA = "0x130551C", Offset = "0x130551C", Length = "0x48")]
	[Token(Token = "0x6001297")]
	protected override void Dispose(bool explicitDisposing) { }

	[Address(RVA = "0x1304648", Offset = "0x1304648", Length = "0xB0")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x600128B")]
	public SafeWaitHandle get_SafeWaitHandle() { }

	[Address(RVA = "0x13044FC", Offset = "0x13044FC", Length = "0x6C")]
	[Token(Token = "0x6001289")]
	private void Init() { }

	[Address(RVA = "0x1304850", Offset = "0x1304850", Length = "0xEC")]
	[Token(Token = "0x6001291")]
	internal static bool InternalWaitOne(SafeHandle waitableSafeHandle, long millisecondsTimeout, bool hasThreadAffinity, bool exitContext) { }

	[Address(RVA = "0x1304568", Offset = "0x1304568", Length = "0xE0")]
	[Token(Token = "0x600128A")]
	public override void set_Handle(IntPtr value) { }

	[Address(RVA = "0x13046F8", Offset = "0x13046F8", Length = "0x34")]
	[Token(Token = "0x600128C")]
	internal void SetHandleInternal(SafeWaitHandle handle) { }

	[Address(RVA = "0x1305338", Offset = "0x1305338", Length = "0x4C")]
	[Token(Token = "0x6001295")]
	private static void ThrowAbandonedMutexException(int location, WaitHandle handle) { }

	[Address(RVA = "0x1304B1C", Offset = "0x1304B1C", Length = "0x38")]
	[Token(Token = "0x6001294")]
	private static void ThrowAbandonedMutexException() { }

	[Address(RVA = "0x13055D0", Offset = "0x13055D0", Length = "0x4")]
	[Token(Token = "0x600129B")]
	internal static int Wait_internal(IntPtr* handles, int numHandles, bool waitAll, int ms) { }

	[Address(RVA = "0x1305384", Offset = "0x1305384", Length = "0x12C")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x6001293")]
	public static int WaitAny(WaitHandle[] waitHandles, TimeSpan timeout, bool exitContext) { }

	[Address(RVA = "0x1304B54", Offset = "0x1304B54", Length = "0x2E4")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x6001292")]
	public static int WaitAny(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext) { }

	[Address(RVA = "0x1304E38", Offset = "0x1304E38", Length = "0x500")]
	[Token(Token = "0x600129A")]
	private static int WaitMultiple(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext, bool WaitAll) { }

	[Address(RVA = "0x1304840", Offset = "0x1304840", Length = "0x10")]
	[Token(Token = "0x600128F")]
	public override bool WaitOne(int millisecondsTimeout) { }

	[Address(RVA = "0x130482C", Offset = "0x130482C", Length = "0x14")]
	[Token(Token = "0x600128E")]
	public override bool WaitOne() { }

	[Address(RVA = "0x130472C", Offset = "0x130472C", Length = "0x80")]
	[Token(Token = "0x600128D")]
	public override bool WaitOne(int millisecondsTimeout, bool exitContext) { }

	[Address(RVA = "0x13047AC", Offset = "0x13047AC", Length = "0x80")]
	[Token(Token = "0x6001290")]
	private bool WaitOne(long timeout, bool exitContext) { }

	[Address(RVA = "0x130493C", Offset = "0x130493C", Length = "0x1E0")]
	[Token(Token = "0x6001299")]
	private static int WaitOneNative(SafeHandle waitableSafeHandle, uint millisecondsTimeout, bool hasThreadAffinity, bool exitContext) { }

}

