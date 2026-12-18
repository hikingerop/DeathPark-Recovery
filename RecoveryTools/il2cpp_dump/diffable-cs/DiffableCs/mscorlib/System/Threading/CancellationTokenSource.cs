namespace System.Threading;

[Token(Token = "0x20001DD")]
public class CancellationTokenSource : IDisposable
{
	[Token(Token = "0x20001DE")]
	private sealed class Linked1CancellationTokenSource : CancellationTokenSource
	{
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400090F")]
		private readonly CancellationTokenRegistration _reg1; //Field offset: 0x40

		[Address(RVA = "0x12FA7C4", Offset = "0x12FA7C4", Length = "0xFC")]
		[Token(Token = "0x6001147")]
		internal Linked1CancellationTokenSource(CancellationToken token1) { }

		[Address(RVA = "0x12FAC2C", Offset = "0x12FAC2C", Length = "0x34")]
		[Token(Token = "0x6001148")]
		protected virtual void Dispose(bool disposing) { }

	}

	[Token(Token = "0x20001DF")]
	private sealed class Linked2CancellationTokenSource : CancellationTokenSource
	{
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000910")]
		private readonly CancellationTokenRegistration _reg1; //Field offset: 0x40
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000911")]
		private readonly CancellationTokenRegistration _reg2; //Field offset: 0x58

		[Address(RVA = "0x12FA8C0", Offset = "0x12FA8C0", Length = "0x12C")]
		[Token(Token = "0x6001149")]
		internal Linked2CancellationTokenSource(CancellationToken token1, CancellationToken token2) { }

		[Address(RVA = "0x12FAC60", Offset = "0x12FAC60", Length = "0x3C")]
		[Token(Token = "0x600114A")]
		protected virtual void Dispose(bool disposing) { }

	}

	[Token(Token = "0x20001E0")]
	private sealed class LinkedNCancellationTokenSource : CancellationTokenSource
	{
		[CompilerGenerated]
		[Token(Token = "0x20001E1")]
		private sealed class <>c
		{
			[Token(Token = "0x4000913")]
			public static readonly <>c <>9; //Field offset: 0x0

			[Address(RVA = "0x12FAD60", Offset = "0x12FAD60", Length = "0x5C")]
			[Token(Token = "0x600114C")]
			private static <>c() { }

			[Address(RVA = "0x12FADBC", Offset = "0x12FADBC", Length = "0x8")]
			[Token(Token = "0x600114D")]
			public <>c() { }

			[Address(RVA = "0x12FADC4", Offset = "0x12FADC4", Length = "0x84")]
			[Token(Token = "0x600114E")]
			internal void <.cctor>b__4_0(object s) { }

		}

		[Token(Token = "0x4000912")]
		internal static readonly Action<Object> s_linkedTokenCancelDelegate; //Field offset: 0x0

		[Address(RVA = "0x12FAC9C", Offset = "0x12FAC9C", Length = "0xC4")]
		[Token(Token = "0x600114B")]
		private static LinkedNCancellationTokenSource() { }

	}

	[Token(Token = "0x4000904")]
	internal static readonly CancellationTokenSource s_canceledSource; //Field offset: 0x0
	[Token(Token = "0x4000905")]
	internal static readonly CancellationTokenSource s_neverCanceledSource; //Field offset: 0x8
	[Token(Token = "0x4000906")]
	private static readonly int s_nLists; //Field offset: 0x10
	[Token(Token = "0x400090E")]
	private static readonly TimerCallback s_timerCallback; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000907")]
	private ManualResetEvent _kernelEvent; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000908")]
	private SparselyPopulatedArray<CancellationCallbackInfo>[] _registeredCallbacksLists; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000909")]
	private int _state; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400090A")]
	private int _threadIDExecutingCallbacks; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400090B")]
	private bool _disposed; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400090C")]
	private CancellationCallbackInfo _executingCallback; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400090D")]
	private Timer _timer; //Field offset: 0x38

