namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x200058C")]
internal static class LayoutProcessor
{
	[Token(Token = "0x40013E1")]
	private static ILayoutProcessor s_Processor; //Field offset: 0x0

	[Address(RVA = "0x1BF1E24", Offset = "0x1BF1E24", Length = "0x98")]
	[Token(Token = "0x6002778")]
	private static LayoutProcessor() { }

	[Address(RVA = "0x1BF1CFC", Offset = "0x1BF1CFC", Length = "0x128")]
	[Token(Token = "0x6002777")]
	public static void CalculateLayout(LayoutNode node, float parentWidth, float parentHeight, LayoutDirection parentDirection) { }

}

