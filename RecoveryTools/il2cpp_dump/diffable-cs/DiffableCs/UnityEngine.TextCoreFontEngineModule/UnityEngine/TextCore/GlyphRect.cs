namespace UnityEngine.TextCore;

[Token(Token = "0x2000004")]
[UsedByNativeCode]
public struct GlyphRect : IEquatable<GlyphRect>
{
	[Token(Token = "0x4000020")]
	private static readonly GlyphRect s_ZeroGlyphRect; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[NativeName("x")]
	[SerializeField]
	[Token(Token = "0x400001C")]
	private int m_X; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[NativeName("y")]
	[SerializeField]
	[Token(Token = "0x400001D")]
	private int m_Y; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[NativeName("width")]
	[SerializeField]
	[Token(Token = "0x400001E")]
	private int m_Width; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[NativeName("height")]
	[SerializeField]
	[Token(Token = "0x400001F")]
	private int m_Height; //Field offset: 0xC

	[Token(Token = "0x17000018")]
	public int height
	{
		[Address(RVA = "0x1AC6B50", Offset = "0x1AC6B50", Length = "0x8")]
		[Token(Token = "0x600001D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000017")]
	public int width
	{
		[Address(RVA = "0x1AC6B48", Offset = "0x1AC6B48", Length = "0x8")]
		[Token(Token = "0x600001C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	public int x
	{
		[Address(RVA = "0x1AC6B38", Offset = "0x1AC6B38", Length = "0x8")]
		[Token(Token = "0x600001A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	public int y
	{
		[Address(RVA = "0x1AC6B40", Offset = "0x1AC6B40", Length = "0x8")]
		[Token(Token = "0x600001B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public static GlyphRect zero
	{
		[Address(RVA = "0x1AC6B58", Offset = "0x1AC6B58", Length = "0x58")]
		[Token(Token = "0x600001E")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1AC6D2C", Offset = "0x1AC6D2C", Length = "0x48")]
	[Token(Token = "0x6000023")]
	private static GlyphRect() { }

	[Address(RVA = "0x1AC6BB0", Offset = "0x1AC6BB0", Length = "0xC")]
	[Token(Token = "0x600001F")]
	public GlyphRect(int x, int y, int width, int height) { }

	[Address(RVA = "0x1AC6C20", Offset = "0x1AC6C20", Length = "0x78")]
	[Token(Token = "0x6000021")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1AC6C98", Offset = "0x1AC6C98", Length = "0x94")]
	[Token(Token = "0x6000022")]
	public override bool Equals(GlyphRect other) { }

	[Address(RVA = "0x1AC6B50", Offset = "0x1AC6B50", Length = "0x8")]
	[Token(Token = "0x600001D")]
	public int get_height() { }

	[Address(RVA = "0x1AC6B48", Offset = "0x1AC6B48", Length = "0x8")]
	[Token(Token = "0x600001C")]
	public int get_width() { }

	[Address(RVA = "0x1AC6B38", Offset = "0x1AC6B38", Length = "0x8")]
	[Token(Token = "0x600001A")]
	public int get_x() { }

	[Address(RVA = "0x1AC6B40", Offset = "0x1AC6B40", Length = "0x8")]
	[Token(Token = "0x600001B")]
	public int get_y() { }

	[Address(RVA = "0x1AC6B58", Offset = "0x1AC6B58", Length = "0x58")]
	[Token(Token = "0x600001E")]
	public static GlyphRect get_zero() { }

	[Address(RVA = "0x1AC6BBC", Offset = "0x1AC6BBC", Length = "0x64")]
	[Token(Token = "0x6000020")]
	public virtual int GetHashCode() { }

}

