namespace System.Drawing;

[Token(Token = "0x2000009")]
public struct RectangleF : IEquatable<RectangleF>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000BF")]
	private float x; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40000C0")]
	private float y; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000C1")]
	private float width; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40000C2")]
	private float height; //Field offset: 0xC

	[Token(Token = "0x17000013")]
	public float Height
	{
		[Address(RVA = "0x15266C0", Offset = "0x15266C0", Length = "0x8")]
		[Token(Token = "0x6000030")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	public float Width
	{
		[Address(RVA = "0x15266B8", Offset = "0x15266B8", Length = "0x8")]
		[Token(Token = "0x600002F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public float X
	{
		[Address(RVA = "0x15266A8", Offset = "0x15266A8", Length = "0x8")]
		[Token(Token = "0x600002D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public float Y
	{
		[Address(RVA = "0x15266B0", Offset = "0x15266B0", Length = "0x8")]
		[Token(Token = "0x600002E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15266C8", Offset = "0x15266C8", Length = "0xB0")]
	[Token(Token = "0x6000031")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1526778", Offset = "0x1526778", Length = "0x30")]
	[Token(Token = "0x6000032")]
	public override bool Equals(RectangleF other) { }

	[Address(RVA = "0x15266C0", Offset = "0x15266C0", Length = "0x8")]
	[Token(Token = "0x6000030")]
	public float get_Height() { }

	[Address(RVA = "0x15266B8", Offset = "0x15266B8", Length = "0x8")]
	[Token(Token = "0x600002F")]
	public float get_Width() { }

	[Address(RVA = "0x15266A8", Offset = "0x15266A8", Length = "0x8")]
	[Token(Token = "0x600002D")]
	public float get_X() { }

	[Address(RVA = "0x15266B0", Offset = "0x15266B0", Length = "0x8")]
	[Token(Token = "0x600002E")]
	public float get_Y() { }

	[Address(RVA = "0x15267D0", Offset = "0x15267D0", Length = "0xD8")]
	[Token(Token = "0x6000034")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x15267A8", Offset = "0x15267A8", Length = "0x28")]
	[Token(Token = "0x6000033")]
	public static bool op_Equality(RectangleF left, RectangleF right) { }

	[Address(RVA = "0x15268A8", Offset = "0x15268A8", Length = "0x1B8")]
	[Token(Token = "0x6000035")]
	public virtual string ToString() { }

}

