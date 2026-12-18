namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000080")]
internal struct Vector2Mask
{
	[Token(Token = "0x4000265")]
	private const byte X = 1; //Field offset: 0x0
	[Token(Token = "0x4000266")]
	private const byte Y = 2; //Field offset: 0x0
	[Token(Token = "0x4000267")]
	public static readonly Vector2Mask XY; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000268")]
	private byte m_Mask; //Field offset: 0x0

	[Token(Token = "0x170000A1")]
	public float x
	{
		[Address(RVA = "0x1836618", Offset = "0x1836618", Length = "0x18")]
		[Token(Token = "0x60003E1")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000A2")]
	public float y
	{
		[Address(RVA = "0x1836630", Offset = "0x1836630", Length = "0x18")]
		[Token(Token = "0x60003E2")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x18367A8", Offset = "0x18367A8", Length = "0x4C")]
	[Token(Token = "0x60003EB")]
	private static Vector2Mask() { }

	[Address(RVA = "0x1836648", Offset = "0x1836648", Length = "0x24")]
	[Token(Token = "0x60003E3")]
	public Vector2Mask(Vector3 v, float epsilon = 1E-45) { }

	[Address(RVA = "0x183666C", Offset = "0x183666C", Length = "0x8")]
	[Token(Token = "0x60003E4")]
	public Vector2Mask(byte mask) { }

	[Address(RVA = "0x1836618", Offset = "0x1836618", Length = "0x18")]
	[Token(Token = "0x60003E1")]
	public float get_x() { }

	[Address(RVA = "0x1836630", Offset = "0x1836630", Length = "0x18")]
	[Token(Token = "0x60003E2")]
	public float get_y() { }

	[Address(RVA = "0x183670C", Offset = "0x183670C", Length = "0x8")]
	[Token(Token = "0x60003E8")]
	public static Vector2Mask op_BitwiseAnd(Vector2Mask left, Vector2Mask right) { }

	[Address(RVA = "0x1836704", Offset = "0x1836704", Length = "0x8")]
	[Token(Token = "0x60003E7")]
	public static Vector2Mask op_BitwiseOr(Vector2Mask left, Vector2Mask right) { }

	[Address(RVA = "0x1836714", Offset = "0x1836714", Length = "0x8")]
	[Token(Token = "0x60003E9")]
	public static Vector2Mask op_ExclusiveOr(Vector2Mask left, Vector2Mask right) { }

	[Address(RVA = "0x1836674", Offset = "0x1836674", Length = "0x68")]
	[Token(Token = "0x60003E5")]
	public static Vector2 op_Implicit(Vector2Mask mask) { }

	[Address(RVA = "0x18366DC", Offset = "0x18366DC", Length = "0x28")]
	[Token(Token = "0x60003E6")]
	public static Vector2Mask op_Implicit(Vector2 v) { }

	[Address(RVA = "0x183671C", Offset = "0x183671C", Length = "0x8C")]
	[Token(Token = "0x60003EA")]
	public static Vector2 op_Multiply(Vector2Mask mask, float value) { }

}

