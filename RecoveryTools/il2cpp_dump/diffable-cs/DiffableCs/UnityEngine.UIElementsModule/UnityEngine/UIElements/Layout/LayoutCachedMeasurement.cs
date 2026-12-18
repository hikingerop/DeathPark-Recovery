namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x2000591")]
internal struct LayoutCachedMeasurement
{
	[Token(Token = "0x40013EC")]
	public static LayoutCachedMeasurement Default; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40013ED")]
	public float AvailableWidth; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40013EE")]
	public float AvailableHeight; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40013EF")]
	public float ParentWidth; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40013F0")]
	public float ParentHeight; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013F1")]
	public LayoutMeasureMode WidthMeasureMode; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40013F2")]
	public LayoutMeasureMode HeightMeasureMode; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013F3")]
	public float ComputedWidth; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40013F4")]
	public float ComputedHeight; //Field offset: 0x1C

	[Address(RVA = "0x1BF2680", Offset = "0x1BF2680", Length = "0x54")]
	[Token(Token = "0x6002781")]
	private static LayoutCachedMeasurement() { }

}

