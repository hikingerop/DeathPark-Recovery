namespace System;

[Token(Token = "0x200011A")]
public class Tuple : IStructuralEquatable, IStructuralComparable, IComparable, ITupleInternal, ITuple
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003B7")]
	private readonly T1 m_Item1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003B8")]
	private readonly T2 m_Item2; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003B9")]
	private readonly T3 m_Item3; //Field offset: 0x0

	[Token(Token = "0x170000B1")]
	public T1 Item1
	{
		[Address(RVA = "0x10771EC", Offset = "0x10771EC", Length = "0x3C")]
		[Token(Token = "0x6000A19")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170000B2")]
	public T2 Item2
	{
		[Address(RVA = "0x1077228", Offset = "0x1077228", Length = "0x44")]
		[Token(Token = "0x6000A1A")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170000B3")]
	public T3 Item3
	{
		[Address(RVA = "0x107726C", Offset = "0x107726C", Length = "0x44")]
		[Token(Token = "0x6000A1B")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170000B4")]
	private override int System.Runtime.CompilerServices.ITuple.Length
	{
		[Address(RVA = "0x1078650", Offset = "0x1078650", Length = "0x8")]
		[Token(Token = "0x6000A25")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x10772B0", Offset = "0x10772B0", Length = "0x1B0")]
	[Token(Token = "0x6000A1C")]
	public Tuple`3(T1 item1, T2 item2, T3 item3) { }

	[Address(RVA = "0x1077460", Offset = "0x1077460", Length = "0xD0")]
	[Token(Token = "0x6000A1D")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x10771EC", Offset = "0x10771EC", Length = "0x3C")]
	[Token(Token = "0x6000A19")]
	public T1 get_Item1() { }

	[Address(RVA = "0x1077228", Offset = "0x1077228", Length = "0x44")]
	[Token(Token = "0x6000A1A")]
	public T2 get_Item2() { }

	[Address(RVA = "0x107726C", Offset = "0x107726C", Length = "0x44")]
	[Token(Token = "0x6000A1B")]
	public T3 get_Item3() { }

	[Address(RVA = "0x1077F88", Offset = "0x1077F88", Length = "0xC4")]
	[Token(Token = "0x6000A21")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1077AA0", Offset = "0x1077AA0", Length = "0x4E8")]
	[Token(Token = "0x6000A20")]
	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	[Address(RVA = "0x1077530", Offset = "0x1077530", Length = "0x4A0")]
	[Token(Token = "0x6000A1E")]
	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	[Address(RVA = "0x107804C", Offset = "0x107804C", Length = "0x300")]
	[Token(Token = "0x6000A22")]
	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x10779D0", Offset = "0x10779D0", Length = "0xD0")]
	[Token(Token = "0x6000A1F")]
	private override int System.IComparable.CompareTo(object obj) { }

	[Address(RVA = "0x1078428", Offset = "0x1078428", Length = "0x228")]
	[Token(Token = "0x6000A24")]
	private override string System.ITupleInternal.ToString(StringBuilder sb) { }

	[Address(RVA = "0x1078650", Offset = "0x1078650", Length = "0x8")]
	[Token(Token = "0x6000A25")]
	private override int System.Runtime.CompilerServices.ITuple.get_Length() { }

	[Address(RVA = "0x107834C", Offset = "0x107834C", Length = "0xDC")]
	[Token(Token = "0x6000A23")]
	public virtual string ToString() { }

}

