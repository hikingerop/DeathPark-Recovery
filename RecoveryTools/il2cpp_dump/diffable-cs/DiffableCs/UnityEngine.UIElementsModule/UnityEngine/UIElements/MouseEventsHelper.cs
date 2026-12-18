namespace UnityEngine.UIElements;

[Token(Token = "0x200020D")]
internal static class MouseEventsHelper
{

	[Address(RVA = "0xF400B0", Offset = "0xF400B0", Length = "0x5DC")]
	[Token(Token = "0x6000EA0")]
	internal static void SendEnterLeave(VisualElement previousTopElementUnderMouse, VisualElement currentTopElementUnderMouse, IMouseEvent triggerEvent, Vector2 mousePosition) { }

	[Address(RVA = "0x1C84518", Offset = "0x1C84518", Length = "0x2B0")]
	[Token(Token = "0x6000EA1")]
	internal static void SendMouseOverMouseOut(VisualElement previousTopElementUnderMouse, VisualElement currentTopElementUnderMouse, IMouseEvent triggerEvent, Vector2 mousePosition) { }

}

