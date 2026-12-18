namespace System.Collections.Concurrent;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IProducerConsumerCollectionDebugView`1))]
[Token(Token = "0x2000193")]
public class ConcurrentBag : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
{
	[Token(Token = "0x2000195")]
	private sealed class Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005EA")]
		private readonly T[] _array; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005EB")]
		private T _current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005EC")]
		private int _index; //Field offset: 0x0

		[Token(Token = "0x170001FD")]
		public override T Current
		{
			[Address(RVA = "0xFD76B0", Offset = "0xFD76B0", Length = "0x40")]
			[Token(Token = "0x6000A0B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170001FE")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFD76F0", Offset = "0xFD76F0", Length = "0x190")]
			[Token(Token = "0x6000A0C")]
			private get { } //Length: 400
		}

		[Address(RVA = "0xFD7450", Offset = "0xFD7450", Length = "0x54")]
		[Token(Token = "0x6000A09")]
		public Enumerator(T[] array) { }

		[Address(RVA = "0xFD78F8", Offset = "0xFD78F8", Length = "0x4")]
		[Token(Token = "0x6000A0E")]
		public override void Dispose() { }

		[Address(RVA = "0xFD76B0", Offset = "0xFD76B0", Length = "0x40")]
		[Token(Token = "0x6000A0B")]
		public override T get_Current() { }

		[Address(RVA = "0xFD74A4", Offset = "0xFD74A4", Length = "0x20C")]
		[Token(Token = "0x6000A0A")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFD7880", Offset = "0xFD7880", Length = "0x78")]
		[Token(Token = "0x6000A0D")]
		public override void Reset() { }

		[Address(RVA = "0xFD76F0", Offset = "0xFD76F0", Length = "0x190")]
		[Token(Token = "0x6000A0C")]
		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[Token(Token = "0x2000194")]
	private sealed class WorkStealingQueue
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E0")]
		private int _headIndex; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E1")]
		private int _tailIndex; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E2")]
		private T[] _array; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E3")]
		private int _mask; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E4")]
		private int _addTakeCount; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E5")]
		private int _stealCount; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E6")]
		internal int _currentOp; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E7")]
		internal bool _frozen; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E8")]
		internal readonly WorkStealingQueue<T> _nextQueue; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E9")]
		internal readonly int _ownerThreadId; //Field offset: 0x0

		[Token(Token = "0x170001FC")]
		internal int DangerousCount
		{
			[Address(RVA = "0x10CAA3C", Offset = "0x10CAA3C", Length = "0xC")]
			[Token(Token = "0x6000A08")]
			internal get { } //Length: 12
		}

		[Address(RVA = "0x10CA2B0", Offset = "0x10CA2B0", Length = "0x80")]
		[Token(Token = "0x6000A05")]
		internal WorkStealingQueue(WorkStealingQueue<T> nextQueue) { }

		[Address(RVA = "0x10CA928", Offset = "0x10CA928", Length = "0x114")]
		[Token(Token = "0x6000A07")]
		internal int DangerousCopyTo(T[] array, int arrayIndex) { }

		[Address(RVA = "0x10CAA3C", Offset = "0x10CAA3C", Length = "0xC")]
		[Token(Token = "0x6000A08")]
		internal int get_DangerousCount() { }

		[Address(RVA = "0x10CA330", Offset = "0x10CA330", Length = "0x5F8")]
		[Token(Token = "0x6000A06")]
		internal void LocalPush(T item, ref long emptyToNonEmptyListTransitionCount) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005DD")]
	private readonly ThreadLocal<WorkStealingQueue<T>> _locals; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005DE")]
	private WorkStealingQueue<T> _workStealingQueues; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005DF")]
	private long _emptyToNonEmptyListTransitionCount; //Field offset: 0x0

	[Token(Token = "0x170001F7")]
	public override int Count
	{
		[Address(RVA = "0xFAB12C", Offset = "0xFAB12C", Length = "0xE4")]
		[Token(Token = "0x60009FE")]
		 get { } //Length: 228
	}

	[Token(Token = "0x170001F8")]
	private int DangerousCount
	{
		[Address(RVA = "0xFAB210", Offset = "0xFAB210", Length = "0x68")]
		[Token(Token = "0x60009FF")]
		private get { } //Length: 104
	}

	[Token(Token = "0x170001FB")]
	private object GlobalQueuesLock
	{
		[Address(RVA = "0xFAB2C8", Offset = "0xFAB2C8", Length = "0x8")]
		[Token(Token = "0x6000A02")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170001F9")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0xFAB278", Offset = "0xFAB278", Length = "0x8")]
		[Token(Token = "0x6000A00")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170001FA")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0xFAB280", Offset = "0xFAB280", Length = "0x48")]
		[Token(Token = "0x6000A01")]
		private get { } //Length: 72
	}

	[Address(RVA = "0xFAA728", Offset = "0xFAA728", Length = "0x5C")]
	[Token(Token = "0x60009F3")]
	public ConcurrentBag`1() { }

	[Address(RVA = "0xFAA784", Offset = "0xFAA784", Length = "0xF8")]
	[Token(Token = "0x60009F4")]
	public void Add(T item) { }

	[Address(RVA = "0xFAAD80", Offset = "0xFAAD80", Length = "0x68")]
	[Token(Token = "0x60009F9")]
	private int CopyFromEachQueueToArray(T[] array, int index) { }

	[Address(RVA = "0xFAAA84", Offset = "0xFAAA84", Length = "0x2FC")]
	[Token(Token = "0x60009F8")]
	public override void CopyTo(T[] array, int index) { }

	[Address(RVA = "0xFAA8E4", Offset = "0xFAA8E4", Length = "0x158")]
	[Token(Token = "0x60009F6")]
	private WorkStealingQueue<T> CreateWorkStealingQueueForCurrentThread() { }

	[Address(RVA = "0xFAB2D0", Offset = "0xFAB2D0", Length = "0xE8")]
	[Token(Token = "0x6000A03")]
	private void FreezeBag(ref bool lockTaken) { }

	[Address(RVA = "0xFAB12C", Offset = "0xFAB12C", Length = "0xE4")]
	[Token(Token = "0x60009FE")]
	public override int get_Count() { }

	[Address(RVA = "0xFAB210", Offset = "0xFAB210", Length = "0x68")]
	[Token(Token = "0x60009FF")]
	private int get_DangerousCount() { }

	[Address(RVA = "0xFAB2C8", Offset = "0xFAB2C8", Length = "0x8")]
	[Token(Token = "0x6000A02")]
	private object get_GlobalQueuesLock() { }

	[Address(RVA = "0xFAA87C", Offset = "0xFAA87C", Length = "0x68")]
	[Token(Token = "0x60009F5")]
	private WorkStealingQueue<T> GetCurrentThreadWorkStealingQueue(bool forceCreate) { }

	[Address(RVA = "0xFAB0A8", Offset = "0xFAB0A8", Length = "0x74")]
	[Token(Token = "0x60009FC")]
	public override IEnumerator<T> GetEnumerator() { }

	[Address(RVA = "0xFAAA3C", Offset = "0xFAAA3C", Length = "0x48")]
	[Token(Token = "0x60009F7")]
	private WorkStealingQueue<T> GetUnownedWorkStealingQueue() { }

	[Address(RVA = "0xFAADE8", Offset = "0xFAADE8", Length = "0x100")]
	[Token(Token = "0x60009FA")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0xFAB278", Offset = "0xFAB278", Length = "0x8")]
	[Token(Token = "0x6000A00")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0xFAB280", Offset = "0xFAB280", Length = "0x48")]
	[Token(Token = "0x6000A01")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0xFAB11C", Offset = "0xFAB11C", Length = "0x10")]
	[Token(Token = "0x60009FD")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xFAAEE8", Offset = "0xFAAEE8", Length = "0x1C0")]
	[Token(Token = "0x60009FB")]
	public override T[] ToArray() { }

	[Address(RVA = "0xFAB3B8", Offset = "0xFAB3B8", Length = "0x54")]
	[Token(Token = "0x6000A04")]
	private void UnfreezeBag(bool lockTaken) { }

}

