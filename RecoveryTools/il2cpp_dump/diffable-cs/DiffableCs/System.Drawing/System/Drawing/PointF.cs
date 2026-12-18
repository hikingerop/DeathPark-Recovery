namespace System.Drawing;

[Token(Token = "0x2000007")]
public struct PointF : IEquatable<PointF>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000B9")]
	private float x; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40000BA")]
	private float y; //Field offset: 0x4

	[Token(Token = "0x1700000A")]
	public float X
	{
		[Address(RVA = "0x15260F8", Offset = "0x15260F8", Length = "0x8")]
		[Token(Token = "0x600001D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000B")]
	public float Y
	{
		[Address(RVA = "0x1526100", Offset = "0x1526100", Length = "0x8")]
		[Token(Token = "0x600001E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1526118", Offset = "0x1526118", Length = "0x88")]
	[Token(Token = "0x6000020")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x15261A0", Offset = "0x15261A0", Length = "0x18")]
	[Token(Token = "0x6000021")]
	public override bool Equals(PointF other) { }

	[Address(RVA = "0x15260F8", Offset = "0x15260F8", Length = "0x8")]
	[Token(Token = "0x600001D")]
	public float get_X() { }

	[Address(RVA = "0x1526100", Offset = "0x1526100", Length = "0x8")]
	[Token(Token = "0x600001E")]
	public float get_Y() { }

	[Address(RVA = "0x15261B8", Offset = "0x15261B8", Length = "0x98")]
	[Token(Token = "0x6000022")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1526108", Offset = "0x1526108", Length = "0x10")]
	[Token(Token = "0x600001F")]
	public static bool op_Equality(PointF left, PointF right) { }

	[Address(RVA = "0x1526250", Offset = "0x1526250", Length = "0x108")]
	[Token(Token = "0x6000023")]
	public virtual string ToString() { }

}

