namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000071")]
public struct SimpleTuple
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400023F")]
	private T1 m_Item1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000240")]
	private T2 m_Item2; //Field offset: 0x0

	[Token(Token = "0x17000091")]
	public T1 item1
	{
		[Address(RVA = "0x104DC44", Offset = "0x104DC44", Length = "0x88")]
		[Token(Token = "0x600037D")]
		 get { } //Length: 136
		[Address(RVA = "0x104DCCC", Offset = "0x104DCCC", Length = "0x124")]
		[Token(Token = "0x600037E")]
		 set { } //Length: 292
	}

	[Token(Token = "0x17000092")]
	public T2 item2
	{
		[Address(RVA = "0x104DDF0", Offset = "0x104DDF0", Length = "0x8C")]
		[Token(Token = "0x600037F")]
		 get { } //Length: 140
		[Address(RVA = "0x104DE7C", Offset = "0x104DE7C", Length = "0x128")]
		[Token(Token = "0x6000380")]
		 set { } //Length: 296
	}

	[Address(RVA = "0x104DFA4", Offset = "0x104DFA4", Length = "0x1F0")]
	[Token(Token = "0x6000381")]
	public SimpleTuple`2(T1 item1, T2 item2) { }

	[Address(RVA = "0x104DC44", Offset = "0x104DC44", Length = "0x88")]
	[Token(Token = "0x600037D")]
	public T1 get_item1() { }

	[Address(RVA = "0x104DDF0", Offset = "0x104DDF0", Length = "0x8C")]
	[Token(Token = "0x600037F")]
	public T2 get_item2() { }

	[Address(RVA = "0x104DCCC", Offset = "0x104DCCC", Length = "0x124")]
	[Token(Token = "0x600037E")]
	public void set_item1(T1 value) { }

	[Address(RVA = "0x104DE7C", Offset = "0x104DE7C", Length = "0x128")]
	[Token(Token = "0x6000380")]
	public void set_item2(T2 value) { }

	[Address(RVA = "0x104E194", Offset = "0x104E194", Length = "0x404")]
	[Token(Token = "0x6000382")]
	public virtual string ToString() { }

}

