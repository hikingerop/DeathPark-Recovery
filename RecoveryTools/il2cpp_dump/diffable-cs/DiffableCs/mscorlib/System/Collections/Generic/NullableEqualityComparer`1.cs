namespace System.Collections.Generic;

[Token(Token = "0x20005F0")]
internal class NullableEqualityComparer : EqualityComparer<Nullable`1<T>>
{

	[Address(RVA = "0x1023EFC", Offset = "0x1023EFC", Length = "0x10")]
	[Token(Token = "0x6002CBD")]
	public NullableEqualityComparer`1() { }

	[Address(RVA = "0x1023500", Offset = "0x1023500", Length = "0x238")]
	[Token(Token = "0x6002CB7")]
	public virtual bool Equals(Nullable<T> x, Nullable<T> y) { }

	[Address(RVA = "0x1023E64", Offset = "0x1023E64", Length = "0x60")]
	[Token(Token = "0x6002CBB")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1023738", Offset = "0x1023738", Length = "0xE0")]
	[Token(Token = "0x6002CB8")]
	public virtual int GetHashCode(Nullable<T> obj) { }

	[Address(RVA = "0x1023EC4", Offset = "0x1023EC4", Length = "0x38")]
	[Token(Token = "0x6002CBC")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1023818", Offset = "0x1023818", Length = "0x328")]
	[Token(Token = "0x6002CB9")]
	internal virtual int IndexOf(Nullable<T>[] array, Nullable<T> value, int startIndex, int count) { }

	[Address(RVA = "0x1023B40", Offset = "0x1023B40", Length = "0x324")]
	[Token(Token = "0x6002CBA")]
	internal virtual int LastIndexOf(Nullable<T>[] array, Nullable<T> value, int startIndex, int count) { }

}

