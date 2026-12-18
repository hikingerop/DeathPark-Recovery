namespace System.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(QueueDebugView))]
[Token(Token = "0x2000588")]
public class Queue : ICollection, IEnumerable, ICloneable
{
	[Token(Token = "0x200058A")]
	public class QueueDebugView
	{

	}

	[Token(Token = "0x2000589")]
	private class QueueEnumerator : IEnumerator, ICloneable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001725")]
		private Queue _q; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001726")]
		private int _index; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001727")]
		private int _version; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001728")]
		private object _currentElement; //Field offset: 0x20

		[Token(Token = "0x17000634")]
		public override object Current
		{
			[Address(RVA = "0x12484C4", Offset = "0x12484C4", Length = "0x90")]
			[Token(Token = "0x60028E3")]
			 get { } //Length: 144
		}

		[Address(RVA = "0x1248208", Offset = "0x1248208", Length = "0x50")]
		[Token(Token = "0x60028E0")]
		internal QueueEnumerator(Queue q) { }

		[Address(RVA = "0x12483F0", Offset = "0x12483F0", Length = "0x8")]
		[Token(Token = "0x60028E1")]
		public override object Clone() { }

		[Address(RVA = "0x12484C4", Offset = "0x12484C4", Length = "0x90")]
		[Token(Token = "0x60028E3")]
		public override object get_Current() { }

		[Address(RVA = "0x12483F8", Offset = "0x12483F8", Length = "0xCC")]
		[Token(Token = "0x60028E2")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1248554", Offset = "0x1248554", Length = "0x88")]
		[Token(Token = "0x60028E4")]
		public override void Reset() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400171E")]
	private Object[] _array; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400171F")]
	private int _head; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4001720")]
	private int _tail; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001721")]
	private int _size; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4001722")]
	private int _growFactor; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001723")]
	private int _version; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001724")]
	private object _syncRoot; //Field offset: 0x30

	[Token(Token = "0x17000631")]
	public override int Count
	{
		[Address(RVA = "0x1247C84", Offset = "0x1247C84", Length = "0x8")]
		[Token(Token = "0x60028D5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000632")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x1247D6C", Offset = "0x1247D6C", Length = "0x8")]
		[Token(Token = "0x60028D7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000633")]
	public override object SyncRoot
	{
		[Address(RVA = "0x1247D74", Offset = "0x1247D74", Length = "0x74")]
		[Token(Token = "0x60028D8")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x1247848", Offset = "0x1247848", Length = "0xC")]
	[Token(Token = "0x60028D1")]
	public Queue() { }

	[Address(RVA = "0x1247A04", Offset = "0x1247A04", Length = "0x8")]
	[Token(Token = "0x60028D2")]
	public Queue(int capacity) { }

	[Address(RVA = "0x1247854", Offset = "0x1247854", Length = "0x1B0")]
	[Token(Token = "0x60028D3")]
	public Queue(int capacity, float growFactor) { }

	[Address(RVA = "0x1247A0C", Offset = "0x1247A0C", Length = "0x278")]
	[Token(Token = "0x60028D4")]
	public Queue(ICollection col) { }

	[Address(RVA = "0x1247C8C", Offset = "0x1247C8C", Length = "0xE0")]
	[Token(Token = "0x60028D6")]
	public override object Clone() { }

	[Address(RVA = "0x1247DE8", Offset = "0x1247DE8", Length = "0x1E4")]
	[Token(Token = "0x60028D9")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x1248258", Offset = "0x1248258", Length = "0xC8")]
	[Token(Token = "0x60028DC")]
	public override object Dequeue() { }

	[Address(RVA = "0x1247FCC", Offset = "0x1247FCC", Length = "0xFC")]
	[Token(Token = "0x60028DA")]
	public override void Enqueue(object obj) { }

	[Address(RVA = "0x1247C84", Offset = "0x1247C84", Length = "0x8")]
	[Token(Token = "0x60028D5")]
	public override int get_Count() { }

	[Address(RVA = "0x1247D6C", Offset = "0x1247D6C", Length = "0x8")]
	[Token(Token = "0x60028D7")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x1247D74", Offset = "0x1247D74", Length = "0x74")]
	[Token(Token = "0x60028D8")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x12483B0", Offset = "0x12483B0", Length = "0x40")]
	[Token(Token = "0x60028DE")]
	internal object GetElement(int i) { }

	[Address(RVA = "0x12481B0", Offset = "0x12481B0", Length = "0x58")]
	[Token(Token = "0x60028DB")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x1248320", Offset = "0x1248320", Length = "0x90")]
	[Token(Token = "0x60028DD")]
	public override object Peek() { }

	[Address(RVA = "0x12480C8", Offset = "0x12480C8", Length = "0xE8")]
	[Token(Token = "0x60028DF")]
	private void SetCapacity(int capacity) { }

}

