namespace System;

[Token(Token = "0x200012C")]
public struct ValueTuple : IEquatable<ValueTuple`5<T1, T2, T3, T4, T5>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple`5<T1, T2, T3, T4, T5>>, IValueTupleInternal, ITuple
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003E9")]
	public T1 Item1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003EA")]
	public T2 Item2; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003EB")]
	public T3 Item3; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003EC")]
	public T4 Item4; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003ED")]
	public T5 Item5; //Field offset: 0x0

	[Token(Token = "0x170000F7")]
	private override int System.Runtime.CompilerServices.ITuple.Length
	{
		[Address(RVA = "0x109F31C", Offset = "0x109F31C", Length = "0x8")]
		[Token(Token = "0x6000B90")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x10999FC", Offset = "0x10999FC", Length = "0x470")]
	[Token(Token = "0x6000B83")]
	public ValueTuple`5(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5) { }

	[Address(RVA = "0x109B3C4", Offset = "0x109B3C4", Length = "0x84C")]
	[Token(Token = "0x6000B88")]
	public override int CompareTo(ValueTuple<T1, T2, T3, T4, T5> other) { }

	[Address(RVA = "0x1099E6C", Offset = "0x1099E6C", Length = "0x18C")]
	[Token(Token = "0x6000B84")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1099FF8", Offset = "0x1099FF8", Length = "0x880")]
	[Token(Token = "0x6000B85")]
	public override bool Equals(ValueTuple<T1, T2, T3, T4, T5> other) { }

	[Address(RVA = "0x109C654", Offset = "0x109C654", Length = "0xBDC")]
	[Token(Token = "0x6000B8A")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x109D278", Offset = "0x109D278", Length = "0x624")]
	[Token(Token = "0x6000B8C")]
	private int GetHashCodeCore(IEqualityComparer comparer) { }

	[Address(RVA = "0x109BC10", Offset = "0x109BC10", Length = "0xA44")]
	[Token(Token = "0x6000B89")]
	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	[Address(RVA = "0x109A878", Offset = "0x109A878", Length = "0x918")]
	[Token(Token = "0x6000B86")]
	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	[Address(RVA = "0x109D230", Offset = "0x109D230", Length = "0x48")]
	[Token(Token = "0x6000B8B")]
	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x109B190", Offset = "0x109B190", Length = "0x234")]
	[Token(Token = "0x6000B87")]
	private override int System.IComparable.CompareTo(object other) { }

	[Address(RVA = "0x109D89C", Offset = "0x109D89C", Length = "0x48")]
	[Token(Token = "0x6000B8D")]
	private override int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x109E614", Offset = "0x109E614", Length = "0xD08")]
	[Token(Token = "0x6000B8F")]
	private override string System.IValueTupleInternal.ToStringEnd() { }

	[Address(RVA = "0x109F31C", Offset = "0x109F31C", Length = "0x8")]
	[Token(Token = "0x6000B90")]
	private override int System.Runtime.CompilerServices.ITuple.get_Length() { }

	[Address(RVA = "0x109D8E4", Offset = "0x109D8E4", Length = "0xD30")]
	[Token(Token = "0x6000B8E")]
	public virtual string ToString() { }

}

