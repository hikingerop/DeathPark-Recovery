namespace UnityEngine;

[NativeHeader("Runtime/Camera/Camera.h")]
[NativeHeader("Runtime/Transform/RectTransform.h")]
[NativeHeader("Modules/UI/RectTransformUtil.h")]
[NativeHeader("Modules/UI/Canvas.h")]
[StaticAccessor("UI", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000005")]
public sealed class RectTransformUtility
{
	[Token(Token = "0x4000002")]
	private static readonly Vector3[] s_Corners; //Field offset: 0x0

	[Address(RVA = "0x1CD7DA4", Offset = "0x1CD7DA4", Length = "0x68")]
	[Token(Token = "0x600004B")]
	private static RectTransformUtility() { }

	[Address(RVA = "0x1CD7B38", Offset = "0x1CD7B38", Length = "0x25C")]
	[Token(Token = "0x6000049")]
	public static void FlipLayoutAxes(RectTransform rect, bool keepPositioning, bool recursive) { }

	[Address(RVA = "0x1CD7844", Offset = "0x1CD7844", Length = "0x2F4")]
	[Token(Token = "0x6000048")]
	public static void FlipLayoutOnAxis(RectTransform rect, int axis, bool keepPositioning, bool recursive) { }

	[Address(RVA = "0x1CD7D94", Offset = "0x1CD7D94", Length = "0x10")]
	[Token(Token = "0x600004A")]
	private static Vector2 GetTransposed(Vector2 input) { }

	[Address(RVA = "0x1CD6B2C", Offset = "0x1CD6B2C", Length = "0xFC")]
	[Token(Token = "0x600003F")]
	public static Vector2 PixelAdjustPoint(Vector2 point, Transform elementTransform, Canvas canvas) { }

	[Address(RVA = "0x1CD6C28", Offset = "0x1CD6C28", Length = "0x5C")]
	[Token(Token = "0x600004C")]
	private static void PixelAdjustPoint_Injected(in Vector2 point, IntPtr elementTransform, IntPtr canvas, out Vector2 ret) { }

	[Address(RVA = "0x1CD6C84", Offset = "0x1CD6C84", Length = "0xF8")]
	[Token(Token = "0x6000040")]
	public static Rect PixelAdjustRect(RectTransform rectTransform, Canvas canvas) { }

	[Address(RVA = "0x1CD6D7C", Offset = "0x1CD6D7C", Length = "0x54")]
	[Token(Token = "0x600004D")]
	private static void PixelAdjustRect_Injected(IntPtr rectTransform, IntPtr canvas, out Rect ret) { }

	[Address(RVA = "0x1CD6DD0", Offset = "0x1CD6DD0", Length = "0x100")]
	[Token(Token = "0x6000041")]
	private static bool PointInRectangle(Vector2 screenPoint, RectTransform rect, Camera cam, Vector4 offset) { }

	[Address(RVA = "0x1CD6ED0", Offset = "0x1CD6ED0", Length = "0x5C")]
	[Token(Token = "0x600004E")]
	private static bool PointInRectangle_Injected(in Vector2 screenPoint, IntPtr rect, IntPtr cam, in Vector4 offset) { }

	[Address(RVA = "0x1CD6F2C", Offset = "0x1CD6F2C", Length = "0xD4")]
	[Token(Token = "0x6000042")]
	public static bool RectangleContainsScreenPoint(RectTransform rect, Vector2 screenPoint, Camera cam) { }

	[Address(RVA = "0x1CD7000", Offset = "0x1CD7000", Length = "0xAC")]
	[Token(Token = "0x6000043")]
	public static bool RectangleContainsScreenPoint(RectTransform rect, Vector2 screenPoint, Camera cam, Vector4 offset) { }

	[Address(RVA = "0x1CD7698", Offset = "0x1CD7698", Length = "0xFC")]
	[Token(Token = "0x6000045")]
	public static bool ScreenPointToLocalPointInRectangle(RectTransform rect, Vector2 screenPoint, Camera cam, out Vector2 localPoint) { }

	[Address(RVA = "0x1CD74C4", Offset = "0x1CD74C4", Length = "0x1D4")]
	[Token(Token = "0x6000046")]
	public static Ray ScreenPointToRay(Camera cam, Vector2 screenPos) { }

	[Address(RVA = "0x1CD70AC", Offset = "0x1CD70AC", Length = "0x418")]
	[Token(Token = "0x6000044")]
	public static bool ScreenPointToWorldPointInRectangle(RectTransform rect, Vector2 screenPoint, Camera cam, out Vector3 worldPoint) { }

	[Address(RVA = "0x1CD7794", Offset = "0x1CD7794", Length = "0xB0")]
	[Token(Token = "0x6000047")]
	public static Vector2 WorldToScreenPoint(Camera cam, Vector3 worldPoint) { }

}

