namespace UnityEngine.UIElements.Layout;

[DefaultMember("Item")]
[Token(Token = "0x200058A")]
internal struct LayoutNode : IEquatable<LayoutNode>
{
	[Token(Token = "0x40013DE")]
	private const int k_DefaultChildCapacity = 4; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40013DF")]
	private readonly LayoutDataAccess m_Access; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40013E0")]
	private readonly LayoutHandle m_Handle; //Field offset: 0x28

	[Token(Token = "0x170009F0")]
	public LayoutAlign AlignContent
	{
		[Address(RVA = "0x1BF024C", Offset = "0x1BF024C", Length = "0x4C")]
		[Token(Token = "0x6002734")]
		 set { } //Length: 76
	}

	[Token(Token = "0x170009EE")]
	public LayoutAlign AlignItems
	{
		[Address(RVA = "0x1BF01B4", Offset = "0x1BF01B4", Length = "0x4C")]
		[Token(Token = "0x6002732")]
		 set { } //Length: 76
	}

	[Token(Token = "0x170009EF")]
	public LayoutAlign AlignSelf
	{
		[Address(RVA = "0x1BF0200", Offset = "0x1BF0200", Length = "0x4C")]
		[Token(Token = "0x6002733")]
		 set { } //Length: 76
	}

	[Token(Token = "0x17000A16")]
	public LayoutBaselineFunction Baseline
	{
		[Address(RVA = "0x1BF1654", Offset = "0x1BF1654", Length = "0x6C")]
		[Token(Token = "0x600276C")]
		 get { } //Length: 108
	}

	[Token(Token = "0x17000A0C")]
	public float BorderBottomWidth
	{
		[Address(RVA = "0x1BF1010", Offset = "0x1BF1010", Length = "0x98")]
		[Token(Token = "0x6002750")]
		 set { } //Length: 152
	}

