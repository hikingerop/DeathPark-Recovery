namespace System;

[Token(Token = "0x2000129")]
public struct ValueTuple : IEquatable<ValueTuple`2<T1, T2>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple`2<T1, T2>>, IValueTupleInternal, ITuple
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003E0")]
	public T1 Item1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003E1")]
	public T2 Item2; //Field offset: 0x0

	[Token(Token = "0x170000F4")]
	private override int System.Runtime.CompilerServices.ITuple.Length
	{
		[Address(RVA = "0x1091494", Offset = "0x1091494", Length = "0x8")]
		[Token(Token = "0x6000B66")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x108E990", Offset = "0x108E990", Length = "0x1F0")]
	[Token(Token = "0x6000B59")]
	public ValueTuple`2(T1 item1, T2 item2) { }

	[Address(RVA = "0x108F800", Offset = "0x108F800", Length = "0x3C0")]
	[Token(Token = "0x6000B5E")]
	public override int CompareTo(ValueTuple<T1, T2> other) { }

	[Address(RVA = "0x108EB80", Offset = "0x108EB80", Length = "0x18C")]
	[Token(Token = "0x6000B5A")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x108ED0C", Offset = "0x108ED0C", Length = "0x3D0")]
	[Token(Token = "0x6000B5B")]
	public override bool Equals(ValueTuple<T1, T2> other) { }

	[Address(RVA = "0x1090160", Offset = "0x1090160", Length = "0x4D0")]
	[Token(Token = "0x6000B60")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1090678", Offset = "0x1090678", Length = "0x2CC")]
	[Token(Token = "0x6000B62")]
	private int GetHashCodeCore(IEqualityComparer comparer) { }

	[Address(RVA = "0x108FBC0", Offset = "0x108FBC0", Length = "0x5A0")]
	[Token(Token = "0x6000B5F")]
	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	[Address(RVA = "0x108F0DC", Offset = "0x108F0DC", Length = "0x4F0")]
	[Token(Token = "0x6000B5C")]
	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	[Address(RVA = "0x1090630", Offset = "0x1090630", Length = "0x48")]
	[Token(Token = "0x6000B61")]
	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x108F5CC", Offset = "0x108F5CC", Length = "0x234")]
	[Token(Token = "0x6000B5D")]
	private override int System.IComparable.CompareTo(object other) { }

	[Address(RVA = "0x1090944", Offset = "0x1090944", Length = "0x48")]
	[Token(Token = "0x6000B63")]
	private override int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x1090F80", Offset = "0x1090F80", Length = "0x514")]
	[Token(Token = "0x6000B65")]
	private override string System.IValueTupleInternal.ToStringEnd() { }

	[Address(RVA = "0x1091494", Offset = "0x1091494", Length = "0x8")]
	[Token(Token = "0x6000B66")]
	private override int System.Runtime.CompilerServices.ITuple.get_Length() { }

	[Address(RVA = "0x109098C", Offset = "0x109098C", Length = "0x5F4")]
	[Token(Token = "0x6000B64")]
	public virtual string ToString() { }

}

