namespace UnityEngine;

[AsyncMethodBuilder(typeof(AwaitableAsyncMethodBuilder))]
[NativeHeader("Runtime/Mono/DelayedCallAwaitable.h")]
[NativeHeader("Runtime/Mono/Awaitable.h")]
[NativeHeader("Runtime/Mono/AsyncOperationAwaitable.h")]
[Token(Token = "0x200015E")]
public class Awaitable : IEnumerator
{
	[CompilerGenerated]
	[Token(Token = "0x2000165")]
	private sealed class <>c
	{
		[Token(Token = "0x40005B4")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40005B5")]
		public static Func<Awaitable> <>9__76_1; //Field offset: 0x8

		[Address(RVA = "0x1A2E358", Offset = "0x1A2E358", Length = "0x5C")]
		[Token(Token = "0x60009E2")]
		private static <>c() { }

		[Address(RVA = "0x1A2E3B4", Offset = "0x1A2E3B4", Length = "0x8")]
		[Token(Token = "0x60009E3")]
		public <>c() { }

		[Address(RVA = "0x1A2E3BC", Offset = "0x1A2E3BC", Length = "0x134")]
		[Token(Token = "0x60009E4")]
		internal ObjectPool<Awaitable> <.cctor>b__76_0() { }

		[Address(RVA = "0x1A2E4F0", Offset = "0x1A2E4F0", Length = "0x58")]
		[Token(Token = "0x60009E5")]
		internal Awaitable <.cctor>b__76_1() { }

	}

	[Token(Token = "0x2000162")]
	private struct AwaitableAndFrameIndex
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005AD")]
		private readonly Awaitable <Awaitable>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005AE")]
		private readonly int <FrameIndex>k__BackingField; //Field offset: 0x8

