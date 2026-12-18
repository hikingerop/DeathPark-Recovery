namespace System;

[Token(Token = "0x200011B")]
public class Tuple : IStructuralEquatable, IStructuralComparable, IComparable, ITupleInternal, ITuple
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003BA")]
	private readonly T1 m_Item1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003BB")]
	private readonly T2 m_Item2; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003BC")]
	private readonly T3 m_Item3; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003BD")]
	private readonly T4 m_Item4; //Field offset: 0x0

	[Token(Token = "0x170000B5")]
	public T1 Item1
	{
		[Address(RVA = "0x1078658", Offset = "0x1078658", Length = "0x3C")]
		[Token(Token = "0x6000A26")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170000B6")]
	public T2 Item2
	{
		[Address(RVA = "0x1078694", Offset = "0x1078694", Length = "0x44")]
		[Token(Token = "0x6000A27")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170000B7")]
	public T3 Item3
	{
		[Address(RVA = "0x10786D8", Offset = "0x10786D8", Length = "0x44")]
		[Token(Token = "0x6000A28")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170000B8")]
	public T4 Item4
	{
		[Address(RVA = "0x107871C", Offset = "0x107871C", Length = "0x44")]
		[Token(Token = "0x6000A29")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170000B9")]
	private override int System.Runtime.CompilerServices.ITuple.Length
	{
		[Address(RVA = "0x1079ED4", Offset = "0x1079ED4", Length = "0x8")]
		[Token(Token = "0x6000A33")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x1078760", Offset = "0x1078760", Length = "0x224")]
	[Token(Token = "0x6000A2A")]
	public Tuple`4(T1 item1, T2 item2, T3 item3, T4 item4) { }

	[Address(RVA = "0x1078984", Offset = "0x1078984", Length = "0xD0")]
	[Token(Token = "0x6000A2B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1078658", Offset = "0x1078658", Length = "0x3C")]
	[Token(Token = "0x6000A26")]
	public T1 get_Item1() { }

	[Address(RVA = "0x1078694", Offset = "0x1078694", Length = "0x44")]
	[Token(Token = "0x6000A27")]
	public T2 get_Item2() { }

	[Address(RVA = "0x10786D8", Offset = "0x10786D8", Length = "0x44")]
	[Token(Token = "0x6000A28")]
	public T3 get_Item3() { }

	[Address(RVA = "0x107871C", Offset = "0x107871C", Length = "0x44")]
	[Token(Token = "0x6000A29")]
	public T4 get_Item4() { }

	[Address(RVA = "0x10796B0", Offset = "0x10796B0", Length = "0xC4")]
	[Token(Token = "0x6000A2F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x10790A0", Offset = "0x10790A0", Length = "0x610")]
	[Token(Token = "0x6000A2E")]
	private override int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	[Address(RVA = "0x1078A54", Offset = "0x1078A54", Length = "0x57C")]
	[Token(Token = "0x6000A2C")]
	private override bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	[Address(RVA = "0x1079774", Offset = "0x1079774", Length = "0x3D4")]
	[Token(Token = "0x6000A30")]
	private override int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	[Address(RVA = "0x1078FD0", Offset = "0x1078FD0", Length = "0xD0")]
	[Token(Token = "0x6000A2D")]
	private override int System.IComparable.CompareTo(object obj) { }

	[Address(RVA = "0x1079C24", Offset = "0x1079C24", Length = "0x2B0")]
	[Token(Token = "0x6000A32")]
	private override string System.ITupleInternal.ToString(StringBuilder sb) { }

	[Address(RVA = "0x1079ED4", Offset = "0x1079ED4", Length = "0x8")]
	[Token(Token = "0x6000A33")]
	private override int System.Runtime.CompilerServices.ITuple.get_Length() { }

	[Address(RVA = "0x1079B48", Offset = "0x1079B48", Length = "0xDC")]
	[Token(Token = "0x6000A31")]
	public virtual string ToString() { }

}

