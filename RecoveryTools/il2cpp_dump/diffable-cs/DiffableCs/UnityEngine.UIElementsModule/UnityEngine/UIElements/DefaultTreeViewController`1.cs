namespace UnityEngine.UIElements;

[Token(Token = "0x200005A")]
public class DefaultTreeViewController : TreeViewController
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001BC")]
	private TreeDataController<T> m_TreeDataController; //Field offset: 0x0

	[Token(Token = "0x17000066")]
	public virtual IList itemsSource
	{
		[Address(RVA = "0xFBC21C", Offset = "0xFBC21C", Length = "0x14")]
		[Token(Token = "0x600030B")]
		 get { } //Length: 20
		[Address(RVA = "0xFBC230", Offset = "0xFBC230", Length = "0x128")]
		[Token(Token = "0x600030C")]
		 set { } //Length: 296
	}

	[Token(Token = "0x17000065")]
	private TreeDataController<T> treeDataController
	{
		[Address(RVA = "0xFBC1BC", Offset = "0xFBC1BC", Length = "0x60")]
		[Token(Token = "0x600030A")]
		private get { } //Length: 96
	}

	[Address(RVA = "0xFBC660", Offset = "0xFBC660", Length = "0x8")]
	[Token(Token = "0x600030F")]
	public DefaultTreeViewController`1() { }

	[Address(RVA = "0xFBC668", Offset = "0xFBC668", Length = "0x20")]
	[CompilerGenerated]
	[Token(Token = "0x6000310")]
	private HierarchyNode <SetRootItems>b__6_0(HierarchyNode node) { }

	[Address(RVA = "0xFBC688", Offset = "0xFBC688", Length = "0x24")]
	[CompilerGenerated]
	[Token(Token = "0x6000311")]
	private void <SetRootItems>b__6_1(int id, HierarchyNode node) { }

	[Address(RVA = "0xFBC21C", Offset = "0xFBC21C", Length = "0x14")]
	[Token(Token = "0x600030B")]
	public virtual IList get_itemsSource() { }

	[Address(RVA = "0xFBC1BC", Offset = "0xFBC1BC", Length = "0x60")]
	[Token(Token = "0x600030A")]
	private TreeDataController<T> get_treeDataController() { }

	[Address(RVA = "0xFBC578", Offset = "0xFBC578", Length = "0xE8")]
	[Token(Token = "0x600030E")]
	public virtual object GetItemForIndex(int index) { }

	[Address(RVA = "0xFBC230", Offset = "0xFBC230", Length = "0x128")]
	[Token(Token = "0x600030C")]
	public virtual void set_itemsSource(IList value) { }

	[Address(RVA = "0xFBC358", Offset = "0xFBC358", Length = "0x220")]
	[Token(Token = "0x600030D")]
	public override void SetRootItems(IList<TreeViewItemData`1<T>> items) { }

}

