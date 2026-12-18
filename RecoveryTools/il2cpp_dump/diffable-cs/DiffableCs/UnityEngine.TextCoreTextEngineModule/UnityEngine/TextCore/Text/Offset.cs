namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000052")]
internal struct Offset
{
	[Token(Token = "0x40002F5")]
	private static readonly Offset k_ZeroOffset; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002F1")]
	private float m_Left; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40002F2")]
	private float m_Right; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40002F3")]
	private float m_Top; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002F4")]
	private float m_Bottom; //Field offset: 0xC

	[Token(Token = "0x17000064")]
	public float bottom
	{
		[Address(RVA = "0x1AFC718", Offset = "0x1AFC718", Length = "0x8")]
		[Token(Token = "0x60001FB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000061")]
	public float left
	{
		[Address(RVA = "0x1AFC700", Offset = "0x1AFC700", Length = "0x8")]
		[Token(Token = "0x60001F8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000062")]
	public float right
	{
		[Address(RVA = "0x1AFC708", Offset = "0x1AFC708", Length = "0x8")]
		[Token(Token = "0x60001F9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000063")]
	public float top
	{
		[Address(RVA = "0x1AFC710", Offset = "0x1AFC710", Length = "0x8")]
		[Token(Token = "0x60001FA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000065")]
	public static Offset zero
	{
		[Address(RVA = "0x1AFC720", Offset = "0x1AFC720", Length = "0x5C")]
		[Token(Token = "0x60001FC")]
		 get { } //Length: 92
	}

	[Address(RVA = "0x1AFC8A0", Offset = "0x1AFC8A0", Length = "0x48")]
	[Token(Token = "0x6000202")]
	private static Offset() { }

	[Address(RVA = "0x1AFC77C", Offset = "0x1AFC77C", Length = "0xC")]
	[Token(Token = "0x60001FD")]
	public Offset(float left, float right, float top, float bottom) { }

	[Address(RVA = "0x1AFC828", Offset = "0x1AFC828", Length = "0x78")]
	[Token(Token = "0x6000201")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1AFC718", Offset = "0x1AFC718", Length = "0x8")]
	[Token(Token = "0x60001FB")]
	public float get_bottom() { }

	[Address(RVA = "0x1AFC700", Offset = "0x1AFC700", Length = "0x8")]
	[Token(Token = "0x60001F8")]
	public float get_left() { }

	[Address(RVA = "0x1AFC708", Offset = "0x1AFC708", Length = "0x8")]
	[Token(Token = "0x60001F9")]
	public float get_right() { }

	[Address(RVA = "0x1AFC710", Offset = "0x1AFC710", Length = "0x8")]
	[Token(Token = "0x60001FA")]
	public float get_top() { }

	[Address(RVA = "0x1AFC720", Offset = "0x1AFC720", Length = "0x5C")]
	[Token(Token = "0x60001FC")]
	public static Offset get_zero() { }

	[Address(RVA = "0x1AFC7C4", Offset = "0x1AFC7C4", Length = "0x64")]
	[Token(Token = "0x6000200")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1AFC788", Offset = "0x1AFC788", Length = "0x28")]
	[Token(Token = "0x60001FE")]
	public static bool op_Equality(Offset lhs, Offset rhs) { }

	[Address(RVA = "0x1AFC7B0", Offset = "0x1AFC7B0", Length = "0x14")]
	[Token(Token = "0x60001FF")]
	public static Offset op_Multiply(Offset a, float b) { }

}

