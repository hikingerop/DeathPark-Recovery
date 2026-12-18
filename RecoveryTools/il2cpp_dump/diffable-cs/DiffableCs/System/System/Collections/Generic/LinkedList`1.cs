namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
[Token(Token = "0x200019B")]
public class LinkedList : ICollection<T>, IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback
{
	[Token(Token = "0x200019C")]
	internal struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator, ISerializable, IDeserializationCallback
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005F8")]
		private LinkedList<T> _list; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005F9")]
		private LinkedListNode<T> _node; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005FA")]
		private int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005FB")]
		private T _current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005FC")]
		private int _index; //Field offset: 0x0

		[Token(Token = "0x17000207")]
		public override T Current
		{
			[Address(RVA = "0xFD85C8", Offset = "0xFD85C8", Length = "0x8C")]
			[Token(Token = "0x6000A39")]
			 get { } //Length: 140
		}

		[Token(Token = "0x17000208")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFD8654", Offset = "0xFD8654", Length = "0x224")]
			[Token(Token = "0x6000A3A")]
			private get { } //Length: 548
		}

		[Address(RVA = "0xFD83F4", Offset = "0xFD83F4", Length = "0x1A0")]
		[Token(Token = "0x6000A37")]
		internal Enumerator(LinkedList<T> list) { }

		[Address(RVA = "0xFD8594", Offset = "0xFD8594", Length = "0x34")]
		[Token(Token = "0x6000A38")]
		private Enumerator(SerializationInfo info, StreamingContext context) { }

		[Address(RVA = "0xFD8F08", Offset = "0xFD8F08", Length = "0x4")]
		[Token(Token = "0x6000A3D")]
		public override void Dispose() { }

		[Address(RVA = "0xFD85C8", Offset = "0xFD85C8", Length = "0x8C")]
		[Token(Token = "0x6000A39")]
		public override T get_Current() { }

		[Address(RVA = "0xFD8878", Offset = "0xFD8878", Length = "0x4A4")]
		[Token(Token = "0x6000A3B")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFD8654", Offset = "0xFD8654", Length = "0x224")]
		[Token(Token = "0x6000A3A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFD8D1C", Offset = "0xFD8D1C", Length = "0x1EC")]
		[Token(Token = "0x6000A3C")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xFD8F40", Offset = "0xFD8F40", Length = "0x34")]
		[Token(Token = "0x6000A3F")]
		private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

		[Address(RVA = "0xFD8F0C", Offset = "0xFD8F0C", Length = "0x34")]
		[Token(Token = "0x6000A3E")]
		private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	}

	[Token(Token = "0x40005F5")]
	private const string VersionName = "Version"; //Field offset: 0x0
	[Token(Token = "0x40005F6")]
	private const string CountName = "Count"; //Field offset: 0x0
	[Token(Token = "0x40005F7")]
	private const string ValuesName = "Data"; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005F0")]
	internal LinkedListNode<T> head; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005F1")]
	internal int count; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005F2")]
	internal int version; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005F3")]
	private object _syncRoot; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005F4")]
	private SerializationInfo _siInfo; //Field offset: 0x0

	[Token(Token = "0x17000201")]
	public override int Count
	{
		[Address(RVA = "0x100E90C", Offset = "0x100E90C", Length = "0x8")]
		[Token(Token = "0x6000A19")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000202")]
	public LinkedListNode<T> First
	{
		[Address(RVA = "0x100E914", Offset = "0x100E914", Length = "0x8")]
		[Token(Token = "0x6000A1A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000203")]
	public LinkedListNode<T> Last
	{
		[Address(RVA = "0x100E91C", Offset = "0x100E91C", Length = "0x30")]
		[Token(Token = "0x6000A1B")]
		 get { } //Length: 48
	}

	[Token(Token = "0x17000204")]
	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		[Address(RVA = "0x100E94C", Offset = "0x100E94C", Length = "0x8")]
		[Token(Token = "0x6000A1C")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000205")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x10100C0", Offset = "0x10100C0", Length = "0x8")]
		[Token(Token = "0x6000A33")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000206")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x10100C8", Offset = "0x10100C8", Length = "0x70")]
		[Token(Token = "0x6000A34")]
		private get { } //Length: 112
	}

	[Address(RVA = "0x100E8DC", Offset = "0x100E8DC", Length = "0x8")]
	[Token(Token = "0x6000A17")]
	public LinkedList`1() { }

	[Address(RVA = "0x100E8E4", Offset = "0x100E8E4", Length = "0x28")]
	[Token(Token = "0x6000A18")]
	protected LinkedList`1(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x100EA30", Offset = "0x100EA30", Length = "0x148")]
	[Token(Token = "0x6000A1E")]
	public LinkedListNode<T> AddFirst(T value) { }

	[Address(RVA = "0x100EB78", Offset = "0x100EB78", Length = "0x9C")]
	[Token(Token = "0x6000A1F")]
	public void AddFirst(LinkedListNode<T> node) { }

	[Address(RVA = "0x100EC14", Offset = "0x100EC14", Length = "0x144")]
	[Token(Token = "0x6000A20")]
	public LinkedListNode<T> AddLast(T value) { }

	[Address(RVA = "0x100ED58", Offset = "0x100ED58", Length = "0x98")]
	[Token(Token = "0x6000A21")]
	public void AddLast(LinkedListNode<T> node) { }

	[Address(RVA = "0x100EDF0", Offset = "0x100EDF0", Length = "0x70")]
	[Token(Token = "0x6000A22")]
	public override void Clear() { }

	[Address(RVA = "0x100EE60", Offset = "0x100EE60", Length = "0xE4")]
	[Token(Token = "0x6000A23")]
	public override bool Contains(T value) { }

	[Address(RVA = "0x100EF44", Offset = "0x100EF44", Length = "0x248")]
	[Token(Token = "0x6000A24")]
	public override void CopyTo(T[] array, int index) { }

	[Address(RVA = "0x100F18C", Offset = "0x100F18C", Length = "0x258")]
	[Token(Token = "0x6000A25")]
	public LinkedListNode<T> Find(T value) { }

	[Address(RVA = "0x100E90C", Offset = "0x100E90C", Length = "0x8")]
	[Token(Token = "0x6000A19")]
	public override int get_Count() { }

	[Address(RVA = "0x100E914", Offset = "0x100E914", Length = "0x8")]
	[Token(Token = "0x6000A1A")]
	public LinkedListNode<T> get_First() { }

	[Address(RVA = "0x100E91C", Offset = "0x100E91C", Length = "0x30")]
	[Token(Token = "0x6000A1B")]
	public LinkedListNode<T> get_Last() { }

	[Address(RVA = "0x100F3E4", Offset = "0x100F3E4", Length = "0xAC")]
	[Token(Token = "0x6000A26")]
	public Enumerator<T> GetEnumerator() { }

	[Address(RVA = "0x100F764", Offset = "0x100F764", Length = "0x180")]
	[Token(Token = "0x6000A2C")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x100FBD8", Offset = "0x100FBD8", Length = "0x144")]
	[Token(Token = "0x6000A2E")]
	private void InternalInsertNodeBefore(LinkedListNode<T> node, LinkedListNode<T> newNode) { }

	[Address(RVA = "0x100FD1C", Offset = "0x100FD1C", Length = "0x9C")]
	[Token(Token = "0x6000A2F")]
	private void InternalInsertNodeToEmptyList(LinkedListNode<T> newNode) { }

	[Address(RVA = "0x100FDB8", Offset = "0x100FDB8", Length = "0x1A0")]
	[Token(Token = "0x6000A30")]
	internal void InternalRemoveNode(LinkedListNode<T> node) { }

	[Address(RVA = "0x100F8E4", Offset = "0x100F8E4", Length = "0x2F4")]
	[Token(Token = "0x6000A2D")]
	public override void OnDeserialization(object sender) { }

	[Address(RVA = "0x100F520", Offset = "0x100F520", Length = "0x110")]
	[Token(Token = "0x6000A28")]
	public override bool Remove(T value) { }

	[Address(RVA = "0x100F630", Offset = "0x100F630", Length = "0x44")]
	[Token(Token = "0x6000A29")]
	public void Remove(LinkedListNode<T> node) { }

	[Address(RVA = "0x100F674", Offset = "0x100F674", Length = "0x64")]
	[Token(Token = "0x6000A2A")]
	public void RemoveFirst() { }

	[Address(RVA = "0x100F6D8", Offset = "0x100F6D8", Length = "0x8C")]
	[Token(Token = "0x6000A2B")]
	public void RemoveLast() { }

	[Address(RVA = "0x100E954", Offset = "0x100E954", Length = "0xDC")]
	[Token(Token = "0x6000A1D")]
	private override void System.Collections.Generic.ICollection<T>.Add(T value) { }

	[Address(RVA = "0x100E94C", Offset = "0x100E94C", Length = "0x8")]
	[Token(Token = "0x6000A1C")]
	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	[Address(RVA = "0x100F490", Offset = "0x100F490", Length = "0x90")]
	[Token(Token = "0x6000A27")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0x1010138", Offset = "0x1010138", Length = "0x50C")]
	[Token(Token = "0x6000A35")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x10100C0", Offset = "0x10100C0", Length = "0x8")]
	[Token(Token = "0x6000A33")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x10100C8", Offset = "0x10100C8", Length = "0x70")]
	[Token(Token = "0x6000A34")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x1010644", Offset = "0x1010644", Length = "0x90")]
	[Token(Token = "0x6000A36")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x100FF58", Offset = "0x100FF58", Length = "0xB0")]
	[Token(Token = "0x6000A31")]
	internal void ValidateNewNode(LinkedListNode<T> node) { }

	[Address(RVA = "0x1010008", Offset = "0x1010008", Length = "0xB8")]
	[Token(Token = "0x6000A32")]
	internal void ValidateNode(LinkedListNode<T> node) { }

}

