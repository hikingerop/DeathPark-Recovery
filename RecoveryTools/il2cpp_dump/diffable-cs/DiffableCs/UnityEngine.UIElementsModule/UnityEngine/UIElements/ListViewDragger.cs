namespace UnityEngine.UIElements;

[Token(Token = "0x20001A0")]
internal class ListViewDragger : DragEventsProcessor
{
	[Token(Token = "0x20001A1")]
	public struct DragPosition : IEquatable<DragPosition>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40007C7")]
		public int insertAtIndex; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40007C8")]
		public int parentId; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007C9")]
		public int childIndex; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007CA")]
		public ReusableCollectionItem recycledItem; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007CB")]
		public DragAndDropPosition dropPosition; //Field offset: 0x18

		[Address(RVA = "0x1C7A650", Offset = "0x1C7A650", Length = "0x80")]
		[Token(Token = "0x6000C5A")]
		public override bool Equals(DragPosition other) { }

		[Address(RVA = "0x1C7C50C", Offset = "0x1C7C50C", Length = "0x88")]
		[Token(Token = "0x6000C5B")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x1C7C594", Offset = "0x1C7C594", Length = "0x64")]
		[Token(Token = "0x6000C5C")]
		public virtual int GetHashCode() { }

	}

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007BF")]
	private DragPosition m_LastDragPosition; //Field offset: 0x30
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40007C0")]
	private VisualElement m_DragHoverBar; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40007C1")]
	private VisualElement m_DragHoverItemMarker; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40007C2")]
	private VisualElement m_DragHoverSiblingMarker; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40007C3")]
	private float m_LeftIndentation; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40007C4")]
	private float m_SiblingBottom; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40007C5")]
	private bool m_Enabled; //Field offset: 0x70
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40007C6")]
	private ICollectionDragAndDropController <dragAndDropController>k__BackingField; //Field offset: 0x78

