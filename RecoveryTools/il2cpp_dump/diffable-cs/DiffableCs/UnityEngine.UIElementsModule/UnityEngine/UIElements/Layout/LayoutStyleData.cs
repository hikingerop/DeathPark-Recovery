namespace UnityEngine.UIElements.Layout;

[NativeHeader("Modules/UIElements/Core/Layout/Native/LayoutModel.h")]
[RequiredByNativeCode]
[Token(Token = "0x20005B8")]
internal struct LayoutStyleData
{
	[Token(Token = "0x400149D")]
	public static LayoutStyleData Default; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400149E")]
	public LayoutDirection Direction; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400149F")]
	public LayoutFlexDirection FlexDirection; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40014A0")]
	public LayoutJustify JustifyContent; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40014A1")]
	public LayoutAlign AlignContent; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40014A2")]
	public LayoutAlign AlignItems; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40014A3")]
	public LayoutAlign AlignSelf; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40014A4")]
	public LayoutPositionType PositionType; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40014A5")]
	public float AspectRatio; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40014A6")]
	public LayoutWrap FlexWrap; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40014A7")]
	public LayoutOverflow Overflow; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40014A8")]
	public LayoutDisplay Display; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40014A9")]
	public float FlexGrow; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40014AA")]
	public float FlexShrink; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40014AB")]
	public LayoutValue FlexBasis; //Field offset: 0x34
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40014AC")]
	public FixedBuffer9<LayoutValue> border; //Field offset: 0x3C
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40014AD")]
	public FixedBuffer9<LayoutValue> position; //Field offset: 0x84
	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x40014AE")]
	public FixedBuffer9<LayoutValue> margin; //Field offset: 0xCC
	[FieldOffset(Offset = "0x114")]
	[Token(Token = "0x40014AF")]
	public FixedBuffer9<LayoutValue> padding; //Field offset: 0x114
	[FieldOffset(Offset = "0x15C")]
	[Token(Token = "0x40014B0")]
	public FixedBuffer2<LayoutValue> maxDimensions; //Field offset: 0x15C
	[FieldOffset(Offset = "0x16C")]
	[Token(Token = "0x40014B1")]
	public FixedBuffer2<LayoutValue> minDimensions; //Field offset: 0x16C
	[FieldOffset(Offset = "0x17C")]
	[Token(Token = "0x40014B2")]
	public FixedBuffer2<LayoutValue> dimensions; //Field offset: 0x17C

	[Address(RVA = "0x1BF3794", Offset = "0x1BF3794", Length = "0x15C")]
	[Token(Token = "0x60027C8")]
	private static LayoutStyleData() { }

}

