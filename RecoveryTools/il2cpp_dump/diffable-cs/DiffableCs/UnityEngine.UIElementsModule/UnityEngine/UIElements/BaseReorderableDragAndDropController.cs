namespace UnityEngine.UIElements;

[Token(Token = "0x200018E")]
internal abstract class BaseReorderableDragAndDropController : ICollectionDragAndDropController, IDragAndDropController<IListDragAndDropArgs>, IReorderable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400078F")]
	protected readonly BaseVerticalCollectionView m_View; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000790")]
	protected List<Int32> m_SortedSelectedIds; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000791")]
	private bool <enableReordering>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000219")]
	public override bool enableReordering
	{
		[Address(RVA = "0x1C75BB4", Offset = "0x1C75BB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000BE3")]
		 get { } //Length: 8
		[Address(RVA = "0x1C75BBC", Offset = "0x1C75BBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000BE4")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1C75B24", Offset = "0x1C75B24", Length = "0x90")]
	[Token(Token = "0x6000BE2")]
	protected BaseReorderableDragAndDropController(BaseVerticalCollectionView view) { }

	[Address(RVA = "0x1C75BCC", Offset = "0x1C75BCC", Length = "0x8")]
	[Token(Token = "0x6000BE6")]
	public override bool CanDrop() { }

	[Address(RVA = "0x1C75BC4", Offset = "0x1C75BC4", Length = "0x8")]
	[Token(Token = "0x6000BE5")]
	public override bool CanStartDrag(IEnumerable<Int32> itemIds) { }

	[Address(RVA = "0x1C7613C", Offset = "0x1C7613C", Length = "0x20")]
	[Token(Token = "0x6000BE8")]
	protected override int CompareId(int id1, int id2) { }

	[Address(RVA = "0x1C76160", Offset = "0x1C76160", Length = "0x4")]
	[Token(Token = "0x6000BEB")]
	public override void DragCleanup() { }

	[Address(RVA = "0x1C75BB4", Offset = "0x1C75BB4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000BE3")]
	public override bool get_enableReordering() { }

	[Address(RVA = "0x1C75B1C", Offset = "0x1C75B1C", Length = "0x8")]
	[Token(Token = "0x6000BE1")]
	public override IEnumerable<Int32> GetSortedSelectedIds() { }

	[Address(RVA = "0x1C76164", Offset = "0x1C76164", Length = "0x4")]
	[Token(Token = "0x6000BEC")]
	public override void HandleAutoExpand(ReusableCollectionItem item, Vector2 pointerPosition) { }

	[Token(Token = "0x6000BE9")]
	public abstract DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args) { }

	[Address(RVA = "0x1C7615C", Offset = "0x1C7615C", Length = "0x4")]
	[Token(Token = "0x6000BEA")]
	public override void OnDrop(IListDragAndDropArgs args) { }

	[Address(RVA = "0x1C75BBC", Offset = "0x1C75BBC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000BE4")]
	public override void set_enableReordering(bool value) { }

	[Address(RVA = "0x1C75BD4", Offset = "0x1C75BD4", Length = "0x568")]
	[Token(Token = "0x6000BE7")]
	public override StartDragArgs SetupDragAndDrop(IEnumerable<Int32> itemIds, bool skipText = false) { }

}

