namespace System;

[Token(Token = "0x2000119")]
public class Tuple : IStructuralEquatable, IStructuralComparable, IComparable, ITupleInternal, ITuple
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003B5")]
	private readonly T1 m_Item1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003B6")]
	private readonly T2 m_Item2; //Field offset: 0x0

	[Token(Token = "0x170000AE")]
	public T1 Item1
	{
		[Address(RVA = "0x1076224", Offset = "0x1076224", Length = "0x3C")]
		[Token(Token = "0x6000A0D")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170000AF")]
	public T2 Item2
	{
		[Address(RVA = "0x1076260", Offset = "0x1076260", Length = "0x44")]
		[Token(Token = "0x6000A0E")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170000B0")]
	private override int System.Runtime.CompilerServices.ITuple.Length
	{
		[Address(RVA = "0x10771E4", Offset = "0x10771E4", Length = "0x8")]
		[Token(Token = "0x6000A18")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x10762A4", Offset = "0x10762A4", Length = "0x13C")]
	[Token(Token = "0x6000A0F")]
	public Tuple`2(T1 item1, T2 item2) { }

	[Address(RVA = "0x10763E0", Offset = "0x10763E0", Length = "0xD0")]
	[Token(Token = "0x6000A10")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1076224", Offset = "0x1076224", Length = "0x3C")]
	[Token(Token = "0x6000A0D")]
	public T1 get_Item1() { }

	[Address(RVA = "0x1076260", Offset = "0x1076260", Length = "0x44")]
	[Token(Token = "0x6000A0E")]
	public T2 get_Item2() { }

	[Address(RVA = "0x1076C70", Offset = "0x1076C70", Length = "0xC4")]
	[Token(Token = "0x6000A14")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x10768A8", Offset = "0x10768A8", Length = "0x3C8")]
	[Token(Token = "0x6000A13")]
	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	[Address(RVA = "0x10764B0", Offset = "0x10764B0", Length = "0x328")]
	[Token(Token = "0x6000A11")]
	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	[Address(RVA = "0x1076D34", Offset = "0x1076D34", Length = "0x230")]
	[Token(Token = "0x6000A15")]
	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x10767D8", Offset = "0x10767D8", Length = "0xD0")]
	[Token(Token = "0x6000A12")]
	private override int System.IComparable.CompareTo(object obj) { }

	[Address(RVA = "0x1077040", Offset = "0x1077040", Length = "0x1A4")]
	[Token(Token = "0x6000A17")]
	private override string System.ITupleInternal.ToString(StringBuilder sb) { }

	[Address(RVA = "0x10771E4", Offset = "0x10771E4", Length = "0x8")]
	[Token(Token = "0x6000A18")]
	private override int System.Runtime.CompilerServices.ITuple.get_Length() { }

	[Address(RVA = "0x1076F64", Offset = "0x1076F64", Length = "0xDC")]
	[Token(Token = "0x6000A16")]
	public virtual string ToString() { }

}

