namespace System.Threading;

[DebuggerDisplay("Set = {IsSet}")]
[Token(Token = "0x20001D7")]
public class ManualResetEventSlim : IDisposable
{
	[Token(Token = "0x40008F7")]
	private static Action<Object> s_cancellationTokenCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008F4")]
	private object m_lock; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008F5")]
	private ManualResetEvent m_eventObj; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008F6")]
	private int m_combinedState; //Field offset: 0x20

	[Token(Token = "0x1700018A")]
	public private bool IsSet
	{
		[Address(RVA = "0x12F7F80", Offset = "0x12F7F80", Length = "0x5C")]
		[Token(Token = "0x6001108")]
		 get { } //Length: 92
		[Address(RVA = "0x12F7FE4", Offset = "0x12F7FE4", Length = "0x20")]
		[Token(Token = "0x6001109")]
		private set { } //Length: 32
	}

	[Token(Token = "0x1700018B")]
	public private int SpinCount
	{
		[Address(RVA = "0x12F80D4", Offset = "0x12F80D4", Length = "0x5C")]
		[Token(Token = "0x600110A")]
		 get { } //Length: 92
		[Address(RVA = "0x12F813C", Offset = "0x12F813C", Length = "0x34")]
		[Token(Token = "0x600110B")]
		private set { } //Length: 52
	}

	[Token(Token = "0x1700018C")]
	private int Waiters
	{
		[Address(RVA = "0x12F8170", Offset = "0x12F8170", Length = "0x5C")]
		[Token(Token = "0x600110C")]
		private get { } //Length: 92
		[Address(RVA = "0x12F81CC", Offset = "0x12F81CC", Length = "0x8C")]
		[Token(Token = "0x600110D")]
		private set { } //Length: 140
	}

	[Token(Token = "0x17000189")]
	public WaitHandle WaitHandle
	{
		[Address(RVA = "0x12F7D54", Offset = "0x12F7D54", Length = "0x3C")]
		[Token(Token = "0x6001107")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x12F90EC", Offset = "0x12F90EC", Length = "0x94")]
	[Token(Token = "0x600111D")]
	private static ManualResetEventSlim() { }

	[Address(RVA = "0x12F8258", Offset = "0x12F8258", Length = "0x7C")]
	[Token(Token = "0x600110E")]
	public ManualResetEventSlim(bool initialState) { }

	[Address(RVA = "0x12F8384", Offset = "0x12F8384", Length = "0x118")]
	[Token(Token = "0x600110F")]
	public ManualResetEventSlim(bool initialState, int spinCount) { }

	[Address(RVA = "0x12F8F68", Offset = "0x12F8F68", Length = "0x12C")]
	[Token(Token = "0x6001119")]
	private static void CancellationTokenCallback(object obj) { }

	[Address(RVA = "0x12F8E68", Offset = "0x12F8E68", Length = "0x100")]
	[Token(Token = "0x6001117")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x12F8DFC", Offset = "0x12F8DFC", Length = "0x6C")]
	[Token(Token = "0x6001116")]
	public override void Dispose() { }

	[Address(RVA = "0x12F849C", Offset = "0x12F849C", Length = "0x80")]
	[Token(Token = "0x6001111")]
	private void EnsureLockObjectCreated() { }

	[Address(RVA = "0x12F7FDC", Offset = "0x12F7FDC", Length = "0x8")]
	[Token(Token = "0x600111C")]
	private static int ExtractStatePortion(int state, int mask) { }

	[Address(RVA = "0x12F8130", Offset = "0x12F8130", Length = "0xC")]
	[Token(Token = "0x600111B")]
	private static int ExtractStatePortionAndShiftRight(int state, int mask, int rightBitShiftCount) { }

	[Address(RVA = "0x12F7F80", Offset = "0x12F7F80", Length = "0x5C")]
	[Token(Token = "0x6001108")]
	public bool get_IsSet() { }

	[Address(RVA = "0x12F80D4", Offset = "0x12F80D4", Length = "0x5C")]
	[Token(Token = "0x600110A")]
	public int get_SpinCount() { }

	[Address(RVA = "0x12F8170", Offset = "0x12F8170", Length = "0x5C")]
	[Token(Token = "0x600110C")]
	private int get_Waiters() { }

	[Address(RVA = "0x12F7D54", Offset = "0x12F7D54", Length = "0x3C")]
	[Token(Token = "0x6001107")]
	public WaitHandle get_WaitHandle() { }

	[Address(RVA = "0x12F82D4", Offset = "0x12F82D4", Length = "0xB0")]
	[Token(Token = "0x6001110")]
	private void Initialize(bool initialState, int spinCount) { }

	[Address(RVA = "0x12F7DF0", Offset = "0x12F7DF0", Length = "0x190")]
	[Token(Token = "0x6001112")]
	private bool LazyInitializeEvent() { }

	[Address(RVA = "0x12F859C", Offset = "0x12F859C", Length = "0x1BC")]
	[Token(Token = "0x6001114")]
	private void Set(bool duringCancellation) { }

	[Address(RVA = "0x12F8594", Offset = "0x12F8594", Length = "0x8")]
	[Token(Token = "0x6001113")]
	public void Set() { }

	[Address(RVA = "0x12F7FE4", Offset = "0x12F7FE4", Length = "0x20")]
	[Token(Token = "0x6001109")]
	private void set_IsSet(bool value) { }

	[Address(RVA = "0x12F813C", Offset = "0x12F813C", Length = "0x34")]
	[Token(Token = "0x600110B")]
	private void set_SpinCount(int value) { }

	[Address(RVA = "0x12F81CC", Offset = "0x12F81CC", Length = "0x8C")]
	[Token(Token = "0x600110D")]
	private void set_Waiters(int value) { }

	[Address(RVA = "0x12F7D90", Offset = "0x12F7D90", Length = "0x60")]
	[Token(Token = "0x6001118")]
	private void ThrowIfDisposed() { }

	[Address(RVA = "0x12F8004", Offset = "0x12F8004", Length = "0xD0")]
	[Token(Token = "0x600111A")]
	private void UpdateStateAtomically(int newBits, int updateBitsMask) { }

	[Address(RVA = "0x12F87AC", Offset = "0x12F87AC", Length = "0x510")]
	[Token(Token = "0x6001115")]
	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken) { }

}

