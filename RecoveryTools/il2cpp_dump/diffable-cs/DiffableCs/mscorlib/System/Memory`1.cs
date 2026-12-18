namespace System;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(MemoryDebugView`1))]
[IsReadOnly]
[Token(Token = "0x20000E4")]
public struct Memory : IEquatable<Memory`1<T>>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400036B")]
	private readonly object _object; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400036C")]
	private readonly int _index; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400036D")]
	private readonly int _length; //Field offset: 0x0

	[Token(Token = "0x1700008B")]
	public int Length
	{
		[Address(RVA = "0x101AEF8", Offset = "0x101AEF8", Length = "0xC")]
		[Token(Token = "0x6000836")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700008C")]
	public Span<T> Span
	{
		[Address(RVA = "0x101B148", Offset = "0x101B148", Length = "0x36C")]
		[Token(Token = "0x6000839")]
		 get { } //Length: 876
	}

	[Address(RVA = "0x101AB9C", Offset = "0x101AB9C", Length = "0x168")]
	[Token(Token = "0x6000831")]
	public Memory`1(T[] array) { }

	[Address(RVA = "0x101AD04", Offset = "0x101AD04", Length = "0x1A0")]
	[Token(Token = "0x6000832")]
	public Memory`1(T[] array, int start, int length) { }

	[Address(RVA = "0x101AEA4", Offset = "0x101AEA4", Length = "0xC")]
	[Token(Token = "0x6000833")]
	internal Memory`1(object obj, int start, int length) { }

	[Address(RVA = "0x101BB24", Offset = "0x101BB24", Length = "0xC")]
	[Token(Token = "0x600083F")]
	private static int CombineHashCodes(int left, int right) { }

	[Address(RVA = "0x101BB30", Offset = "0x101BB30", Length = "0x6C")]
	[Token(Token = "0x6000840")]
	private static int CombineHashCodes(int h1, int h2, int h3) { }

	[Address(RVA = "0x101B860", Offset = "0x101B860", Length = "0x1F4")]
	[Token(Token = "0x600083C")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x101BA54", Offset = "0x101BA54", Length = "0x34")]
	[Token(Token = "0x600083D")]
	public override bool Equals(Memory<T> other) { }

	[Address(RVA = "0x101AEF8", Offset = "0x101AEF8", Length = "0xC")]
	[Token(Token = "0x6000836")]
	public int get_Length() { }

	[Address(RVA = "0x101B148", Offset = "0x101B148", Length = "0x36C")]
	[Token(Token = "0x6000839")]
	public Span<T> get_Span() { }

	[Address(RVA = "0x101BA88", Offset = "0x101BA88", Length = "0x9C")]
	[Token(Token = "0x600083E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x101AEB0", Offset = "0x101AEB0", Length = "0x44")]
	[Token(Token = "0x6000834")]
	public static Memory<T> op_Implicit(T[] array) { }

	[Address(RVA = "0x101AEF4", Offset = "0x101AEF4", Length = "0x4")]
	[Token(Token = "0x6000835")]
	public static ReadOnlyMemory<T> op_Implicit(Memory<T> memory) { }

	[Address(RVA = "0x101B4B4", Offset = "0x101B4B4", Length = "0x33C")]
	[Token(Token = "0x600083A")]
	public MemoryHandle Pin() { }

	[Address(RVA = "0x101B0D0", Offset = "0x101B0D0", Length = "0x78")]
	[Token(Token = "0x6000838")]
	public Memory<T> Slice(int start, int length) { }

	[Address(RVA = "0x101B7F0", Offset = "0x101B7F0", Length = "0x70")]
	[Token(Token = "0x600083B")]
	public T[] ToArray() { }

	[Address(RVA = "0x101AF04", Offset = "0x101AF04", Length = "0x1CC")]
	[Token(Token = "0x6000837")]
	public virtual string ToString() { }

}

