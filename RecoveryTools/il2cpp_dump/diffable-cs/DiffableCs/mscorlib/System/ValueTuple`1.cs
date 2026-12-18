namespace System;

[Token(Token = "0x2000128")]
public struct ValueTuple : IEquatable<ValueTuple`1<T1>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple`1<T1>>, IValueTupleInternal, ITuple
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003DF")]
	public T1 Item1; //Field offset: 0x0

	[Token(Token = "0x170000F3")]
	private override int System.Runtime.CompilerServices.ITuple.Length
	{
		[Address(RVA = "0x108E988", Offset = "0x108E988", Length = "0x8")]
		[Token(Token = "0x6000B58")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x108CBEC", Offset = "0x108CBEC", Length = "0x124")]
	[Token(Token = "0x6000B4C")]
	public ValueTuple`1(T1 item1) { }

	[Address(RVA = "0x108D7E4", Offset = "0x108D7E4", Length = "0x238")]
	[Token(Token = "0x6000B51")]
	public override int CompareTo(ValueTuple<T1> other) { }

	[Address(RVA = "0x108CD10", Offset = "0x108CD10", Length = "0x18C")]
	[Token(Token = "0x6000B4D")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x108CE9C", Offset = "0x108CE9C", Length = "0x240")]
	[Token(Token = "0x6000B4E")]
	public override bool Equals(ValueTuple<T1> other) { }

	[Address(RVA = "0x108DE28", Offset = "0x108DE28", Length = "0x280")]
	[Token(Token = "0x6000B53")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x108DA1C", Offset = "0x108DA1C", Length = "0x40C")]
	[Token(Token = "0x6000B52")]
	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	[Address(RVA = "0x108D0DC", Offset = "0x108D0DC", Length = "0x34C")]
	[Token(Token = "0x6000B4F")]
	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	[Address(RVA = "0x108E0A8", Offset = "0x108E0A8", Length = "0x1A4")]
	[Token(Token = "0x6000B54")]
	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x108D428", Offset = "0x108D428", Length = "0x3BC")]
	[Token(Token = "0x6000B50")]
	private override int System.IComparable.CompareTo(object other) { }

	[Address(RVA = "0x108E24C", Offset = "0x108E24C", Length = "0x1A4")]
	[Token(Token = "0x6000B55")]
	private override int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x108E6CC", Offset = "0x108E6CC", Length = "0x2BC")]
	[Token(Token = "0x6000B57")]
	private override string System.IValueTupleInternal.ToStringEnd() { }

	[Address(RVA = "0x108E988", Offset = "0x108E988", Length = "0x8")]
	[Token(Token = "0x6000B58")]
	private override int System.Runtime.CompilerServices.ITuple.get_Length() { }

	[Address(RVA = "0x108E3F0", Offset = "0x108E3F0", Length = "0x2DC")]
	[Token(Token = "0x6000B56")]
	public virtual string ToString() { }

}

