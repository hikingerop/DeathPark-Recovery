namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x200019C")]
public struct SetupDragAndDropArgs
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40007B5")]
	public readonly VisualElement draggedElement; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40007B6")]
	public readonly IEnumerable<Int32> selectedIds; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007B7")]
	public readonly StartDragArgs startDragArgs; //Field offset: 0x10

	[Address(RVA = "0x1C783C4", Offset = "0x1C783C4", Length = "0x18")]
	[Token(Token = "0x6000C31")]
	internal SetupDragAndDropArgs(VisualElement draggedElement, IEnumerable<Int32> selectedIds, StartDragArgs startDragArgs) { }

}

