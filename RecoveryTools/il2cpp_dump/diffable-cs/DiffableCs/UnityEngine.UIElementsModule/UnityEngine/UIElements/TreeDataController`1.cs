namespace UnityEngine.UIElements;

[Token(Token = "0x200005E")]
internal sealed class TreeDataController
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001BF")]
	private Dictionary<HierarchyNode, TreeViewItemData`1<T>> m_NodeToItemDataDictionary; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001C0")]
	private Stack<IEnumerator`1<TreeViewItemData`1<T>>> m_ItemStack; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001C1")]
	private Stack<HierarchyNode> m_NodeStack; //Field offset: 0x0

	[Address(RVA = "0x1075B6C", Offset = "0x1075B6C", Length = "0xF0")]
	[Token(Token = "0x6000336")]
	public TreeDataController`1() { }

	[Address(RVA = "0x1075B4C", Offset = "0x1075B4C", Length = "0x20")]
	[Token(Token = "0x6000335")]
	internal void ClearNodeToDataDictionary() { }

	[Address(RVA = "0x10753CC", Offset = "0x10753CC", Length = "0x6C4")]
	[Token(Token = "0x6000333")]
	internal void ConvertTreeViewItemDataToHierarchy(IEnumerable<TreeViewItemData`1<T>> list, Func<HierarchyNode, HierarchyNode> createNode, Action<Int32, HierarchyNode> updateDictionary) { }

	[Address(RVA = "0x10751F4", Offset = "0x10751F4", Length = "0x1D8")]
	[Token(Token = "0x6000332")]
	public T GetDataForNode(HierarchyNode node) { }

	[Address(RVA = "0x1075A90", Offset = "0x1075A90", Length = "0xBC")]
	[Token(Token = "0x6000334")]
	internal void UpdateNodeToDataDictionary(HierarchyNode node, TreeViewItemData<T> item) { }

}

