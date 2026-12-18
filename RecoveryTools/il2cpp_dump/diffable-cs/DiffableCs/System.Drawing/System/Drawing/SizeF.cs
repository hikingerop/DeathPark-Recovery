namespace System.Drawing;

[Token(Token = "0x200000B")]
public struct SizeF : IEquatable<SizeF>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C5")]
	private float width; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40000C6")]
	private float height; //Field offset: 0x4

	[Token(Token = "0x17000017")]
	public float Height
	{
		[Address(RVA = "0x1526C84", Offset = "0x1526C84", Length = "0x8")]
		[Token(Token = "0x600003F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	public float Width
	{
		[Address(RVA = "0x1526C7C", Offset = "0x1526C7C", Length = "0x8")]
		[Token(Token = "0x600003E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1526C8C", Offset = "0x1526C8C", Length = "0x88")]
	[Token(Token = "0x6000040")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1526D14", Offset = "0x1526D14", Length = "0x18")]
	[Token(Token = "0x6000041")]
	public override bool Equals(SizeF other) { }

	[Address(RVA = "0x1526C84", Offset = "0x1526C84", Length = "0x8")]
	[Token(Token = "0x600003F")]
	public float get_Height() { }

	[Address(RVA = "0x1526C7C", Offset = "0x1526C7C", Length = "0x8")]
	[Token(Token = "0x600003E")]
	public float get_Width() { }

	[Address(RVA = "0x1526D2C", Offset = "0x1526D2C", Length = "0x98")]
	[Token(Token = "0x6000042")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1526C6C", Offset = "0x1526C6C", Length = "0x10")]
	[Token(Token = "0x600003D")]
	public static bool op_Equality(SizeF sz1, SizeF sz2) { }

	[Address(RVA = "0x1526DC4", Offset = "0x1526DC4", Length = "0x108")]
	[Token(Token = "0x6000043")]
	public virtual string ToString() { }

}

