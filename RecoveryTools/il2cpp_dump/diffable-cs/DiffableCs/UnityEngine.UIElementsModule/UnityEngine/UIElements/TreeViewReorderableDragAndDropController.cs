namespace UnityEngine.UIElements;

[Token(Token = "0x20001A5")]
internal class TreeViewReorderableDragAndDropController : BaseReorderableDragAndDropController
{
	[Token(Token = "0x20001A6")]
	internal class DropData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007D9")]
		public Int32[] expandedIdsBeforeDrag; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007DA")]
		public Int32[] draggedIds; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40007DB")]
		public int lastItemId; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40007DC")]
		public float expandItemBeginTimerMs; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40007DD")]
		public Vector2 expandItemBeginPosition; //Field offset: 0x28

		[Address(RVA = "0x1C7E718", Offset = "0x1C7E718", Length = "0x10")]
		[Token(Token = "0x6000C78")]
		public DropData() { }

	}

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007D5")]
	protected DropData m_DropData; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007D6")]
	protected readonly BaseTreeView m_TreeView; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40007D7")]
	private IVisualElementScheduledItem m_ExpandDropItemScheduledItem; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40007D8")]
	private Action m_ExpandDropItemCallback; //Field offset: 0x40

	[Address(RVA = "0x1C7E648", Offset = "0x1C7E648", Length = "0xD0")]
	[Token(Token = "0x6000C6D")]
	public TreeViewReorderableDragAndDropController(BaseTreeView view) { }

	[Address(RVA = "0x1C7EEF0", Offset = "0x1C7EEF0", Length = "0x40")]
	[Token(Token = "0x6000C71")]
	public virtual bool CanDrop() { }

	[Address(RVA = "0x1C7E728", Offset = "0x1C7E728", Length = "0x588")]
	[Token(Token = "0x6000C6E")]
	protected virtual int CompareId(int id1, int id2) { }

	[Address(RVA = "0x1C7FC80", Offset = "0x1C7FC80", Length = "0x21C")]
	[Token(Token = "0x6000C76")]
	private void DelayExpandDropItem() { }

	[Address(RVA = "0x1C7F68C", Offset = "0x1C7F68C", Length = "0x154")]
	[Token(Token = "0x6000C73")]
	public virtual void DragCleanup() { }

	[Address(RVA = "0x1C7FE9C", Offset = "0x1C7FE9C", Length = "0x244")]
	[Token(Token = "0x6000C77")]
	private void ExpandDropItem() { }

	[Address(RVA = "0x1C7FB50", Offset = "0x1C7FB50", Length = "0x130")]
	[Token(Token = "0x6000C75")]
	public virtual void HandleAutoExpand(ReusableCollectionItem item, Vector2 pointerPosition) { }

	[Address(RVA = "0x1C7EE04", Offset = "0x1C7EE04", Length = "0xEC")]
	[Token(Token = "0x6000C70")]
	public virtual DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args) { }

	[Address(RVA = "0x1C7EF30", Offset = "0x1C7EF30", Length = "0x75C")]
	[Token(Token = "0x6000C72")]
	public virtual void OnDrop(IListDragAndDropArgs args) { }

	[Address(RVA = "0x1C7F7E0", Offset = "0x1C7F7E0", Length = "0x370")]
	[Token(Token = "0x6000C74")]
	private void RestoreExpanded(List<Int32> ids) { }

	[Address(RVA = "0x1C7ECB0", Offset = "0x1C7ECB0", Length = "0x154")]
	[Token(Token = "0x6000C6F")]
	public virtual StartDragArgs SetupDragAndDrop(IEnumerable<Int32> itemIds, bool skipText = false) { }

}

