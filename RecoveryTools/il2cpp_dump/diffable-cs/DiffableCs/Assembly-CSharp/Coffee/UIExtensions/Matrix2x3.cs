namespace Coffee.UIExtensions;

[Token(Token = "0x2000266")]
public struct Matrix2x3
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000989")]
	public float m00; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400098A")]
	public float m01; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400098B")]
	public float m02; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400098C")]
	public float m10; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400098D")]
	public float m11; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400098E")]
	public float m12; //Field offset: 0x14

	[Address(RVA = "0xE87714", Offset = "0xE87714", Length = "0x5C")]
	[Token(Token = "0x6000C74")]
	public Matrix2x3(Rect rect, float cos, float sin) { }

	[Address(RVA = "0xE86A28", Offset = "0xE86A28", Length = "0x34")]
	[Token(Token = "0x6000C75")]
	public static Vector2 op_Multiply(Matrix2x3 m, Vector2 v) { }

}

