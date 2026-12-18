namespace System;

[Token(Token = "0x2000127")]
public struct ValueTuple : IEquatable<ValueTuple>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple>, IValueTupleInternal, ITuple
{

	[Token(Token = "0x170000F2")]
	private override int System.Runtime.CompilerServices.ITuple.Length
	{
		[Address(RVA = "0x12B5FC0", Offset = "0x12B5FC0", Length = "0x8")]
		[Token(Token = "0x6000B43")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x12B6344", Offset = "0x12B6344", Length = "0xC0")]
	[Token(Token = "0x6000B4B")]
	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5, int h6, int h7, int h8) { }

	[Address(RVA = "0x12B61EC", Offset = "0x12B61EC", Length = "0xA8")]
	[Token(Token = "0x6000B49")]
	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5, int h6) { }

	[Address(RVA = "0x12B6154", Offset = "0x12B6154", Length = "0x98")]
	[Token(Token = "0x6000B48")]
	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5) { }

	[Address(RVA = "0x12B60C4", Offset = "0x12B60C4", Length = "0x90")]
	[Token(Token = "0x6000B47")]
	internal static int CombineHashCodes(int h1, int h2, int h3, int h4) { }

	[Address(RVA = "0x12B6044", Offset = "0x12B6044", Length = "0x80")]
	[Token(Token = "0x6000B46")]
	internal static int CombineHashCodes(int h1, int h2, int h3) { }

	[Address(RVA = "0x12B5FC8", Offset = "0x12B5FC8", Length = "0x7C")]
	[Token(Token = "0x6000B45")]
	internal static int CombineHashCodes(int h1, int h2) { }

	[Address(RVA = "0x12B6294", Offset = "0x12B6294", Length = "0xB0")]
	[Token(Token = "0x6000B4A")]
	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5, int h6, int h7) { }

	[Address(RVA = "0x12B5E0C", Offset = "0x12B5E0C", Length = "0x8")]
	[Token(Token = "0x6000B3C")]
	public override int CompareTo(ValueTuple other) { }

	[Address(RVA = "0xF5E4A4", Offset = "0xF5E4A4", Length = "0x1AC")]
	[Token(Token = "0x6000B44")]
	public static ValueTuple<T1, T2> Create(T1 item1, T2 item2) { }

	[Address(RVA = "0x12B5C38", Offset = "0x12B5C38", Length = "0x5C")]
	[Token(Token = "0x6000B38")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12B5C94", Offset = "0x12B5C94", Length = "0x8")]
	[Token(Token = "0x6000B39")]
	public override bool Equals(ValueTuple other) { }

	[Address(RVA = "0x12B5F28", Offset = "0x12B5F28", Length = "0x8")]
	[Token(Token = "0x6000B3E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12B5E14", Offset = "0x12B5E14", Length = "0x114")]
	[Token(Token = "0x6000B3D")]
	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	[Address(RVA = "0x12B5C9C", Offset = "0x12B5C9C", Length = "0x5C")]
	[Token(Token = "0x6000B3A")]
	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	[Address(RVA = "0x12B5F30", Offset = "0x12B5F30", Length = "0x8")]
	[Token(Token = "0x6000B3F")]
	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x12B5CF8", Offset = "0x12B5CF8", Length = "0x114")]
	[Token(Token = "0x6000B3B")]
	private override int System.IComparable.CompareTo(object other) { }

	[Address(RVA = "0x12B5F38", Offset = "0x12B5F38", Length = "0x8")]
	[Token(Token = "0x6000B40")]
	private override int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x12B5F80", Offset = "0x12B5F80", Length = "0x40")]
	[Token(Token = "0x6000B42")]
	private override string System.IValueTupleInternal.ToStringEnd() { }

	[Address(RVA = "0x12B5FC0", Offset = "0x12B5FC0", Length = "0x8")]
	[Token(Token = "0x6000B43")]
	private override int System.Runtime.CompilerServices.ITuple.get_Length() { }

	[Address(RVA = "0x12B5F40", Offset = "0x12B5F40", Length = "0x40")]
	[Token(Token = "0x6000B41")]
	public virtual string ToString() { }

}

