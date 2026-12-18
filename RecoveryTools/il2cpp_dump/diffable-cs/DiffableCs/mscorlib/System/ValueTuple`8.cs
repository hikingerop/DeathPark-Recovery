namespace System;

[Token(Token = "0x200012D")]
public struct ValueTuple : IEquatable<ValueTuple`8<T1, T2, T3, T4, T5, T6, T7, TRest>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple`8<T1, T2, T3, T4, T5, T6, T7, TRest>>, IValueTupleInternal, ITuple
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003EE")]
	public T1 Item1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003EF")]
	public T2 Item2; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003F0")]
	public T3 Item3; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003F1")]
	public T4 Item4; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003F2")]
	public T5 Item5; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003F3")]
	public T6 Item6; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003F4")]
	public T7 Item7; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003F5")]
	public TRest Rest; //Field offset: 0x0

	[Token(Token = "0x170000F8")]
	private override int System.Runtime.CompilerServices.ITuple.Length
	{
		[Address(RVA = "0x10AE688", Offset = "0x10AE688", Length = "0x1024")]
		[Token(Token = "0x6000B9E")]
		private get { } //Length: 4132
	}

	[Address(RVA = "0x109F324", Offset = "0x109F324", Length = "0x768")]
	[Token(Token = "0x6000B91")]
	public ValueTuple`8(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, TRest rest) { }

	[Address(RVA = "0x10A186C", Offset = "0x10A186C", Length = "0xCAC")]
	[Token(Token = "0x6000B96")]
	public override int CompareTo(ValueTuple<T1, T2, T3, T4, T5, T6, T7, TRest> other) { }

	[Address(RVA = "0x109FA8C", Offset = "0x109FA8C", Length = "0x18C")]
	[Token(Token = "0x6000B92")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x109FC18", Offset = "0x109FC18", Length = "0xCF4")]
	[Token(Token = "0x6000B93")]
	public override bool Equals(ValueTuple<T1, T2, T3, T4, T5, T6, T7, TRest> other) { }

	[Address(RVA = "0x10A3354", Offset = "0x10A3354", Length = "0x4820")]
	[Token(Token = "0x6000B98")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x10A7BBC", Offset = "0x10A7BBC", Length = "0x253C")]
	[Token(Token = "0x6000B9A")]
	private int GetHashCodeCore(IEqualityComparer comparer) { }

	[Address(RVA = "0x10A2518", Offset = "0x10A2518", Length = "0xE3C")]
	[Token(Token = "0x6000B97")]
	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	[Address(RVA = "0x10A090C", Offset = "0x10A090C", Length = "0xD2C")]
	[Token(Token = "0x6000B94")]
	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	[Address(RVA = "0x10A7B74", Offset = "0x10A7B74", Length = "0x48")]
	[Token(Token = "0x6000B99")]
	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x10A1638", Offset = "0x10A1638", Length = "0x234")]
	[Token(Token = "0x6000B95")]
	private override int System.IComparable.CompareTo(object other) { }

	[Address(RVA = "0x10AA0F8", Offset = "0x10AA0F8", Length = "0x48")]
	[Token(Token = "0x6000B9B")]
	private override int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x10AC410", Offset = "0x10AC410", Length = "0x2278")]
	[Token(Token = "0x6000B9D")]
	private override string System.IValueTupleInternal.ToStringEnd() { }

	[Address(RVA = "0x10AE688", Offset = "0x10AE688", Length = "0x1024")]
	[Token(Token = "0x6000B9E")]
	private override int System.Runtime.CompilerServices.ITuple.get_Length() { }

	[Address(RVA = "0x10AA140", Offset = "0x10AA140", Length = "0x22D0")]
	[Token(Token = "0x6000B9C")]
	public virtual string ToString() { }

}

