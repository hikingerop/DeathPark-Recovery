namespace UnityEngine.UIElements;

[Token(Token = "0x2000151")]
internal class TabLayout
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006AE")]
	private TabView m_TabView; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006AF")]
	private List<VisualElement> m_TabHeaders; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006B0")]
	private bool m_IsVertical; //Field offset: 0x20

	[Address(RVA = "0x1C608FC", Offset = "0x1C608FC", Length = "0x44")]
	[Token(Token = "0x6000A3B")]
	public TabLayout(TabView tabView, bool isVertical) { }

	[Address(RVA = "0x1C60940", Offset = "0x1C60940", Length = "0x20")]
	[Token(Token = "0x6000A3C")]
	public static float GetHeight(VisualElement t) { }

	[Address(RVA = "0x1C60980", Offset = "0x1C60980", Length = "0x134")]
	[Token(Token = "0x6000A3E")]
	public float GetTabOffset(VisualElement tab) { }

	[Address(RVA = "0x1C60960", Offset = "0x1C60960", Length = "0x20")]
	[Token(Token = "0x6000A3D")]
	public static float GetWidth(VisualElement t) { }

	[Address(RVA = "0x1C60AB4", Offset = "0x1C60AB4", Length = "0x74")]
	[Token(Token = "0x6000A3F")]
	private void InitOrderTabs() { }

	[Address(RVA = "0x1C60B28", Offset = "0x1C60B28", Length = "0x38")]
	[Token(Token = "0x6000A40")]
	public void ReorderDisplay(int from, int to) { }

}

