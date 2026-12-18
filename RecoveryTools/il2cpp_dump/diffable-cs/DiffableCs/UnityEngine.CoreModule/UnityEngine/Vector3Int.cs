namespace UnityEngine;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[Token(Token = "0x200012D")]
[UsedByNativeCode]
public struct Vector3Int : IEquatable<Vector3Int>, IFormattable
{
	[Token(Token = "0x4000546")]
	private static readonly Vector3Int s_Zero; //Field offset: 0x0
	[Token(Token = "0x4000547")]
	private static readonly Vector3Int s_One; //Field offset: 0xC
	[Token(Token = "0x4000548")]
	private static readonly Vector3Int s_Up; //Field offset: 0x18
	[Token(Token = "0x4000549")]
	private static readonly Vector3Int s_Down; //Field offset: 0x24
	[Token(Token = "0x400054A")]
	private static readonly Vector3Int s_Left; //Field offset: 0x30
	[Token(Token = "0x400054B")]
	private static readonly Vector3Int s_Right; //Field offset: 0x3C
	[Token(Token = "0x400054C")]
	private static readonly Vector3Int s_Forward; //Field offset: 0x48
	[Token(Token = "0x400054D")]
	private static readonly Vector3Int s_Back; //Field offset: 0x54
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000543")]
	private int m_X; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000544")]
	private int m_Y; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000545")]
	private int m_Z; //Field offset: 0x8

	[Token(Token = "0x17000194")]
	public static Vector3Int one
	{
		[Address(RVA = "0x1A27000", Offset = "0x1A27000", Length = "0x4C")]
		[Token(Token = "0x60008E6")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000190")]
	public int x
	{
		[Address(RVA = "0x1A26B74", Offset = "0x1A26B74", Length = "0x8")]
		[Token(Token = "0x60008D1")]
		 get { } //Length: 8
		[Address(RVA = "0x1A26B7C", Offset = "0x1A26B7C", Length = "0x8")]
		[Token(Token = "0x60008D2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000191")]
	public int y
	{
		[Address(RVA = "0x1A26B84", Offset = "0x1A26B84", Length = "0x8")]
		[Token(Token = "0x60008D3")]
		 get { } //Length: 8
		[Address(RVA = "0x1A26B8C", Offset = "0x1A26B8C", Length = "0x8")]
		[Token(Token = "0x60008D4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000192")]
	public int z
	{
		[Address(RVA = "0x1A26B94", Offset = "0x1A26B94", Length = "0x8")]
		[Token(Token = "0x60008D5")]
		 get { } //Length: 8
		[Address(RVA = "0x1A26B9C", Offset = "0x1A26B9C", Length = "0x8")]
		[Token(Token = "0x60008D6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000193")]
	public static Vector3Int zero
	{
		[Address(RVA = "0x1A26FB4", Offset = "0x1A26FB4", Length = "0x4C")]
		[Token(Token = "0x60008E5")]
		 get { } //Length: 76
	}

	[Address(RVA = "0x1A2704C", Offset = "0x1A2704C", Length = "0xCC")]
	[Token(Token = "0x60008E7")]
	private static Vector3Int() { }

	[Address(RVA = "0x1A26BA4", Offset = "0x1A26BA4", Length = "0xC")]
	[Token(Token = "0x60008D7")]
	public Vector3Int(int x, int y, int z) { }

	[Address(RVA = "0x1A26D38", Offset = "0x1A26D38", Length = "0x30")]
	[Token(Token = "0x60008E1")]
	public override bool Equals(Vector3Int other) { }

	[Address(RVA = "0x1A26CA4", Offset = "0x1A26CA4", Length = "0x94")]
	[Token(Token = "0x60008E0")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A27000", Offset = "0x1A27000", Length = "0x4C")]
	[Token(Token = "0x60008E6")]
	public static Vector3Int get_one() { }

	[Address(RVA = "0x1A26B74", Offset = "0x1A26B74", Length = "0x8")]
	[Token(Token = "0x60008D1")]
	public int get_x() { }

	[Address(RVA = "0x1A26B84", Offset = "0x1A26B84", Length = "0x8")]
	[Token(Token = "0x60008D3")]
	public int get_y() { }

	[Address(RVA = "0x1A26B94", Offset = "0x1A26B94", Length = "0x8")]
	[Token(Token = "0x60008D5")]
	public int get_z() { }

	[Address(RVA = "0x1A26FB4", Offset = "0x1A26FB4", Length = "0x4C")]
	[Token(Token = "0x60008E5")]
	public static Vector3Int get_zero() { }

	[Address(RVA = "0x1A26D68", Offset = "0x1A26D68", Length = "0x78")]
	[Token(Token = "0x60008E2")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A26BD8", Offset = "0x1A26BD8", Length = "0x28")]
	[Token(Token = "0x60008D9")]
	public static Vector3Int Max(Vector3Int lhs, Vector3Int rhs) { }

	[Address(RVA = "0x1A26BB0", Offset = "0x1A26BB0", Length = "0x28")]
	[Token(Token = "0x60008D8")]
	public static Vector3Int Min(Vector3Int lhs, Vector3Int rhs) { }

	[Address(RVA = "0x1A26C14", Offset = "0x1A26C14", Length = "0x1C")]
	[Token(Token = "0x60008DB")]
	public static Vector3Int op_Addition(Vector3Int a, Vector3Int b) { }

	[Address(RVA = "0x1A26C64", Offset = "0x1A26C64", Length = "0x18")]
	[Token(Token = "0x60008DE")]
	public static Vector3Int op_Division(Vector3Int a, int b) { }

	[Address(RVA = "0x1A26C7C", Offset = "0x1A26C7C", Length = "0x28")]
	[Token(Token = "0x60008DF")]
	public static bool op_Equality(Vector3Int lhs, Vector3Int rhs) { }

	[Address(RVA = "0x1A26C00", Offset = "0x1A26C00", Length = "0x14")]
	[Token(Token = "0x60008DA")]
	public static Vector3 op_Implicit(Vector3Int v) { }

	[Address(RVA = "0x1A26C4C", Offset = "0x1A26C4C", Length = "0x18")]
	[Token(Token = "0x60008DD")]
	public static Vector3Int op_Multiply(Vector3Int a, int b) { }

	[Address(RVA = "0x1A26C30", Offset = "0x1A26C30", Length = "0x1C")]
	[Token(Token = "0x60008DC")]
	public static Vector3Int op_Subtraction(Vector3Int a, Vector3Int b) { }

	[Address(RVA = "0x1A26B7C", Offset = "0x1A26B7C", Length = "0x8")]
	[Token(Token = "0x60008D2")]
	public void set_x(int value) { }

	[Address(RVA = "0x1A26B8C", Offset = "0x1A26B8C", Length = "0x8")]
	[Token(Token = "0x60008D4")]
	public void set_y(int value) { }

	[Address(RVA = "0x1A26B9C", Offset = "0x1A26B9C", Length = "0x8")]
	[Token(Token = "0x60008D6")]
	public void set_z(int value) { }

	[Address(RVA = "0x1A26DE0", Offset = "0x1A26DE0", Length = "0x10")]
	[Token(Token = "0x60008E3")]
	public virtual string ToString() { }

	[Address(RVA = "0x1A26DF0", Offset = "0x1A26DF0", Length = "0x1C4")]
	[Token(Token = "0x60008E4")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

