namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x20005BA")]
internal class LayoutProcessorNative : ILayoutProcessor
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40014B9")]
	private LayoutState m_State; //Field offset: 0x10

	[Address(RVA = "0x1BF1EBC", Offset = "0x1BF1EBC", Length = "0x3C")]
	[Token(Token = "0x60027CB")]
	public LayoutProcessorNative() { }

	[Address(RVA = "0x1BF3958", Offset = "0x1BF3958", Length = "0x1C8")]
	[Token(Token = "0x60027CA")]
	private override void UnityEngine.UIElements.Layout.ILayoutProcessor.CalculateLayout(LayoutNode node, float parentWidth, float parentHeight, LayoutDirection parentDirection) { }

}

