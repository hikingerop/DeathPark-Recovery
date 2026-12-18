namespace System.Collections.Generic;

[Token(Token = "0x20005F1")]
internal class ObjectEqualityComparer : EqualityComparer<T>
{

	[Address(RVA = "0x1025A70", Offset = "0x1025A70", Length = "0x10")]
	[Token(Token = "0x6002CC4")]
	public ObjectEqualityComparer`1() { }

	[Address(RVA = "0x10250E0", Offset = "0x10250E0", Length = "0x1F8")]
	[Token(Token = "0x6002CBE")]
	public virtual bool Equals(T x, T y) { }

	[Address(RVA = "0x10259D8", Offset = "0x10259D8", Length = "0x60")]
	[Token(Token = "0x6002CC2")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x10252D8", Offset = "0x10252D8", Length = "0x15C")]
	[Token(Token = "0x6002CBF")]
	public virtual int GetHashCode(T obj) { }

	[Address(RVA = "0x1025A38", Offset = "0x1025A38", Length = "0x38")]
	[Token(Token = "0x6002CC3")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1025434", Offset = "0x1025434", Length = "0x2C0")]
	[Token(Token = "0x6002CC0")]
	internal virtual int IndexOf(T[] array, T value, int startIndex, int count) { }

	[Address(RVA = "0x10256F4", Offset = "0x10256F4", Length = "0x2E4")]
	[Token(Token = "0x6002CC1")]
	internal virtual int LastIndexOf(T[] array, T value, int startIndex, int count) { }

}

