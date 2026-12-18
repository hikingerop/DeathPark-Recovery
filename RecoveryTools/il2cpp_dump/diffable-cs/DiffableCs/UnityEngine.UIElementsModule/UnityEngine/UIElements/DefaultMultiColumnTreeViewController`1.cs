namespace UnityEngine.UIElements;

[Token(Token = "0x2000059")]
public class DefaultMultiColumnTreeViewController : MultiColumnTreeViewController
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001BB")]
	private TreeDataController<T> m_TreeDataController; //Field offset: 0x0

	[Token(Token = "0x17000064")]
	public virtual IList itemsSource
	{
		[Address(RVA = "0xFBBD34", Offset = "0xFBBD34", Length = "0x14")]
		[Token(Token = "0x6000304")]
		 get { } //Length: 20
		[Address(RVA = "0xFBBD48", Offset = "0xFBBD48", Length = "0x128")]
		[Token(Token = "0x6000305")]
		 set { } //Length: 296
	}

	[Token(Token = "0x17000063")]
	private TreeDataController<T> treeDataController
	{
		[Address(RVA = "0xFBBCCC", Offset = "0xFBBCCC", Length = "0x60")]
		[Token(Token = "0x6000302")]
		private get { } //Length: 96
	}

	[Address(RVA = "0xFBBD2C", Offset = "0xFBBD2C", Length = "0x8")]
	[Token(Token = "0x6000303")]
	public DefaultMultiColumnTreeViewController`1(Columns columns, SortColumnDescriptions sortDescriptions, List<SortColumnDescription> sortedColumns) { }

	[Address(RVA = "0xFBC178", Offset = "0xFBC178", Length = "0x20")]
	[CompilerGenerated]
	[Token(Token = "0x6000308")]
	private HierarchyNode <SetRootItems>b__7_0(HierarchyNode node) { }

	[Address(RVA = "0xFBC198", Offset = "0xFBC198", Length = "0x24")]
	[CompilerGenerated]
	[Token(Token = "0x6000309")]
	private void <SetRootItems>b__7_1(int id, HierarchyNode node) { }

	[Address(RVA = "0xFBBD34", Offset = "0xFBBD34", Length = "0x14")]
	[Token(Token = "0x6000304")]
	public virtual IList get_itemsSource() { }

	[Address(RVA = "0xFBBCCC", Offset = "0xFBBCCC", Length = "0x60")]
	[Token(Token = "0x6000302")]
	private TreeDataController<T> get_treeDataController() { }

	[Address(RVA = "0xFBC090", Offset = "0xFBC090", Length = "0xE8")]
	[Token(Token = "0x6000307")]
	public virtual object GetItemForIndex(int index) { }

	[Address(RVA = "0xFBBD48", Offset = "0xFBBD48", Length = "0x128")]
	[Token(Token = "0x6000305")]
	public virtual void set_itemsSource(IList value) { }

	[Address(RVA = "0xFBBE70", Offset = "0xFBBE70", Length = "0x220")]
	[Token(Token = "0x6000306")]
	public override void SetRootItems(IList<TreeViewItemData`1<T>> items) { }

}

