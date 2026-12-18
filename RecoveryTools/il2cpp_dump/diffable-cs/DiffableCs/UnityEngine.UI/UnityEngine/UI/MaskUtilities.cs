namespace UnityEngine.UI;

[Token(Token = "0x2000058")]
public class MaskUtilities
{

	[Address(RVA = "0x1CECE70", Offset = "0x1CECE70", Length = "0x48")]
	[Token(Token = "0x6000363")]
	public MaskUtilities() { }

	[Address(RVA = "0x1CEB4BC", Offset = "0x1CEB4BC", Length = "0x1A8")]
	[Token(Token = "0x600035E")]
	public static Transform FindRootSortOverrideCanvas(Transform start) { }

	[Address(RVA = "0x1CEC138", Offset = "0x1CEC138", Length = "0x440")]
	[Token(Token = "0x6000361")]
	public static RectMask2D GetRectMaskForClippable(IClippable clippable) { }

	[Address(RVA = "0x1CECAEC", Offset = "0x1CECAEC", Length = "0x384")]
	[Token(Token = "0x6000362")]
	public static void GetRectMasksForClip(RectMask2D clipper, List<RectMask2D> masks) { }

	[Address(RVA = "0x1CEB664", Offset = "0x1CEB664", Length = "0x298")]
	[Token(Token = "0x600035F")]
	public static int GetStencilDepth(Transform transform, Transform stopAfter) { }

	[Address(RVA = "0x1CEC994", Offset = "0x1CEC994", Length = "0x158")]
	[Token(Token = "0x6000360")]
	public static bool IsDescendantOrSelf(Transform father, Transform child) { }

	[Address(RVA = "0x1CEC71C", Offset = "0x1CEC71C", Length = "0x278")]
	[Token(Token = "0x600035C")]
	public static void Notify2DMaskStateChanged(Component mask) { }

	[Address(RVA = "0x1CEAD34", Offset = "0x1CEAD34", Length = "0x274")]
	[Token(Token = "0x600035D")]
	public static void NotifyStencilStateChanged(Component mask) { }

}