	[Token(Token = "0x17000195")]
	internal CancellationCallbackInfo ExecutingCallback
	{
		[Address(RVA = "0x12F9988", Offset = "0x12F9988", Length = "0x18")]
		[Token(Token = "0x6001134")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000191")]
	internal bool IsCancellationCompleted
	{
		[Address(RVA = "0x12F968C", Offset = "0x12F968C", Length = "0x1C")]
		[Token(Token = "0x600112F")]
		internal get { } //Length: 28
	}

	[Token(Token = "0x17000190")]
	public bool IsCancellationRequested
	{
		[Address(RVA = "0x12F7228", Offset = "0x12F7228", Length = "0x1C")]
		[Token(Token = "0x600112E")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000192")]
	internal bool IsDisposed
	{
		[Address(RVA = "0x12F98E8", Offset = "0x12F98E8", Length = "0x8")]
		[Token(Token = "0x6001130")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000193")]
	internal int ThreadIDExecutingCallbacks
	{
		[Address(RVA = "0x12F96A8", Offset = "0x12F96A8", Length = "0x18")]
		[Token(Token = "0x6001131")]
		internal get { } //Length: 24
		[Address(RVA = "0x12F98F0", Offset = "0x12F98F0", Length = "0x24")]
		[Token(Token = "0x6001132")]
		internal set { } //Length: 36
	}

	[Token(Token = "0x17000194")]
	public CancellationToken Token
	{
		[Address(RVA = "0x12F9914", Offset = "0x12F9914", Length = "0x18")]
		[Token(Token = "0x6001133")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x12FAAB8", Offset = "0x12FAAB8", Length = "0x174")]
	[Token(Token = "0x6001146")]
	private static CancellationTokenSource() { }

	[Address(RVA = "0x12F99A0", Offset = "0x12F99A0", Length = "0x34")]
	[Token(Token = "0x6001135")]
	public CancellationTokenSource() { }

	[Address(RVA = "0x12F99D4", Offset = "0x12F99D4", Length = "0x1C")]
	[Token(Token = "0x6001136")]
	public void Cancel() { }

	[Address(RVA = "0x12F99F0", Offset = "0x12F99F0", Length = "0x28")]
	[Token(Token = "0x6001137")]
	public void Cancel(bool throwOnFirstException) { }

	[Address(RVA = "0x12F9AC8", Offset = "0x12F9AC8", Length = "0x1E8")]
	[Token(Token = "0x6001138")]
	public void CancelAfter(int millisecondsDelay) { }

	[Address(RVA = "0x12FA488", Offset = "0x12FA488", Length = "0xBC")]
	[Token(Token = "0x6001142")]
	private void CancellationCallbackCoreWork(CancellationCallbackCoreWorkArguments args) { }

	[Address(RVA = "0x12FA544", Offset = "0x12FA544", Length = "0x7C")]
	[Token(Token = "0x6001141")]
	private void CancellationCallbackCoreWork_OnSyncContext(object obj) { }

	[Address(RVA = "0x12FA9EC", Offset = "0x12FA9EC", Length = "0xCC")]
	[Token(Token = "0x6001144")]
	internal static CancellationTokenSource CreateLinkedTokenSource(CancellationToken token) { }

	[Address(RVA = "0x12FA6B4", Offset = "0x12FA6B4", Length = "0x110")]
	[Token(Token = "0x6001143")]
	public static CancellationTokenSource CreateLinkedTokenSource(CancellationToken token1, CancellationToken token2) { }

	[Address(RVA = "0x12F9E34", Offset = "0x12F9E34", Length = "0x90")]
	[Token(Token = "0x600113B")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x12F9DC8", Offset = "0x12F9DC8", Length = "0x6C")]
	[Token(Token = "0x600113A")]
	public override void Dispose() { }

	[Address(RVA = "0x12F9FA4", Offset = "0x12F9FA4", Length = "0x4D8")]
	[Token(Token = "0x6001140")]
	private void ExecuteCallbackHandlers(bool throwOnFirstException) { }

	[Address(RVA = "0x12F9988", Offset = "0x12F9988", Length = "0x18")]
	[Token(Token = "0x6001134")]
	internal CancellationCallbackInfo get_ExecutingCallback() { }

	[Address(RVA = "0x12F968C", Offset = "0x12F968C", Length = "0x1C")]
	[Token(Token = "0x600112F")]
	internal bool get_IsCancellationCompleted() { }

	[Address(RVA = "0x12F7228", Offset = "0x12F7228", Length = "0x1C")]
	[Token(Token = "0x600112E")]
	public bool get_IsCancellationRequested() { }

	[Address(RVA = "0x12F98E8", Offset = "0x12F98E8", Length = "0x8")]
	[Token(Token = "0x6001130")]
	internal bool get_IsDisposed() { }

	[Address(RVA = "0x12F96A8", Offset = "0x12F96A8", Length = "0x18")]
	[Token(Token = "0x6001131")]
	internal int get_ThreadIDExecutingCallbacks() { }

	[Address(RVA = "0x12F9914", Offset = "0x12F9914", Length = "0x18")]
	[Token(Token = "0x6001133")]
	public CancellationToken get_Token() { }

	[Address(RVA = "0x12F7630", Offset = "0x12F7630", Length = "0x2C4")]
	[Token(Token = "0x600113E")]
	internal CancellationTokenRegistration InternalRegister(Action<Object> callback, object stateForCallback, SynchronizationContext targetSyncContext, ExecutionContext executionContext) { }

	[Address(RVA = "0x12F9A18", Offset = "0x12F9A18", Length = "0xB0")]
	[Token(Token = "0x600113F")]
	private void NotifyCancellation(bool throwOnFirstException) { }

	[Address(RVA = "0x12F98F0", Offset = "0x12F98F0", Length = "0x24")]
	[Token(Token = "0x6001132")]
	internal void set_ThreadIDExecutingCallbacks(int value) { }

	[Address(RVA = "0x12F992C", Offset = "0x12F992C", Length = "0x5C")]
	[Token(Token = "0x600113C")]
	internal void ThrowIfDisposed() { }

	[Address(RVA = "0x12F9EC4", Offset = "0x12F9EC4", Length = "0x50")]
	[Token(Token = "0x600113D")]
	private static void ThrowObjectDisposedException() { }

	[Address(RVA = "0x12F9CB0", Offset = "0x12F9CB0", Length = "0x118")]
	[Token(Token = "0x6001139")]
	private static void TimerCallbackLogic(object obj) { }

	[Address(RVA = "0x12F96C0", Offset = "0x12F96C0", Length = "0x88")]
	[Token(Token = "0x6001145")]
	internal void WaitForCallbackToComplete(CancellationCallbackInfo callbackInfo) { }

}

