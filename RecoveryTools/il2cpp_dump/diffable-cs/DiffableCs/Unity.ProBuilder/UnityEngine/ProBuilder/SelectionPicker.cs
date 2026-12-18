namespace UnityEngine.ProBuilder;

[Token(Token = "0x200005F")]
public static class SelectionPicker
{

	[Address(RVA = "0x181DF84", Offset = "0x181DF84", Length = "0x8DC")]
	[Token(Token = "0x60002ED")]
	public static Dictionary<ProBuilderMesh, HashSet`1<Edge>> PickEdgesInRect(Camera cam, Rect rect, IList<ProBuilderMesh> selectable, PickerOptions options, float pixelsPerPoint = 1) { }

	[Address(RVA = "0x181F368", Offset = "0x181F368", Length = "0xA0")]
	[Token(Token = "0x60002EE")]
	public static Face PickFace(Camera camera, Vector3 mousePosition, ProBuilderMesh pickable) { }

	[Address(RVA = "0x181C898", Offset = "0x181C898", Length = "0xF44")]
	[Token(Token = "0x60002EC")]
	public static Dictionary<ProBuilderMesh, HashSet`1<Face>> PickFacesInRect(Camera cam, Rect rect, IList<ProBuilderMesh> selectable, PickerOptions options, float pixelsPerPoint = 1) { }

	[Address(RVA = "0x181B4B0", Offset = "0x181B4B0", Length = "0x628")]
	[Token(Token = "0x60002EB")]
	public static Dictionary<ProBuilderMesh, HashSet`1<Int32>> PickVerticesInRect(Camera cam, Rect rect, IList<ProBuilderMesh> selectable, PickerOptions options, float pixelsPerPoint = 1) { }

}

