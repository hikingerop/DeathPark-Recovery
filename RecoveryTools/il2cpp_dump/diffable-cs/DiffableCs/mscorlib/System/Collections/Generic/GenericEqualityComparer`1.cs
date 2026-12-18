namespace System.Collections.Generic;

[Token(Token = "0x20005EF")]
internal class GenericEqualityComparer : EqualityComparer<T>
{

	[Address(RVA = "0xFF27B4", Offset = "0xFF27B4", Length = "0x8")]
	[Token(Token = "0x6002CB6")]
	public GenericEqualityComparer`1() { }

	[Address(RVA = "0xFF1E64", Offset = "0xFF1E64", Length = "0x1E8")]
	[Token(Token = "0x6002CB0")]
	public virtual bool Equals(T x, T y) { }

	[Address(RVA = "0xFF271C", Offset = "0xFF271C", Length = "0x60")]
	[Token(Token = "0x6002CB4")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0xFF204C", Offset = "0xFF204C", Length = "0x15C")]
	[Token(Token = "0x6002CB1")]
	public virtual int GetHashCode(T obj) { }

	[Address(RVA = "0xFF277C", Offset = "0xFF277C", Length = "0x38")]
	[Token(Token = "0x6002CB5")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0xFF21A8", Offset = "0xFF21A8", Length = "0x2B0")]
	[Token(Token = "0x6002CB2")]
	internal virtual int IndexOf(T[] array, T value, int startIndex, int count) { }

	[Address(RVA = "0xFF2458", Offset = "0xFF2458", Length = "0x2C4")]
	[Token(Token = "0x6002CB3")]
	internal virtual int LastIndexOf(T[] array, T value, int startIndex, int count) { }

}

