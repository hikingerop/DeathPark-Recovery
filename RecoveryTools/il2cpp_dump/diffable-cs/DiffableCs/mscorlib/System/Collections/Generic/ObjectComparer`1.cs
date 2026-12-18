namespace System.Collections.Generic;

[Token(Token = "0x20005ED")]
internal class ObjectComparer : Comparer<T>
{

	[Address(RVA = "0x1024FBC", Offset = "0x1024FBC", Length = "0x10")]
	[Token(Token = "0x6002CA6")]
	public ObjectComparer`1() { }

	[Address(RVA = "0x1024DA4", Offset = "0x1024DA4", Length = "0x180")]
	[Token(Token = "0x6002CA3")]
	public virtual int Compare(T x, T y) { }

	[Address(RVA = "0x1024F24", Offset = "0x1024F24", Length = "0x60")]
	[Token(Token = "0x6002CA4")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1024F84", Offset = "0x1024F84", Length = "0x38")]
	[Token(Token = "0x6002CA5")]
	public virtual int GetHashCode() { }

}

