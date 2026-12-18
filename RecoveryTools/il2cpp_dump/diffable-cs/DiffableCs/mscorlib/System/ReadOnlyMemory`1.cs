namespace System;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(MemoryDebugView`1))]
[IsReadOnly]
[Token(Token = "0x20000FE")]
public struct ReadOnlyMemory : IEquatable<ReadOnlyMemory`1<T>>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000392")]
	private readonly object _object; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000393")]
	private readonly int _index; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000394")]
	private readonly int _length; //Field offset: 0x0

	[Token(Token = "0x17000099")]
	public int Length
	{
		[Address(RVA = "0x1042EE0", Offset = "0x1042EE0", Length = "0xC")]
		[Token(Token = "0x600091A")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700009A")]
	public ReadOnlySpan<T> Span
	{
		[Address(RVA = "0x10430B8", Offset = "0x10430B8", Length = "0x3D8")]
		[Token(Token = "0x600091C")]
		 get { } //Length: 984
	}

	[Address(RVA = "0x1042E74", Offset = "0x1042E74", Length = "0x6C")]
	[Token(Token = "0x6000919")]
	public ReadOnlyMemory`1(T[] array, int start, int length) { }

	[Address(RVA = "0x1043750", Offset = "0x1043750", Length = "0xC")]
	[Token(Token = "0x6000920")]
	private static int CombineHashCodes(int left, int right) { }

	[Address(RVA = "0x104375C", Offset = "0x104375C", Length = "0x6C")]
	[Token(Token = "0x6000921")]
	private static int CombineHashCodes(int h1, int h2, int h3) { }

	[Address(RVA = "0x1043490", Offset = "0x1043490", Length = "0x1F0")]
	[Token(Token = "0x600091D")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1043680", Offset = "0x1043680", Length = "0x34")]
	[Token(Token = "0x600091E")]
	public override bool Equals(ReadOnlyMemory<T> other) { }

	[Address(RVA = "0x1042EE0", Offset = "0x1042EE0", Length = "0xC")]
	[Token(Token = "0x600091A")]
	public int get_Length() { }

	[Address(RVA = "0x10430B8", Offset = "0x10430B8", Length = "0x3D8")]
	[Token(Token = "0x600091C")]
	public ReadOnlySpan<T> get_Span() { }

	[Address(RVA = "0x10436B4", Offset = "0x10436B4", Length = "0x9C")]
	[Token(Token = "0x600091F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x10437C8", Offset = "0x10437C8", Length = "0x1C")]
	[Token(Token = "0x6000922")]
	internal object GetObjectStartLength(out int start, out int length) { }

	[Address(RVA = "0x1042EEC", Offset = "0x1042EEC", Length = "0x1CC")]
	[Token(Token = "0x600091B")]
	public virtual string ToString() { }

}