	[Token(Token = "0x17000A09")]
	public float BorderLeftWidth
	{
		[Address(RVA = "0x1BF0E00", Offset = "0x1BF0E00", Length = "0x80")]
		[Token(Token = "0x600274D")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000A0B")]
	public float BorderRightWidth
	{
		[Address(RVA = "0x1BF0F7C", Offset = "0x1BF0F7C", Length = "0x94")]
		[Token(Token = "0x600274F")]
		 set { } //Length: 148
	}

	[Token(Token = "0x17000A0A")]
	public float BorderTopWidth
	{
		[Address(RVA = "0x1BF0EE8", Offset = "0x1BF0EE8", Length = "0x94")]
		[Token(Token = "0x600274E")]
		 set { } //Length: 148
	}

	[Token(Token = "0x17000A00")]
	public LayoutValue Bottom
	{
		[Address(RVA = "0x1BF0A44", Offset = "0x1BF0A44", Length = "0xC")]
		[Token(Token = "0x6002744")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170009E9")]
	private LayoutList<LayoutHandle> Children
	{
		[Address(RVA = "0x1BEFACC", Offset = "0x1BEFACC", Length = "0x5C")]
		[Token(Token = "0x600272A")]
		private get { } //Length: 92
	}

	[Token(Token = "0x170009E7")]
	public float ComputedFlexBasis
	{
		[Address(RVA = "0x1BEF968", Offset = "0x1BEF968", Length = "0x14")]
		[Token(Token = "0x6002726")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000A17")]
	public LayoutConfig Config
	{
		[Address(RVA = "0x1BF16C0", Offset = "0x1BF16C0", Length = "0x68")]
		[Token(Token = "0x600276D")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170009EA")]
	public int Count
	{
		[Address(RVA = "0x1BEFB28", Offset = "0x1BEFB28", Length = "0xA4")]
		[Token(Token = "0x600272B")]
		 get { } //Length: 164
	}

	[Token(Token = "0x170009ED")]
	public LayoutDisplay Display
	{
		[Address(RVA = "0x1BF0168", Offset = "0x1BF0168", Length = "0x4C")]
		[Token(Token = "0x6002731")]
		 set { } //Length: 76
	}

	[Token(Token = "0x170009F5")]
	public LayoutValue FlexBasis
	{
		[Address(RVA = "0x1BF0430", Offset = "0x1BF0430", Length = "0x30")]
		[Token(Token = "0x6002739")]
		 set { } //Length: 48
	}

	[Token(Token = "0x170009EB")]
	public LayoutFlexDirection FlexDirection
	{
		[Address(RVA = "0x1BF007C", Offset = "0x1BF007C", Length = "0x4C")]
		[Token(Token = "0x600272F")]
		 set { } //Length: 76
	}

	[Token(Token = "0x170009F3")]
	public float FlexGrow
	{
		[Address(RVA = "0x1BF0330", Offset = "0x1BF0330", Length = "0x58")]
		[Token(Token = "0x6002737")]
		 set { } //Length: 88
	}

	[Token(Token = "0x170009F4")]
	public float FlexShrink
	{
		[Address(RVA = "0x1BF03D8", Offset = "0x1BF03D8", Length = "0x58")]
		[Token(Token = "0x6002738")]
		 set { } //Length: 88
	}

	[Token(Token = "0x17000A0F")]
	public LayoutHandle Handle
	{
		[Address(RVA = "0x1BF1234", Offset = "0x1BF1234", Length = "0x8")]
		[Token(Token = "0x6002760")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000A13")]
	public bool HasNewLayout
	{
		[Address(RVA = "0x1BF1320", Offset = "0x1BF1320", Length = "0x5C")]
		[Token(Token = "0x6002765")]
		 get { } //Length: 92
		[Address(RVA = "0x1BF1388", Offset = "0x1BF1388", Length = "0x7C")]
		[Token(Token = "0x6002766")]
		 set { } //Length: 124
	}

	[Token(Token = "0x170009F7")]
	public LayoutValue Height
	{
		[Address(RVA = "0x1BF0550", Offset = "0x1BF0550", Length = "0x94")]
		[Token(Token = "0x600273B")]
		 set { } //Length: 148
	}

	[Token(Token = "0x17000A12")]
	public bool IsDirty
	{
		[Address(RVA = "0x1BF123C", Offset = "0x1BF123C", Length = "0x5C")]
		[Token(Token = "0x6002763")]
		 get { } //Length: 92
		[Address(RVA = "0x1BF12A4", Offset = "0x1BF12A4", Length = "0x6C")]
		[Token(Token = "0x6002764")]
		 set { } //Length: 108
	}

	[Token(Token = "0x17000A14")]
	public bool IsMeasureDefined
	{
		[Address(RVA = "0x1BF1424", Offset = "0x1BF1424", Length = "0x60")]
		[Token(Token = "0x6002767")]
		 get { } //Length: 96
	}

	[Token(Token = "0x17000A0E")]
	public bool IsUndefined
	{
		[Address(RVA = "0x1BEF19C", Offset = "0x1BEF19C", Length = "0x20")]
		[Token(Token = "0x600275F")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170009EC")]
	public LayoutJustify JustifyContent
	{
		[Address(RVA = "0x1BF011C", Offset = "0x1BF011C", Length = "0x4C")]
		[Token(Token = "0x6002730")]
		 set { } //Length: 76
	}

	[Token(Token = "0x17000A10")]
	public LayoutComputedData Layout
	{
		[Address(RVA = "0x1BEF6A0", Offset = "0x1BEF6A0", Length = "0x54")]
		[Token(Token = "0x6002761")]
		 get { } //Length: 84
	}

	[Token(Token = "0x170009E6")]
	public float LayoutBorderBottom
	{
		[Address(RVA = "0x1BEF954", Offset = "0x1BEF954", Length = "0x14")]
		[Token(Token = "0x6002725")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009E3")]
	public float LayoutBorderLeft
	{
		[Address(RVA = "0x1BEF8B8", Offset = "0x1BEF8B8", Length = "0x44")]
		[Token(Token = "0x6002722")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170009E5")]
	public float LayoutBorderRight
	{
		[Address(RVA = "0x1BEF910", Offset = "0x1BEF910", Length = "0x44")]
		[Token(Token = "0x6002724")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170009E4")]
	public float LayoutBorderTop
	{
		[Address(RVA = "0x1BEF8FC", Offset = "0x1BEF8FC", Length = "0x14")]
		[Token(Token = "0x6002723")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009D8")]
	public float LayoutBottom
	{
		[Address(RVA = "0x1BEF71C", Offset = "0x1BEF71C", Length = "0x14")]
		[Token(Token = "0x6002717")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009DA")]
	public float LayoutHeight
	{
		[Address(RVA = "0x1BEF744", Offset = "0x1BEF744", Length = "0x14")]
		[Token(Token = "0x6002719")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009DE")]
	public float LayoutMarginBottom
	{
		[Address(RVA = "0x1BEF7F4", Offset = "0x1BEF7F4", Length = "0x14")]
		[Token(Token = "0x600271D")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009DB")]
	public float LayoutMarginLeft
	{
		[Address(RVA = "0x1BEF758", Offset = "0x1BEF758", Length = "0x44")]
		[Token(Token = "0x600271A")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170009DD")]
	public float LayoutMarginRight
	{
		[Address(RVA = "0x1BEF7B0", Offset = "0x1BEF7B0", Length = "0x44")]
		[Token(Token = "0x600271C")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170009DC")]
	public float LayoutMarginTop
	{
		[Address(RVA = "0x1BEF79C", Offset = "0x1BEF79C", Length = "0x14")]
		[Token(Token = "0x600271B")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009E2")]
	public float LayoutPaddingBottom
	{
		[Address(RVA = "0x1BEF8A4", Offset = "0x1BEF8A4", Length = "0x14")]
		[Token(Token = "0x6002721")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009DF")]
	public float LayoutPaddingLeft
	{
		[Address(RVA = "0x1BEF808", Offset = "0x1BEF808", Length = "0x44")]
		[Token(Token = "0x600271E")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170009E1")]
	public float LayoutPaddingRight
	{
		[Address(RVA = "0x1BEF860", Offset = "0x1BEF860", Length = "0x44")]
		[Token(Token = "0x6002720")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170009E0")]
	public float LayoutPaddingTop
	{
		[Address(RVA = "0x1BEF84C", Offset = "0x1BEF84C", Length = "0x14")]
		[Token(Token = "0x600271F")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009D7")]
	public float LayoutRight
	{
		[Address(RVA = "0x1BEF708", Offset = "0x1BEF708", Length = "0x14")]
		[Token(Token = "0x6002716")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009D9")]
	public float LayoutWidth
	{
		[Address(RVA = "0x1BEF730", Offset = "0x1BEF730", Length = "0x14")]
		[Token(Token = "0x6002718")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009D5")]
	public float LayoutX
	{
		[Address(RVA = "0x1BEF68C", Offset = "0x1BEF68C", Length = "0x14")]
		[Token(Token = "0x6002714")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009D6")]
	public float LayoutY
	{
		[Address(RVA = "0x1BEF6F4", Offset = "0x1BEF6F4", Length = "0x14")]
		[Token(Token = "0x6002715")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170009FD")]
	public LayoutValue Left
	{
		[Address(RVA = "0x1BF08A8", Offset = "0x1BF08A8", Length = "0xC")]
		[Token(Token = "0x6002741")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000A04")]
	public LayoutValue MarginBottom
	{
		[Address(RVA = "0x1BF0C4C", Offset = "0x1BF0C4C", Length = "0xC")]
		[Token(Token = "0x6002748")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000A01")]
	public LayoutValue MarginLeft
	{
		[Address(RVA = "0x1BF0A50", Offset = "0x1BF0A50", Length = "0xC")]
		[Token(Token = "0x6002745")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000A03")]
	public LayoutValue MarginRight
	{
		[Address(RVA = "0x1BF0C40", Offset = "0x1BF0C40", Length = "0xC")]
		[Token(Token = "0x6002747")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000A02")]
	public LayoutValue MarginTop
	{
		[Address(RVA = "0x1BF0C34", Offset = "0x1BF0C34", Length = "0xC")]
		[Token(Token = "0x6002746")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170009F9")]
	public LayoutValue MaxHeight
	{
		[Address(RVA = "0x1BF06B4", Offset = "0x1BF06B4", Length = "0x94")]
		[Token(Token = "0x600273D")]
		 set { } //Length: 148
	}

	[Token(Token = "0x170009F8")]
	public LayoutValue MaxWidth
	{
		[Address(RVA = "0x1BF05E4", Offset = "0x1BF05E4", Length = "0x80")]
		[Token(Token = "0x600273C")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000A15")]
	public LayoutMeasureFunction Measure
	{
		[Address(RVA = "0x1BF1484", Offset = "0x1BF1484", Length = "0x6C")]
		[Token(Token = "0x6002768")]
		 get { } //Length: 108
		[Address(RVA = "0x1BF14F0", Offset = "0x1BF14F0", Length = "0x7C")]
		[Token(Token = "0x6002769")]
		 set { } //Length: 124
	}

	[Token(Token = "0x170009FB")]
	public LayoutValue MinHeight
	{
		[Address(RVA = "0x1BF07C8", Offset = "0x1BF07C8", Length = "0x94")]
		[Token(Token = "0x600273F")]
		 set { } //Length: 148
	}

	[Token(Token = "0x170009FA")]
	public LayoutValue MinWidth
	{
		[Address(RVA = "0x1BF0748", Offset = "0x1BF0748", Length = "0x80")]
		[Token(Token = "0x600273E")]
		 set { } //Length: 128
	}

	[Token(Token = "0x170009FC")]
	public LayoutOverflow Overflow
	{
		[Address(RVA = "0x1BF085C", Offset = "0x1BF085C", Length = "0x4C")]
		[Token(Token = "0x6002740")]
		 set { } //Length: 76
	}

	[Token(Token = "0x17000A08")]
	public LayoutValue PaddingBottom
	{
		[Address(RVA = "0x1BF0DF4", Offset = "0x1BF0DF4", Length = "0xC")]
		[Token(Token = "0x600274C")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000A05")]
	public LayoutValue PaddingLeft
	{
		[Address(RVA = "0x1BF0C58", Offset = "0x1BF0C58", Length = "0xC")]
		[Token(Token = "0x6002749")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000A07")]
	public LayoutValue PaddingRight
	{
		[Address(RVA = "0x1BF0DE8", Offset = "0x1BF0DE8", Length = "0xC")]
		[Token(Token = "0x600274B")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000A06")]
	public LayoutValue PaddingTop
	{
		[Address(RVA = "0x1BF0DDC", Offset = "0x1BF0DDC", Length = "0xC")]
		[Token(Token = "0x600274A")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170009E8")]
	public LayoutNode Parent
	{
		[Address(RVA = "0x1BEF9DC", Offset = "0x1BEF9DC", Length = "0x88")]
		[Token(Token = "0x6002728")]
		 get { } //Length: 136
		[Address(RVA = "0x1BEFA64", Offset = "0x1BEFA64", Length = "0x68")]
		[Token(Token = "0x6002729")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170009F1")]
	public LayoutPositionType PositionType
	{
		[Address(RVA = "0x1BF0298", Offset = "0x1BF0298", Length = "0x4C")]
		[Token(Token = "0x6002735")]
		 set { } //Length: 76
	}

	[Token(Token = "0x170009FF")]
	public LayoutValue Right
	{
		[Address(RVA = "0x1BF0A38", Offset = "0x1BF0A38", Length = "0xC")]
		[Token(Token = "0x6002743")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000A11")]
	public LayoutStyleData Style
	{
		[Address(RVA = "0x1BF00C8", Offset = "0x1BF00C8", Length = "0x54")]
		[Token(Token = "0x6002762")]
		 get { } //Length: 84
	}

	[Token(Token = "0x170009FE")]
	public LayoutValue Top
	{
		[Address(RVA = "0x1BF0A2C", Offset = "0x1BF0A2C", Length = "0xC")]
		[Token(Token = "0x6002742")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000A0D")]
	public static LayoutNode Undefined
	{
		[Address(RVA = "0x1BEF1DC", Offset = "0x1BEF1DC", Length = "0x10")]
		[Token(Token = "0x600275D")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170009F6")]
	public LayoutValue Width
	{
		[Address(RVA = "0x1BF04D0", Offset = "0x1BF04D0", Length = "0x80")]
		[Token(Token = "0x600273A")]
		 set { } //Length: 128
	}

	[Token(Token = "0x170009F2")]
	public LayoutWrap Wrap
	{
		[Address(RVA = "0x1BF02E4", Offset = "0x1BF02E4", Length = "0x4C")]
		[Token(Token = "0x6002736")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x1BEEE84", Offset = "0x1BEEE84", Length = "0x14")]
	[Token(Token = "0x600275E")]
	internal LayoutNode(LayoutDataAccess access, LayoutHandle handle) { }

	[Address(RVA = "0x1BF1C60", Offset = "0x1BF1C60", Length = "0x9C")]
	[Token(Token = "0x6002775")]
	public void CalculateLayout(float width = NaN, float height = NaN) { }

	[Address(RVA = "0x1BEFF98", Offset = "0x1BEFF98", Length = "0xE4")]
	[Token(Token = "0x600272E")]
	public void Clear() { }

	[Address(RVA = "0x1BF1730", Offset = "0x1BF1730", Length = "0x408")]
	[Token(Token = "0x6002770")]
	public void CopyFromComputedStyle(ComputedStyle style) { }

	[Address(RVA = "0x1BF1BC4", Offset = "0x1BF1BC4", Length = "0x88")]
	[Token(Token = "0x6002773")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1BF1B98", Offset = "0x1BF1B98", Length = "0x2C")]
	[Token(Token = "0x6002772")]
	public override bool Equals(LayoutNode other) { }

	[Address(RVA = "0x1BF1654", Offset = "0x1BF1654", Length = "0x6C")]
	[Token(Token = "0x600276C")]
	public LayoutBaselineFunction get_Baseline() { }

	[Address(RVA = "0x1BEFACC", Offset = "0x1BEFACC", Length = "0x5C")]
	[Token(Token = "0x600272A")]
	private LayoutList<LayoutHandle> get_Children() { }

	[Address(RVA = "0x1BEF968", Offset = "0x1BEF968", Length = "0x14")]
	[Token(Token = "0x6002726")]
	public float get_ComputedFlexBasis() { }

	[Address(RVA = "0x1BEFB28", Offset = "0x1BEFB28", Length = "0xA4")]
	[Token(Token = "0x600272B")]
	public int get_Count() { }

	[Address(RVA = "0x1BF1234", Offset = "0x1BF1234", Length = "0x8")]
	[Token(Token = "0x6002760")]
	public LayoutHandle get_Handle() { }

	[Address(RVA = "0x1BF1320", Offset = "0x1BF1320", Length = "0x5C")]
	[Token(Token = "0x6002765")]
	public bool get_HasNewLayout() { }

	[Address(RVA = "0x1BF123C", Offset = "0x1BF123C", Length = "0x5C")]
	[Token(Token = "0x6002763")]
	public bool get_IsDirty() { }

	[Address(RVA = "0x1BF1424", Offset = "0x1BF1424", Length = "0x60")]
	[Token(Token = "0x6002767")]
	public bool get_IsMeasureDefined() { }

	[Address(RVA = "0x1BEF19C", Offset = "0x1BEF19C", Length = "0x20")]
	[Token(Token = "0x600275F")]
	public bool get_IsUndefined() { }

	[Address(RVA = "0x1BEF6A0", Offset = "0x1BEF6A0", Length = "0x54")]
	[Token(Token = "0x6002761")]
	public LayoutComputedData get_Layout() { }

	[Address(RVA = "0x1BEF954", Offset = "0x1BEF954", Length = "0x14")]
	[Token(Token = "0x6002725")]
	public float get_LayoutBorderBottom() { }

	[Address(RVA = "0x1BEF8B8", Offset = "0x1BEF8B8", Length = "0x44")]
	[Token(Token = "0x6002722")]
	public float get_LayoutBorderLeft() { }

	[Address(RVA = "0x1BEF910", Offset = "0x1BEF910", Length = "0x44")]
	[Token(Token = "0x6002724")]
	public float get_LayoutBorderRight() { }

	[Address(RVA = "0x1BEF8FC", Offset = "0x1BEF8FC", Length = "0x14")]
	[Token(Token = "0x6002723")]
	public float get_LayoutBorderTop() { }

	[Address(RVA = "0x1BEF71C", Offset = "0x1BEF71C", Length = "0x14")]
	[Token(Token = "0x6002717")]
	public float get_LayoutBottom() { }

	[Address(RVA = "0x1BEF744", Offset = "0x1BEF744", Length = "0x14")]
	[Token(Token = "0x6002719")]
	public float get_LayoutHeight() { }

	[Address(RVA = "0x1BEF7F4", Offset = "0x1BEF7F4", Length = "0x14")]
	[Token(Token = "0x600271D")]
	public float get_LayoutMarginBottom() { }

	[Address(RVA = "0x1BEF758", Offset = "0x1BEF758", Length = "0x44")]
	[Token(Token = "0x600271A")]
	public float get_LayoutMarginLeft() { }

	[Address(RVA = "0x1BEF7B0", Offset = "0x1BEF7B0", Length = "0x44")]
	[Token(Token = "0x600271C")]
	public float get_LayoutMarginRight() { }

	[Address(RVA = "0x1BEF79C", Offset = "0x1BEF79C", Length = "0x14")]
	[Token(Token = "0x600271B")]
	public float get_LayoutMarginTop() { }

	[Address(RVA = "0x1BEF8A4", Offset = "0x1BEF8A4", Length = "0x14")]
	[Token(Token = "0x6002721")]
	public float get_LayoutPaddingBottom() { }

	[Address(RVA = "0x1BEF808", Offset = "0x1BEF808", Length = "0x44")]
	[Token(Token = "0x600271E")]
	public float get_LayoutPaddingLeft() { }

	[Address(RVA = "0x1BEF860", Offset = "0x1BEF860", Length = "0x44")]
	[Token(Token = "0x6002720")]
	public float get_LayoutPaddingRight() { }

	[Address(RVA = "0x1BEF84C", Offset = "0x1BEF84C", Length = "0x14")]
	[Token(Token = "0x600271F")]
	public float get_LayoutPaddingTop() { }

	[Address(RVA = "0x1BEF708", Offset = "0x1BEF708", Length = "0x14")]
	[Token(Token = "0x6002716")]
	public float get_LayoutRight() { }

	[Address(RVA = "0x1BEF730", Offset = "0x1BEF730", Length = "0x14")]
	[Token(Token = "0x6002718")]
	public float get_LayoutWidth() { }

	[Address(RVA = "0x1BEF68C", Offset = "0x1BEF68C", Length = "0x14")]
	[Token(Token = "0x6002714")]
	public float get_LayoutX() { }

	[Address(RVA = "0x1BEF6F4", Offset = "0x1BEF6F4", Length = "0x14")]
	[Token(Token = "0x6002715")]
	public float get_LayoutY() { }

	[Address(RVA = "0x1BF1484", Offset = "0x1BF1484", Length = "0x6C")]
	[Token(Token = "0x6002768")]
	public LayoutMeasureFunction get_Measure() { }

	[Address(RVA = "0x1BEF9DC", Offset = "0x1BEF9DC", Length = "0x88")]
	[Token(Token = "0x6002728")]
	public LayoutNode get_Parent() { }

	[Address(RVA = "0x1BF00C8", Offset = "0x1BF00C8", Length = "0x54")]
	[Token(Token = "0x6002762")]
	public LayoutStyleData get_Style() { }

	[Address(RVA = "0x1BEF1DC", Offset = "0x1BEF1DC", Length = "0x10")]
	[Token(Token = "0x600275D")]
	public static LayoutNode get_Undefined() { }

	[Address(RVA = "0x1BF1C4C", Offset = "0x1BF1C4C", Length = "0x14")]
	[Token(Token = "0x6002774")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1BEF97C", Offset = "0x1BEF97C", Length = "0x60")]
	[Token(Token = "0x6002727")]
	private float GetLayoutValue(Single* buffer, LayoutEdge edge) { }

	[Address(RVA = "0x1BF15E8", Offset = "0x1BF15E8", Length = "0x6C")]
	[Token(Token = "0x600276B")]
	public VisualElement GetOwner() { }

	[Address(RVA = "0x1BEFBCC", Offset = "0x1BEFBCC", Length = "0x138")]
	[Token(Token = "0x600272C")]
	public void Insert(int index, LayoutNode child) { }

	[Address(RVA = "0x1BEFD04", Offset = "0x1BEFD04", Length = "0x74")]
	[Token(Token = "0x600276E")]
	public void MarkDirty() { }

	[Address(RVA = "0x1BF1728", Offset = "0x1BF1728", Length = "0x8")]
	[Token(Token = "0x600276F")]
	public void MarkLayoutSeen() { }

	[Address(RVA = "0x1BEFD78", Offset = "0x1BEFD78", Length = "0x220")]
	[Token(Token = "0x600272D")]
	public void RemoveAt(int index) { }

	[Address(RVA = "0x1BF024C", Offset = "0x1BF024C", Length = "0x4C")]
	[Token(Token = "0x6002734")]
	public void set_AlignContent(LayoutAlign value) { }

	[Address(RVA = "0x1BF01B4", Offset = "0x1BF01B4", Length = "0x4C")]
	[Token(Token = "0x6002732")]
	public void set_AlignItems(LayoutAlign value) { }

	[Address(RVA = "0x1BF0200", Offset = "0x1BF0200", Length = "0x4C")]
	[Token(Token = "0x6002733")]
	public void set_AlignSelf(LayoutAlign value) { }

	[Address(RVA = "0x1BF1010", Offset = "0x1BF1010", Length = "0x98")]
	[Token(Token = "0x6002750")]
	public void set_BorderBottomWidth(float value) { }

	[Address(RVA = "0x1BF0E00", Offset = "0x1BF0E00", Length = "0x80")]
	[Token(Token = "0x600274D")]
	public void set_BorderLeftWidth(float value) { }

	[Address(RVA = "0x1BF0F7C", Offset = "0x1BF0F7C", Length = "0x94")]
	[Token(Token = "0x600274F")]
	public void set_BorderRightWidth(float value) { }

	[Address(RVA = "0x1BF0EE8", Offset = "0x1BF0EE8", Length = "0x94")]
	[Token(Token = "0x600274E")]
	public void set_BorderTopWidth(float value) { }

	[Address(RVA = "0x1BF0A44", Offset = "0x1BF0A44", Length = "0xC")]
	[Token(Token = "0x6002744")]
	public void set_Bottom(LayoutValue value) { }

	[Address(RVA = "0x1BF16C0", Offset = "0x1BF16C0", Length = "0x68")]
	[Token(Token = "0x600276D")]
	public void set_Config(LayoutConfig value) { }

	[Address(RVA = "0x1BF0168", Offset = "0x1BF0168", Length = "0x4C")]
	[Token(Token = "0x6002731")]
	public void set_Display(LayoutDisplay value) { }

	[Address(RVA = "0x1BF0430", Offset = "0x1BF0430", Length = "0x30")]
	[Token(Token = "0x6002739")]
	public void set_FlexBasis(LayoutValue value) { }

	[Address(RVA = "0x1BF007C", Offset = "0x1BF007C", Length = "0x4C")]
	[Token(Token = "0x600272F")]
	public void set_FlexDirection(LayoutFlexDirection value) { }

	[Address(RVA = "0x1BF0330", Offset = "0x1BF0330", Length = "0x58")]
	[Token(Token = "0x6002737")]
	public void set_FlexGrow(float value) { }

	[Address(RVA = "0x1BF03D8", Offset = "0x1BF03D8", Length = "0x58")]
	[Token(Token = "0x6002738")]
	public void set_FlexShrink(float value) { }

	[Address(RVA = "0x1BF1388", Offset = "0x1BF1388", Length = "0x7C")]
	[Token(Token = "0x6002766")]
	public void set_HasNewLayout(bool value) { }

	[Address(RVA = "0x1BF0550", Offset = "0x1BF0550", Length = "0x94")]
	[Token(Token = "0x600273B")]
	public void set_Height(LayoutValue value) { }

	[Address(RVA = "0x1BF12A4", Offset = "0x1BF12A4", Length = "0x6C")]
	[Token(Token = "0x6002764")]
	public void set_IsDirty(bool value) { }

	[Address(RVA = "0x1BF011C", Offset = "0x1BF011C", Length = "0x4C")]
	[Token(Token = "0x6002730")]
	public void set_JustifyContent(LayoutJustify value) { }

	[Address(RVA = "0x1BF08A8", Offset = "0x1BF08A8", Length = "0xC")]
	[Token(Token = "0x6002741")]
	public void set_Left(LayoutValue value) { }

	[Address(RVA = "0x1BF0C4C", Offset = "0x1BF0C4C", Length = "0xC")]
	[Token(Token = "0x6002748")]
	public void set_MarginBottom(LayoutValue value) { }

	[Address(RVA = "0x1BF0A50", Offset = "0x1BF0A50", Length = "0xC")]
	[Token(Token = "0x6002745")]
	public void set_MarginLeft(LayoutValue value) { }

	[Address(RVA = "0x1BF0C40", Offset = "0x1BF0C40", Length = "0xC")]
	[Token(Token = "0x6002747")]
	public void set_MarginRight(LayoutValue value) { }

	[Address(RVA = "0x1BF0C34", Offset = "0x1BF0C34", Length = "0xC")]
	[Token(Token = "0x6002746")]
	public void set_MarginTop(LayoutValue value) { }

	[Address(RVA = "0x1BF06B4", Offset = "0x1BF06B4", Length = "0x94")]
	[Token(Token = "0x600273D")]
	public void set_MaxHeight(LayoutValue value) { }

	[Address(RVA = "0x1BF05E4", Offset = "0x1BF05E4", Length = "0x80")]
	[Token(Token = "0x600273C")]
	public void set_MaxWidth(LayoutValue value) { }

	[Address(RVA = "0x1BF14F0", Offset = "0x1BF14F0", Length = "0x7C")]
	[Token(Token = "0x6002769")]
	public void set_Measure(LayoutMeasureFunction value) { }

	[Address(RVA = "0x1BF07C8", Offset = "0x1BF07C8", Length = "0x94")]
	[Token(Token = "0x600273F")]
	public void set_MinHeight(LayoutValue value) { }

	[Address(RVA = "0x1BF0748", Offset = "0x1BF0748", Length = "0x80")]
	[Token(Token = "0x600273E")]
	public void set_MinWidth(LayoutValue value) { }

	[Address(RVA = "0x1BF085C", Offset = "0x1BF085C", Length = "0x4C")]
	[Token(Token = "0x6002740")]
	public void set_Overflow(LayoutOverflow value) { }

	[Address(RVA = "0x1BF0DF4", Offset = "0x1BF0DF4", Length = "0xC")]
	[Token(Token = "0x600274C")]
	public void set_PaddingBottom(LayoutValue value) { }

	[Address(RVA = "0x1BF0C58", Offset = "0x1BF0C58", Length = "0xC")]
	[Token(Token = "0x6002749")]
	public void set_PaddingLeft(LayoutValue value) { }

	[Address(RVA = "0x1BF0DE8", Offset = "0x1BF0DE8", Length = "0xC")]
	[Token(Token = "0x600274B")]
	public void set_PaddingRight(LayoutValue value) { }

	[Address(RVA = "0x1BF0DDC", Offset = "0x1BF0DDC", Length = "0xC")]
	[Token(Token = "0x600274A")]
	public void set_PaddingTop(LayoutValue value) { }

	[Address(RVA = "0x1BEFA64", Offset = "0x1BEFA64", Length = "0x68")]
	[Token(Token = "0x6002729")]
	public void set_Parent(LayoutNode value) { }

	[Address(RVA = "0x1BF0298", Offset = "0x1BF0298", Length = "0x4C")]
	[Token(Token = "0x6002735")]
	public void set_PositionType(LayoutPositionType value) { }

	[Address(RVA = "0x1BF0A38", Offset = "0x1BF0A38", Length = "0xC")]
	[Token(Token = "0x6002743")]
	public void set_Right(LayoutValue value) { }

	[Address(RVA = "0x1BF0A2C", Offset = "0x1BF0A2C", Length = "0xC")]
	[Token(Token = "0x6002742")]
	public void set_Top(LayoutValue value) { }

	[Address(RVA = "0x1BF04D0", Offset = "0x1BF04D0", Length = "0x80")]
	[Token(Token = "0x600273A")]
	public void set_Width(LayoutValue value) { }

	[Address(RVA = "0x1BF02E4", Offset = "0x1BF02E4", Length = "0x4C")]
	[Token(Token = "0x6002736")]
	public void set_Wrap(LayoutWrap value) { }

	[Address(RVA = "0x1BF156C", Offset = "0x1BF156C", Length = "0x7C")]
	[Token(Token = "0x600276A")]
	public void SetOwner(VisualElement func) { }

	[Address(RVA = "0x1BF0A5C", Offset = "0x1BF0A5C", Length = "0x1D8")]
	[Token(Token = "0x6002758")]
	private void SetStyleEdgeMargin(LayoutEdge edge, LayoutValue value) { }

	[Address(RVA = "0x1BF0C64", Offset = "0x1BF0C64", Length = "0x178")]
	[Token(Token = "0x6002759")]
	private void SetStyleEdgePadding(LayoutEdge edge, LayoutValue value) { }

	[Address(RVA = "0x1BF08B4", Offset = "0x1BF08B4", Length = "0x178")]
	[Token(Token = "0x6002757")]
	private void SetStyleEdgePosition(LayoutEdge edge, LayoutValue value) { }

	[Address(RVA = "0x1BF0664", Offset = "0x1BF0664", Length = "0x50")]
	[Token(Token = "0x6002752")]
	private void SetStyleValue(ref LayoutValue currentValue, LayoutValue newValue) { }

	[Address(RVA = "0x1BF1160", Offset = "0x1BF1160", Length = "0x20")]
	[Token(Token = "0x6002756")]
	private void SetStyleValueAuto(ref LayoutValue currentValue) { }

	[Address(RVA = "0x1BF10A8", Offset = "0x1BF10A8", Length = "0x40")]
	[Token(Token = "0x6002755")]
	private void SetStyleValuePercent(ref LayoutValue currentValue, LayoutValue newValue) { }

	[Address(RVA = "0x1BF10E8", Offset = "0x1BF10E8", Length = "0x78")]
	[Token(Token = "0x6002754")]
	private void SetStyleValuePoint(ref LayoutValue currentValue, LayoutValue newValue) { }

	[Address(RVA = "0x1BF0460", Offset = "0x1BF0460", Length = "0x70")]
	[Token(Token = "0x6002753")]
	private void SetStyleValueUnit(ref LayoutValue currentValue, LayoutValue newValue) { }

	[Address(RVA = "0x1BF0388", Offset = "0x1BF0388", Length = "0x50")]
	[Token(Token = "0x6002751")]
	private void SetValue(ref float currentValue, float newValue) { }

	[Address(RVA = "0x1BF1B38", Offset = "0x1BF1B38", Length = "0x60")]
	[Token(Token = "0x6002771")]
	public void SoftReset() { }

	[Address(RVA = "0x1BF11EC", Offset = "0x1BF11EC", Length = "0x20")]
	[Token(Token = "0x600275B")]
	private void StyleEdgeSetAuto(ref LayoutValue value) { }

	[Address(RVA = "0x1BF11AC", Offset = "0x1BF11AC", Length = "0x40")]
	[Token(Token = "0x600275A")]
	private void StyleEdgeSetPercent(ref LayoutValue value, float newValue) { }

	[Address(RVA = "0x1BF0E80", Offset = "0x1BF0E80", Length = "0x68")]
	[Token(Token = "0x600275C")]
	private void StyleEdgeSetPoint(ref LayoutValue value, float newValue) { }

}

