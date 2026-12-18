namespace UnityEngine.UIElements;

[Token(Token = "0x2000199")]
internal interface IDragAndDropController
{

	[Token(Token = "0x6000C29")]
	public bool CanStartDrag(IEnumerable<Int32> itemIds) { }

	[Address(RVA = "0xFFB4D4", Offset = "0xFFB4D4", Length = "0x4")]
	[Token(Token = "0x6000C2D")]
	public void DragCleanup() { }

	[Address(RVA = "0xFFB4DC", Offset = "0xFFB4DC", Length = "0x94")]
	[Token(Token = "0x6000C2F")]
	public IEnumerable<Int32> GetSortedSelectedIds() { }

	[Address(RVA = "0xFFB4D8", Offset = "0xFFB4D8", Length = "0x4")]
	[Token(Token = "0x6000C2E")]
	public void HandleAutoExpand(ReusableCollectionItem item, Vector2 pointerPosition) { }

	[Token(Token = "0x6000C2B")]
	public DragVisualMode HandleDragAndDrop(TArgs args) { }

	[Token(Token = "0x6000C2C")]
	public void OnDrop(TArgs args) { }

	[Token(Token = "0x6000C2A")]
	public StartDragArgs SetupDragAndDrop(IEnumerable<Int32> itemIds, bool skipText = false) { }

}

