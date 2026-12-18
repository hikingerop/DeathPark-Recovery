namespace System;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(SpanDebugView`1))]
[DefaultMember("Item")]
[IsByRefLike]
[IsReadOnly]
[NonVersionable]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x2000105")]
public struct Span
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400039B")]
	internal readonly ByReference<T> _pointer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400039C")]
	private readonly int _length; //Field offset: 0x0

	[Token(Token = "0x1700009F")]
	public T Item
	{
		[Address(RVA = "0x105A2FC", Offset = "0x105A2FC", Length = "0x5C")]
		[Intrinsic]
		[NonVersionable]
		[Token(Token = "0x6000982")]
		 get { } //Length: 92
	}

	[Token(Token = "0x170000A0")]
	public int Length
	{
		[Address(RVA = "0x105B4E8", Offset = "0x105B4E8", Length = "0x8")]
		[NonVersionable]
		[Token(Token = "0x600098D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1059F04", Offset = "0x1059F04", Length = "0x16C")]
	[Token(Token = "0x600097E")]
	public Span`1(T[] array) { }

	[Address(RVA = "0x105A070", Offset = "0x105A070", Length = "0x1C8")]
	[Token(Token = "0x600097F")]
	public Span`1(T[] array, int start, int length) { }

	[Address(RVA = "0x105A238", Offset = "0x105A238", Length = "0xB8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000980")]
	public Span`1(Void* pointer, int length) { }

	[Address(RVA = "0x105A2F0", Offset = "0x105A2F0", Length = "0xC")]
	[Token(Token = "0x6000981")]
	internal Span`1(ref T ptr, int length) { }

	[Address(RVA = "0x105A370", Offset = "0x105A370", Length = "0xC4")]
	[Token(Token = "0x6000984")]
	public void Clear() { }

	[Address(RVA = "0x105B00C", Offset = "0x105B00C", Length = "0x90")]
	[Token(Token = "0x6000986")]
	public void CopyTo(Span<T> destination) { }

	[Address(RVA = "0x105B4F0", Offset = "0x105B4F0", Length = "0x48")]
	[Obsolete("Equals() on Span will always throw an exception. Use == instead.")]
	[Token(Token = "0x600098E")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x105A434", Offset = "0x105A434", Length = "0xBD8")]
	[Token(Token = "0x6000985")]
	public void Fill(T value) { }

	[Address(RVA = "0x105A2FC", Offset = "0x105A2FC", Length = "0x5C")]
	[Intrinsic]
	[NonVersionable]
	[Token(Token = "0x6000982")]
	public T get_Item(int index) { }

	[Address(RVA = "0x105B4E8", Offset = "0x105B4E8", Length = "0x8")]
	[NonVersionable]
	[Token(Token = "0x600098D")]
	public int get_Length() { }

	[Address(RVA = "0x105B538", Offset = "0x105B538", Length = "0x48")]
	[Obsolete("GetHashCode() on Span will always throw an exception.")]
	[Token(Token = "0x600098F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x105A358", Offset = "0x105A358", Length = "0x18")]
	[Token(Token = "0x6000983")]
	public T GetPinnableReference() { }

	[Address(RVA = "0x105B580", Offset = "0x105B580", Length = "0x44")]
	[Token(Token = "0x6000990")]
	public static Span<T> op_Implicit(T[] array) { }

	[Address(RVA = "0x105B124", Offset = "0x105B124", Length = "0x3C")]
	[Token(Token = "0x6000988")]
	public static ReadOnlySpan<T> op_Implicit(Span<T> span) { }

	[Address(RVA = "0x105B34C", Offset = "0x105B34C", Length = "0x98")]
	[Token(Token = "0x600098B")]
	public Span<T> Slice(int start, int length) { }

	[Address(RVA = "0x105B2BC", Offset = "0x105B2BC", Length = "0x90")]
	[Token(Token = "0x600098A")]
	public Span<T> Slice(int start) { }

	[Address(RVA = "0x105B3E4", Offset = "0x105B3E4", Length = "0x104")]
	[Token(Token = "0x600098C")]
	public T[] ToArray() { }

	[Address(RVA = "0x105B160", Offset = "0x105B160", Length = "0x15C")]
	[Token(Token = "0x6000989")]
	public virtual string ToString() { }

	[Address(RVA = "0x105B09C", Offset = "0x105B09C", Length = "0x88")]
	[Token(Token = "0x6000987")]
	public bool TryCopyTo(Span<T> destination) { }

}

