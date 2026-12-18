namespace System;

[ComVisible(True)]
[Token(Token = "0x20001AF")]
public abstract class ValueType
{

	[Address(RVA = "0x12EEA34", Offset = "0x12EEA34", Length = "0x8")]
	[Token(Token = "0x6001012")]
	protected ValueType() { }

	[Address(RVA = "0x12EEA40", Offset = "0x12EEA40", Length = "0x1B4")]
	[Token(Token = "0x6001014")]
	internal static bool DefaultEquals(object o1, object o2) { }

	[Address(RVA = "0x12EEBF4", Offset = "0x12EEBF4", Length = "0x4")]
	[Token(Token = "0x6001015")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12EEBFC", Offset = "0x12EEBFC", Length = "0x78")]
	[Token(Token = "0x6001017")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12EEA3C", Offset = "0x12EEA3C", Length = "0x4")]
	[Token(Token = "0x6001013")]
	private static bool InternalEquals(object o1, object o2, out Object[] fields) { }

	[Address(RVA = "0x12EEBF8", Offset = "0x12EEBF8", Length = "0x4")]
	[Token(Token = "0x6001016")]
	internal static int InternalGetHashCode(object o, out Object[] fields) { }

	[Address(RVA = "0x12EEC74", Offset = "0x12EEC74", Length = "0x28")]
	[Token(Token = "0x6001018")]
	public virtual string ToString() { }

}

