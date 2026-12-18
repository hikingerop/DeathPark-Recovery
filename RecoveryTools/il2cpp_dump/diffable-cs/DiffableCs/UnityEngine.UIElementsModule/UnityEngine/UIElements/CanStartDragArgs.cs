namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x200019B")]
public struct CanStartDragArgs
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40007B2")]
	public readonly VisualElement draggedElement; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40007B3")]
	public readonly int id; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007B4")]
	public readonly IEnumerable<Int32> selectedIds; //Field offset: 0x10

	[Address(RVA = "0x1C783B4", Offset = "0x1C783B4", Length = "0x10")]
	[Token(Token = "0x6000C30")]
	internal CanStartDragArgs(VisualElement draggedElement, int id, IEnumerable<Int32> selectedIds) { }

}

