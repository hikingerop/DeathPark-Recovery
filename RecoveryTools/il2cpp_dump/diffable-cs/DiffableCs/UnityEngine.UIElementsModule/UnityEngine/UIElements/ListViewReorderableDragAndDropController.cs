namespace UnityEngine.UIElements;

[Token(Token = "0x20001A4")]
internal class ListViewReorderableDragAndDropController : BaseReorderableDragAndDropController
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007D4")]
	protected readonly BaseListView m_ListView; //Field offset: 0x28

	[Address(RVA = "0x1C7E240", Offset = "0x1C7E240", Length = "0x28")]
	[Token(Token = "0x6000C6A")]
	public ListViewReorderableDragAndDropController(BaseListView view) { }

	[Address(RVA = "0x1C7E268", Offset = "0x1C7E268", Length = "0x148")]
	[Token(Token = "0x6000C6B")]
	public virtual DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args) { }

	[Address(RVA = "0x1C7E3B0", Offset = "0x1C7E3B0", Length = "0x298")]
	[Token(Token = "0x6000C6C")]
	public virtual void OnDrop(IListDragAndDropArgs args) { }

}

