namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x200058D")]
[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class InvokeMeasureFunctionDelegate : MulticastDelegate
{

	[Address(RVA = "0x1BF1EF8", Offset = "0x1BF1EF8", Length = "0xA0")]
	[Token(Token = "0x6002779")]
	public InvokeMeasureFunctionDelegate(object object, IntPtr method) { }

	[Address(RVA = "0x1BF1F98", Offset = "0x1BF1F98", Length = "0x14")]
	[Token(Token = "0x600277A")]
	public override void Invoke(ref LayoutNode node, float width, LayoutMeasureMode widthMode, float height, LayoutMeasureMode heightMode, ref IntPtr exception, out LayoutSize result) { }

}

