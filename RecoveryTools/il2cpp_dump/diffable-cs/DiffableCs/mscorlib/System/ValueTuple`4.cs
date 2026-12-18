namespace System;

[Token(Token = "0x200012B")]
public struct ValueTuple : IEquatable<ValueTuple`4<T1, T2, T3, T4>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple`4<T1, T2, T3, T4>>, IValueTupleInternal, ITuple
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003E5")]
	public T1 Item1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003E6")]
	public T2 Item2; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003E7")]
	public T3 Item3; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003E8")]
	public T4 Item4; //Field offset: 0x0

	[Token(Token = "0x170000F6")]
	private override int System.Runtime.CompilerServices.ITuple.Length
	{
		[Address(RVA = "0x10999F4", Offset = "0x10999F4", Length = "0x8")]
		[Token(Token = "0x6000B82")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x1094FA0", Offset = "0x1094FA0", Length = "0x394")]
	[Token(Token = "0x6000B75")]
	public ValueTuple`4(T1 item1, T2 item2, T3 item3, T4 item4) { }

	[Address(RVA = "0x10965AC", Offset = "0x10965AC", Length = "0x6D8")]
	[Token(Token = "0x6000B7A")]
	public override int CompareTo(ValueTuple<T1, T2, T3, T4> other) { }

	[Address(RVA = "0x1095334", Offset = "0x1095334", Length = "0x18C")]
	[Token(Token = "0x6000B76")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x10954C0", Offset = "0x10954C0", Length = "0x6EC")]
	[Token(Token = "0x6000B77")]
	public override bool Equals(ValueTuple<T1, T2, T3, T4> other) { }

	[Address(RVA = "0x109756C", Offset = "0x109756C", Length = "0x988")]
	[Token(Token = "0x6000B7C")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1097F3C", Offset = "0x1097F3C", Length = "0x50C")]
	[Token(Token = "0x6000B7E")]
	private int GetHashCodeCore(IEqualityComparer comparer) { }

	[Address(RVA = "0x1096C84", Offset = "0x1096C84", Length = "0x8E8")]
	[Token(Token = "0x6000B7B")]
	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	[Address(RVA = "0x1095BAC", Offset = "0x1095BAC", Length = "0x7CC")]
	[Token(Token = "0x6000B78")]
	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	[Address(RVA = "0x1097EF4", Offset = "0x1097EF4", Length = "0x48")]
	[Token(Token = "0x6000B7D")]
	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x1096378", Offset = "0x1096378", Length = "0x234")]
	[Token(Token = "0x6000B79")]
	private override int System.IComparable.CompareTo(object other) { }

	[Address(RVA = "0x1098448", Offset = "0x1098448", Length = "0x48")]
	[Token(Token = "0x6000B7F")]
	private override int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x1098F3C", Offset = "0x1098F3C", Length = "0xAB8")]
	[Token(Token = "0x6000B81")]
	private override string System.IValueTupleInternal.ToStringEnd() { }

	[Address(RVA = "0x10999F4", Offset = "0x10999F4", Length = "0x8")]
	[Token(Token = "0x6000B82")]
	private override int System.Runtime.CompilerServices.ITuple.get_Length() { }

	[Address(RVA = "0x1098490", Offset = "0x1098490", Length = "0xAAC")]
	[Token(Token = "0x6000B80")]
	public virtual string ToString() { }

}

