namespace System.Collections.Generic;

[Token(Token = "0x20005EB")]
internal class GenericComparer : Comparer<T>
{

	[Address(RVA = "0xFF1E54", Offset = "0xFF1E54", Length = "0x10")]
	[Token(Token = "0x6002C9E")]
	public GenericComparer`1() { }

	[Address(RVA = "0xFF1BE0", Offset = "0xFF1BE0", Length = "0x1DC")]
	[Token(Token = "0x6002C9B")]
	public virtual int Compare(T x, T y) { }

	[Address(RVA = "0xFF1DBC", Offset = "0xFF1DBC", Length = "0x60")]
	[Token(Token = "0x6002C9C")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0xFF1E1C", Offset = "0xFF1E1C", Length = "0x38")]
	[Token(Token = "0x6002C9D")]
	public virtual int GetHashCode() { }

}

