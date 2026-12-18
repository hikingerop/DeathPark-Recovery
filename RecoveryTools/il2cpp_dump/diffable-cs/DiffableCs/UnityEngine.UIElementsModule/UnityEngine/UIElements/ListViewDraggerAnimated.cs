namespace UnityEngine.UIElements;

[Token(Token = "0x20001A3")]
internal class ListViewDraggerAnimated : ListViewDragger
{
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40007CC")]
	private int m_DragStartIndex; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40007CD")]
	private int m_CurrentIndex; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40007CE")]
	private float m_SelectionHeight; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40007CF")]
	private float m_LocalOffsetOnStart; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40007D0")]
	private Vector3 m_CurrentPointerPosition; //Field offset: 0x90
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40007D1")]
	private ReusableCollectionItem m_Item; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40007D2")]
	private ReusableCollectionItem m_OffsetItem; //Field offset: 0xA8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40007D3")]
	private bool <isDragging>k__BackingField; //Field offset: 0xB0

	[Token(Token = "0x17000239")]
	public ReusableCollectionItem draggedItem
	{
		[Address(RVA = "0x1C7C90C", Offset = "0x1C7C90C", Length = "0x8")]
		[Token(Token = "0x6000C61")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000238")]
	public private bool isDragging
	{
		[Address(RVA = "0x1C7C8FC", Offset = "0x1C7C8FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C5F")]
		 get { } //Length: 8
		[Address(RVA = "0x1C7C904", Offset = "0x1C7C904", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C60")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700023A")]
	protected virtual bool supportsDragEvents
	{
		[Address(RVA = "0x1C7C914", Offset = "0x1C7C914", Length = "0x8")]
		[Token(Token = "0x6000C62")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1C7C91C", Offset = "0x1C7C91C", Length = "0x18")]
	[Token(Token = "0x6000C63")]
	public ListViewDraggerAnimated(BaseVerticalCollectionView listView) { }

	[Address(RVA = "0x1C7D0E8", Offset = "0x1C7D0E8", Length = "0x3C4")]
	[Token(Token = "0x6000C66")]
	private void Animate(ReusableCollectionItem element, float paddingTop) { }

	[Address(RVA = "0x1C7E21C", Offset = "0x1C7E21C", Length = "0x4")]
	[Token(Token = "0x6000C68")]
	protected virtual void ClearDragAndDropUI(bool dragCancelled) { }

	[Address(RVA = "0x1C7C90C", Offset = "0x1C7C90C", Length = "0x8")]
	[Token(Token = "0x6000C61")]
	public ReusableCollectionItem get_draggedItem() { }

	[Address(RVA = "0x1C7C8FC", Offset = "0x1C7C8FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C5F")]
	public bool get_isDragging() { }

	[Address(RVA = "0x1C7C914", Offset = "0x1C7C914", Length = "0x8")]
	[Token(Token = "0x6000C62")]
	protected virtual bool get_supportsDragEvents() { }

	[Address(RVA = "0x1C7DDE0", Offset = "0x1C7DDE0", Length = "0x43C")]
	[Token(Token = "0x6000C67")]
	protected private virtual void OnDrop(Vector3 pointerPosition) { }

	[Address(RVA = "0x1C7C904", Offset = "0x1C7C904", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C60")]
	private void set_isDragging(bool value) { }

	[Address(RVA = "0x1C7C934", Offset = "0x1C7C934", Length = "0x7B4")]
	[Token(Token = "0x6000C64")]
	protected private virtual StartDragArgs StartDrag(Vector3 pointerPosition) { }

	[Address(RVA = "0x1C7E220", Offset = "0x1C7E220", Length = "0x20")]
	[Token(Token = "0x6000C69")]
	protected virtual bool TryGetDragPosition(Vector2 pointerPosition, ref DragPosition dragPosition) { }

	[Address(RVA = "0x1C7D4AC", Offset = "0x1C7D4AC", Length = "0x934")]
	[Token(Token = "0x6000C65")]
	protected private virtual void UpdateDrag(Vector3 pointerPosition) { }

}

