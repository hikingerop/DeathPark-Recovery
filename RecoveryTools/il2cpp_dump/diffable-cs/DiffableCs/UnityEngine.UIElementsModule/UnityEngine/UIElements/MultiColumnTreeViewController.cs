namespace UnityEngine.UIElements;

[Token(Token = "0x200005D")]
public abstract class MultiColumnTreeViewController : BaseTreeViewController
{
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40001BE")]
	private MultiColumnController m_ColumnController; //Field offset: 0x68

	[Token(Token = "0x17000069")]
	public MultiColumnController columnController
	{
		[Address(RVA = "0x1B465C4", Offset = "0x1B465C4", Length = "0x8")]
		[Token(Token = "0x6000328")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B465CC", Offset = "0x1B465CC", Length = "0xAC")]
	[Token(Token = "0x6000329")]
	protected MultiColumnTreeViewController(Columns columns, SortColumnDescriptions sortDescriptions, List<SortColumnDescription> sortedColumns) { }

	[Address(RVA = "0x1B46B30", Offset = "0x1B46B30", Length = "0x88")]
	[Token(Token = "0x600032D")]
	protected virtual void BindItem(VisualElement element, int index) { }

	[Address(RVA = "0x1B46BD0", Offset = "0x1B46BD0", Length = "0x18")]
	[Token(Token = "0x600032F")]
	protected virtual void DestroyItem(VisualElement element) { }

	[Address(RVA = "0x1B46C08", Offset = "0x1B46C08", Length = "0x30")]
	[Token(Token = "0x6000331")]
	public virtual void Dispose() { }

	[Address(RVA = "0x1B465C4", Offset = "0x1B465C4", Length = "0x8")]
	[Token(Token = "0x6000328")]
	public MultiColumnController get_columnController() { }

	[Address(RVA = "0x1B466A8", Offset = "0x1B466A8", Length = "0xC8")]
	[Token(Token = "0x600032B")]
	internal virtual void InvokeMakeItem(ReusableCollectionItem reusableItem) { }

	[Address(RVA = "0x1B46B18", Offset = "0x1B46B18", Length = "0x18")]
	[Token(Token = "0x600032C")]
	protected virtual VisualElement MakeItem() { }

	[Address(RVA = "0x1B46BE8", Offset = "0x1B46BE8", Length = "0x20")]
	[Token(Token = "0x6000330")]
	protected virtual void PrepareView() { }

	[Address(RVA = "0x1B46678", Offset = "0x1B46678", Length = "0x30")]
	[Token(Token = "0x600032A")]
	internal virtual void PreRefresh() { }

	[Address(RVA = "0x1B46BB8", Offset = "0x1B46BB8", Length = "0x18")]
	[Token(Token = "0x600032E")]
	protected virtual void UnbindItem(VisualElement element, int index) { }

}

