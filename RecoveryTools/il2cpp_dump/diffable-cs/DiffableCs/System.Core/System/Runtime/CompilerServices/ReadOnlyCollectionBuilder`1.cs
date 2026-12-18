namespace System.Runtime.CompilerServices;

[DefaultMember("Item")]
[Token(Token = "0x2000250")]
public sealed class ReadOnlyCollectionBuilder : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection
{
	[Token(Token = "0x2000251")]
	private class Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400042C")]
		private readonly ReadOnlyCollectionBuilder<T> _builder; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400042D")]
		private readonly int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400042E")]
		private int _index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400042F")]
		private T _current; //Field offset: 0x0

		[Token(Token = "0x17000254")]
		public override T Current
		{
			[Address(RVA = "0xFDBD84", Offset = "0xFDBD84", Length = "0x40")]
			[Token(Token = "0x6000B6D")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000255")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFDBDC8", Offset = "0xFDBDC8", Length = "0x150")]
			[Token(Token = "0x6000B6F")]
			private get { } //Length: 336
		}

		[Address(RVA = "0xFDBC90", Offset = "0xFDBC90", Length = "0xF4")]
		[Token(Token = "0x6000B6C")]
		internal Enumerator(ReadOnlyCollectionBuilder<T> builder) { }

		[Address(RVA = "0xFDBDC4", Offset = "0xFDBDC4", Length = "0x4")]
		[Token(Token = "0x6000B6E")]
		public override void Dispose() { }

		[Address(RVA = "0xFDBD84", Offset = "0xFDBD84", Length = "0x40")]
		[Token(Token = "0x6000B6D")]
		public override T get_Current() { }

		[Address(RVA = "0xFDBF18", Offset = "0xFDBF18", Length = "0x2A8")]
		[Token(Token = "0x6000B70")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFDBDC8", Offset = "0xFDBDC8", Length = "0x150")]
		[Token(Token = "0x6000B6F")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFDC1C0", Offset = "0xFDC1C0", Length = "0xD4")]
		[Token(Token = "0x6000B71")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000429")]
	private T[] _items; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400042A")]
	private int _size; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400042B")]
	private int _version; //Field offset: 0x0

	[Token(Token = "0x1700024B")]
	public int Capacity
	{
		[Address(RVA = "0x103DCC4", Offset = "0x103DCC4", Length = "0x134")]
		[Token(Token = "0x6000B4C")]
		 set { } //Length: 308
	}

	[Token(Token = "0x1700024C")]
	public override int Count
	{
		[Address(RVA = "0x103DDF8", Offset = "0x103DDF8", Length = "0x8")]
		[Token(Token = "0x6000B4D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700024D")]
	public override T Item
	{
		[Address(RVA = "0x103E180", Offset = "0x103E180", Length = "0xAC")]
		[Token(Token = "0x6000B51")]
		 get { } //Length: 172
		[Address(RVA = "0x103E22C", Offset = "0x103E22C", Length = "0x100")]
		[Token(Token = "0x6000B52")]
		 set { } //Length: 256
	}

	[Token(Token = "0x1700024E")]
	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		[Address(RVA = "0x103E6F4", Offset = "0x103E6F4", Length = "0x8")]
		[Token(Token = "0x6000B57")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000252")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x103F430", Offset = "0x103F430", Length = "0x8")]
		[Token(Token = "0x6000B65")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000253")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x103F438", Offset = "0x103F438", Length = "0x4")]
		[Token(Token = "0x6000B66")]
		private get { } //Length: 4
	}

	[Token(Token = "0x17000250")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0x103EF64", Offset = "0x103EF64", Length = "0x8")]
		[Token(Token = "0x6000B60")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700024F")]
	private override bool System.Collections.IList.IsReadOnly
	{
		[Address(RVA = "0x103E880", Offset = "0x103E880", Length = "0x8")]
		[Token(Token = "0x6000B5B")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000251")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x103F07C", Offset = "0x103F07C", Length = "0x90")]
		[Token(Token = "0x6000B62")]
		private get { } //Length: 144
		[Address(RVA = "0x103F10C", Offset = "0x103F10C", Length = "0x258")]
		[Token(Token = "0x6000B63")]
		private set { } //Length: 600
	}

	[Address(RVA = "0x103DBAC", Offset = "0x103DBAC", Length = "0x88")]
	[Token(Token = "0x6000B4A")]
	public ReadOnlyCollectionBuilder`1() { }

	[Address(RVA = "0x103DC34", Offset = "0x103DC34", Length = "0x90")]
	[Token(Token = "0x6000B4B")]
	public ReadOnlyCollectionBuilder`1(int capacity) { }

	[Address(RVA = "0x103E32C", Offset = "0x103E32C", Length = "0x104")]
	[Token(Token = "0x6000B53")]
	public override void Add(T item) { }

	[Address(RVA = "0x103E430", Offset = "0x103E430", Length = "0x3C")]
	[Token(Token = "0x6000B54")]
	public override void Clear() { }

	[Address(RVA = "0x103E46C", Offset = "0x103E46C", Length = "0x268")]
	[Token(Token = "0x6000B55")]
	public override bool Contains(T item) { }

	[Address(RVA = "0x103E6D4", Offset = "0x103E6D4", Length = "0x20")]
	[Token(Token = "0x6000B56")]
	public override void CopyTo(T[] array, int arrayIndex) { }

	[Address(RVA = "0x103F5A4", Offset = "0x103F5A4", Length = "0x48")]
	[Token(Token = "0x6000B69")]
	private void EnsureCapacity(int min) { }

	[Address(RVA = "0x103DDF8", Offset = "0x103DDF8", Length = "0x8")]
	[Token(Token = "0x6000B4D")]
	public override int get_Count() { }

	[Address(RVA = "0x103E180", Offset = "0x103E180", Length = "0xAC")]
	[Token(Token = "0x6000B51")]
	public override T get_Item(int index) { }

	[Address(RVA = "0x103E80C", Offset = "0x103E80C", Length = "0x64")]
	[Token(Token = "0x6000B59")]
	public override IEnumerator<T> GetEnumerator() { }

	[Address(RVA = "0x103DE00", Offset = "0x103DE00", Length = "0xF4")]
	[Token(Token = "0x6000B4E")]
	public override int IndexOf(T item) { }

	[Address(RVA = "0x103DEF4", Offset = "0x103DEF4", Length = "0x16C")]
	[Token(Token = "0x6000B4F")]
	public override void Insert(int index, T item) { }

	[Address(RVA = "0x103F5EC", Offset = "0x103F5EC", Length = "0x130")]
	[Token(Token = "0x6000B6A")]
	private static bool IsCompatibleObject(object value) { }

	[Address(RVA = "0x103E6FC", Offset = "0x103E6FC", Length = "0x110")]
	[Token(Token = "0x6000B58")]
	public override bool Remove(T item) { }

	[Address(RVA = "0x103E060", Offset = "0x103E060", Length = "0x120")]
	[Token(Token = "0x6000B50")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0x103DCC4", Offset = "0x103DCC4", Length = "0x134")]
	[Token(Token = "0x6000B4C")]
	public void set_Capacity(int value) { }

	[Address(RVA = "0x103E22C", Offset = "0x103E22C", Length = "0x100")]
	[Token(Token = "0x6000B52")]
	public override void set_Item(int index, T value) { }

	[Address(RVA = "0x103E6F4", Offset = "0x103E6F4", Length = "0x8")]
	[Token(Token = "0x6000B57")]
	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	[Address(RVA = "0x103F364", Offset = "0x103F364", Length = "0xCC")]
	[Token(Token = "0x6000B64")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x103F430", Offset = "0x103F430", Length = "0x8")]
	[Token(Token = "0x6000B65")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x103F438", Offset = "0x103F438", Length = "0x4")]
	[Token(Token = "0x6000B66")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x103E870", Offset = "0x103E870", Length = "0x10")]
	[Token(Token = "0x6000B5A")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x103E888", Offset = "0x103E888", Length = "0x250")]
	[Token(Token = "0x6000B5C")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0x103EAD8", Offset = "0x103EAD8", Length = "0x11C")]
	[Token(Token = "0x6000B5D")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0x103EF64", Offset = "0x103EF64", Length = "0x8")]
	[Token(Token = "0x6000B60")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0x103E880", Offset = "0x103E880", Length = "0x8")]
	[Token(Token = "0x6000B5B")]
	private override bool System.Collections.IList.get_IsReadOnly() { }

	[Address(RVA = "0x103F07C", Offset = "0x103F07C", Length = "0x90")]
	[Token(Token = "0x6000B62")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0x103EBF4", Offset = "0x103EBF4", Length = "0x118")]
	[Token(Token = "0x6000B5E")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0x103ED0C", Offset = "0x103ED0C", Length = "0x258")]
	[Token(Token = "0x6000B5F")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0x103EF6C", Offset = "0x103EF6C", Length = "0x110")]
	[Token(Token = "0x6000B61")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0x103F10C", Offset = "0x103F10C", Length = "0x258")]
	[Token(Token = "0x6000B63")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

	[Address(RVA = "0x103F43C", Offset = "0x103F43C", Length = "0x68")]
	[Token(Token = "0x6000B67")]
	public T[] ToArray() { }

	[Address(RVA = "0x103F4A4", Offset = "0x103F4A4", Length = "0x100")]
	[Token(Token = "0x6000B68")]
	public ReadOnlyCollection<T> ToReadOnlyCollection() { }

	[Address(RVA = "0x103F71C", Offset = "0x103F71C", Length = "0x120")]
	[Token(Token = "0x6000B6B")]
	private static void ValidateNullValue(object value, string argument) { }

}

