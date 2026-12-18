namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x20004E1")]
public static class VisualElementExtensions
{

	[Address(RVA = "0x1BBA4F4", Offset = "0x1BBA4F4", Length = "0xAC")]
	[Extension]
	[Token(Token = "0x6002379")]
	public static void AddManipulator(VisualElement ele, IManipulator manipulator) { }

	[Address(RVA = "0x1BBA8F0", Offset = "0x1BBA8F0", Length = "0x18")]
	[Extension]
	[Token(Token = "0x600237E")]
	public static Vector2 ChangeCoordinatesTo(VisualElement src, VisualElement dest, Vector2 point) { }

	[Address(RVA = "0x1BBA728", Offset = "0x1BBA728", Length = "0xE0")]
	[Extension]
	[Token(Token = "0x600237C")]
	public static Vector2 LocalToWorld(VisualElement ele, Vector2 p) { }

	[Address(RVA = "0x1BBA5A0", Offset = "0x1BBA5A0", Length = "0xA8")]
	[Extension]
	[Token(Token = "0x600237A")]
	public static void RemoveManipulator(VisualElement ele, IManipulator manipulator) { }

	[Address(RVA = "0x1BBA1C0", Offset = "0x1BBA1C0", Length = "0x334")]
	[Extension]
	[Token(Token = "0x6002378")]
	public static void StretchToParentSize(VisualElement elem) { }

	[Address(RVA = "0x1BBA648", Offset = "0x1BBA648", Length = "0xE0")]
	[Extension]
	[Token(Token = "0x600237B")]
	public static Vector2 WorldToLocal(VisualElement ele, Vector2 p) { }

	[Address(RVA = "0x1BBA808", Offset = "0x1BBA808", Length = "0xE8")]
	[Extension]
	[Token(Token = "0x600237D")]
	public static Rect WorldToLocal(VisualElement ele, Rect r) { }

}

