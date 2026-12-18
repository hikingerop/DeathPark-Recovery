namespace UnityEngine.UIElements;

[Token(Token = "0x200005C")]
public class MultiColumnListViewController : BaseListViewController
{
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001BD")]
	private MultiColumnController m_ColumnController; //Field offset: 0x48

	[Token(Token = "0x17000068")]
	public MultiColumnController columnController
	{
		[Address(RVA = "0x1B45950", Offset = "0x1B45950", Length = "0x8")]
		[Token(Token = "0x6000318")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B45958", Offset = "0x1B45958", Length = "0x108")]
	[Token(Token = "0x6000319")]
	public MultiColumnListViewController(Columns columns, SortColumnDescriptions sortDescriptions, List<SortColumnDescription> sortedColumns) { }

	[Address(RVA = "0x1B461C4", Offset = "0x1B461C4", Length = "0x88")]
	[Token(Token = "0x6000322")]
	protected virtual void BindItem(VisualElement element, int index) { }

	[Address(RVA = "0x1B46264", Offset = "0x1B46264", Length = "0x18")]
	[Token(Token = "0x6000324")]
	protected virtual void DestroyItem(VisualElement element) { }

	[Address(RVA = "0x1B463BC", Offset = "0x1B463BC", Length = "0xB8")]
	[Token(Token = "0x6000326")]
	public virtual void Dispose() { }

	[Address(RVA = "0x1B45950", Offset = "0x1B45950", Length = "0x8")]
	[Token(Token = "0x6000318")]
	public MultiColumnController get_columnController() { }

	[Address(RVA = "0x1B46194", Offset = "0x1B46194", Length = "0x18")]
	[Token(Token = "0x6000320")]
	public virtual int GetIdForIndex(int index) { }

	[Address(RVA = "0x1B4617C", Offset = "0x1B4617C", Length = "0x18")]
	[Token(Token = "0x600031F")]
	public virtual int GetIndexForId(int id) { }

	[Address(RVA = "0x1B46150", Offset = "0x1B46150", Length = "0x2C")]
	[Token(Token = "0x600031E")]
	public virtual object GetItemForIndex(int index) { }

	[Address(RVA = "0x1B45F6C", Offset = "0x1B45F6C", Length = "0x148")]
	[Token(Token = "0x600031D")]
	internal virtual void InvokeBindItem(ReusableCollectionItem reusableItem, int index) { }

	[Address(RVA = "0x1B45AC4", Offset = "0x1B45AC4", Length = "0xF0")]
	[Token(Token = "0x600031C")]
	internal virtual void InvokeMakeItem(ReusableCollectionItem reusableItem) { }

	[Address(RVA = "0x1B461AC", Offset = "0x1B461AC", Length = "0x18")]
	[Token(Token = "0x6000321")]
	protected virtual VisualElement MakeItem() { }

	[Address(RVA = "0x1B4627C", Offset = "0x1B4627C", Length = "0xA4")]
	[Token(Token = "0x6000325")]
	protected virtual void PrepareView() { }

	[Address(RVA = "0x1B45A60", Offset = "0x1B45A60", Length = "0x18")]
	[Token(Token = "0x600031A")]
	internal virtual void PreRefresh() { }

	[Address(RVA = "0x1B45A78", Offset = "0x1B45A78", Length = "0x4C")]
	[Token(Token = "0x600031B")]
	private void SortIfNeeded() { }

	[Address(RVA = "0x1B4624C", Offset = "0x1B4624C", Length = "0x18")]
	[Token(Token = "0x6000323")]
	protected virtual void UnbindItem(VisualElement element, int index) { }

	[Address(RVA = "0x1B46510", Offset = "0x1B46510", Length = "0xB4")]
	[Token(Token = "0x6000327")]
	private void UpdateReorderClassList() { }

}

