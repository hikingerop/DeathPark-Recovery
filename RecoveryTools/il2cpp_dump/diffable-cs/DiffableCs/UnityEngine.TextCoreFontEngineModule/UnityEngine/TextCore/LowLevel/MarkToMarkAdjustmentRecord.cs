namespace UnityEngine.TextCore.LowLevel;

[Token(Token = "0x2000016")]
[UsedByNativeCode]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
internal struct MarkToMarkAdjustmentRecord
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("baseMarkGlyphID")]
	[SerializeField]
	[Token(Token = "0x4000086")]
	private uint m_BaseMarkGlyphID; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[NativeName("baseMarkAnchor")]
	[SerializeField]
	[Token(Token = "0x4000087")]
	private GlyphAnchorPoint m_BaseMarkGlyphAnchorPoint; //Field offset: 0x4
	[FieldOffset(Offset = "0xC")]
	[NativeName("combiningMarkGlyphID")]
	[SerializeField]
	[Token(Token = "0x4000088")]
	private uint m_CombiningMarkGlyphID; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[NativeName("combiningMarkPositionAdjustment")]
	[SerializeField]
	[Token(Token = "0x4000089")]
	private MarkPositionAdjustment m_CombiningMarkPositionAdjustment; //Field offset: 0x10

	[Token(Token = "0x17000036")]
	public GlyphAnchorPoint baseMarkGlyphAnchorPoint
	{
		[Address(RVA = "0x1ACB08C", Offset = "0x1ACB08C", Length = "0x8")]
		[Token(Token = "0x60000A0")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB094", Offset = "0x1ACB094", Length = "0x8")]
		[Token(Token = "0x60000A1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000035")]
	public uint baseMarkGlyphID
	{
		[Address(RVA = "0x1ACB07C", Offset = "0x1ACB07C", Length = "0x8")]
		[Token(Token = "0x600009E")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB084", Offset = "0x1ACB084", Length = "0x8")]
		[Token(Token = "0x600009F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000037")]
	public uint combiningMarkGlyphID
	{
		[Address(RVA = "0x1ACB09C", Offset = "0x1ACB09C", Length = "0x8")]
		[Token(Token = "0x60000A2")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB0A4", Offset = "0x1ACB0A4", Length = "0x8")]
		[Token(Token = "0x60000A3")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000038")]
	public MarkPositionAdjustment combiningMarkPositionAdjustment
	{
		[Address(RVA = "0x1ACB0AC", Offset = "0x1ACB0AC", Length = "0x8")]
		[Token(Token = "0x60000A4")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB0B4", Offset = "0x1ACB0B4", Length = "0x8")]
		[Token(Token = "0x60000A5")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1ACB08C", Offset = "0x1ACB08C", Length = "0x8")]
	[Token(Token = "0x60000A0")]
	public GlyphAnchorPoint get_baseMarkGlyphAnchorPoint() { }

	[Address(RVA = "0x1ACB07C", Offset = "0x1ACB07C", Length = "0x8")]
	[Token(Token = "0x600009E")]
	public uint get_baseMarkGlyphID() { }

	[Address(RVA = "0x1ACB09C", Offset = "0x1ACB09C", Length = "0x8")]
	[Token(Token = "0x60000A2")]
	public uint get_combiningMarkGlyphID() { }

	[Address(RVA = "0x1ACB0AC", Offset = "0x1ACB0AC", Length = "0x8")]
	[Token(Token = "0x60000A4")]
	public MarkPositionAdjustment get_combiningMarkPositionAdjustment() { }

	[Address(RVA = "0x1ACB094", Offset = "0x1ACB094", Length = "0x8")]
	[Token(Token = "0x60000A1")]
	public void set_baseMarkGlyphAnchorPoint(GlyphAnchorPoint value) { }

	[Address(RVA = "0x1ACB084", Offset = "0x1ACB084", Length = "0x8")]
	[Token(Token = "0x600009F")]
	public void set_baseMarkGlyphID(uint value) { }

	[Address(RVA = "0x1ACB0A4", Offset = "0x1ACB0A4", Length = "0x8")]
	[Token(Token = "0x60000A3")]
	public void set_combiningMarkGlyphID(uint value) { }

	[Address(RVA = "0x1ACB0B4", Offset = "0x1ACB0B4", Length = "0x8")]
	[Token(Token = "0x60000A5")]
	public void set_combiningMarkPositionAdjustment(MarkPositionAdjustment value) { }

}

