namespace UnityEngine;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[NativeType("Runtime/Math/Vector2Int.h")]
[Token(Token = "0x200012C")]
[UsedByNativeCode]
public struct Vector2Int : IEquatable<Vector2Int>, IFormattable
{
	[Token(Token = "0x400053D")]
	private static readonly Vector2Int s_Zero; //Field offset: 0x0
	[Token(Token = "0x400053E")]
	private static readonly Vector2Int s_One; //Field offset: 0x8
	[Token(Token = "0x400053F")]
	private static readonly Vector2Int s_Up; //Field offset: 0x10
	[Token(Token = "0x4000540")]
	private static readonly Vector2Int s_Down; //Field offset: 0x18
	[Token(Token = "0x4000541")]
	private static readonly Vector2Int s_Left; //Field offset: 0x20
	[Token(Token = "0x4000542")]
	private static readonly Vector2Int s_Right; //Field offset: 0x28
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400053B")]
	private int m_X; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400053C")]
	private int m_Y; //Field offset: 0x4

	[Token(Token = "0x1700018D")]
	public float magnitude
	{
		[Address(RVA = "0x1A266DC", Offset = "0x1A266DC", Length = "0x18")]
		[Token(Token = "0x60008C3")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700018F")]
	public static Vector2Int one
	{
		[Address(RVA = "0x1A26AA4", Offset = "0x1A26AA4", Length = "0x48")]
		[Token(Token = "0x60008CF")]
		 get { } //Length: 72
	}

	[Token(Token = "0x1700018B")]
	public int x
	{
		[Address(RVA = "0x1A266B4", Offset = "0x1A266B4", Length = "0x8")]
		[Token(Token = "0x60008BE")]
		 get { } //Length: 8
		[Address(RVA = "0x1A266BC", Offset = "0x1A266BC", Length = "0x8")]
		[Token(Token = "0x60008BF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700018C")]
	public int y
	{
		[Address(RVA = "0x1A266C4", Offset = "0x1A266C4", Length = "0x8")]
		[Token(Token = "0x60008C0")]
		 get { } //Length: 8
		[Address(RVA = "0x1A266CC", Offset = "0x1A266CC", Length = "0x8")]
		[Token(Token = "0x60008C1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700018E")]
	public static Vector2Int zero
	{
		[Address(RVA = "0x1A26A5C", Offset = "0x1A26A5C", Length = "0x48")]
		[Token(Token = "0x60008CE")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x1A26AEC", Offset = "0x1A26AEC", Length = "0x88")]
	[Token(Token = "0x60008D0")]
	private static Vector2Int() { }

	[Address(RVA = "0x1A266D4", Offset = "0x1A266D4", Length = "0x8")]
	[Token(Token = "0x60008C2")]
	public Vector2Int(int x, int y) { }

	[Address(RVA = "0x1A26884", Offset = "0x1A26884", Length = "0x28")]
	[Token(Token = "0x60008CA")]
	public override bool Equals(Vector2Int other) { }

	[Address(RVA = "0x1A267FC", Offset = "0x1A267FC", Length = "0x88")]
	[Token(Token = "0x60008C9")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A26724", Offset = "0x1A26724", Length = "0xC0")]
	[Token(Token = "0x60008C6")]
	public static Vector2Int FloorToInt(Vector2 v) { }

	[Address(RVA = "0x1A266DC", Offset = "0x1A266DC", Length = "0x18")]
	[Token(Token = "0x60008C3")]
	public float get_magnitude() { }

	[Address(RVA = "0x1A26AA4", Offset = "0x1A26AA4", Length = "0x48")]
	[Token(Token = "0x60008CF")]
	public static Vector2Int get_one() { }

	[Address(RVA = "0x1A266B4", Offset = "0x1A266B4", Length = "0x8")]
	[Token(Token = "0x60008BE")]
	public int get_x() { }

	[Address(RVA = "0x1A266C4", Offset = "0x1A266C4", Length = "0x8")]
	[Token(Token = "0x60008C0")]
	public int get_y() { }

	[Address(RVA = "0x1A26A5C", Offset = "0x1A26A5C", Length = "0x48")]
	[Token(Token = "0x60008CE")]
	public static Vector2Int get_zero() { }

	[Address(RVA = "0x1A268AC", Offset = "0x1A268AC", Length = "0x24")]
	[Token(Token = "0x60008CB")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A266F4", Offset = "0x1A266F4", Length = "0x20")]
	[Token(Token = "0x60008C4")]
	public static Vector2Int Max(Vector2Int lhs, Vector2Int rhs) { }

	[Address(RVA = "0x1A267E4", Offset = "0x1A267E4", Length = "0xC")]
	[Token(Token = "0x60008C7")]
	public static bool op_Equality(Vector2Int lhs, Vector2Int rhs) { }

	[Address(RVA = "0x1A26714", Offset = "0x1A26714", Length = "0x10")]
	[Token(Token = "0x60008C5")]
	public static Vector2 op_Implicit(Vector2Int v) { }

	[Address(RVA = "0x1A267F0", Offset = "0x1A267F0", Length = "0xC")]
	[Token(Token = "0x60008C8")]
	public static bool op_Inequality(Vector2Int lhs, Vector2Int rhs) { }

	[Address(RVA = "0x1A266BC", Offset = "0x1A266BC", Length = "0x8")]
	[Token(Token = "0x60008BF")]
	public void set_x(int value) { }

	[Address(RVA = "0x1A266CC", Offset = "0x1A266CC", Length = "0x8")]
	[Token(Token = "0x60008C1")]
	public void set_y(int value) { }

	[Address(RVA = "0x1A268D0", Offset = "0x1A268D0", Length = "0x10")]
	[Token(Token = "0x60008CC")]
	public virtual string ToString() { }

	[Address(RVA = "0x1A268E0", Offset = "0x1A268E0", Length = "0x17C")]
	[Token(Token = "0x60008CD")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

