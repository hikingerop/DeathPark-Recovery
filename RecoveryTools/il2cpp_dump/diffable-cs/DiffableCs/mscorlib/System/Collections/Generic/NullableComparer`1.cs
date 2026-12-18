namespace System.Collections.Generic;

[Token(Token = "0x20005EC")]
internal class NullableComparer : Comparer<Nullable`1<T>>
{

	[Address(RVA = "0x10234F0", Offset = "0x10234F0", Length = "0x10")]
	[Token(Token = "0x6002CA2")]
	public NullableComparer`1() { }

	[Address(RVA = "0x102322C", Offset = "0x102322C", Length = "0x22C")]
	[Token(Token = "0x6002C9F")]
	public virtual int Compare(Nullable<T> x, Nullable<T> y) { }

	[Address(RVA = "0x1023458", Offset = "0x1023458", Length = "0x60")]
	[Token(Token = "0x6002CA0")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x10234B8", Offset = "0x10234B8", Length = "0x38")]
	[Token(Token = "0x6002CA1")]
	public virtual int GetHashCode() { }

}

