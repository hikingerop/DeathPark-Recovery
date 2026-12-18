namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000072")]
internal struct SimpleTuple
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000241")]
	private T1 m_Item1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000242")]
	private T2 m_Item2; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000243")]
	private T3 m_Item3; //Field offset: 0x0

	[Token(Token = "0x17000093")]
	public T1 item1
	{
		[Address(RVA = "0x104E598", Offset = "0x104E598", Length = "0x88")]
		[Token(Token = "0x6000383")]
		 get { } //Length: 136
		[Address(RVA = "0x104E620", Offset = "0x104E620", Length = "0x124")]
		[Token(Token = "0x6000384")]
		 set { } //Length: 292
	}

	[Token(Token = "0x17000094")]
	public T2 item2
	{
		[Address(RVA = "0x104E744", Offset = "0x104E744", Length = "0x8C")]
		[Token(Token = "0x6000385")]
		 get { } //Length: 140
		[Address(RVA = "0x104E7D0", Offset = "0x104E7D0", Length = "0x128")]
		[Token(Token = "0x6000386")]
		 set { } //Length: 296
	}

	[Token(Token = "0x17000095")]
	public T3 item3
	{
		[Address(RVA = "0x104E8F8", Offset = "0x104E8F8", Length = "0x8C")]
		[Token(Token = "0x6000387")]
		 get { } //Length: 140
		[Address(RVA = "0x104E984", Offset = "0x104E984", Length = "0x128")]
		[Token(Token = "0x6000388")]
		 set { } //Length: 296
	}

	[Address(RVA = "0x104EAAC", Offset = "0x104EAAC", Length = "0x2C4")]
	[Token(Token = "0x6000389")]
	public SimpleTuple`3(T1 item1, T2 item2, T3 item3) { }

	[Address(RVA = "0x104E598", Offset = "0x104E598", Length = "0x88")]
	[Token(Token = "0x6000383")]
	public T1 get_item1() { }

	[Address(RVA = "0x104E744", Offset = "0x104E744", Length = "0x8C")]
	[Token(Token = "0x6000385")]
	public T2 get_item2() { }

	[Address(RVA = "0x104E8F8", Offset = "0x104E8F8", Length = "0x8C")]
	[Token(Token = "0x6000387")]
	public T3 get_item3() { }

	[Address(RVA = "0x104E620", Offset = "0x104E620", Length = "0x124")]
	[Token(Token = "0x6000384")]
	public void set_item1(T1 value) { }

	[Address(RVA = "0x104E7D0", Offset = "0x104E7D0", Length = "0x128")]
	[Token(Token = "0x6000386")]
	public void set_item2(T2 value) { }

	[Address(RVA = "0x104E984", Offset = "0x104E984", Length = "0x128")]
	[Token(Token = "0x6000388")]
	public void set_item3(T3 value) { }

	[Address(RVA = "0x104ED70", Offset = "0x104ED70", Length = "0x5D4")]
	[Token(Token = "0x600038A")]
	public virtual string ToString() { }

}

