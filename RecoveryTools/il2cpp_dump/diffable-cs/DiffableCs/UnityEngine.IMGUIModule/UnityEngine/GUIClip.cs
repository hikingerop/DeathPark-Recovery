namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUIState.h")]
[NativeHeader("Modules/IMGUI/GUIClip.h")]
[Token(Token = "0x200000A")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEditor.UIBuilderModule"})]
internal sealed class GUIClip
{
	[Token(Token = "0x200000B")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEditor.UIBuilderModule"})]
	public struct ParentClipScope : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004C")]
		private bool m_Disposed; //Field offset: 0x0

		[Address(RVA = "0x1A84A8C", Offset = "0x1A84A8C", Length = "0x44")]
		[Token(Token = "0x60000BB")]
		public ParentClipScope(Matrix4x4 objectTransform, Rect clipRect) { }

		[Address(RVA = "0x1A84AD0", Offset = "0x1A84AD0", Length = "0x40")]
		[Token(Token = "0x60000BC")]
		public override void Dispose() { }

	}


	[Token(Token = "0x17000030")]
	internal static Rect visibleRect
	{
		[Address(RVA = "0x1A811B0", Offset = "0x1A811B0", Length = "0x48")]
		[FreeFunction("GetGUIState().m_CanvasGUIState.m_GUIClipState.GetVisibleRect")]
		[Token(Token = "0x60000AB")]
		internal get { } //Length: 72
	}

	[Address(RVA = "0x1A811B0", Offset = "0x1A811B0", Length = "0x48")]
	[FreeFunction("GetGUIState().m_CanvasGUIState.m_GUIClipState.GetVisibleRect")]
	[Token(Token = "0x60000AB")]
	internal static Rect get_visibleRect() { }

	[Address(RVA = "0x1A847B8", Offset = "0x1A847B8", Length = "0x3C")]
	[Token(Token = "0x60000B6")]
	private static void get_visibleRect_Injected(out Rect ret) { }

	[Address(RVA = "0x1A7EE00", Offset = "0x1A7EE00", Length = "0x64")]
	[FreeFunction("GetGUIState().m_CanvasGUIState.m_GUIClipState.GetUserMatrix")]
	[Token(Token = "0x60000AF")]
	internal static Matrix4x4 GetMatrix() { }

	[Address(RVA = "0x1A84904", Offset = "0x1A84904", Length = "0x3C")]
	[Token(Token = "0x60000B8")]
	private static void GetMatrix_Injected(out Matrix4x4 ret) { }

	[Address(RVA = "0x1A848DC", Offset = "0x1A848DC", Length = "0x28")]
	[FreeFunction("GetGUIState().m_CanvasGUIState.m_GUIClipState.GetCount")]
	[Token(Token = "0x60000AE")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static int Internal_GetCount() { }

	[Address(RVA = "0x1A848B4", Offset = "0x1A848B4", Length = "0x28")]
	[Token(Token = "0x60000AD")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void Internal_Pop() { }

	[Address(RVA = "0x1A84A64", Offset = "0x1A84A64", Length = "0x28")]
	[Token(Token = "0x60000B3")]
	internal static void Internal_PopParentClip() { }

	[Address(RVA = "0x1A847F4", Offset = "0x1A847F4", Length = "0x64")]
	[Token(Token = "0x60000AC")]
	internal static void Internal_Push(Rect screenRect, Vector2 scrollOffset, Vector2 renderOffset, bool resetOffset) { }

	[Address(RVA = "0x1A84858", Offset = "0x1A84858", Length = "0x5C")]
	[Token(Token = "0x60000B7")]
	private static void Internal_Push_Injected(in Rect screenRect, in Vector2 scrollOffset, in Vector2 renderOffset, bool resetOffset) { }

	[Address(RVA = "0x1A8497C", Offset = "0x1A8497C", Length = "0x38")]
	[Token(Token = "0x60000B1")]
	internal static void Internal_PushParentClip(Matrix4x4 objectTransform, Rect clipRect) { }

	[Address(RVA = "0x1A849B4", Offset = "0x1A849B4", Length = "0x5C")]
	[Token(Token = "0x60000B2")]
	internal static void Internal_PushParentClip(Matrix4x4 renderTransform, Matrix4x4 inputTransform, Rect clipRect) { }

	[Address(RVA = "0x1A84A10", Offset = "0x1A84A10", Length = "0x54")]
	[Token(Token = "0x60000BA")]
	private static void Internal_PushParentClip_Injected(in Matrix4x4 renderTransform, in Matrix4x4 inputTransform, in Rect clipRect) { }

	[Address(RVA = "0x1A83B64", Offset = "0x1A83B64", Length = "0x28")]
	[Token(Token = "0x60000B5")]
	internal static void Pop() { }

	[Address(RVA = "0x1A83038", Offset = "0x1A83038", Length = "0x4")]
	[Token(Token = "0x60000B4")]
	internal static void Push(Rect screenRect, Vector2 scrollOffset, Vector2 renderOffset, bool resetOffset) { }

	[Address(RVA = "0x1A7EEB0", Offset = "0x1A7EEB0", Length = "0x3C")]
	[Token(Token = "0x60000B0")]
	internal static void SetMatrix(Matrix4x4 m) { }

	[Address(RVA = "0x1A84940", Offset = "0x1A84940", Length = "0x3C")]
	[Token(Token = "0x60000B9")]
	private static void SetMatrix_Injected(in Matrix4x4 m) { }

}

