namespace UnityEngine.TextCore;

[Token(Token = "0x2000005")]
[UsedByNativeCode]
public struct GlyphMetrics : IEquatable<GlyphMetrics>
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("width")]
	[SerializeField]
	[Token(Token = "0x4000021")]
	private float m_Width; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[NativeName("height")]
	[SerializeField]
	[Token(Token = "0x4000022")]
	private float m_Height; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[NativeName("horizontalBearingX")]
	[SerializeField]
	[Token(Token = "0x4000023")]
	private float m_HorizontalBearingX; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[NativeName("horizontalBearingY")]
	[SerializeField]
	[Token(Token = "0x4000024")]
	private float m_HorizontalBearingY; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[NativeName("horizontalAdvance")]
	[SerializeField]
	[Token(Token = "0x4000025")]
	private float m_HorizontalAdvance; //Field offset: 0x10

	[Token(Token = "0x1700001B")]
	public float height
	{
		[Address(RVA = "0x1AC6D7C", Offset = "0x1AC6D7C", Length = "0x8")]
		[Token(Token = "0x6000025")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public float horizontalAdvance
	{
		[Address(RVA = "0x1AC6D94", Offset = "0x1AC6D94", Length = "0x8")]
		[Token(Token = "0x6000028")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001C")]
	public float horizontalBearingX
	{
		[Address(RVA = "0x1AC6D84", Offset = "0x1AC6D84", Length = "0x8")]
		[Token(Token = "0x6000026")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001D")]
	public float horizontalBearingY
	{
		[Address(RVA = "0x1AC6D8C", Offset = "0x1AC6D8C", Length = "0x8")]
		[Token(Token = "0x6000027")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public float width
	{
		[Address(RVA = "0x1AC6D74", Offset = "0x1AC6D74", Length = "0x8")]
		[Token(Token = "0x6000024")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1AC6D9C", Offset = "0x1AC6D9C", Length = "0x10")]
	[Token(Token = "0x6000029")]
	public GlyphMetrics(float width, float height, float bearingX, float bearingY, float advance) { }

	[Address(RVA = "0x1AC6E18", Offset = "0x1AC6E18", Length = "0x80")]
	[Token(Token = "0x600002B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1AC6E98", Offset = "0x1AC6E98", Length = "0xA4")]
	[Token(Token = "0x600002C")]
	public override bool Equals(GlyphMetrics other) { }

	[Address(RVA = "0x1AC6D7C", Offset = "0x1AC6D7C", Length = "0x8")]
	[Token(Token = "0x6000025")]
	public float get_height() { }

	[Address(RVA = "0x1AC6D94", Offset = "0x1AC6D94", Length = "0x8")]
	[Token(Token = "0x6000028")]
	public float get_horizontalAdvance() { }

	[Address(RVA = "0x1AC6D84", Offset = "0x1AC6D84", Length = "0x8")]
	[Token(Token = "0x6000026")]
	public float get_horizontalBearingX() { }

	[Address(RVA = "0x1AC6D8C", Offset = "0x1AC6D8C", Length = "0x8")]
	[Token(Token = "0x6000027")]
	public float get_horizontalBearingY() { }

	[Address(RVA = "0x1AC6D74", Offset = "0x1AC6D74", Length = "0x8")]
	[Token(Token = "0x6000024")]
	public float get_width() { }

	[Address(RVA = "0x1AC6DAC", Offset = "0x1AC6DAC", Length = "0x6C")]
	[Token(Token = "0x600002A")]
	public virtual int GetHashCode() { }

}