		[Token(Token = "0x170001A8")]
		public Awaitable Awaitable
		{
			[Address(RVA = "0x1A2E2DC", Offset = "0x1A2E2DC", Length = "0x8")]
			[CompilerGenerated]
			[IsReadOnly]
			[Token(Token = "0x60009D8")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170001A9")]
		public int FrameIndex
		{
			[Address(RVA = "0x1A2E2E4", Offset = "0x1A2E2E4", Length = "0x8")]
			[CompilerGenerated]
			[IsReadOnly]
			[Token(Token = "0x60009D9")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1A2E2DC", Offset = "0x1A2E2DC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60009D8")]
		public Awaitable get_Awaitable() { }

		[Address(RVA = "0x1A2E2E4", Offset = "0x1A2E2E4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60009D9")]
		public int get_FrameIndex() { }

	}

	[ExcludeFromDocs]
	[Token(Token = "0x2000160")]
	internal struct AwaitableAsyncMethodBuilder
	{
		[Token(Token = "0x2000161")]
		private interface IStateMachineBox : IDisposable
		{

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005AB")]
		private IStateMachineBox _stateMachineBox; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005AC")]
		private Awaitable _resultingCoroutine; //Field offset: 0x8

	}

	[IsReadOnly]
	[Token(Token = "0x2000164")]
	private struct AwaitableHandle
	{
		[Token(Token = "0x40005B2")]
		public static AwaitableHandle ManagedHandle; //Field offset: 0x0
		[Token(Token = "0x40005B3")]
		public static AwaitableHandle NullHandle; //Field offset: 0x8
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005B1")]
		private readonly IntPtr _handle; //Field offset: 0x0

		[Token(Token = "0x170001AB")]
		public bool IsManaged
		{
			[Address(RVA = "0x1A2DA24", Offset = "0x1A2DA24", Length = "0x68")]
			[Token(Token = "0x60009DE")]
			 get { } //Length: 104
		}

		[Token(Token = "0x170001AA")]
		public bool IsNull
		{
			[Address(RVA = "0x1A2DA8C", Offset = "0x1A2DA8C", Length = "0x10")]
			[Token(Token = "0x60009DD")]
			 get { } //Length: 16
		}

		[Address(RVA = "0x1A2E2F8", Offset = "0x1A2E2F8", Length = "0x60")]
		[Token(Token = "0x60009E1")]
		private static AwaitableHandle() { }

		[Address(RVA = "0x1A2E2EC", Offset = "0x1A2E2EC", Length = "0x8")]
		[Token(Token = "0x60009DF")]
		public AwaitableHandle(IntPtr handle) { }

		[Address(RVA = "0x1A2DA24", Offset = "0x1A2DA24", Length = "0x68")]
		[Token(Token = "0x60009DE")]
		public bool get_IsManaged() { }

		[Address(RVA = "0x1A2DA8C", Offset = "0x1A2DA8C", Length = "0x10")]
		[Token(Token = "0x60009DD")]
		public bool get_IsNull() { }

		[Address(RVA = "0x1A2E2F4", Offset = "0x1A2E2F4", Length = "0x4")]
		[Token(Token = "0x60009E0")]
		public static IntPtr op_Implicit(AwaitableHandle handle) { }

	}

	[Token(Token = "0x200015F")]
	public enum AwaiterCompletionThreadAffinity
	{
		None = 0,
		MainThread = 1,
		BackgroundThread = 2,
	}

	[Token(Token = "0x2000163")]
	private class DoubleBufferedAwaitableList
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005AF")]
		private List<AwaitableAndFrameIndex> _awaitables; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005B0")]
		private List<AwaitableAndFrameIndex> _scratch; //Field offset: 0x18

		[Address(RVA = "0x1A2E248", Offset = "0x1A2E248", Length = "0x94")]
		[Token(Token = "0x60009DC")]
		public DoubleBufferedAwaitableList() { }

		[Address(RVA = "0x1A2CCEC", Offset = "0x1A2CCEC", Length = "0x9C")]
		[Token(Token = "0x60009DB")]
		public void Clear() { }

		[Address(RVA = "0x1A2CDE8", Offset = "0x1A2CDE8", Length = "0x30C")]
		[Token(Token = "0x60009DA")]
		public void SwapAndComplete() { }

	}

	[Token(Token = "0x4000598")]
	private static bool _nextFrameAndEndOfFrameWiredUp; //Field offset: 0x0
	[Token(Token = "0x4000599")]
	private static CancellationTokenRegistration _nextFrameAndEndOfFrameWiredUpCTRegistration; //Field offset: 0x8
	[Token(Token = "0x400059A")]
	private static readonly DoubleBufferedAwaitableList _nextFrameAwaitables; //Field offset: 0x20
	[Token(Token = "0x400059B")]
	private static readonly DoubleBufferedAwaitableList _endOfFrameAwaitables; //Field offset: 0x28
	[Token(Token = "0x400059C")]
	private static SynchronizationContext _synchronizationContext; //Field offset: 0x30
	[Token(Token = "0x400059D")]
	private static int _mainThreadId; //Field offset: 0x38
	[Token(Token = "0x400059F")]
	private static readonly ThreadLocal<ObjectPool`1<Awaitable>> _pool; //Field offset: 0x40
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400059E")]
	private SpinLock _spinLock; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005A0")]
	private AwaitableHandle _handle; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005A1")]
	private ExceptionDispatchInfo _exceptionToRethrow; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005A2")]
	private bool _managedAwaitableDone; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40005A3")]
	private AwaiterCompletionThreadAffinity _completionThreadAffinity; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005A4")]
	private Action _continuation; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005A5")]
	private Nullable<CancellationTokenRegistration> _cancelTokenRegistration; //Field offset: 0x38
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40005A6")]
	private DoubleBufferedAwaitableList _managedCompletionQueue; //Field offset: 0x58

	[Token(Token = "0x170001A5")]
	public bool IsCompleted
	{
		[Address(RVA = "0x1A2DC30", Offset = "0x1A2DC30", Length = "0x128")]
		[Token(Token = "0x60009D1")]
		 get { } //Length: 296
	}

	[Token(Token = "0x170001A4")]
	private bool IsCompletedNoLock
	{
		[Address(RVA = "0x1A2DA9C", Offset = "0x1A2DA9C", Length = "0x194")]
		[Token(Token = "0x60009D0")]
		private get { } //Length: 404
	}

	[Token(Token = "0x170001A6")]
	internal bool IsDettachedOrCompleted
	{
		[Address(RVA = "0x1A2DD58", Offset = "0x1A2DD58", Length = "0x298")]
		[Token(Token = "0x60009D2")]
		internal get { } //Length: 664
	}

	[Token(Token = "0x170001A7")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0x1A2E0CC", Offset = "0x1A2E0CC", Length = "0x8")]
		[Token(Token = "0x60009D6")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x1A2E0D4", Offset = "0x1A2E0D4", Length = "0x174")]
	[Token(Token = "0x60009D7")]
	private static Awaitable() { }

	[Address(RVA = "0x1A2D1C0", Offset = "0x1A2D1C0", Length = "0xC")]
	[Token(Token = "0x60009CA")]
	private Awaitable() { }

	[Address(RVA = "0x1A2DFF0", Offset = "0x1A2DFF0", Length = "0xA4")]
	[Token(Token = "0x60009D3")]
	private AwaitableHandle CheckPointerValidity() { }

	[Address(RVA = "0x1A2D418", Offset = "0x1A2D418", Length = "0x6C")]
	[Token(Token = "0x60009CD")]
	private static void DoRunContinuationOnSynchonizationContext(object continuation) { }

	[Address(RVA = "0x1A2DC30", Offset = "0x1A2DC30", Length = "0x128")]
	[Token(Token = "0x60009D1")]
	public bool get_IsCompleted() { }

	[Address(RVA = "0x1A2DA9C", Offset = "0x1A2DA9C", Length = "0x194")]
	[Token(Token = "0x60009D0")]
	private bool get_IsCompletedNoLock() { }

	[Address(RVA = "0x1A2DD58", Offset = "0x1A2DD58", Length = "0x298")]
	[Token(Token = "0x60009D2")]
	internal bool get_IsDettachedOrCompleted() { }

	[Address(RVA = "0x1A2CC38", Offset = "0x1A2CC38", Length = "0x3C")]
	[FreeFunction("Scripting::Awaitables::IsCompleted", IsThreadSafe = True)]
	[Token(Token = "0x60009C5")]
	private static int IsNativeAwaitableCompleted(IntPtr nativeAwaitable) { }

	[Address(RVA = "0x1A2D1CC", Offset = "0x1A2D1CC", Length = "0xE8")]
	[Token(Token = "0x60009CB")]
	private static bool MatchCompletionThreadAffinity(AwaiterCompletionThreadAffinity awaiterCompletionThreadAffinity) { }

	[Address(RVA = "0x1A2CC74", Offset = "0x1A2CC74", Length = "0x78")]
	[RequiredByNativeCode]
	[Token(Token = "0x60009C6")]
	private static void OnDelayedCallManagerCleared() { }

	[Address(RVA = "0x1A2D0F4", Offset = "0x1A2D0F4", Length = "0x60")]
	[RequiredByNativeCode]
	[Token(Token = "0x60009C8")]
	private static void OnEndOfFrame() { }

	[Address(RVA = "0x1A2CD88", Offset = "0x1A2CD88", Length = "0x60")]
	[RequiredByNativeCode]
	[Token(Token = "0x60009C7")]
	private static void OnUpdate() { }

	[Address(RVA = "0x1A2D5D0", Offset = "0x1A2D5D0", Length = "0x454")]
	[Token(Token = "0x60009CF")]
	internal void PropagateExceptionAndRelease() { }

	[Address(RVA = "0x1A2D484", Offset = "0x1A2D484", Length = "0x14C")]
	[Token(Token = "0x60009CE")]
	internal void RaiseManagedCompletion() { }

	[Address(RVA = "0x1A2CBFC", Offset = "0x1A2CBFC", Length = "0x3C")]
	[FreeFunction("Scripting::Awaitables::Release", IsThreadSafe = True)]
	[Token(Token = "0x60009C4")]
	private static void ReleaseNativeAwaitable(IntPtr nativeAwaitable) { }

	[Address(RVA = "0x1A2CAC8", Offset = "0x1A2CAC8", Length = "0x134")]
	[RequiredByNativeCode(GenerateProxy = True)]
	[Token(Token = "0x60009C3")]
	private void RunContinuation() { }

	[Address(RVA = "0x1A2D2B4", Offset = "0x1A2D2B4", Length = "0x164")]
	[Token(Token = "0x60009CC")]
	private void RunOrScheduleContinuation(AwaiterCompletionThreadAffinity awaiterCompletionThreadAffinity, Action continuation) { }

	[Address(RVA = "0x1A2C994", Offset = "0x1A2C994", Length = "0x134")]
	[RequiredByNativeCode(GenerateProxy = True)]
	[Token(Token = "0x60009C2")]
	private void SetExceptionFromNative(Exception ex) { }

	[Address(RVA = "0x1A2D154", Offset = "0x1A2D154", Length = "0x6C")]
	[Token(Token = "0x60009C9")]
	internal static void SetSynchronizationContext(UnitySynchronizationContext synchronizationContext) { }

	[Address(RVA = "0x1A2E0CC", Offset = "0x1A2E0CC", Length = "0x8")]
	[Token(Token = "0x60009D6")]
	private override object System.Collections.IEnumerator.get_Current() { }

	[Address(RVA = "0x1A2E094", Offset = "0x1A2E094", Length = "0x34")]
	[Token(Token = "0x60009D4")]
	private override bool System.Collections.IEnumerator.MoveNext() { }

	[Address(RVA = "0x1A2E0C8", Offset = "0x1A2E0C8", Length = "0x4")]
	[Token(Token = "0x60009D5")]
	private override void System.Collections.IEnumerator.Reset() { }

}

