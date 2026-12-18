namespace System.Drawing;

[Token(Token = "0x2000006")]
public struct Point : IEquatable<Point>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000B7")]
	private int x; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40000B8")]
	private int y; //Field offset: 0x4

	[Token(Token = "0x17000008")]
	public int X
	{
		[Address(RVA = "0x1525ECC", Offset = "0x1525ECC", Length = "0x8")]
		[Token(Token = "0x6000016")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	public int Y
	{
		[Address(RVA = "0x1525ED4", Offset = "0x1525ED4", Length = "0x8")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1525EE8", Offset = "0x1525EE8", Length = "0x78")]
	[Token(Token = "0x6000019")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1525F60", Offset = "0x1525F60", Length = "0x10")]
	[Token(Token = "0x600001A")]
	public override bool Equals(Point other) { }

	[Address(RVA = "0x1525ECC", Offset = "0x1525ECC", Length = "0x8")]
	[Token(Token = "0x6000016")]
	public int get_X() { }

	[Address(RVA = "0x1525ED4", Offset = "0x1525ED4", Length = "0x8")]
	[Token(Token = "0x6000017")]
	public int get_Y() { }

	[Address(RVA = "0x1525F70", Offset = "0x1525F70", Length = "0x60")]
	[Token(Token = "0x600001B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1525EDC", Offset = "0x1525EDC", Length = "0xC")]
	[Token(Token = "0x6000018")]
	public static bool op_Equality(Point left, Point right) { }

	[Address(RVA = "0x1525FD0", Offset = "0x1525FD0", Length = "0x128")]
	[Token(Token = "0x600001C")]
	public virtual string ToString() { }

}

