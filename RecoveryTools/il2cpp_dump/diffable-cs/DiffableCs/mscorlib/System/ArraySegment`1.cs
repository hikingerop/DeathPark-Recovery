namespace System;

[DefaultMember("Item")]
[IsReadOnly]
[Token(Token = "0x200008D")]
public struct ArraySegment : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	[Token(Token = "0x200008E")]
	internal struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001E1")]
		private readonly T[] _array; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001E2")]
		private readonly int _start; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001E3")]
		private readonly int _end; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001E4")]
		private int _current; //Field offset: 0x0

		[Token(Token = "0x17000058")]
		public override T Current
		{
			[Address(RVA = "0xFD72A8", Offset = "0xFD72A8", Length = "0xB0")]
			[Token(Token = "0x60003D2")]
			 get { } //Length: 176
		}

		[Token(Token = "0x17000059")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFD7358", Offset = "0xFD7358", Length = "0xE4")]
			[Token(Token = "0x60003D3")]
			private get { } //Length: 228
		}

		[Address(RVA = "0xFD7194", Offset = "0xFD7194", Length = "0xEC")]
		[Token(Token = "0x60003D0")]
		internal Enumerator(ArraySegment<T> arraySegment) { }

		[Address(RVA = "0xFD744C", Offset = "0xFD744C", Length = "0x4")]
		[Token(Token = "0x60003D5")]
		public override void Dispose() { }

		[Address(RVA = "0xFD72A8", Offset = "0xFD72A8", Length = "0xB0")]
		[Token(Token = "0x60003D2")]
		public override T get_Current() { }

		[Address(RVA = "0xFD7280", Offset = "0xFD7280", Length = "0x28")]
		[Token(Token = "0x60003D1")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFD7358", Offset = "0xFD7358", Length = "0xE4")]
		[Token(Token = "0x60003D3")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFD743C", Offset = "0xFD743C", Length = "0x10")]
		[Token(Token = "0x60003D4")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x40001DD")]
	private static readonly ArraySegment<T> <Empty>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001DE")]
	private readonly T[] _array; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001DF")]
	private readonly int _offset; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001E0")]
	private readonly int _count; //Field offset: 0x0

	[Token(Token = "0x17000052")]
	public T[] Array
	{
		[Address(RVA = "0xF86968", Offset = "0xF86968", Length = "0x8")]
		[Token(Token = "0x60003B9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000054")]
	public override int Count
	{
		[Address(RVA = "0xF86978", Offset = "0xF86978", Length = "0x8")]
		[Token(Token = "0x60003BB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000051")]
	public static ArraySegment<T> Empty
	{
		[Address(RVA = "0xF8685C", Offset = "0xF8685C", Length = "0x7C")]
		[CompilerGenerated]
		[Token(Token = "0x60003B6")]
		 get { } //Length: 124
	}

	[Token(Token = "0x17000053")]
	public int Offset
	{
		[Address(RVA = "0xF86970", Offset = "0xF86970", Length = "0x8")]
		[Token(Token = "0x60003BA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000057")]
	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		[Address(RVA = "0xF872E4", Offset = "0xF872E4", Length = "0x8")]
		[Token(Token = "0x60003C7")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000055")]
	private override T System.Collections.Generic.IList<T>.Item
	{
		[Address(RVA = "0xF86CF8", Offset = "0xF86CF8", Length = "0x124")]
		[Token(Token = "0x60003C1")]
		private get { } //Length: 292
		[Address(RVA = "0xF86E1C", Offset = "0xF86E1C", Length = "0x194")]
		[Token(Token = "0x60003C2")]
		private set { } //Length: 404
	}

	[Token(Token = "0x17000056")]
	private override T System.Collections.Generic.IReadOnlyList<T>.Item
	{
		[Address(RVA = "0xF871C0", Offset = "0xF871C0", Length = "0x124")]
		[Token(Token = "0x60003C6")]
		private get { } //Length: 292
	}

	[Address(RVA = "0xF87690", Offset = "0xF87690", Length = "0xEC")]
	[Token(Token = "0x60003CF")]
	private static ArraySegment`1() { }

	[Address(RVA = "0xF868D8", Offset = "0xF868D8", Length = "0x30")]
	[Token(Token = "0x60003B7")]
	public ArraySegment`1(T[] array) { }

	[Address(RVA = "0xF86908", Offset = "0xF86908", Length = "0x60")]
	[Token(Token = "0x60003B8")]
	public ArraySegment`1(T[] array, int offset, int count) { }

	[Address(RVA = "0xF86AE0", Offset = "0xF86AE0", Length = "0xA8")]
	[Token(Token = "0x60003BE")]
	public override void CopyTo(T[] destination, int destinationIndex) { }

	[Address(RVA = "0xF86CC4", Offset = "0xF86CC4", Length = "0x34")]
	[Token(Token = "0x60003C0")]
	public bool Equals(ArraySegment<T> obj) { }

	[Address(RVA = "0xF86B88", Offset = "0xF86B88", Length = "0x13C")]
	[Token(Token = "0x60003BF")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0xF86968", Offset = "0xF86968", Length = "0x8")]
	[Token(Token = "0x60003B9")]
	public T[] get_Array() { }

	[Address(RVA = "0xF86978", Offset = "0xF86978", Length = "0x8")]
	[Token(Token = "0x60003BB")]
	public override int get_Count() { }

	[Address(RVA = "0xF8685C", Offset = "0xF8685C", Length = "0x7C")]
	[CompilerGenerated]
	[Token(Token = "0x60003B6")]
	public static ArraySegment<T> get_Empty() { }

	[Address(RVA = "0xF86970", Offset = "0xF86970", Length = "0x8")]
	[Token(Token = "0x60003BA")]
	public int get_Offset() { }

	[Address(RVA = "0xF86980", Offset = "0xF86980", Length = "0xBC")]
	[Token(Token = "0x60003BC")]
	public Enumerator<T> GetEnumerator() { }

	[Address(RVA = "0xF86A3C", Offset = "0xF86A3C", Length = "0xA4")]
	[Token(Token = "0x60003BD")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0xF872EC", Offset = "0xF872EC", Length = "0x8")]
	[Token(Token = "0x60003C8")]
	private override void System.Collections.Generic.ICollection<T>.Add(T item) { }

	[Address(RVA = "0xF872F4", Offset = "0xF872F4", Length = "0x8")]
	[Token(Token = "0x60003C9")]
	private override void System.Collections.Generic.ICollection<T>.Clear() { }

	[Address(RVA = "0xF872FC", Offset = "0xF872FC", Length = "0x1EC")]
	[Token(Token = "0x60003CA")]
	private override bool System.Collections.Generic.ICollection<T>.Contains(T item) { }

	[Address(RVA = "0xF872E4", Offset = "0xF872E4", Length = "0x8")]
	[Token(Token = "0x60003C7")]
	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	[Address(RVA = "0xF874E8", Offset = "0xF874E8", Length = "0x18")]
	[Token(Token = "0x60003CB")]
	private override bool System.Collections.Generic.ICollection<T>.Remove(T item) { }

	[Address(RVA = "0xF87500", Offset = "0xF87500", Length = "0xBC")]
	[Token(Token = "0x60003CC")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0xF86CF8", Offset = "0xF86CF8", Length = "0x124")]
	[Token(Token = "0x60003C1")]
	private override T System.Collections.Generic.IList<T>.get_Item(int index) { }

	[Address(RVA = "0xF86FB0", Offset = "0xF86FB0", Length = "0x200")]
	[Token(Token = "0x60003C3")]
	private override int System.Collections.Generic.IList<T>.IndexOf(T item) { }

	[Address(RVA = "0xF871B0", Offset = "0xF871B0", Length = "0x8")]
	[Token(Token = "0x60003C4")]
	private override void System.Collections.Generic.IList<T>.Insert(int index, T item) { }

	[Address(RVA = "0xF871B8", Offset = "0xF871B8", Length = "0x8")]
	[Token(Token = "0x60003C5")]
	private override void System.Collections.Generic.IList<T>.RemoveAt(int index) { }

	[Address(RVA = "0xF86E1C", Offset = "0xF86E1C", Length = "0x194")]
	[Token(Token = "0x60003C2")]
	private override void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }

	[Address(RVA = "0xF871C0", Offset = "0xF871C0", Length = "0x124")]
	[Token(Token = "0x60003C6")]
	private override T System.Collections.Generic.IReadOnlyList<T>.get_Item(int index) { }

	[Address(RVA = "0xF875BC", Offset = "0xF875BC", Length = "0xBC")]
	[Token(Token = "0x60003CD")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xF87678", Offset = "0xF87678", Length = "0x18")]
	[Token(Token = "0x60003CE")]
	private void ThrowInvalidOperationIfDefault() { }

}

