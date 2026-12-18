namespace System.Threading;

[Token(Token = "0x200020C")]
internal sealed class ThreadPoolWorkQueue
{
	[Token(Token = "0x200020F")]
	public class QueueSegment
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000996")]
		internal readonly IThreadPoolWorkItem[] nodes; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000997")]
		private int indexes; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000998")]
		public QueueSegment Next; //Field offset: 0x20

		[Address(RVA = "0x1303584", Offset = "0x1303584", Length = "0x5C")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
		[Token(Token = "0x6001267")]
		public QueueSegment() { }

		[Address(RVA = "0x1303514", Offset = "0x1303514", Length = "0x6C")]
		[Token(Token = "0x6001266")]
		private bool CompareExchangeIndexes(ref int prevUpper, int newUpper, ref int prevLower, int newLower) { }

		[Address(RVA = "0x13034E0", Offset = "0x13034E0", Length = "0x34")]
		[Token(Token = "0x6001265")]
		private void GetIndexes(out int upper, out int lower) { }

		[Address(RVA = "0x13035E0", Offset = "0x13035E0", Length = "0x40")]
		[Token(Token = "0x6001268")]
		public bool IsUsedUp() { }

		[Address(RVA = "0x13036D0", Offset = "0x13036D0", Length = "0x13C")]
		[Token(Token = "0x600126A")]
		public bool TryDequeue(out IThreadPoolWorkItem node) { }

		[Address(RVA = "0x1303620", Offset = "0x1303620", Length = "0xB0")]
		[Token(Token = "0x6001269")]
		public bool TryEnqueue(IThreadPoolWorkItem node) { }

	}

	[Token(Token = "0x200020D")]
	public class SparseArray
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000990")]
		private T[] m_array; //Field offset: 0x0

		[Token(Token = "0x170001BB")]
		internal T[] Current
		{
			[Address(RVA = "0x105B61C", Offset = "0x105B61C", Length = "0x18")]
			[Token(Token = "0x600125C")]
			internal get { } //Length: 24
		}

		[Address(RVA = "0x105B5C4", Offset = "0x105B5C4", Length = "0x58")]
		[Token(Token = "0x600125B")]
		internal SparseArray`1(int initialSize) { }

		[Address(RVA = "0x105B634", Offset = "0x105B634", Length = "0x230")]
		[Token(Token = "0x600125D")]
		internal int Add(T e) { }

		[Address(RVA = "0x105B61C", Offset = "0x105B61C", Length = "0x18")]
		[Token(Token = "0x600125C")]
		internal T[] get_Current() { }

		[Address(RVA = "0x105B864", Offset = "0x105B864", Length = "0x178")]
		[Token(Token = "0x600125E")]
		internal void Remove(T e) { }

	}

	[Token(Token = "0x200020E")]
	public class WorkStealingQueue
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000991")]
		internal IThreadPoolWorkItem[] m_array; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000992")]
		private int m_mask; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000993")]
		private int m_headIndex; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000994")]
		private int m_tailIndex; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000995")]
		private SpinLock m_foreignLock; //Field offset: 0x24

		[Address(RVA = "0x13031D4", Offset = "0x13031D4", Length = "0x30C")]
		[Token(Token = "0x6001264")]
		public WorkStealingQueue() { }

		[Address(RVA = "0x1302220", Offset = "0x1302220", Length = "0x348")]
		[Token(Token = "0x6001260")]
		public bool LocalFindAndPop(IThreadPoolWorkItem obj) { }

		[Address(RVA = "0x130272C", Offset = "0x130272C", Length = "0x2F0")]
		[Token(Token = "0x6001261")]
		public bool LocalPop(out IThreadPoolWorkItem obj) { }

		[Address(RVA = "0x1301CC8", Offset = "0x1301CC8", Length = "0x4E8")]
		[Token(Token = "0x600125F")]
		public void LocalPush(IThreadPoolWorkItem obj) { }

		[Address(RVA = "0x1302A1C", Offset = "0x1302A1C", Length = "0x8")]
		[Token(Token = "0x6001262")]
		public bool TrySteal(out IThreadPoolWorkItem obj, ref bool missedSteal) { }

		[Address(RVA = "0x1302F1C", Offset = "0x1302F1C", Length = "0x2B8")]
		[Token(Token = "0x6001263")]
		private bool TrySteal(out IThreadPoolWorkItem obj, ref bool missedSteal, int millisecondsTimeout) { }

	}

	[Token(Token = "0x400098E")]
	internal static SparseArray<WorkStealingQueue> allThreadQueues; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400098C")]
	internal QueueSegment queueHead; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400098D")]
	internal QueueSegment queueTail; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400098F")]
	private int numOutstandingThreadRequests; //Field offset: 0x20

	[Address(RVA = "0x1302E8C", Offset = "0x1302E8C", Length = "0x90")]
	[Token(Token = "0x600125A")]
	private static ThreadPoolWorkQueue() { }

	[Address(RVA = "0x13019A8", Offset = "0x13019A8", Length = "0x70")]
	[Token(Token = "0x6001252")]
	public ThreadPoolWorkQueue() { }

	[Address(RVA = "0x1302568", Offset = "0x1302568", Length = "0x1C4")]
	[Token(Token = "0x6001258")]
	public void Dequeue(ThreadPoolWorkQueueThreadLocals tl, out IThreadPoolWorkItem callback, out bool missedSteal) { }

	[Address(RVA = "0x1302A24", Offset = "0x1302A24", Length = "0x468")]
	[Token(Token = "0x6001259")]
	internal static bool Dispatch() { }

	[Address(RVA = "0x1301B8C", Offset = "0x1301B8C", Length = "0x13C")]
	[Token(Token = "0x6001256")]
	public void Enqueue(IThreadPoolWorkItem callback, bool forceGlobal) { }

	[Address(RVA = "0x1301A18", Offset = "0x1301A18", Length = "0x88")]
	[Token(Token = "0x6001253")]
	public ThreadPoolWorkQueueThreadLocals EnsureCurrentThreadHasQueue() { }

	[Address(RVA = "0x1301AA0", Offset = "0x1301AA0", Length = "0xA0")]
	[Token(Token = "0x6001254")]
	internal void EnsureThreadRequested() { }

	[Address(RVA = "0x13021B0", Offset = "0x13021B0", Length = "0x70")]
	[Token(Token = "0x6001257")]
	internal bool LocalFindAndPop(IThreadPoolWorkItem callback) { }

	[Address(RVA = "0x1301B40", Offset = "0x1301B40", Length = "0x4C")]
	[Token(Token = "0x6001255")]
	internal void MarkThreadRequestSatisfied() { }

}

