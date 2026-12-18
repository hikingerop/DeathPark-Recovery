namespace UnityEngine.UIElements;

[Token(Token = "0x20002BF")]
internal struct Spacing
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B11")]
	public float left; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000B12")]
	public float top; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B13")]
	public float right; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000B14")]
	public float bottom; //Field offset: 0xC

	[Token(Token = "0x170003A6")]
	public float horizontal
	{
		[Address(RVA = "0x1CC8FD4", Offset = "0x1CC8FD4", Length = "0x10")]
		[Token(Token = "0x600132C")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170003A7")]
	public float vertical
	{
		[Address(RVA = "0x1CC8FE4", Offset = "0x1CC8FE4", Length = "0x10")]
		[Token(Token = "0x600132D")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x1CC8FF4", Offset = "0x1CC8FF4", Length = "0xC")]
	[Token(Token = "0x600132E")]
	public Spacing(float left, float top, float right, float bottom) { }

	[Address(RVA = "0x1CC8FD4", Offset = "0x1CC8FD4", Length = "0x10")]
	[Token(Token = "0x600132C")]
	public float get_horizontal() { }

	[Address(RVA = "0x1CC8FE4", Offset = "0x1CC8FE4", Length = "0x10")]
	[Token(Token = "0x600132D")]
	public float get_vertical() { }

	[Address(RVA = "0x1CC9000", Offset = "0x1CC9000", Length = "0x30")]
	[Token(Token = "0x600132F")]
	public static Rect op_Subtraction(Rect r, Spacing a) { }

}

