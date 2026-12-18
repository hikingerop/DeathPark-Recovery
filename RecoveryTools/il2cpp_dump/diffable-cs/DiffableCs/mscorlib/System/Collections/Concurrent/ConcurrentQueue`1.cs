namespace System.Collections.Concurrent;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IProducerConsumerCollectionDebugView`1))]
[Token(Token = "0x20005A4")]
public class ConcurrentQueue : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
{
	[CompilerGenerated]
	[Token(Token = "0x20005A7")]
	private sealed class <Enumerate>d__28 : IEnumerator<T>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400177F")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001780")]
		private T <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001781")]
		public Segment<T> head; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001782")]
		public Segment<T> tail; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001783")]
		public int tailTail; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001784")]
		public int headHead; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001785")]
		public ConcurrentQueue<T> <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001786")]
		private int <headTail>5__2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001787")]
		private int <i>5__3; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001788")]
		private Segment<T> <s>5__4; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001789")]
		private int <i>5__5; //Field offset: 0x0

		[Token(Token = "0x17000694")]
		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[Address(RVA = "0xF758A0", Offset = "0xF758A0", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x6002A3F")]
			private get { } //Length: 68
		}

		[Token(Token = "0x17000695")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF75918", Offset = "0xF75918", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x6002A41")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF74C40", Offset = "0xF74C40", Length = "0x54")]
		[DebuggerHidden]
		[Token(Token = "0x6002A3C")]
		public <Enumerate>d__28(int <>1__state) { }

		[Address(RVA = "0xF74C98", Offset = "0xF74C98", Length = "0xC08")]
		[Token(Token = "0x6002A3E")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF758A0", Offset = "0xF758A0", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x6002A3F")]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[Address(RVA = "0xF75918", Offset = "0xF75918", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x6002A41")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF758E4", Offset = "0xF758E4", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6002A40")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF74C94", Offset = "0xF74C94", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6002A3D")]
		private override void System.IDisposable.Dispose() { }

	}

	[DebuggerDisplay("Capacity = {Capacity}")]
	[Token(Token = "0x20005A5")]
	public sealed class Segment
	{
		[DebuggerDisplay("Item = {Item}, SequenceNumber = {SequenceNumber}")]
		[Token(Token = "0x20005A6")]
		public struct Slot
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400177D")]
			public T Item; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400177E")]
			public int SequenceNumber; //Field offset: 0x0

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001777")]
		internal readonly Slot<T>[] _slots; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001778")]
		internal readonly int _slotsMask; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001779")]
		internal PaddedHeadAndTail _headAndTail; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400177A")]
		internal bool _preservedForObservation; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400177B")]
		internal bool _frozenForEnqueues; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400177C")]
		internal Segment<T> _nextSegment; //Field offset: 0x0

		[Token(Token = "0x17000692")]
		internal int Capacity
		{
			[Address(RVA = "0x1049C30", Offset = "0x1049C30", Length = "0x18")]
			[Token(Token = "0x6002A37")]
			internal get { } //Length: 24
		}

		[Token(Token = "0x17000693")]
		internal int FreezeOffset
		{
			[Address(RVA = "0x1049C48", Offset = "0x1049C48", Length = "0x1C")]
			[Token(Token = "0x6002A38")]
			internal get { } //Length: 28
		}

		[Address(RVA = "0x1049B60", Offset = "0x1049B60", Length = "0xD0")]
		[Token(Token = "0x6002A36")]
		public Segment(int boundedLength) { }

		[Address(RVA = "0x1049C64", Offset = "0x1049C64", Length = "0xC0")]
		[Token(Token = "0x6002A39")]
		internal void EnsureFrozenForEnqueues() { }

		[Address(RVA = "0x1049C30", Offset = "0x1049C30", Length = "0x18")]
		[Token(Token = "0x6002A37")]
		internal int get_Capacity() { }

		[Address(RVA = "0x1049C48", Offset = "0x1049C48", Length = "0x1C")]
		[Token(Token = "0x6002A38")]
		internal int get_FreezeOffset() { }

		[Address(RVA = "0x1049D24", Offset = "0x1049D24", Length = "0x2B4")]
		[Token(Token = "0x6002A3A")]
		public bool TryDequeue(out T item) { }

		[Address(RVA = "0x1049FD8", Offset = "0x1049FD8", Length = "0x284")]
		[Token(Token = "0x6002A3B")]
		public bool TryEnqueue(T item) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001774")]
	private object _crossSegmentLock; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001775")]
	private Segment<T> _tail; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001776")]
	private Segment<T> _head; //Field offset: 0x0

	[Token(Token = "0x17000691")]
	public override int Count
	{
		[Address(RVA = "0xFB3B5C", Offset = "0xFB3B5C", Length = "0x28C")]
		[Token(Token = "0x6002A2A")]
		 get { } //Length: 652
	}

	[Token(Token = "0x1700068F")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0xFB366C", Offset = "0xFB366C", Length = "0x8")]
		[Token(Token = "0x6002A26")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000690")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0xFB3674", Offset = "0xFB3674", Length = "0x48")]
		[Token(Token = "0x6002A27")]
		private get { } //Length: 72
	}

	[Address(RVA = "0xFB34C8", Offset = "0xFB34C8", Length = "0xB8")]
	[Token(Token = "0x6002A24")]
	public ConcurrentQueue`1() { }

	[Address(RVA = "0xFB3FB4", Offset = "0xFB3FB4", Length = "0x4E8")]
	[Token(Token = "0x6002A2D")]
	public override void CopyTo(T[] array, int index) { }

	[Address(RVA = "0xFB49A0", Offset = "0xFB49A0", Length = "0x168")]
	[Token(Token = "0x6002A32")]
	public void Enqueue(T item) { }

	[Address(RVA = "0xFB4B08", Offset = "0xFB4B08", Length = "0x2E4")]
	[Token(Token = "0x6002A33")]
	private void EnqueueSlow(T item) { }

	[Address(RVA = "0xFB482C", Offset = "0xFB482C", Length = "0x174")]
	[IteratorStateMachine(typeof(<Enumerate>d__28))]
	[Token(Token = "0x6002A31")]
	private IEnumerator<T> Enumerate(Segment<T> head, int headHead, Segment<T> tail, int tailTail) { }

	[Address(RVA = "0xFB3B5C", Offset = "0xFB3B5C", Length = "0x28C")]
	[Token(Token = "0x6002A2A")]
	public override int get_Count() { }

	[Address(RVA = "0xFB3DE8", Offset = "0xFB3DE8", Length = "0x8C")]
	[Token(Token = "0x6002A2B")]
	private static int GetCount(Segment<T> s, int head, int tail) { }

	[Address(RVA = "0xFB3E74", Offset = "0xFB3E74", Length = "0x140")]
	[Token(Token = "0x6002A2C")]
	private static long GetCount(Segment<T> head, int headHead, Segment<T> tail, int tailTail) { }

	[Address(RVA = "0xFB449C", Offset = "0xFB449C", Length = "0x60")]
	[Token(Token = "0x6002A2E")]
	public override IEnumerator<T> GetEnumerator() { }

	[Address(RVA = "0xFB4678", Offset = "0xFB4678", Length = "0x1B4")]
	[Token(Token = "0x6002A30")]
	private T GetItemWhenAvailable(Segment<T> segment, int i) { }

	[Address(RVA = "0xFB44FC", Offset = "0xFB44FC", Length = "0x17C")]
	[Token(Token = "0x6002A2F")]
	private void SnapForObservation(out Segment<T> head, out int headHead, out Segment<T> tail, out int tailTail) { }

	[Address(RVA = "0xFB3580", Offset = "0xFB3580", Length = "0xEC")]
	[Token(Token = "0x6002A25")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0xFB366C", Offset = "0xFB366C", Length = "0x8")]
	[Token(Token = "0x6002A26")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0xFB3674", Offset = "0xFB3674", Length = "0x48")]
	[Token(Token = "0x6002A27")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0xFB36BC", Offset = "0xFB36BC", Length = "0x8C")]
	[Token(Token = "0x6002A28")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xFB3748", Offset = "0xFB3748", Length = "0x414")]
	[Token(Token = "0x6002A29")]
	public override T[] ToArray() { }

	[Address(RVA = "0xFB4DEC", Offset = "0xFB4DEC", Length = "0x7C")]
	[Token(Token = "0x6002A34")]
	public bool TryDequeue(out T result) { }

	[Address(RVA = "0xFB4E68", Offset = "0xFB4E68", Length = "0x19C")]
	[Token(Token = "0x6002A35")]
	private bool TryDequeueSlow(out T item) { }

}

