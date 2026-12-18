namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x200058F")]
internal static class LayoutDelegates
{
	[Token(Token = "0x40013E2")]
	private static readonly ProfilerMarker s_InvokeMeasureFunctionMarker; //Field offset: 0x0
	[Token(Token = "0x40013E3")]
	private static readonly ProfilerMarker s_InvokeBaselineFunctionMarker; //Field offset: 0x8
	[Token(Token = "0x40013E4")]
	private static readonly InvokeMeasureFunctionDelegate s_InvokeMeasureDelegate; //Field offset: 0x10
	[Token(Token = "0x40013E5")]
	private static readonly InvokeBaselineFunctionDelegate s_InvokeBaselineDelegate; //Field offset: 0x18
	[Token(Token = "0x40013E6")]
	internal static readonly IntPtr s_InvokeMeasureFunction; //Field offset: 0x20
	[Token(Token = "0x40013E7")]
	internal static readonly IntPtr s_InvokeBaselineFunction; //Field offset: 0x28

	[Address(RVA = "0x1BF23F0", Offset = "0x1BF23F0", Length = "0x1F0")]
	[Token(Token = "0x600277F")]
	private static LayoutDelegates() { }

	[Address(RVA = "0x1BF22C0", Offset = "0x1BF22C0", Length = "0x130")]
	[MonoPInvokeCallback(typeof(InvokeBaselineFunctionDelegate))]
	[Token(Token = "0x600277E")]
	private static float InvokeBaselineFunction(ref LayoutNode node, float width, float height) { }

	[Address(RVA = "0x1BF2060", Offset = "0x1BF2060", Length = "0x260")]
	[MonoPInvokeCallback(typeof(InvokeMeasureFunctionDelegate))]
	[Token(Token = "0x600277D")]
	private static void InvokeMeasureFunction(ref LayoutNode node, float width, LayoutMeasureMode widthMode, float height, LayoutMeasureMode heightMode, ref IntPtr exception, out LayoutSize result) { }

}

