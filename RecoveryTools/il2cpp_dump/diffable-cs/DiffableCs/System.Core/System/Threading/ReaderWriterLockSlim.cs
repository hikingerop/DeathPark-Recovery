namespace System.Threading;

[Token(Token = "0x200028D")]
public class ReaderWriterLockSlim : IDisposable
{
	[Token(Token = "0x200028E")]
	private struct TimeoutTracker
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004C3")]
		private int m_total; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40004C4")]
		private int m_start; //Field offset: 0x4

		[Token(Token = "0x17000296")]
		public bool IsExpired
		{
			[Address(RVA = "0x14225C8", Offset = "0x14225C8", Length = "0x18")]
			[Token(Token = "0x6000D1D")]
			 get { } //Length: 24
		}

		[Token(Token = "0x17000295")]
		public int RemainingMilliseconds
		{
			[Address(RVA = "0x14234BC", Offset = "0x14234BC", Length = "0x48")]
			[Token(Token = "0x6000D1C")]
			 get { } //Length: 72
		}

		[Address(RVA = "0x14221D4", Offset = "0x14221D4", Length = "0x84")]
		[Token(Token = "0x6000D1B")]
		public TimeoutTracker(int millisecondsTimeout) { }

		[Address(RVA = "0x14225C8", Offset = "0x14225C8", Length = "0x18")]
		[Token(Token = "0x6000D1D")]
		public bool get_IsExpired() { }