	[Token(Token = "0x17000236")]
	public ICollectionDragAndDropController dragAndDropController
	{
		[Address(RVA = "0x1C78568", Offset = "0x1C78568", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C41")]
		 get { } //Length: 8
		[Address(RVA = "0x1C78570", Offset = "0x1C78570", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C42")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000237")]
	internal bool enabled
	{
		[Address(RVA = "0x1C78578", Offset = "0x1C78578", Length = "0x8")]
		[Token(Token = "0x6000C43")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C78580", Offset = "0x1C78580", Length = "0x380")]
		[Token(Token = "0x6000C44")]
		internal set { } //Length: 896
	}

	[Token(Token = "0x17000235")]
	protected ScrollView targetScrollView
	{
		[Address(RVA = "0x1C7854C", Offset = "0x1C7854C", Length = "0x1C")]
		[Token(Token = "0x6000C40")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000234")]
	protected BaseVerticalCollectionView targetView
	{
		[Address(RVA = "0x1C784D0", Offset = "0x1C784D0", Length = "0x7C")]
		[Token(Token = "0x6000C3F")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x1C78900", Offset = "0x1C78900", Length = "0x18")]
	[Token(Token = "0x6000C45")]
	public ListViewDragger(BaseVerticalCollectionView listView) { }

	[Address(RVA = "0x1C7C428", Offset = "0x1C7C428", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x6000C59")]
	private void <ApplyDragAndDropUI>g__GeometryChangedCallback|31_0(GeometryChangedEvent e) { }

	[Address(RVA = "0x1C79918", Offset = "0x1C79918", Length = "0x794")]
	[Token(Token = "0x6000C4D")]
	private void ApplyDragAndDropUI(DragPosition dragPosition) { }

	[Address(RVA = "0x1C78918", Offset = "0x1C78918", Length = "0x300")]
	[Token(Token = "0x6000C46")]
	protected virtual bool CanStartDrag(Vector3 pointerPosition) { }

	[Address(RVA = "0x1C7BDD4", Offset = "0x1C7BDD4", Length = "0x654")]
	[Token(Token = "0x6000C56")]
	protected virtual void ClearDragAndDropUI(bool dragCancelled) { }

	[Address(RVA = "0x1C78568", Offset = "0x1C78568", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C41")]
	public ICollectionDragAndDropController get_dragAndDropController() { }

	[Address(RVA = "0x1C78578", Offset = "0x1C78578", Length = "0x8")]
	[Token(Token = "0x6000C43")]
	internal bool get_enabled() { }

	[Address(RVA = "0x1C7854C", Offset = "0x1C7854C", Length = "0x1C")]
	[Token(Token = "0x6000C40")]
	protected ScrollView get_targetScrollView() { }

	[Address(RVA = "0x1C784D0", Offset = "0x1C784D0", Length = "0x7C")]
	[Token(Token = "0x6000C3F")]
	protected BaseVerticalCollectionView get_targetView() { }

	[Address(RVA = "0x1C7BD48", Offset = "0x1C7BD48", Length = "0x8C")]
	[Token(Token = "0x6000C53")]
	private float GetHoverBarTopPosition(ReusableCollectionItem item) { }

	[Address(RVA = "0x1C7BAC0", Offset = "0x1C7BAC0", Length = "0x288")]
	[Token(Token = "0x6000C51")]
	private void GetPreviousAndNextItemsIgnoringDraggedItems(int insertAtIndex, out int previousItemId, out int nextItemId) { }

	[Address(RVA = "0x1C78C18", Offset = "0x1C78C18", Length = "0x338")]
	[Token(Token = "0x6000C57")]
	protected ReusableCollectionItem GetRecycledItem(Vector3 pointerPosition) { }

	[Address(RVA = "0x1C794A8", Offset = "0x1C794A8", Length = "0x188")]
	[Token(Token = "0x6000C49")]
	private DragVisualMode GetVisualMode(Vector3 pointerPosition, ref DragPosition dragPosition) { }

	[Address(RVA = "0x1C7982C", Offset = "0x1C7982C", Length = "0xEC")]
	[Token(Token = "0x6000C4C")]
	private void HandleAutoExpansion(Vector2 pointerPosition) { }

	[Address(RVA = "0x1C79630", Offset = "0x1C79630", Length = "0x1FC")]
	[Token(Token = "0x6000C4B")]
	internal void HandleDragAndScroll(Vector2 pointerPosition) { }

	[Address(RVA = "0x1C7B504", Offset = "0x1C7B504", Length = "0x5BC")]
	[Token(Token = "0x6000C50")]
	private void HandleSiblingInsertionAtAvailableDepthsAndChangeTargetIfNeeded(ref DragPosition dragPosition, Vector2 pointerPosition) { }

	[Address(RVA = "0x1C7B3F8", Offset = "0x1C7B3F8", Length = "0x10C")]
	[Token(Token = "0x6000C4F")]
	private void HandleTreePosition(Vector2 pointerPosition, ref DragPosition dragPosition) { }

	[Address(RVA = "0x1C7A564", Offset = "0x1C7A564", Length = "0xEC")]
	[Token(Token = "0x6000C58")]
	private bool IsDraggingDisabled() { }

	[Address(RVA = "0x1C7A0AC", Offset = "0x1C7A0AC", Length = "0x128")]
	[Token(Token = "0x6000C52")]
	protected DragAndDropArgs MakeDragAndDropArgs(DragPosition dragPosition) { }

	[Address(RVA = "0x1C7A1D4", Offset = "0x1C7A1D4", Length = "0x390")]
	[Token(Token = "0x6000C4A")]
	protected private virtual void OnDrop(Vector3 pointerPosition) { }

	[Address(RVA = "0x1C7A6D0", Offset = "0x1C7A6D0", Length = "0x660")]
	[Token(Token = "0x6000C55")]
	private void PlaceHoverBarAt(float top, float indentationPadding = -1, float siblingBottom = -1) { }

	[Address(RVA = "0x1C7B034", Offset = "0x1C7B034", Length = "0x1C")]
	[Token(Token = "0x6000C54")]
	private void PlaceHoverBarAtElement(ReusableCollectionItem item) { }

	[Address(RVA = "0x1C78570", Offset = "0x1C78570", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C42")]
	public void set_dragAndDropController(ICollectionDragAndDropController value) { }

	[Address(RVA = "0x1C78580", Offset = "0x1C78580", Length = "0x380")]
	[Token(Token = "0x6000C44")]
	internal void set_enabled(bool value) { }

	[Address(RVA = "0x1C78F50", Offset = "0x1C78F50", Length = "0x380")]
	[Token(Token = "0x6000C47")]
	protected private virtual StartDragArgs StartDrag(Vector3 pointerPosition) { }

	[Address(RVA = "0x1C7B050", Offset = "0x1C7B050", Length = "0x3A8")]
	[Token(Token = "0x6000C4E")]
	protected override bool TryGetDragPosition(Vector2 pointerPosition, ref DragPosition dragPosition) { }

	[Address(RVA = "0x1C792D0", Offset = "0x1C792D0", Length = "0x1D8")]
	[Token(Token = "0x6000C48")]
	protected private virtual void UpdateDrag(Vector3 pointerPosition) { }

}

