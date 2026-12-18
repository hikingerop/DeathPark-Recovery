namespace System.Collections.Generic;

[Token(Token = "0x20005EA")]
[TypeDependency("System.Collections.Generic.ObjectComparer`1")]
public abstract class Comparer : IComparer, IComparer<T>
{
	[Token(Token = "0x400180E")]
	private static Comparer<T> defaultComparer; //Field offset: 0x0

	[Token(Token = "0x1700072C")]
	public static Comparer<T> Default
	{
		[Address(RVA = "0xFA99C0", Offset = "0xFA99C0", Length = "0xE0")]
		[Token(Token = "0x6002C96")]
		 get { } //Length: 224
	}

	[Address(RVA = "0xFAA068", Offset = "0xFAA068", Length = "0x8")]
	[Token(Token = "0x6002C9A")]
	protected Comparer`1() { }

	[Token(Token = "0x6002C98")]
	public abstract int Compare(T x, T y) { }

	[Address(RVA = "0xFA9AA0", Offset = "0xFA9AA0", Length = "0x408")]
	[Token(Token = "0x6002C97")]
	private static Comparer<T> CreateComparer() { }

	[Address(RVA = "0xFA99C0", Offset = "0xFA99C0", Length = "0xE0")]
	[Token(Token = "0x6002C96")]
	public static Comparer<T> get_Default() { }

	[Address(RVA = "0xFA9EA8", Offset = "0xFA9EA8", Length = "0x1C0")]
	[Token(Token = "0x6002C99")]
	private override int System.Collections.IComparer.Compare(object x, object y) { }

}

