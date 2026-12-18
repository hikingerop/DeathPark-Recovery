namespace System.Data;

[DefaultMember("Item")]
[Token(Token = "0x200007A")]
internal abstract class RBTree : IEnumerable
{
	[Token(Token = "0x200007C")]
	private struct Node
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400027A")]
		internal int _selfId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400027B")]
		internal int _leftId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400027C")]
		internal int _rightId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400027D")]
		internal int _parentId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400027E")]
		internal int _nextId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400027F")]
		internal int _subTreeSize; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000280")]
		internal K _keyOfNode; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000281")]
		internal NodeColor<K> _nodeColor; //Field offset: 0x0

	}

	[Token(Token = "0x200007B")]
	private enum NodeColor
	{
		red = 0,
		black = 1,
	}

	[IsReadOnly]
	[Token(Token = "0x200007D")]
	private struct NodePath
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000282")]
		internal readonly int _nodeID; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000283")]
		internal readonly int _mainTreeNodeID; //Field offset: 0x0

		[Address(RVA = "0x1023224", Offset = "0x1023224", Length = "0x8")]
		[Token(Token = "0x6000691")]
		internal NodePath(int nodeID, int mainTreeNodeID) { }

	}

	[Token(Token = "0x200007F")]
	public struct RBTreeEnumerator : IEnumerator<K>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000289")]
		private readonly RBTree<K> _tree; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400028A")]
		private readonly int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400028B")]
		private int _index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400028C")]
		private int _mainTreeNodeId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400028D")]
		private K _current; //Field offset: 0x0

		[Token(Token = "0x170000FA")]
		public override K Current
		{
			[Address(RVA = "0x103718C", Offset = "0x103718C", Length = "0x8C")]
			[Token(Token = "0x600069C")]
			 get { } //Length: 140
		}

		[Token(Token = "0x170000FB")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1037218", Offset = "0x1037218", Length = "0x150")]
			[Token(Token = "0x600069D")]
			private get { } //Length: 336
		}

		[Address(RVA = "0x1036A54", Offset = "0x1036A54", Length = "0x1A4")]
		[Token(Token = "0x6000698")]
		internal RBTreeEnumerator(RBTree<K> tree) { }

		[Address(RVA = "0x1036BF8", Offset = "0x1036BF8", Length = "0x2A0")]
		[Token(Token = "0x6000699")]
		internal RBTreeEnumerator(RBTree<K> tree, int position) { }

		[Address(RVA = "0x1036E98", Offset = "0x1036E98", Length = "0x4")]
		[Token(Token = "0x600069A")]
		public override void Dispose() { }

		[Address(RVA = "0x103718C", Offset = "0x103718C", Length = "0x8C")]
		[Token(Token = "0x600069C")]
		public override K get_Current() { }

		[Address(RVA = "0x1036E9C", Offset = "0x1036E9C", Length = "0x2F0")]
		[Token(Token = "0x600069B")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1037218", Offset = "0x1037218", Length = "0x150")]
		[Token(Token = "0x600069D")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1037368", Offset = "0x1037368", Length = "0x1C4")]
		[Token(Token = "0x600069E")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[Token(Token = "0x200007E")]
	private sealed class TreePage
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000284")]
		internal readonly Node<K>[] _slots; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000285")]
		internal readonly Int32[] _slotMap; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000286")]
		private int _inUseCount; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000287")]
		private int _pageId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000288")]
		private int _nextFreeSlotLine; //Field offset: 0x0

		[Token(Token = "0x170000F8")]
		internal int InUseCount
		{
			[Address(RVA = "0x1075E60", Offset = "0x1075E60", Length = "0x8")]
			[Token(Token = "0x6000694")]
			internal get { } //Length: 8
			[Address(RVA = "0x1075E68", Offset = "0x1075E68", Length = "0x8")]
			[Token(Token = "0x6000695")]
			internal set { } //Length: 8
		}

		[Token(Token = "0x170000F9")]
		internal int PageId
		{
			[Address(RVA = "0x1075E70", Offset = "0x1075E70", Length = "0x8")]
			[Token(Token = "0x6000696")]
			internal get { } //Length: 8
			[Address(RVA = "0x1075E78", Offset = "0x1075E78", Length = "0x8")]
			[Token(Token = "0x6000697")]
			internal set { } //Length: 8
		}

		[Address(RVA = "0x1075C5C", Offset = "0x1075C5C", Length = "0xC0")]
		[Token(Token = "0x6000692")]
		internal TreePage(int size) { }

		[Address(RVA = "0x1075D1C", Offset = "0x1075D1C", Length = "0x144")]
		[Token(Token = "0x6000693")]
		internal int AllocSlot(RBTree<K> tree) { }

		[Address(RVA = "0x1075E60", Offset = "0x1075E60", Length = "0x8")]
		[Token(Token = "0x6000694")]
		internal int get_InUseCount() { }

		[Address(RVA = "0x1075E70", Offset = "0x1075E70", Length = "0x8")]
		[Token(Token = "0x6000696")]
		internal int get_PageId() { }

		[Address(RVA = "0x1075E68", Offset = "0x1075E68", Length = "0x8")]
		[Token(Token = "0x6000695")]
		internal void set_InUseCount(int value) { }

		[Address(RVA = "0x1075E78", Offset = "0x1075E78", Length = "0x8")]
		[Token(Token = "0x6000697")]
		internal void set_PageId(int value) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400026E")]
	private TreePage<K>[] _pageTable; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400026F")]
	private Int32[] _pageTableMap; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000270")]
	private int _inUsePageCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000271")]
	private int _nextFreePageLine; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000272")]
	public int root; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000273")]
	private int _version; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000274")]
	private int _inUseNodeCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000275")]
	private int _inUseSatelliteTreeCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000276")]
	private readonly TreeAccessMethod _accessMethod; //Field offset: 0x0

	[Token(Token = "0x170000F5")]
	public int Count
	{
		[Address(RVA = "0x1037CBC", Offset = "0x1037CBC", Length = "0xC")]
		[Token(Token = "0x600065D")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170000F6")]
	public bool HasDuplicates
	{
		[Address(RVA = "0x1037CC8", Offset = "0x1037CC8", Length = "0x10")]
		[Token(Token = "0x600065E")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000F7")]
	public K Item
	{
		[Address(RVA = "0x103B2E0", Offset = "0x103B2E0", Length = "0xB4")]
		[Token(Token = "0x600066C")]
		 get { } //Length: 180
	}

	[Address(RVA = "0x103752C", Offset = "0x103752C", Length = "0x3C")]
	[Token(Token = "0x6000654")]
	protected RBTree`1(TreeAccessMethod accessMethod) { }

	[Address(RVA = "0x103C05C", Offset = "0x103C05C", Length = "0x118")]
	[Token(Token = "0x6000677")]
	public int Add(K item) { }

	[Address(RVA = "0x1037714", Offset = "0x1037714", Length = "0x220")]
	[Token(Token = "0x6000657")]
	private TreePage<K> AllocPage(int size) { }

	[Address(RVA = "0x103C6E0", Offset = "0x103C6E0", Length = "0x2C")]
	[Token(Token = "0x600067D")]
	public void Clear() { }

	[Address(RVA = "0x103D384", Offset = "0x103D384", Length = "0x80")]
	[Token(Token = "0x600068D")]
	private NodeColor<K> color(int nodeId) { }

	[Token(Token = "0x6000652")]
	protected abstract int CompareNode(K record1, K record2) { }

	[Token(Token = "0x6000653")]
	protected abstract int CompareSateliteTreeNode(K record1, K record2) { }

	[Address(RVA = "0x103B9EC", Offset = "0x103B9EC", Length = "0xD8")]
	[Token(Token = "0x6000671")]
	private int ComputeIndexByNode(int nodeId) { }

	[Address(RVA = "0x103BAC4", Offset = "0x103BAC4", Length = "0x130")]
	[Token(Token = "0x6000672")]
	private int ComputeIndexWithSatelliteByNode(int nodeId) { }

	[Address(RVA = "0x103BE9C", Offset = "0x103BE9C", Length = "0xA8")]
	[Token(Token = "0x6000675")]
	private int ComputeNodeByIndex(int x_id, int index) { }

	[Address(RVA = "0x103BCC4", Offset = "0x103BCC4", Length = "0x1D8")]
	[Token(Token = "0x6000674")]
	private int ComputeNodeByIndex(int index, out int satelliteRootId) { }

	[Address(RVA = "0x103C8C8", Offset = "0x103C8C8", Length = "0x210")]
	[Token(Token = "0x600067F")]
	public void CopyTo(K[] array, int index) { }

	[Address(RVA = "0x103C70C", Offset = "0x103C70C", Length = "0x1BC")]
	[Token(Token = "0x600067E")]
	public void CopyTo(Array array, int index) { }

	[Address(RVA = "0x103D17C", Offset = "0x103D17C", Length = "0x88")]
	[Token(Token = "0x6000689")]
	private void DecreaseSize(int nodeId) { }

	[Address(RVA = "0x1039C80", Offset = "0x1039C80", Length = "0xE0")]
	[Token(Token = "0x6000667")]
	public K DeleteByIndex(int i) { }

	[Address(RVA = "0x1037A48", Offset = "0x1037A48", Length = "0x134")]
	[Token(Token = "0x600065B")]
	private void FreeNode(int nodeId) { }

	[Address(RVA = "0x10376BC", Offset = "0x10376BC", Length = "0x58")]
	[Token(Token = "0x6000656")]
	private void FreePage(TreePage<K> page) { }

	[Address(RVA = "0x1037CBC", Offset = "0x1037CBC", Length = "0xC")]
	[Token(Token = "0x600065D")]
	public int get_Count() { }

	[Address(RVA = "0x1037CC8", Offset = "0x1037CC8", Length = "0x10")]
	[Token(Token = "0x600065E")]
	public bool get_HasDuplicates() { }

	[Address(RVA = "0x103B2E0", Offset = "0x103B2E0", Length = "0xB4")]
	[Token(Token = "0x600066C")]
	public K get_Item(int index) { }

	[Address(RVA = "0x103C174", Offset = "0x103C174", Length = "0xAC")]
	[Token(Token = "0x6000678")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x103B67C", Offset = "0x103B67C", Length = "0x10C")]
	[Token(Token = "0x600066E")]
	public int GetIndexByKey(K key) { }

	[Address(RVA = "0x103B788", Offset = "0x103B788", Length = "0x1CC")]
	[Token(Token = "0x600066F")]
	public int GetIndexByNode(int node) { }

	[Address(RVA = "0x103B954", Offset = "0x103B954", Length = "0x98")]
	[Token(Token = "0x6000670")]
	private int GetIndexByNodePath(NodePath<K> path) { }

	[Address(RVA = "0x1037B7C", Offset = "0x1037B7C", Length = "0x140")]
	[Token(Token = "0x600065C")]
	private int GetIndexOfPageWithFreeSlot(bool allocatedPage) { }

	[Address(RVA = "0x10379E4", Offset = "0x10379E4", Length = "0x64")]
	[Token(Token = "0x600065A")]
	private static int GetIntValueFromBitMap(uint bitMap) { }

	[Address(RVA = "0x1037CD8", Offset = "0x1037CD8", Length = "0x358")]
	[Token(Token = "0x600065F")]
	private int GetNewNode(K key) { }

	[Address(RVA = "0x103BBF4", Offset = "0x103BBF4", Length = "0xD0")]
	[Token(Token = "0x6000673")]
	private NodePath<K> GetNodeByIndex(int userIndex) { }

	[Address(RVA = "0x103B394", Offset = "0x103B394", Length = "0x2E8")]
	[Token(Token = "0x600066D")]
	private NodePath<K> GetNodeByKey(K key) { }

	[Address(RVA = "0x103CF90", Offset = "0x103CF90", Length = "0x88")]
	[Token(Token = "0x6000687")]
	private void IncreaseSize(int nodeId) { }

	[Address(RVA = "0x103C220", Offset = "0x103C220", Length = "0x244")]
	[Token(Token = "0x6000679")]
	public int IndexOf(int nodeId, K item) { }

	[Address(RVA = "0x1037568", Offset = "0x1037568", Length = "0x154")]
	[Token(Token = "0x6000655")]
	private void InitTree() { }

	[Address(RVA = "0x103C464", Offset = "0x103C464", Length = "0xF0")]
	[Token(Token = "0x600067A")]
	public int Insert(int position, K item) { }

	[Address(RVA = "0x103BF44", Offset = "0x103BF44", Length = "0x118")]
	[Token(Token = "0x6000676")]
	public int Insert(K item) { }

	[Address(RVA = "0x103C554", Offset = "0x103C554", Length = "0x120")]
	[Token(Token = "0x600067B")]
	public int InsertAt(int position, K item, bool append) { }

	[Address(RVA = "0x103D504", Offset = "0x103D504", Length = "0x9C")]
	[Token(Token = "0x6000690")]
	public K Key(int nodeId) { }

	[Address(RVA = "0x103D284", Offset = "0x103D284", Length = "0x80")]
	[Token(Token = "0x600068B")]
	public int Left(int nodeId) { }

	[Address(RVA = "0x1038290", Offset = "0x1038290", Length = "0x4B0")]
	[Token(Token = "0x6000663")]
	private int LeftRotate(int root_id, int x_id, int mainTreeNode) { }

	[Address(RVA = "0x103798C", Offset = "0x103798C", Length = "0x58")]
	[Token(Token = "0x6000659")]
	private void MarkPageFree(TreePage<K> page) { }

	[Address(RVA = "0x1037934", Offset = "0x1037934", Length = "0x58")]
	[Token(Token = "0x6000658")]
	private void MarkPageFull(TreePage<K> page) { }

	[Address(RVA = "0x1038224", Offset = "0x1038224", Length = "0x6C")]
	[Token(Token = "0x6000662")]
	private int Minimum(int x_id) { }

	[Address(RVA = "0x103D404", Offset = "0x103D404", Length = "0x80")]
	[Token(Token = "0x600068E")]
	public int Next(int nodeId) { }

	[Address(RVA = "0x103D304", Offset = "0x103D304", Length = "0x80")]
	[Token(Token = "0x600068C")]
	public int Parent(int nodeId) { }

	[Address(RVA = "0x1039D60", Offset = "0x1039D60", Length = "0x1C")]
	[Token(Token = "0x6000668")]
	public int RBDelete(int z_id) { }

	[Address(RVA = "0x103A9BC", Offset = "0x103A9BC", Length = "0x750")]
	[Token(Token = "0x600066A")]
	private int RBDeleteFixup(int root_id, int x_id, int px_id, int mainTreeNodeID) { }

	[Address(RVA = "0x1039D7C", Offset = "0x1039D7C", Length = "0xC40")]
	[Token(Token = "0x6000669")]
	private int RBDeleteX(int root_id, int z_id, int mainTreeNodeID) { }

	[Address(RVA = "0x1038BF4", Offset = "0x1038BF4", Length = "0xEA4")]
	[Token(Token = "0x6000665")]
	private int RBInsert(int root_id, int x_id, int mainTreeNodeID, int position, bool append) { }

	[Address(RVA = "0x103D018", Offset = "0x103D018", Length = "0x164")]
	[Token(Token = "0x6000688")]
	private void RecomputeSize(int nodeId) { }

	[Address(RVA = "0x103C674", Offset = "0x103C674", Length = "0x6C")]
	[Token(Token = "0x600067C")]
	public void RemoveAt(int position) { }

	[Address(RVA = "0x103D204", Offset = "0x103D204", Length = "0x80")]
	[Token(Token = "0x600068A")]
	public int Right(int nodeId) { }

	[Address(RVA = "0x1038740", Offset = "0x1038740", Length = "0x4B4")]
	[Token(Token = "0x6000664")]
	private int RightRotate(int root_id, int x_id, int mainTreeNode) { }

	[Address(RVA = "0x103B10C", Offset = "0x103B10C", Length = "0x1D4")]
	[Token(Token = "0x600066B")]
	private int SearchSubTree(int root_id, K key) { }

	[Address(RVA = "0x103CCA0", Offset = "0x103CCA0", Length = "0x98")]
	[Token(Token = "0x6000683")]
	private void SetColor(int nodeId, NodeColor<K> color) { }

	[Address(RVA = "0x103CD38", Offset = "0x103CD38", Length = "0x128")]
	[Token(Token = "0x6000684")]
	private void SetKey(int nodeId, K key) { }

	[Address(RVA = "0x103CB70", Offset = "0x103CB70", Length = "0x98")]
	[Token(Token = "0x6000681")]
	private void SetLeft(int nodeId, int leftNodeId) { }

	[Address(RVA = "0x103CE60", Offset = "0x103CE60", Length = "0x98")]
	[Token(Token = "0x6000685")]
	private void SetNext(int nodeId, int nextNodeId) { }

	[Address(RVA = "0x103CC08", Offset = "0x103CC08", Length = "0x98")]
	[Token(Token = "0x6000682")]
	private void SetParent(int nodeId, int parentNodeId) { }

	[Address(RVA = "0x103CAD8", Offset = "0x103CAD8", Length = "0x98")]
	[Token(Token = "0x6000680")]
	private void SetRight(int nodeId, int rightNodeId) { }

	[Address(RVA = "0x103CEF8", Offset = "0x103CEF8", Length = "0x98")]
	[Token(Token = "0x6000686")]
	private void SetSubTreeSize(int nodeId, int size) { }

	[Address(RVA = "0x103D484", Offset = "0x103D484", Length = "0x80")]
	[Token(Token = "0x600068F")]
	public int SubTreeSize(int nodeId) { }

	[Address(RVA = "0x1038030", Offset = "0x1038030", Length = "0xD4")]
	[Token(Token = "0x6000660")]
	private int Successor(int x_id) { }

	[Address(RVA = "0x1038104", Offset = "0x1038104", Length = "0x120")]
	[Token(Token = "0x6000661")]
	private bool Successor(ref int nodeId, ref int mainTreeNodeId) { }

	[Address(RVA = "0x1039A98", Offset = "0x1039A98", Length = "0x1E8")]
	[Token(Token = "0x6000666")]
	public void UpdateNodeKey(K currentKey, K newKey) { }

}

