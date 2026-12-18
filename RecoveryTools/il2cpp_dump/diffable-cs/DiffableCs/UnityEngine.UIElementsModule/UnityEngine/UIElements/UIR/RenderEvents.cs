namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000553")]
internal static class RenderEvents
{
	[Token(Token = "0x4001298")]
	private static readonly ProfilerMarker k_NudgeVerticesMarker; //Field offset: 0x0
	[Token(Token = "0x4001299")]
	private static readonly float VisibilityTreshold; //Field offset: 0x8

	[Address(RVA = "0x1BE1164", Offset = "0x1BE1164", Length = "0x80")]
	[Token(Token = "0x60025F7")]
	private static RenderEvents() { }

	[Address(RVA = "0x1BDEA04", Offset = "0x1BDEA04", Length = "0x530")]
	[Token(Token = "0x60025E5")]
	internal static uint DepthFirstOnChildAdded(RenderChain renderChain, VisualElement parent, VisualElement ve, int index, bool resetState) { }

	[Address(RVA = "0x1BDF690", Offset = "0x1BDF690", Length = "0x4A0")]
	[Token(Token = "0x60025E6")]
	internal static uint DepthFirstOnChildRemoving(RenderChain renderChain, VisualElement ve) { }

	[Address(RVA = "0x1BDD690", Offset = "0x1BDD690", Length = "0x530")]
	[Token(Token = "0x60025E7")]
	private static void DepthFirstOnClippingChanged(RenderChain renderChain, VisualElement parent, VisualElement ve, uint dirtyID, bool hierarchical, bool isRootOfChange, bool isPendingHierarchicalRepaint, bool inheritedClipRectIDChanged, bool inheritedMaskingChanged, UIRenderDevice device, ref ChainBuilderStats stats) { }

	[Address(RVA = "0x1BDDCA4", Offset = "0x1BDDCA4", Length = "0x3D0")]
	[Token(Token = "0x60025E8")]
	private static void DepthFirstOnOpacityChanged(RenderChain renderChain, float parentCompositeOpacity, VisualElement ve, uint dirtyID, bool hierarchical, ref ChainBuilderStats stats, bool isDoingFullVertexRegeneration = false) { }

	[Address(RVA = "0x1BDE3E0", Offset = "0x1BDE3E0", Length = "0x378")]
	[Token(Token = "0x60025EA")]
	private static void DepthFirstOnTransformOrSizeChanged(RenderChain renderChain, VisualElement parent, VisualElement ve, uint dirtyID, UIRenderDevice device, bool isAncestorOfChangeSkinned, bool transformChanged, ref ChainBuilderStats stats) { }

	[Address(RVA = "0x1BE0270", Offset = "0x1BE0270", Length = "0xC4")]
	[Token(Token = "0x60025EF")]
	private static ClipMethod DetermineSelfClipMethod(RenderChain renderChain, VisualElement ve) { }

	[Address(RVA = "0x1BDE884", Offset = "0x1BDE884", Length = "0x180")]
	[Token(Token = "0x60025E4")]
	private static Vector4 GetClipRectIDClipInfo(VisualElement ve) { }

	[Address(RVA = "0x1BDF06C", Offset = "0x1BDF06C", Length = "0x80")]
	[Token(Token = "0x60025EE")]
	private static VisualElement GetLastDeepestChild(VisualElement ve) { }

	[Address(RVA = "0x1BDE758", Offset = "0x1BDE758", Length = "0x12C")]
	[Token(Token = "0x60025E3")]
	private static Matrix4x4 GetTransformIDTransformInfo(VisualElement ve) { }

	[Address(RVA = "0x1BDF164", Offset = "0x1BDF164", Length = "0x3D0")]
	[Token(Token = "0x60025F5")]
	private static bool InitColorIDs(RenderChain renderChain, VisualElement ve) { }

	[Address(RVA = "0x1BDF144", Offset = "0x1BDF144", Length = "0x20")]
	[Token(Token = "0x60025F3")]
	internal static bool NeedsColorID(VisualElement ve) { }

	[Address(RVA = "0x1BE0B4C", Offset = "0x1BE0B4C", Length = "0xA0")]
	[Token(Token = "0x60025F4")]
	internal static bool NeedsTextCoreSettings(VisualElement ve) { }

	[Address(RVA = "0x1BDF0EC", Offset = "0x1BDF0EC", Length = "0x30")]
	[Token(Token = "0x60025F2")]
	private static bool NeedsTransformID(VisualElement ve) { }

	[Address(RVA = "0x1BE0750", Offset = "0x1BE0750", Length = "0x3FC")]
	[Token(Token = "0x60025EC")]
	private static bool NudgeVerticesToNewSpace(VisualElement ve, RenderChain renderChain, UIRenderDevice device) { }

	[Address(RVA = "0x1BDE0FC", Offset = "0x1BDE0FC", Length = "0x224")]
	[Token(Token = "0x60025E9")]
	private static void OnColorChanged(RenderChain renderChain, VisualElement ve, uint dirtyID, ref ChainBuilderStats stats) { }

	[Address(RVA = "0x1BE0ED4", Offset = "0x1BE0ED4", Length = "0x110")]
	[Token(Token = "0x60025ED")]
	private static void PrepareNudgeVertices(VisualElement ve, UIRenderDevice device, MeshHandle mesh, out IntPtr src, out IntPtr dst, out int count) { }

	[Address(RVA = "0x1BDD5A4", Offset = "0x1BDD5A4", Length = "0xEC")]
	[Token(Token = "0x60025DF")]
	internal static void ProcessOnClippingChanged(RenderChain renderChain, VisualElement ve, uint dirtyID, ref ChainBuilderStats stats) { }

	[Address(RVA = "0x1BDE074", Offset = "0x1BDE074", Length = "0x88")]
	[Token(Token = "0x60025E1")]
	internal static void ProcessOnColorChanged(RenderChain renderChain, VisualElement ve, uint dirtyID, ref ChainBuilderStats stats) { }

	[Address(RVA = "0x1BDDBC0", Offset = "0x1BDDBC0", Length = "0xE4")]
	[Token(Token = "0x60025E0")]
	internal static void ProcessOnOpacityChanged(RenderChain renderChain, VisualElement ve, uint dirtyID, ref ChainBuilderStats stats) { }

	[Address(RVA = "0x1BDE320", Offset = "0x1BDE320", Length = "0xC0")]
	[Token(Token = "0x60025E2")]
	internal static void ProcessOnTransformOrSizeChanged(RenderChain renderChain, VisualElement ve, uint dirtyID, ref ChainBuilderStats stats) { }

	[Address(RVA = "0x1BDC684", Offset = "0x1BDC684", Length = "0x4A0")]
	[Token(Token = "0x60025F6")]
	public static void SetColorValues(RenderChain renderChain, VisualElement ve) { }

	[Address(RVA = "0x1BDEF34", Offset = "0x1BDEF34", Length = "0x138")]
	[Token(Token = "0x60025F0")]
	private static bool UpdateLocalFlipsWinding(VisualElement ve) { }

	[Address(RVA = "0x1BDC424", Offset = "0x1BDC424", Length = "0x260")]
	[Token(Token = "0x60025EB")]
	public static bool UpdateTextCoreSettings(RenderChain renderChain, VisualElement ve) { }

	[Address(RVA = "0x1BE0590", Offset = "0x1BE0590", Length = "0x1C0")]
	[Token(Token = "0x60025F1")]
	private static void UpdateZeroScaling(VisualElement ve) { }

}

