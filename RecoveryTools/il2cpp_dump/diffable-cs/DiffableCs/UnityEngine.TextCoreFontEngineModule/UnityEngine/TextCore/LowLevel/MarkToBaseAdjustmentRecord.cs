namespace UnityEngine.TextCore.LowLevel;

[Token(Token = "0x2000015")]
[UsedByNativeCode]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
internal struct MarkToBaseAdjustmentRecord
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("baseGlyphID")]
	[SerializeField]
	[Token(Token = "0x4000082")]
	private uint m_BaseGlyphID; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[NativeName("baseAnchor")]
	[SerializeField]
	[Token(Token = "0x4000083")]
	private GlyphAnchorPoint m_BaseGlyphAnchorPoint; //Field offset: 0x4
	[FieldOffset(Offset = "0xC")]
	[NativeName("markGlyphID")]
	[SerializeField]
	[Token(Token = "0x4000084")]
	private uint m_MarkGlyphID; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[NativeName("markPositionAdjustment")]
	[SerializeField]
	[Token(Token = "0x4000085")]
	private MarkPositionAdjustment m_MarkPositionAdjustment; //Field offset: 0x10

	[Token(Token = "0x17000032")]
	public GlyphAnchorPoint baseGlyphAnchorPoint
	{
		[Address(RVA = "0x1ACB04C", Offset = "0x1ACB04C", Length = "0x8")]
		[Token(Token = "0x6000098")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB054", Offset = "0x1ACB054", Length = "0x8")]
		[Token(Token = "0x6000099")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000031")]
	public uint baseGlyphID
	{
		[Address(RVA = "0x1ACB03C", Offset = "0x1ACB03C", Length = "0x8")]
		[Token(Token = "0x6000096")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB044", Offset = "0x1ACB044", Length = "0x8")]
		[Token(Token = "0x6000097")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000033")]
	public uint markGlyphID
	{
		[Address(RVA = "0x1ACB05C", Offset = "0x1ACB05C", Length = "0x8")]
		[Token(Token = "0x600009A")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB064", Offset = "0x1ACB064", Length = "0x8")]
		[Token(Token = "0x600009B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000034")]
	public MarkPositionAdjustment markPositionAdjustment
	{
		[Address(RVA = "0x1ACB06C", Offset = "0x1ACB06C", Length = "0x8")]
		[Token(Token = "0x600009C")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB074", Offset = "0x1ACB074", Length = "0x8")]
		[Token(Token = "0x600009D")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1ACB04C", Offset = "0x1ACB04C", Length = "0x8")]
	[Token(Token = "0x6000098")]
	public GlyphAnchorPoint get_baseGlyphAnchorPoint() { }

	[Address(RVA = "0x1ACB03C", Offset = "0x1ACB03C", Length = "0x8")]
	[Token(Token = "0x6000096")]
	public uint get_baseGlyphID() { }

	[Address(RVA = "0x1ACB05C", Offset = "0x1ACB05C", Length = "0x8")]
	[Token(Token = "0x600009A")]
	public uint get_markGlyphID() { }

	[Address(RVA = "0x1ACB06C", Offset = "0x1ACB06C", Length = "0x8")]
	[Token(Token = "0x600009C")]
	public MarkPositionAdjustment get_markPositionAdjustment() { }

	[Address(RVA = "0x1ACB054", Offset = "0x1ACB054", Length = "0x8")]
	[Token(Token = "0x6000099")]
	public void set_baseGlyphAnchorPoint(GlyphAnchorPoint value) { }

	[Address(RVA = "0x1ACB044", Offset = "0x1ACB044", Length = "0x8")]
	[Token(Token = "0x6000097")]
	public void set_baseGlyphID(uint value) { }

	[Address(RVA = "0x1ACB064", Offset = "0x1ACB064", Length = "0x8")]
	[Token(Token = "0x600009B")]
	public void set_markGlyphID(uint value) { }

	[Address(RVA = "0x1ACB074", Offset = "0x1ACB074", Length = "0x8")]
	[Token(Token = "0x600009D")]
	public void set_markPositionAdjustment(MarkPositionAdjustment value) { }

}

