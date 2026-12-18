namespace UnityEngine;

[Token(Token = "0x20000B1")]
[UsedByNativeCode]
public struct RectInt : IEquatable<RectInt>, IFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000212")]
	private int m_XMin; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000213")]
	private int m_YMin; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000214")]
	private int m_Width; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000215")]
	private int m_Height; //Field offset: 0xC

	[Token(Token = "0x17000097")]
	public int height
	{
		[Address(RVA = "0x19FF468", Offset = "0x19FF468", Length = "0x8")]
		[Token(Token = "0x6000321")]
		 get { } //Length: 8
		[Address(RVA = "0x19FF470", Offset = "0x19FF470", Length = "0x8")]
		[Token(Token = "0x6000322")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000096")]
	public int width
	{
		[Address(RVA = "0x19FF458", Offset = "0x19FF458", Length = "0x8")]
		[Token(Token = "0x600031F")]
		 get { } //Length: 8
		[Address(RVA = "0x19FF460", Offset = "0x19FF460", Length = "0x8")]
		[Token(Token = "0x6000320")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000094")]
	public int x
	{
		[Address(RVA = "0x19FF438", Offset = "0x19FF438", Length = "0x8")]
		[Token(Token = "0x600031B")]
		 get { } //Length: 8
		[Address(RVA = "0x19FF440", Offset = "0x19FF440", Length = "0x8")]
		[Token(Token = "0x600031C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700009A")]
	public int xMax
	{
		[Address(RVA = "0x19FF540", Offset = "0x19FF540", Length = "0x64")]
		[Token(Token = "0x6000325")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000098")]
	public int xMin
	{
		[Address(RVA = "0x19FF478", Offset = "0x19FF478", Length = "0x64")]
		[Token(Token = "0x6000323")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000095")]
	public int y
	{
		[Address(RVA = "0x19FF448", Offset = "0x19FF448", Length = "0x8")]
		[Token(Token = "0x600031D")]
		 get { } //Length: 8
		[Address(RVA = "0x19FF450", Offset = "0x19FF450", Length = "0x8")]
		[Token(Token = "0x600031E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700009B")]
	public int yMax
	{
		[Address(RVA = "0x19FF5A4", Offset = "0x19FF5A4", Length = "0x64")]
		[Token(Token = "0x6000326")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000099")]
	public int yMin
	{
		[Address(RVA = "0x19FF4DC", Offset = "0x19FF4DC", Length = "0x64")]
		[Token(Token = "0x6000324")]
		 get { } //Length: 100
	}

	[Address(RVA = "0x19FF608", Offset = "0x19FF608", Length = "0xC")]
	[Token(Token = "0x6000327")]
	public RectInt(int xMin, int yMin, int width, int height) { }

	[Address(RVA = "0x19FFBFC", Offset = "0x19FFBFC", Length = "0x44")]
	[Token(Token = "0x600032D")]
	public override bool Equals(RectInt other) { }

	[Address(RVA = "0x19FFB54", Offset = "0x19FFB54", Length = "0xA8")]
	[Token(Token = "0x600032C")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x19FF468", Offset = "0x19FF468", Length = "0x8")]
	[Token(Token = "0x6000321")]
	public int get_height() { }

	[Address(RVA = "0x19FF458", Offset = "0x19FF458", Length = "0x8")]
	[Token(Token = "0x600031F")]
	public int get_width() { }

	[Address(RVA = "0x19FF438", Offset = "0x19FF438", Length = "0x8")]
	[Token(Token = "0x600031B")]
	public int get_x() { }

	[Address(RVA = "0x19FF540", Offset = "0x19FF540", Length = "0x64")]
	[Token(Token = "0x6000325")]
	public int get_xMax() { }

	[Address(RVA = "0x19FF478", Offset = "0x19FF478", Length = "0x64")]
	[Token(Token = "0x6000323")]
	public int get_xMin() { }

	[Address(RVA = "0x19FF448", Offset = "0x19FF448", Length = "0x8")]
	[Token(Token = "0x600031D")]
	public int get_y() { }

	[Address(RVA = "0x19FF5A4", Offset = "0x19FF5A4", Length = "0x64")]
	[Token(Token = "0x6000326")]
	public int get_yMax() { }

	[Address(RVA = "0x19FF4DC", Offset = "0x19FF4DC", Length = "0x64")]
	[Token(Token = "0x6000324")]
	public int get_yMin() { }

	[Address(RVA = "0x19FFAC0", Offset = "0x19FFAC0", Length = "0x94")]
	[Token(Token = "0x600032B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x19FF614", Offset = "0x19FF614", Length = "0x290")]
	[Token(Token = "0x6000328")]
	public bool Overlaps(RectInt other) { }

	[Address(RVA = "0x19FF470", Offset = "0x19FF470", Length = "0x8")]
	[Token(Token = "0x6000322")]
	public void set_height(int value) { }

	[Address(RVA = "0x19FF460", Offset = "0x19FF460", Length = "0x8")]
	[Token(Token = "0x6000320")]
	public void set_width(int value) { }

	[Address(RVA = "0x19FF440", Offset = "0x19FF440", Length = "0x8")]
	[Token(Token = "0x600031C")]
	public void set_x(int value) { }

	[Address(RVA = "0x19FF450", Offset = "0x19FF450", Length = "0x8")]
	[Token(Token = "0x600031E")]
	public void set_y(int value) { }

	[Address(RVA = "0x19FF8A4", Offset = "0x19FF8A4", Length = "0x10")]
	[Token(Token = "0x6000329")]
	public virtual string ToString() { }

	[Address(RVA = "0x19FF8B4", Offset = "0x19FF8B4", Length = "0x20C")]
	[Token(Token = "0x600032A")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

