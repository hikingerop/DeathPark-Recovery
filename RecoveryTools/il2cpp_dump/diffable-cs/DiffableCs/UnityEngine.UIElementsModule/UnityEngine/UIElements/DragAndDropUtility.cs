namespace UnityEngine.UIElements;

[Token(Token = "0x200018F")]
internal static class DragAndDropUtility
{
	[Token(Token = "0x4000792")]
	private static Func<IDragAndDrop> s_MakeDragAndDropClientFunc; //Field offset: 0x0
	[Token(Token = "0x4000793")]
	private static IDragAndDrop s_DragAndDropEditor; //Field offset: 0x8
	[Token(Token = "0x4000794")]
	private static IDragAndDrop s_DragAndDropPlayMode; //Field offset: 0x10

	[Address(RVA = "0x1C76168", Offset = "0x1C76168", Length = "0x154")]
	[Token(Token = "0x6000BED")]
	internal static IDragAndDrop GetDragAndDrop(IPanel panel) { }

}

