namespace UnityEngine.TextCore;

[Token(Token = "0x2000006")]
[UsedByNativeCode]
public class Glyph
{
	[FieldOffset(Offset = "0x10")]
	[NativeName("index")]
	[SerializeField]
	[Token(Token = "0x4000026")]
	private uint m_Index; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[NativeName("metrics")]
	[SerializeField]
	[Token(Token = "0x4000027")]
	private GlyphMetrics m_Metrics; //Field offset: 0x14
	[FieldOffset(Offset = "0x28")]
	[NativeName("glyphRect")]
	[SerializeField]
	[Token(Token = "0x4000028")]
	private GlyphRect m_GlyphRect; //Field offset: 0x28
	[FieldOffset(Offset = "0x38")]
	[NativeName("scale")]
	[SerializeField]
	[Token(Token = "0x4000029")]
	private float m_Scale; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[NativeName("atlasIndex")]
	[SerializeField]
	[Token(Token = "0x400002A")]
	private int m_AtlasIndex; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[NativeName("type")]
	[SerializeField]
	[Token(Token = "0x400002B")]
	private GlyphClassDefinitionType m_ClassDefinitionType; //Field offset: 0x40

	[Token(Token = "0x17000023")]
	public int atlasIndex
	{
		[Address(RVA = "0x1AC6F6C", Offset = "0x1AC6F6C", Length = "0x8")]
		[Token(Token = "0x6000031")]
		 get { } //Length: 8
		[Address(RVA = "0x1AC6F74", Offset = "0x1AC6F74", Length = "0x8")]
		[Token(Token = "0x6000032")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000021")]
	public GlyphRect glyphRect
	{
		[Address(RVA = "0x1AC6F58", Offset = "0x1AC6F58", Length = "0xC")]
		[Token(Token = "0x600002F")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700001F")]
	public uint index
	{
		[Address(RVA = "0x1AC6F3C", Offset = "0x1AC6F3C", Length = "0x8")]
		[Token(Token = "0x600002D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000020")]
	public GlyphMetrics metrics
	{
		[Address(RVA = "0x1AC6F44", Offset = "0x1AC6F44", Length = "0x14")]
		[Token(Token = "0x600002E")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000022")]
	public float scale
	{
		[Address(RVA = "0x1AC6F64", Offset = "0x1AC6F64", Length = "0x8")]
		[Token(Token = "0x6000030")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1AC6F7C", Offset = "0x1AC6F7C", Length = "0x28")]
	[Token(Token = "0x6000033")]
	public Glyph() { }

	[Address(RVA = "0x1AC6FA4", Offset = "0x1AC6FA4", Length = "0x7C")]
	[Token(Token = "0x6000034")]
	internal Glyph(GlyphMarshallingStruct glyphStruct) { }

	[Address(RVA = "0x1AC7020", Offset = "0x1AC7020", Length = "0x70")]
	[Token(Token = "0x6000035")]
	public Glyph(uint index, GlyphMetrics metrics, GlyphRect glyphRect, float scale, int atlasIndex) { }

	[Address(RVA = "0x1AC6F6C", Offset = "0x1AC6F6C", Length = "0x8")]
	[Token(Token = "0x6000031")]
	public int get_atlasIndex() { }

	[Address(RVA = "0x1AC6F58", Offset = "0x1AC6F58", Length = "0xC")]
	[Token(Token = "0x600002F")]
	public GlyphRect get_glyphRect() { }

	[Address(RVA = "0x1AC6F3C", Offset = "0x1AC6F3C", Length = "0x8")]
	[Token(Token = "0x600002D")]
	public uint get_index() { }

	[Address(RVA = "0x1AC6F44", Offset = "0x1AC6F44", Length = "0x14")]
	[Token(Token = "0x600002E")]
	public GlyphMetrics get_metrics() { }

	[Address(RVA = "0x1AC6F64", Offset = "0x1AC6F64", Length = "0x8")]
	[Token(Token = "0x6000030")]
	public float get_scale() { }

	[Address(RVA = "0x1AC6F74", Offset = "0x1AC6F74", Length = "0x8")]
	[Token(Token = "0x6000032")]
	public void set_atlasIndex(int value) { }

}

