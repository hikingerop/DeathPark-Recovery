namespace UnityEngine.ProBuilder;

[Token(Token = "0x200002E")]
internal struct IntVec4 : IEquatable<IntVec4>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000093")]
	public Vector4 value; //Field offset: 0x0

	[Token(Token = "0x17000040")]
	public float w
	{
		[Address(RVA = "0x17FFDF0", Offset = "0x17FFDF0", Length = "0x8")]
		[Token(Token = "0x6000156")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003D")]
	public float x
	{
		[Address(RVA = "0x17FFDD8", Offset = "0x17FFDD8", Length = "0x8")]
		[Token(Token = "0x6000153")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003E")]
	public float y
	{
		[Address(RVA = "0x17FFDE0", Offset = "0x17FFDE0", Length = "0x8")]
		[Token(Token = "0x6000154")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003F")]
	public float z
	{
		[Address(RVA = "0x17FFDE8", Offset = "0x17FFDE8", Length = "0x8")]
		[Token(Token = "0x6000155")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17FFDF8", Offset = "0x17FFDF8", Length = "0xC")]
	[Token(Token = "0x6000157")]
	public IntVec4(Vector4 vector) { }

	[Address(RVA = "0x17FFFE0", Offset = "0x17FFFE0", Length = "0xB4")]
	[Token(Token = "0x600015B")]
	public override bool Equals(IntVec4 p) { }

	[Address(RVA = "0x180013C", Offset = "0x180013C", Length = "0xB4")]
	[Token(Token = "0x600015C")]
	public bool Equals(Vector4 p) { }

	[Address(RVA = "0x18001F0", Offset = "0x18001F0", Length = "0xC8")]
	[Token(Token = "0x600015D")]
	public virtual bool Equals(object b) { }

	[Address(RVA = "0x17FFDF0", Offset = "0x17FFDF0", Length = "0x8")]
	[Token(Token = "0x6000156")]
	public float get_w() { }

	[Address(RVA = "0x17FFDD8", Offset = "0x17FFDD8", Length = "0x8")]
	[Token(Token = "0x6000153")]
	public float get_x() { }

	[Address(RVA = "0x17FFDE0", Offset = "0x17FFDE0", Length = "0x8")]
	[Token(Token = "0x6000154")]
	public float get_y() { }

	[Address(RVA = "0x17FFDE8", Offset = "0x17FFDE8", Length = "0x8")]
	[Token(Token = "0x6000155")]
	public float get_z() { }

	[Address(RVA = "0x18002B8", Offset = "0x18002B8", Length = "0x14")]
	[Token(Token = "0x600015E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17FFFA4", Offset = "0x17FFFA4", Length = "0x3C")]
	[Token(Token = "0x6000159")]
	public static bool op_Equality(IntVec4 a, IntVec4 b) { }

	[Address(RVA = "0x18002CC", Offset = "0x18002CC", Length = "0x4")]
	[Token(Token = "0x6000160")]
	public static Vector4 op_Implicit(IntVec4 p) { }

	[Address(RVA = "0x18002D0", Offset = "0x18002D0", Length = "0x4")]
	[Token(Token = "0x6000161")]
	public static IntVec4 op_Implicit(Vector4 p) { }

	[Address(RVA = "0x1800094", Offset = "0x1800094", Length = "0x40")]
	[Token(Token = "0x600015A")]
	public static bool op_Inequality(IntVec4 a, IntVec4 b) { }

	[Address(RVA = "0x18000D4", Offset = "0x18000D4", Length = "0x68")]
	[Token(Token = "0x600015F")]
	private static int round(float v) { }

	[Address(RVA = "0x17FFE04", Offset = "0x17FFE04", Length = "0x1A0")]
	[Token(Token = "0x6000158")]
	public virtual string ToString() { }

}

