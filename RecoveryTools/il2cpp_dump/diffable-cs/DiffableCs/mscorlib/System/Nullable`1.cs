namespace System;

[NonVersionable]
[Token(Token = "0x20000EF")]
public struct Nullable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000371")]
	private readonly bool hasValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000372")]
	internal T value; //Field offset: 0x0

	[Token(Token = "0x1700008E")]
	public bool HasValue
	{
		[Address(RVA = "0x102403C", Offset = "0x102403C", Length = "0x44")]
		[NonVersionable]
		[Token(Token = "0x6000870")]
		 get { } //Length: 68
	}

	[Token(Token = "0x1700008F")]
	public T Value
	{
		[Address(RVA = "0x1024080", Offset = "0x1024080", Length = "0xCC")]
		[Token(Token = "0x6000871")]
		 get { } //Length: 204
	}

	[Address(RVA = "0x1023F0C", Offset = "0x1023F0C", Length = "0x130")]
	[NonVersionable]
	[Token(Token = "0x600086F")]
	public Nullable`1(T value) { }

	[Address(RVA = "0x102478C", Offset = "0x102478C", Length = "0x1A0")]
	[Token(Token = "0x6000877")]
	private static object Box(Nullable<T> o) { }

	[Address(RVA = "0x10242A4", Offset = "0x10242A4", Length = "0x1A8")]
	[Token(Token = "0x6000874")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x102403C", Offset = "0x102403C", Length = "0x44")]
	[NonVersionable]
	[Token(Token = "0x6000870")]
	public bool get_HasValue() { }

	[Address(RVA = "0x1024080", Offset = "0x1024080", Length = "0xCC")]
	[Token(Token = "0x6000871")]
	public T get_Value() { }

	[Address(RVA = "0x102444C", Offset = "0x102444C", Length = "0x190")]
	[Token(Token = "0x6000875")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x102414C", Offset = "0x102414C", Length = "0x8C")]
	[NonVersionable]
	[Token(Token = "0x6000872")]
	public T GetValueOrDefault() { }

	[Address(RVA = "0x10241D8", Offset = "0x10241D8", Length = "0xCC")]
	[NonVersionable]
	[Token(Token = "0x6000873")]
	public T GetValueOrDefault(T defaultValue) { }

	[Address(RVA = "0x10245DC", Offset = "0x10245DC", Length = "0x1B0")]
	[Token(Token = "0x6000876")]
	public virtual string ToString() { }

	[Address(RVA = "0x102492C", Offset = "0x102492C", Length = "0x1DC")]
	[Token(Token = "0x6000878")]
	private static Nullable<T> Unbox(object o) { }

	[Address(RVA = "0x1024B08", Offset = "0x1024B08", Length = "0x29C")]
	[Token(Token = "0x6000879")]
	private static Nullable<T> UnboxExact(object o) { }

}

