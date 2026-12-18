namespace System.Drawing;

[Token(Token = "0x2000008")]
public struct Rectangle : IEquatable<Rectangle>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000BB")]
	private int x; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40000BC")]
	private int y; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000BD")]
	private int width; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40000BE")]
	private int height; //Field offset: 0xC

	[Token(Token = "0x1700000F")]
	public int Height
	{
		[Address(RVA = "0x1526370", Offset = "0x1526370", Length = "0x8")]
		[Token(Token = "0x6000027")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public int Width
	{
		[Address(RVA = "0x1526368", Offset = "0x1526368", Length = "0x8")]
		[Token(Token = "0x6000026")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public int X
	{
		[Address(RVA = "0x1526358", Offset = "0x1526358", Length = "0x8")]
		[Token(Token = "0x6000024")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public int Y
	{
		[Address(RVA = "0x1526360", Offset = "0x1526360", Length = "0x8")]
		[Token(Token = "0x6000025")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1526378", Offset = "0x1526378", Length = "0xA0")]
	[Token(Token = "0x6000028")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1526418", Offset = "0x1526418", Length = "0x34")]
	[Token(Token = "0x6000029")]
	public override bool Equals(Rectangle other) { }

	[Address(RVA = "0x1526370", Offset = "0x1526370", Length = "0x8")]
	[Token(Token = "0x6000027")]
	public int get_Height() { }

	[Address(RVA = "0x1526368", Offset = "0x1526368", Length = "0x8")]
	[Token(Token = "0x6000026")]
	public int get_Width() { }

	[Address(RVA = "0x1526358", Offset = "0x1526358", Length = "0x8")]
	[Token(Token = "0x6000024")]
	public int get_X() { }

	[Address(RVA = "0x1526360", Offset = "0x1526360", Length = "0x8")]
	[Token(Token = "0x6000025")]
	public int get_Y() { }

	[Address(RVA = "0x1526474", Offset = "0x1526474", Length = "0x7C")]
	[Token(Token = "0x600002B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x152644C", Offset = "0x152644C", Length = "0x28")]
	[Token(Token = "0x600002A")]
	public static bool op_Equality(Rectangle left, Rectangle right) { }

	[Address(RVA = "0x15264F0", Offset = "0x15264F0", Length = "0x1B8")]
	[Token(Token = "0x600002C")]
	public virtual string ToString() { }

}

