namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(QueueDebugView`1))]
[Token(Token = "0x20005DC")]
[TypeForwardedFrom("System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
public class Queue : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
{
	[Token(Token = "0x20005DD")]
	internal struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017F8")]
		private readonly Queue<T> _q; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017F9")]
		private readonly int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017FA")]
		private int _index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017FB")]
		private T _currentElement; //Field offset: 0x0

		[Token(Token = "0x1700071D")]
		public override T Current
		{
			[Address(RVA = "0xFDB8B4", Offset = "0xFDB8B4", Length = "0xE4")]
			[Token(Token = "0x6002C3B")]
			 get { } //Length: 228
		}

		[Token(Token = "0x1700071E")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFDBA2C", Offset = "0xFDBA2C", Length = "0xE4")]
			[Token(Token = "0x6002C3D")]
			private get { } //Length: 228
		}

		[Address(RVA = "0xFDB24C", Offset = "0xFDB24C", Length = "0x15C")]
		[Token(Token = "0x6002C38")]
		internal Enumerator(Queue<T> q) { }

		[Address(RVA = "0xFDB3A8", Offset = "0xFDB3A8", Length = "0xD0")]
		[Token(Token = "0x6002C39")]
		public override void Dispose() { }

		[Address(RVA = "0xFDB8B4", Offset = "0xFDB8B4", Length = "0xE4")]
		[Token(Token = "0x6002C3B")]
		public override T get_Current() { }

		[Address(RVA = "0xFDB478", Offset = "0xFDB478", Length = "0x43C")]
		[Token(Token = "0x6002C3A")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFDBA2C", Offset = "0xFDBA2C", Length = "0xE4")]
		[Token(Token = "0x6002C3D")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFDBB10", Offset = "0xFDBB10", Length = "0x180")]
		[Token(Token = "0x6002C3E")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xFDB998", Offset = "0xFDB998", Length = "0x94")]
		[Token(Token = "0x6002C3C")]
		private void ThrowEnumerationNotStartedOrEnded() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017F2")]
	private T[] _array; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017F3")]
	private int _head; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017F4")]
	private int _tail; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017F5")]
	private int _size; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017F6")]
	private int _version; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017F7")]
	private object _syncRoot; //Field offset: 0x0

	[Token(Token = "0x1700071A")]
	public override int Count
	{
		[Address(RVA = "0x1035ECC", Offset = "0x1035ECC", Length = "0x8")]
		[Token(Token = "0x6002C2A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700071B")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x1035ED4", Offset = "0x1035ED4", Length = "0x8")]
		[Token(Token = "0x6002C2B")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700071C")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x1035EDC", Offset = "0x1035EDC", Length = "0x70")]
		[Token(Token = "0x6002C2C")]
		private get { } //Length: 112
	}

	[Address(RVA = "0x1035D78", Offset = "0x1035D78", Length = "0x88")]
	[Token(Token = "0x6002C28")]
	public Queue`1() { }

	[Address(RVA = "0x1035E00", Offset = "0x1035E00", Length = "0xCC")]
	[Token(Token = "0x6002C29")]
	public Queue`1(int capacity) { }

	[Address(RVA = "0x1035F4C", Offset = "0x1035F4C", Length = "0x84")]
	[Token(Token = "0x6002C2D")]
	public void Clear() { }

	[Address(RVA = "0x1036520", Offset = "0x1036520", Length = "0x230")]
	[Token(Token = "0x6002C32")]
	public T Dequeue() { }

	[Address(RVA = "0x10362A0", Offset = "0x10362A0", Length = "0x128")]
	[Token(Token = "0x6002C2F")]
	public void Enqueue(T item) { }

	[Address(RVA = "0x1035ECC", Offset = "0x1035ECC", Length = "0x8")]
	[Token(Token = "0x6002C2A")]
	public override int get_Count() { }

	[Address(RVA = "0x10369E0", Offset = "0x10369E0", Length = "0x2C")]
	[Token(Token = "0x6002C36")]
	private void MoveNext(ref int index) { }

	[Address(RVA = "0x1036908", Offset = "0x1036908", Length = "0xD8")]
	[Token(Token = "0x6002C35")]
	private void SetCapacity(int capacity) { }

	[Address(RVA = "0x10363C8", Offset = "0x10363C8", Length = "0xAC")]
	[Token(Token = "0x6002C30")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0x1035FD0", Offset = "0x1035FD0", Length = "0x2D0")]
	[Token(Token = "0x6002C2E")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x1035ED4", Offset = "0x1035ED4", Length = "0x8")]
	[Token(Token = "0x6002C2B")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x1035EDC", Offset = "0x1035EDC", Length = "0x70")]
	[Token(Token = "0x6002C2C")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x1036474", Offset = "0x1036474", Length = "0xAC")]
	[Token(Token = "0x6002C31")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x1036A0C", Offset = "0x1036A0C", Length = "0x48")]
	[Token(Token = "0x6002C37")]
	private void ThrowForEmptyQueue() { }

	[Address(RVA = "0x10367F4", Offset = "0x10367F4", Length = "0x114")]
	[Token(Token = "0x6002C34")]
	public T[] ToArray() { }

	[Address(RVA = "0x1036750", Offset = "0x1036750", Length = "0xA4")]
	[Token(Token = "0x6002C33")]
	public bool TryPeek(out T result) { }

}

