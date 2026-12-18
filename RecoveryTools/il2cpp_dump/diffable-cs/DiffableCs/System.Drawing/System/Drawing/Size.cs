namespace System.Drawing;

[Token(Token = "0x200000A")]
public struct Size : IEquatable<Size>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C3")]
	private int width; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40000C4")]
	private int height; //Field offset: 0x4

	[Token(Token = "0x17000015")]
	public int Height
	{
		[Address(RVA = "0x1526A74", Offset = "0x1526A74", Length = "0x8")]
		[Token(Token = "0x6000038")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public int Width
	{
		[Address(RVA = "0x1526A6C", Offset = "0x1526A6C", Length = "0x8")]
		[Token(Token = "0x6000037")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1526A7C", Offset = "0x1526A7C", Length = "0x78")]
	[Token(Token = "0x6000039")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1526AF4", Offset = "0x1526AF4", Length = "0x10")]
	[Token(Token = "0x600003A")]
	public override bool Equals(Size other) { }

	[Address(RVA = "0x1526A74", Offset = "0x1526A74", Length = "0x8")]
	[Token(Token = "0x6000038")]
	public int get_Height() { }

	[Address(RVA = "0x1526A6C", Offset = "0x1526A6C", Length = "0x8")]
	[Token(Token = "0x6000037")]
	public int get_Width() { }

	[Address(RVA = "0x1526B04", Offset = "0x1526B04", Length = "0x60")]
	[Token(Token = "0x600003B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1526A60", Offset = "0x1526A60", Length = "0xC")]
	[Token(Token = "0x6000036")]
	public static bool op_Equality(Size sz1, Size sz2) { }

	[Address(RVA = "0x1526B64", Offset = "0x1526B64", Length = "0x108")]
	[Token(Token = "0x600003C")]
	public virtual string ToString() { }

}

