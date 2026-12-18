namespace UnityEngine.UIElements;

[Token(Token = "0x2000068")]
internal class ReusableListViewItem : ReusableCollectionItem
{
	[Token(Token = "0x40001F0")]
	private static readonly string k_SortingDisablesReorderingTooltip; //Field offset: 0x0
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001F1")]
	private VisualElement m_Container; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001F2")]
	private VisualElement m_DragHandle; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40001F3")]
	private VisualElement m_ItemContainer; //Field offset: 0x58

	[Token(Token = "0x1700007C")]
	public virtual VisualElement rootElement
	{
		[Address(RVA = "0x1B47900", Offset = "0x1B47900", Length = "0x18")]
		[Token(Token = "0x60003A4")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1B47D1C", Offset = "0x1B47D1C", Length = "0x60")]
	[Token(Token = "0x60003AE")]
	private static ReusableListViewItem() { }

	[Address(RVA = "0x1B47D18", Offset = "0x1B47D18", Length = "0x4")]
	[Token(Token = "0x60003AD")]
	public ReusableListViewItem() { }

	[Address(RVA = "0x1B47BF4", Offset = "0x1B47BF4", Length = "0x8C")]
	[Token(Token = "0x60003AA")]
	public virtual void DetachElement() { }

	[Address(RVA = "0x1B47900", Offset = "0x1B47900", Length = "0x18")]
	[Token(Token = "0x60003A4")]
	public virtual VisualElement get_rootElement() { }

	[Address(RVA = "0x1B3DCC4", Offset = "0x1B3DCC4", Length = "0xC4")]
	[Token(Token = "0x60003A5")]
	public void Init(VisualElement item, bool usesAnimatedDragger) { }

	[Address(RVA = "0x1B47CF0", Offset = "0x1B47CF0", Length = "0x28")]
	[Token(Token = "0x60003AC")]
	protected virtual void OnGeometryChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1B47B68", Offset = "0x1B47B68", Length = "0x8C")]
	[Token(Token = "0x60003A9")]
	public virtual void PreAttachElement() { }

	[Address(RVA = "0x1B47C80", Offset = "0x1B47C80", Length = "0x70")]
	[Token(Token = "0x60003AB")]
	public virtual void SetDragGhost(bool dragGhost) { }

	[Address(RVA = "0x1B460B4", Offset = "0x1B460B4", Length = "0x9C")]
	[Token(Token = "0x60003A8")]
	public void SetDragHandleEnabled(bool enabled) { }

	[Address(RVA = "0x1B3E3E4", Offset = "0x1B3E3E4", Length = "0x144")]
	[Token(Token = "0x60003A7")]
	public void UpdateDragHandle(bool needsDragHandle) { }

	[Address(RVA = "0x1B47918", Offset = "0x1B47918", Length = "0x250")]
	[Token(Token = "0x60003A6")]
	protected void UpdateHierarchy(VisualElement root, VisualElement item, bool usesAnimatedDragger) { }

}