		[Address(RVA = "0x14234BC", Offset = "0x14234BC", Length = "0x48")]
		[Token(Token = "0x6000D1C")]
		public int get_RemainingMilliseconds() { }

	}

	[ThreadStatic]
	[Token(Token = "0x40004BF")]
	private static ReaderWriterCount t_rwc; //Field offset: 0x80000000
	[Token(Token = "0x40004BD")]
	private static long s_nextLockID; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004B0")]
	private bool fIsReentrant; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40004B1")]
	private int myLock; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004B2")]
	private uint numWriteWaiters; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40004B3")]
	private uint numReadWaiters; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004B4")]
	private uint numWriteUpgradeWaiters; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40004B5")]
	private uint numUpgradeWaiters; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004B6")]
	private bool fNoWaiters; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40004B7")]
	private int upgradeLockOwnerId; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40004B8")]
	private int writeLockOwnerId; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40004B9")]
	private EventWaitHandle writeEvent; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40004BA")]
	private EventWaitHandle readEvent; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40004BB")]
	private EventWaitHandle upgradeEvent; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40004BC")]
	private EventWaitHandle waitUpgradeEvent; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40004BE")]
	private long lockID; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40004C0")]
	private bool fUpgradeThreadHoldingRead; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40004C1")]
	private uint owners; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40004C2")]
	private bool fDisposed; //Field offset: 0x68

	[Token(Token = "0x1700028C")]
	public bool IsReadLockHeld
	{
		[Address(RVA = "0x142387C", Offset = "0x142387C", Length = "0x18")]
		[Token(Token = "0x6000D12")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700028D")]
	public bool IsUpgradeableReadLockHeld
	{
		[Address(RVA = "0x1423894", Offset = "0x1423894", Length = "0x18")]
		[Token(Token = "0x6000D13")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700028E")]
	public bool IsWriteLockHeld
	{
		[Address(RVA = "0x14238AC", Offset = "0x14238AC", Length = "0x18")]
		[Token(Token = "0x6000D14")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700028F")]
	public int RecursiveReadCount
	{
		[Address(RVA = "0x14238C4", Offset = "0x14238C4", Length = "0x80")]
		[Token(Token = "0x6000D15")]
		 get { } //Length: 128
	}

	[Token(Token = "0x17000290")]
	public int RecursiveUpgradeCount
	{
		[Address(RVA = "0x1423944", Offset = "0x1423944", Length = "0xB0")]
		[Token(Token = "0x6000D16")]
		 get { } //Length: 176
	}

	[Token(Token = "0x17000291")]
	public int RecursiveWriteCount
	{
		[Address(RVA = "0x14239F4", Offset = "0x14239F4", Length = "0xB0")]
		[Token(Token = "0x6000D17")]
		 get { } //Length: 176
	}

	[Token(Token = "0x17000292")]
	public int WaitingReadCount
	{
		[Address(RVA = "0x1423AA4", Offset = "0x1423AA4", Length = "0x8")]
		[Token(Token = "0x6000D18")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000293")]
	public int WaitingUpgradeCount
	{
		[Address(RVA = "0x1423AAC", Offset = "0x1423AAC", Length = "0x8")]
		[Token(Token = "0x6000D19")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000294")]
	public int WaitingWriteCount
	{
		[Address(RVA = "0x1423AB4", Offset = "0x1423AB4", Length = "0x128")]
		[Token(Token = "0x6000D1A")]
		 get { } //Length: 296
	}

	[Address(RVA = "0x1421F98", Offset = "0x1421F98", Length = "0x8")]
	[Token(Token = "0x6000CEB")]
	public ReaderWriterLockSlim() { }

	[Address(RVA = "0x1421FA0", Offset = "0x1421FA0", Length = "0x84")]
	[Token(Token = "0x6000CEC")]
	public ReaderWriterLockSlim(LockRecursionPolicy recursionPolicy) { }

	[Address(RVA = "0x142362C", Offset = "0x142362C", Length = "0x10")]
	[Token(Token = "0x6000D0A")]
	private void ClearUpgraderWaiting() { }

	[Address(RVA = "0x1423308", Offset = "0x1423308", Length = "0x10")]
	[Token(Token = "0x6000D06")]
	private void ClearWriterAcquired() { }

	[Address(RVA = "0x142361C", Offset = "0x142361C", Length = "0x10")]
	[Token(Token = "0x6000D08")]
	private void ClearWritersWaiting() { }

	[Address(RVA = "0x142374C", Offset = "0x142374C", Length = "0x130")]
	[Token(Token = "0x6000D11")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1423744", Offset = "0x1423744", Length = "0x8")]
	[Token(Token = "0x6000D10")]
	public override void Dispose() { }

	[Address(RVA = "0x142363C", Offset = "0x142363C", Length = "0x34")]
	[Token(Token = "0x6000D0C")]
	private void EnterMyLock() { }

	[Address(RVA = "0x1423670", Offset = "0x1423670", Length = "0xD4")]
	[Token(Token = "0x6000D0D")]
	private void EnterMyLockSpin() { }

	[Address(RVA = "0x14221A0", Offset = "0x14221A0", Length = "0x8")]
	[Token(Token = "0x6000CF0")]
	public void EnterReadLock() { }

	[Address(RVA = "0x1422CA8", Offset = "0x1422CA8", Length = "0x8")]
	[Token(Token = "0x6000CF8")]
	public void EnterUpgradeableReadLock() { }

	[Address(RVA = "0x1422894", Offset = "0x1422894", Length = "0x8")]
	[Token(Token = "0x6000CF4")]
	public void EnterWriteLock() { }

	[Address(RVA = "0x1423588", Offset = "0x1423588", Length = "0x94")]
	[Token(Token = "0x6000D03")]
	private void ExitAndWakeUpAppropriateReadWaiters() { }

	[Address(RVA = "0x14231A8", Offset = "0x14231A8", Length = "0x2C")]
	[Token(Token = "0x6000D01")]
	private void ExitAndWakeUpAppropriateWaiters() { }

	[Address(RVA = "0x1423504", Offset = "0x1423504", Length = "0x84")]
	[Token(Token = "0x6000D02")]
	private void ExitAndWakeUpAppropriateWaitersPreferringWriters() { }

	[Address(RVA = "0x14225B0", Offset = "0x14225B0", Length = "0x18")]
	[Token(Token = "0x6000D0E")]
	private void ExitMyLock() { }

	[Address(RVA = "0x1423044", Offset = "0x1423044", Length = "0x164")]
	[Token(Token = "0x6000CFC")]
	public void ExitReadLock() { }

	[Address(RVA = "0x1423318", Offset = "0x1423318", Length = "0x184")]
	[Token(Token = "0x6000CFE")]
	public void ExitUpgradeableReadLock() { }

	[Address(RVA = "0x14231D4", Offset = "0x14231D4", Length = "0x134")]
	[Token(Token = "0x6000CFD")]
	public void ExitWriteLock() { }

	[Address(RVA = "0x142387C", Offset = "0x142387C", Length = "0x18")]
	[Token(Token = "0x6000D12")]
	public bool get_IsReadLockHeld() { }

	[Address(RVA = "0x1423894", Offset = "0x1423894", Length = "0x18")]
	[Token(Token = "0x6000D13")]
	public bool get_IsUpgradeableReadLockHeld() { }

	[Address(RVA = "0x14238AC", Offset = "0x14238AC", Length = "0x18")]
	[Token(Token = "0x6000D14")]
	public bool get_IsWriteLockHeld() { }

	[Address(RVA = "0x14238C4", Offset = "0x14238C4", Length = "0x80")]
	[Token(Token = "0x6000D15")]
	public int get_RecursiveReadCount() { }

	[Address(RVA = "0x1423944", Offset = "0x1423944", Length = "0xB0")]
	[Token(Token = "0x6000D16")]
	public int get_RecursiveUpgradeCount() { }

	[Address(RVA = "0x14239F4", Offset = "0x14239F4", Length = "0xB0")]
	[Token(Token = "0x6000D17")]
	public int get_RecursiveWriteCount() { }

	[Address(RVA = "0x1423AA4", Offset = "0x1423AA4", Length = "0x8")]
	[Token(Token = "0x6000D18")]
	public int get_WaitingReadCount() { }

	[Address(RVA = "0x1423AAC", Offset = "0x1423AAC", Length = "0x8")]
	[Token(Token = "0x6000D19")]
	public int get_WaitingUpgradeCount() { }

	[Address(RVA = "0x1423AB4", Offset = "0x1423AB4", Length = "0x128")]
	[Token(Token = "0x6000D1A")]
	public int get_WaitingWriteCount() { }

	[Address(RVA = "0x1422C9C", Offset = "0x1422C9C", Length = "0xC")]
	[Token(Token = "0x6000D0B")]
	private uint GetNumReaders() { }

	[Address(RVA = "0x1422080", Offset = "0x1422080", Length = "0x120")]
	[Token(Token = "0x6000CEF")]
	private ReaderWriterCount GetThreadRWCount(bool dontAllocate) { }

	[Address(RVA = "0x1421F8C", Offset = "0x1421F8C", Length = "0xC")]
	[Token(Token = "0x6000CEA")]
	private void InitializeThreadCounts() { }

	[Address(RVA = "0x1422024", Offset = "0x1422024", Length = "0x3C")]
	[Token(Token = "0x6000CED")]
	private static bool IsRWEntryEmpty(ReaderWriterCount rwc) { }

	[Address(RVA = "0x1422060", Offset = "0x1422060", Length = "0x20")]
	[Token(Token = "0x6000CEE")]
	private bool IsRwHashEntryChanged(ReaderWriterCount lrwc) { }

	[Address(RVA = "0x1422C7C", Offset = "0x1422C7C", Length = "0x10")]
	[Token(Token = "0x6000D04")]
	private bool IsWriterAcquired() { }

	[Address(RVA = "0x1422678", Offset = "0x1422678", Length = "0xF8")]
	[Token(Token = "0x6000CFF")]
	private void LazyCreateEvent(ref EventWaitHandle waitEvent, bool makeAutoResetEvent) { }

	[Address(RVA = "0x14234AC", Offset = "0x14234AC", Length = "0x10")]
	[Token(Token = "0x6000D09")]
	private void SetUpgraderWaiting() { }

	[Address(RVA = "0x1422C8C", Offset = "0x1422C8C", Length = "0x10")]
	[Token(Token = "0x6000D05")]
	private void SetWriterAcquired() { }

	[Address(RVA = "0x142349C", Offset = "0x142349C", Length = "0x10")]
	[Token(Token = "0x6000D07")]
	private void SetWritersWaiting() { }

	[Address(RVA = "0x14225E0", Offset = "0x14225E0", Length = "0x98")]
	[Token(Token = "0x6000D0F")]
	private static void SpinWait(int SpinCount) { }

	[Address(RVA = "0x1422258", Offset = "0x1422258", Length = "0x4")]
	[Token(Token = "0x6000CF2")]
	private bool TryEnterReadLock(TimeoutTracker timeout) { }

	[Address(RVA = "0x14221A8", Offset = "0x14221A8", Length = "0x2C")]
	[Token(Token = "0x6000CF1")]
	public bool TryEnterReadLock(int millisecondsTimeout) { }

	[Address(RVA = "0x142225C", Offset = "0x142225C", Length = "0x354")]
	[Token(Token = "0x6000CF3")]
	private bool TryEnterReadLockCore(TimeoutTracker timeout) { }

	[Address(RVA = "0x1422CDC", Offset = "0x1422CDC", Length = "0x4")]
	[Token(Token = "0x6000CFA")]
	private bool TryEnterUpgradeableReadLock(TimeoutTracker timeout) { }

	[Address(RVA = "0x1422CB0", Offset = "0x1422CB0", Length = "0x2C")]
	[Token(Token = "0x6000CF9")]
	public bool TryEnterUpgradeableReadLock(int millisecondsTimeout) { }

	[Address(RVA = "0x1422CE0", Offset = "0x1422CE0", Length = "0x364")]
	[Token(Token = "0x6000CFB")]
	private bool TryEnterUpgradeableReadLockCore(TimeoutTracker timeout) { }

	[Address(RVA = "0x14228C8", Offset = "0x14228C8", Length = "0x4")]
	[Token(Token = "0x6000CF6")]
	private bool TryEnterWriteLock(TimeoutTracker timeout) { }

	[Address(RVA = "0x142289C", Offset = "0x142289C", Length = "0x2C")]
	[Token(Token = "0x6000CF5")]
	public bool TryEnterWriteLock(int millisecondsTimeout) { }

	[Address(RVA = "0x14228CC", Offset = "0x14228CC", Length = "0x3B0")]
	[Token(Token = "0x6000CF7")]
	private bool TryEnterWriteLockCore(TimeoutTracker timeout) { }

	[Address(RVA = "0x1422770", Offset = "0x1422770", Length = "0x124")]
	[Token(Token = "0x6000D00")]
	private bool WaitOnEvent(EventWaitHandle waitEvent, ref uint numWaiters, TimeoutTracker timeout, bool isWriteWaiter) { }

}

