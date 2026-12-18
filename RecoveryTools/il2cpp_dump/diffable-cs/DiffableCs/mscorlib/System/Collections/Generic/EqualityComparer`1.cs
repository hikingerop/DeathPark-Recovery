namespace System.Collections.Generic;

[Token(Token = "0x20005EE")]
[TypeDependency("System.Collections.Generic.ObjectEqualityComparer`1")]
public abstract class EqualityComparer : IEqualityComparer, IEqualityComparer<T>
{
	[Token(Token = "0x400180F")]
	private static EqualityComparer<T> defaultComparer; //Field offset: 0x0

	[Token(Token = "0x1700072D")]
	public static EqualityComparer<T> Default
	{
		[Address(RVA = "0xFE4EB8", Offset = "0xFE4EB8", Length = "0xE0")]
		[Token(Token = "0x6002CA7")]
		 get { } //Length: 224
	}

	[Address(RVA = "0xFE5C98", Offset = "0xFE5C98", Length = "0x8")]
	[Token(Token = "0x6002CAF")]
	protected EqualityComparer`1() { }

	[Address(RVA = "0xFE4F98", Offset = "0xFE4F98", Length = "0x6BC")]
	[Token(Token = "0x6002CA8")]
	private static EqualityComparer<T> CreateComparer() { }

	[Token(Token = "0x6002CA9")]
	public abstract bool Equals(T x, T y) { }

	[Address(RVA = "0xFE4EB8", Offset = "0xFE4EB8", Length = "0xE0")]
	[Token(Token = "0x6002CA7")]
	public static EqualityComparer<T> get_Default() { }

	[Token(Token = "0x6002CAA")]
	public abstract int GetHashCode(T obj) { }

	[Address(RVA = "0xFE5654", Offset = "0xFE5654", Length = "0x1A4")]
	[Token(Token = "0x6002CAB")]
	internal override int IndexOf(T[] array, T value, int startIndex, int count) { }

	[Address(RVA = "0xFE57F8", Offset = "0xFE57F8", Length = "0x1B0")]
	[Token(Token = "0x6002CAC")]
	internal override int LastIndexOf(T[] array, T value, int startIndex, int count) { }

	[Address(RVA = "0xFE5AD0", Offset = "0xFE5AD0", Length = "0x1C8")]
	[Token(Token = "0x6002CAE")]
	private override bool System.Collections.IEqualityComparer.Equals(object x, object y) { }

	[Address(RVA = "0xFE59A8", Offset = "0xFE59A8", Length = "0x128")]
	[Token(Token = "0x6002CAD")]
	private override int System.Collections.IEqualityComparer.GetHashCode(object obj) { }

}

