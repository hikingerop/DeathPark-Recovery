namespace System;

[Token(Token = "0x200012A")]
public struct ValueTuple : IEquatable<ValueTuple`3<T1, T2, T3>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple`3<T1, T2, T3>>, IValueTupleInternal, ITuple
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003E2")]
	public T1 Item1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003E3")]
	public T2 Item2; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003E4")]
	public T3 Item3; //Field offset: 0x0

	[Token(Token = "0x170000F5")]
	private override int System.Runtime.CompilerServices.ITuple.Length
	{
		[Address(RVA = "0x1094F98", Offset = "0x1094F98", Length = "0x8")]
		[Token(Token = "0x6000B74")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x109149C", Offset = "0x109149C", Length = "0x2C4")]
	[Token(Token = "0x6000B67")]
	public ValueTuple`3(T1 item1, T2 item2, T3 item3) { }

	[Address(RVA = "0x1092708", Offset = "0x1092708", Length = "0x54C")]
	[Token(Token = "0x6000B6C")]
	public override int CompareTo(ValueTuple<T1, T2, T3> other) { }

	[Address(RVA = "0x1091760", Offset = "0x1091760", Length = "0x18C")]
	[Token(Token = "0x6000B68")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x10918EC", Offset = "0x10918EC", Length = "0x564")]
	[Token(Token = "0x6000B69")]
	public override bool Equals(ValueTuple<T1, T2, T3> other) { }

	[Address(RVA = "0x1093398", Offset = "0x1093398", Length = "0x738")]
	[Token(Token = "0x6000B6E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1093B18", Offset = "0x1093B18", Length = "0x3E8")]
	[Token(Token = "0x6000B70")]
	private int GetHashCodeCore(IEqualityComparer comparer) { }

	[Address(RVA = "0x1092C54", Offset = "0x1092C54", Length = "0x744")]
	[Token(Token = "0x6000B6D")]
	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	[Address(RVA = "0x1091E50", Offset = "0x1091E50", Length = "0x684")]
	[Token(Token = "0x6000B6A")]
	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	[Address(RVA = "0x1093AD0", Offset = "0x1093AD0", Length = "0x48")]
	[Token(Token = "0x6000B6F")]
	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x10924D4", Offset = "0x10924D4", Length = "0x234")]
	[Token(Token = "0x6000B6B")]
	private override int System.IComparable.CompareTo(object other) { }

	[Address(RVA = "0x1093F00", Offset = "0x1093F00", Length = "0x48")]
	[Token(Token = "0x6000B71")]
	private override int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x1094784", Offset = "0x1094784", Length = "0x814")]
	[Token(Token = "0x6000B73")]
	private override string System.IValueTupleInternal.ToStringEnd() { }

	[Address(RVA = "0x1094F98", Offset = "0x1094F98", Length = "0x8")]
	[Token(Token = "0x6000B74")]
	private override int System.Runtime.CompilerServices.ITuple.get_Length() { }

	[Address(RVA = "0x1093F48", Offset = "0x1093F48", Length = "0x83C")]
	[Token(Token = "0x6000B72")]
	public virtual string ToString() { }

}

