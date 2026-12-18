namespace UnityEngine.UI;

[Token(Token = "0x200005B")]
internal static class MultipleDisplayUtilities
{

	[Address(RVA = "0x1CED0B4", Offset = "0x1CED0B4", Length = "0x6C")]
	[Token(Token = "0x6000367")]
	public static bool GetRelativeMousePositionForDrag(PointerEventData eventData, ref Vector2 position) { }

	[Address(RVA = "0x1CED59C", Offset = "0x1CED59C", Length = "0xC8")]
	[Token(Token = "0x6000368")]
	internal static Vector3 GetRelativeMousePositionForRaycast(PointerEventData eventData) { }

	[Address(RVA = "0x1CED120", Offset = "0x1CED120", Length = "0x47C")]
	[Token(Token = "0x6000369")]
	public static Vector3 RelativeMouseAtScaled(Vector2 position, int displayIndex) { }

}

