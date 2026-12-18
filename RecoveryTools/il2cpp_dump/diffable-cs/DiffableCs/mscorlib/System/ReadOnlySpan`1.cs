namespace System;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(SpanDebugView`1))]
[DefaultMember("Item")]
[IsByRefLike]
[IsReadOnly]
[NonVersionable]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x20000FF")]
public struct ReadOnlySpan
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000395")]
	internal readonly ByReference<T> _pointer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000396")]
	private readonly int _length; //Field offset: 0x0

	[Token(Token = "0x1700009E")]
	public static ReadOnlySpan<T> Empty
	{
		[Address(RVA = "0x10444C0", Offset = "0x10444C0", Length = "0xC")]
		[Token(Token = "0x6000934")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700009D")]
	public bool IsEmpty
	{
		[Address(RVA = "0x10443E0", Offset = "0x10443E0", Length = "0x10")]
		[NonVersionable]
		[Token(Token = "0x6000930")]
		 get { } //Length: 16
	}

	[IsReadOnly]
	[Token(Token = "0x1700009B")]
	public T Item
	{
		[Address(RVA = "0x1043EC4", Offset = "0x1043EC4", Length = "0x5C")]
		[Intrinsic]
		[NonVersionable]
		[Token(Token = "0x6000927")]
		 get { } //Length: 92
	}

	[Token(Token = "0x1700009C")]
	public int Length
	{
		[Address(RVA = "0x10443D8", Offset = "0x10443D8", Length = "0x8")]
		[NonVersionable]
		[Token(Token = "0x600092F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1043D48", Offset = "0x1043D48", Length = "0x20")]
	[Token(Token = "0x6000923")]
	public ReadOnlySpan`1(T[] array) { }

	[Address(RVA = "0x1043D68", Offset = "0x1043D68", Length = "0x98")]
	[Token(Token = "0x6000924")]
	public ReadOnlySpan`1(T[] array, int start, int length) { }

	[Address(RVA = "0x1043E00", Offset = "0x1043E00", Length = "0xB8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000925")]
	public ReadOnlySpan`1(Void* pointer, int length) { }

	[Address(RVA = "0x1043EB8", Offset = "0x1043EB8", Length = "0xC")]
	[Token(Token = "0x6000926")]
	internal ReadOnlySpan`1(ref T ptr, int length) { }

	[Address(RVA = "0x1043F38", Offset = "0x1043F38", Length = "0x90")]
	[Token(Token = "0x6000929")]
	public void CopyTo(Span<T> destination) { }

	[Address(RVA = "0x10443F0", Offset = "0x10443F0", Length = "0x48")]
	[Obsolete("Equals() on ReadOnlySpan will always throw an exception. Use == instead.")]
	[Token(Token = "0x6000931")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x10444C0", Offset = "0x10444C0", Length = "0xC")]
	[Token(Token = "0x6000934")]
	public static ReadOnlySpan<T> get_Empty() { }

	[Address(RVA = "0x10443E0", Offset = "0x10443E0", Length = "0x10")]
	[NonVersionable]
	[Token(Token = "0x6000930")]
	public bool get_IsEmpty() { }

	[Address(RVA = "0x1043EC4", Offset = "0x1043EC4", Length = "0x5C")]
	[Intrinsic]
	[NonVersionable]
	[Token(Token = "0x6000927")]
	public T get_Item(int index) { }

	[Address(RVA = "0x10443D8", Offset = "0x10443D8", Length = "0x8")]
	[NonVersionable]
	[Token(Token = "0x600092F")]
	public int get_Length() { }

	[Address(RVA = "0x1044438", Offset = "0x1044438", Length = "0x48")]
	[Obsolete("GetHashCode() on ReadOnlySpan will always throw an exception.")]
	[Token(Token = "0x6000932")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1043F20", Offset = "0x1043F20", Length = "0x18")]
	[Token(Token = "0x6000928")]
	public T GetPinnableReference() { }

	[Address(RVA = "0x1044480", Offset = "0x1044480", Length = "0x40")]
	[Token(Token = "0x6000933")]
	public static ReadOnlySpan<T> op_Implicit(T[] array) { }

	[Address(RVA = "0x10441AC", Offset = "0x10441AC", Length = "0x90")]
	[Token(Token = "0x600092C")]
	public ReadOnlySpan<T> Slice(int start) { }

	[Address(RVA = "0x104423C", Offset = "0x104423C", Length = "0x98")]
	[Token(Token = "0x600092D")]
	public ReadOnlySpan<T> Slice(int start, int length) { }

	[Address(RVA = "0x10442D4", Offset = "0x10442D4", Length = "0x104")]
	[Token(Token = "0x600092E")]
	public T[] ToArray() { }

	[Address(RVA = "0x1044050", Offset = "0x1044050", Length = "0x15C")]
	[Token(Token = "0x600092B")]
	public virtual string ToString() { }

	[Address(RVA = "0x1043FC8", Offset = "0x1043FC8", Length = "0x88")]
	[Token(Token = "0x600092A")]
	public bool TryCopyTo(Span<T> destination) { }

}

