namespace UnityEngine.UIElements;

[Token(Token = "0x2000054")]
public abstract class BaseTreeViewController : CollectionViewController
{
	[CompilerGenerated]
	[Token(Token = "0x2000055")]
	private sealed class <GetAllItemIds>d__23 : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000195")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000196")]
		private int <>2__current; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000197")]
		private int <>l__initialThreadId; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000198")]
		private IEnumerable<Int32> rootIds; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000199")]
		public IEnumerable<Int32> <>3__rootIds; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400019A")]
		public BaseTreeViewController <>4__this; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400019B")]
		private Enumerator <>s__1; //Field offset: 0x38
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400019C")]
		private HierarchyFlattenedNode <flattenedNode>5__2; //Field offset: 0x58
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400019D")]
		private HierarchyNode <node>5__3; //Field offset: 0x74
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400019E")]
		private IEnumerator<Int32> <>s__4; //Field offset: 0x80
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400019F")]
		private int <id>5__5; //Field offset: 0x88
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x40001A0")]
		private HierarchyNode <parentNode>5__6; //Field offset: 0x8C
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40001A1")]
		private HierarchyFlattenedNodeChildren <flattenedNodeChildren>5__7; //Field offset: 0x98
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x40001A2")]
		private Enumerator <>s__8; //Field offset: 0xB0
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x40001A3")]
		private HierarchyNode <node>5__9; //Field offset: 0xE8

		[Token(Token = "0x1700005B")]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[Address(RVA = "0x1B44698", Offset = "0x1B44698", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002D0")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700005C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1B446D8", Offset = "0x1B446D8", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x60002D2")]
			private get { } //Length: 40
		}

		[Address(RVA = "0x1B40860", Offset = "0x1B40860", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60002CC")]
		public <GetAllItemIds>d__23(int <>1__state) { }

		[Address(RVA = "0x1B445E8", Offset = "0x1B445E8", Length = "0xB0")]
		[Token(Token = "0x60002CF")]
		private void <>m__Finally1() { }

		[Address(RVA = "0x1B43EB8", Offset = "0x1B43EB8", Length = "0x730")]
		[Token(Token = "0x60002CE")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1B44700", Offset = "0x1B44700", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x60002D3")]
		private override IEnumerator<Int32> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		[Address(RVA = "0x1B44698", Offset = "0x1B44698", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002D0")]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[Address(RVA = "0x1B447A4", Offset = "0x1B447A4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60002D4")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x1B446D8", Offset = "0x1B446D8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60002D2")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1B446A0", Offset = "0x1B446A0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60002D1")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1B43E8C", Offset = "0x1B43E8C", Length = "0x2C")]
		[DebuggerHidden]
		[Token(Token = "0x60002CD")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000056")]
	private sealed class <GetChildrenIds>d__25 : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001A4")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001A5")]
		private int <>2__current; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001A6")]
		private int <>l__initialThreadId; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001A7")]
		private int id; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001A8")]
		public int <>3__id; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001A9")]
		public BaseTreeViewController <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001AA")]
		private HierarchyNode <nodeById>5__1; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40001AB")]
		private HierarchyNodeChildren <nodes>5__2; //Field offset: 0x38
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40001AC")]
		private Enumerator <>s__3; //Field offset: 0x50
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40001AD")]
		private HierarchyNode <node>5__4; //Field offset: 0x70

		[Token(Token = "0x1700005D")]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[Address(RVA = "0x1B449E4", Offset = "0x1B449E4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002D8")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700005E")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1B44A24", Offset = "0x1B44A24", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x60002DA")]
			private get { } //Length: 40
		}

		[Address(RVA = "0x1B40B24", Offset = "0x1B40B24", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60002D5")]
		public <GetChildrenIds>d__25(int <>1__state) { }

		[Address(RVA = "0x1B447AC", Offset = "0x1B447AC", Length = "0x238")]
		[Token(Token = "0x60002D7")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1B44A4C", Offset = "0x1B44A4C", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x60002DB")]
		private override IEnumerator<Int32> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		[Address(RVA = "0x1B449E4", Offset = "0x1B449E4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002D8")]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[Address(RVA = "0x1B44AF0", Offset = "0x1B44AF0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60002DC")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x1B44A24", Offset = "0x1B44A24", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60002DA")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1B449EC", Offset = "0x1B449EC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60002D9")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1B447A8", Offset = "0x1B447A8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60002D6")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000057")]
	private sealed class <GetChildrenIdsByIndex>d__41 : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001AE")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001AF")]
		private int <>2__current; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001B0")]
		private int <>l__initialThreadId; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001B1")]
		private int index; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001B2")]
		public int <>3__index; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001B3")]
		public BaseTreeViewController <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001B4")]
		private HierarchyNodeChildren <nodes>5__1; //Field offset: 0x30
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40001B5")]
		private Enumerator <>s__2; //Field offset: 0x48
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40001B6")]
		private HierarchyNode <node>5__3; //Field offset: 0x68

		[Token(Token = "0x1700005F")]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[Address(RVA = "0x1B44D0C", Offset = "0x1B44D0C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002E0")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000060")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1B44D4C", Offset = "0x1B44D4C", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x60002E2")]
			private get { } //Length: 40
		}

		[Address(RVA = "0x1B429F4", Offset = "0x1B429F4", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60002DD")]
		public <GetChildrenIdsByIndex>d__41(int <>1__state) { }

		[Address(RVA = "0x1B44AF8", Offset = "0x1B44AF8", Length = "0x214")]
		[Token(Token = "0x60002DF")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1B44D74", Offset = "0x1B44D74", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x60002E3")]
		private override IEnumerator<Int32> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		[Address(RVA = "0x1B44D0C", Offset = "0x1B44D0C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002E0")]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[Address(RVA = "0x1B44E18", Offset = "0x1B44E18", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60002E4")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x1B44D4C", Offset = "0x1B44D4C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60002E2")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1B44D14", Offset = "0x1B44D14", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60002E1")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1B44AF4", Offset = "0x1B44AF4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60002DE")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x4000194")]
	private static readonly ProfilerMarker K_ExpandItemByIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400018D")]
	 Hierarchy m_Hierarchy; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400018E")]
	 HierarchyFlattened m_HierarchyFlattened; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400018F")]
	 HierarchyViewModel m_HierarchyViewModel; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000190")]
	 Dictionary<Int32, HierarchyNode> m_IdToNodeDictionary; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000191")]
	private IHierarchyProperty<Int32> m_TreeViewDataProperty; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000192")]
	private bool m_HierarchyHasPendingChanged; //Field offset: 0x58
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000193")]
	private Action<TreeViewExpansionChangedArgs> itemExpandedChanged; //Field offset: 0x60

	[Token(Token = "0x14000009")]
	internal event Action<TreeViewExpansionChangedArgs> itemExpandedChanged
	{
		[Address(RVA = "0x1B40340", Offset = "0x1B40340", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000297")]
		internal add { } //Length: 176
		[Address(RVA = "0x1B403F0", Offset = "0x1B403F0", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000298")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x17000058")]
	protected BaseTreeView baseTreeView
	{
		[Address(RVA = "0x1B402C4", Offset = "0x1B402C4", Length = "0x7C")]
		[Token(Token = "0x6000296")]
		 get { } //Length: 124
	}

	[Token(Token = "0x17000059")]
	 Hierarchy hierarchy
	{
		[Address(RVA = "0x1B40788", Offset = "0x1B40788", Length = "0x8")]
		[Token(Token = "0x600029B")]
		 get { } //Length: 8
		[Address(RVA = "0x1B40550", Offset = "0x1B40550", Length = "0x128")]
		[Token(Token = "0x600029C")]
		 set { } //Length: 296
	}

	[Token(Token = "0x1700005A")]
	public virtual IList itemsSource
	{
		[Address(RVA = "0x1B40790", Offset = "0x1B40790", Length = "0x8")]
		[Token(Token = "0x600029E")]
		 get { } //Length: 8
		[Address(RVA = "0x1B40798", Offset = "0x1B40798", Length = "0x4C")]
		[Token(Token = "0x600029F")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x1B43E00", Offset = "0x1B43E00", Length = "0x8C")]
	[Token(Token = "0x60002CB")]
	private static BaseTreeViewController() { }

	[Address(RVA = "0x1B404A0", Offset = "0x1B404A0", Length = "0xB0")]
	[Token(Token = "0x6000299")]
	protected BaseTreeViewController() { }

	[Address(RVA = "0x1B40340", Offset = "0x1B40340", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000297")]
	internal void add_itemExpandedChanged(Action<TreeViewExpansionChangedArgs> value) { }

	[Address(RVA = "0x1B42AE0", Offset = "0x1B42AE0", Length = "0x8")]
	[Token(Token = "0x60002B4")]
	public override bool CanChangeExpandedState(int id) { }

	[Address(RVA = "0x1B43B88", Offset = "0x1B43B88", Length = "0x50")]
	[Token(Token = "0x60002C5")]
	internal void ClearIdToNodeDictionary() { }

	[Address(RVA = "0x1B4365C", Offset = "0x1B4365C", Length = "0xD0")]
	[Token(Token = "0x60002BA")]
	public void CollapseItem(int id, bool collapseAllChildren, bool refresh = true) { }

	[Address(RVA = "0x1B424B4", Offset = "0x1B424B4", Length = "0x70")]
	[Token(Token = "0x60002B9")]
	public void CollapseItemByIndex(int index, bool collapseAllChildren, bool refresh = true) { }

	[Address(RVA = "0x1B431F0", Offset = "0x1B431F0", Length = "0x46C")]
	[Token(Token = "0x60002BC")]
	private void CollapseItemByNode(in HierarchyNode node, bool collapseAllChildren, bool refresh) { }

	[Address(RVA = "0x1B439C8", Offset = "0x1B439C8", Length = "0x80")]
	[Token(Token = "0x60002C3")]
	internal HierarchyNode CreateNode(in HierarchyNode parent) { }

	[Address(RVA = "0x1B406FC", Offset = "0x1B406FC", Length = "0x8C")]
	[Token(Token = "0x600029D")]
	internal void DisposeHierarchy() { }

	[Address(RVA = "0x1B42988", Offset = "0x1B42988", Length = "0x6C")]
	[Token(Token = "0x60002AE")]
	public bool Exists(int id) { }

	[Address(RVA = "0x1B43120", Offset = "0x1B43120", Length = "0xD0")]
	[Token(Token = "0x60002B8")]
	public void ExpandItem(int id, bool expandAllChildren, bool refresh = true) { }

	[Address(RVA = "0x1B42524", Offset = "0x1B42524", Length = "0x15C")]
	[Token(Token = "0x60002B7")]
	public void ExpandItemByIndex(int index, bool expandAllChildren, bool refresh = true) { }

	[Address(RVA = "0x1B42BF0", Offset = "0x1B42BF0", Length = "0x530")]
	[Token(Token = "0x60002BB")]
	private void ExpandItemByNode(in HierarchyNode node, bool expandAllChildren, bool refresh) { }

	[Address(RVA = "0x1B40678", Offset = "0x1B40678", Length = "0x84")]
	[Token(Token = "0x600029A")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1B402C4", Offset = "0x1B402C4", Length = "0x7C")]
	[Token(Token = "0x6000296")]
	protected BaseTreeView get_baseTreeView() { }

	[Address(RVA = "0x1B40788", Offset = "0x1B40788", Length = "0x8")]
	[Token(Token = "0x600029B")]
	 Hierarchy get_hierarchy() { }

	[Address(RVA = "0x1B40790", Offset = "0x1B40790", Length = "0x8")]
	[Token(Token = "0x600029E")]
	public virtual IList get_itemsSource() { }

	[Address(RVA = "0x1B407E4", Offset = "0x1B407E4", Length = "0x7C")]
	[IteratorStateMachine(typeof(<GetAllItemIds>d__23))]
	[Token(Token = "0x60002A0")]
	public override IEnumerable<Int32> GetAllItemIds(IEnumerable<Int32> rootIds = null) { }

	[Address(RVA = "0x1B40E64", Offset = "0x1B40E64", Length = "0x1FC")]
	[Token(Token = "0x60002B1")]
	public int GetChildIndexForId(int id) { }

	[Address(RVA = "0x1B40AA4", Offset = "0x1B40AA4", Length = "0x80")]
	[IteratorStateMachine(typeof(<GetChildrenIds>d__25))]
	[Token(Token = "0x60002A2")]
	public override IEnumerable<Int32> GetChildrenIds(int id) { }

	[Address(RVA = "0x1B42178", Offset = "0x1B42178", Length = "0x80")]
	[IteratorStateMachine(typeof(<GetChildrenIdsByIndex>d__41))]
	[Token(Token = "0x60002B0")]
	public IEnumerable<Int32> GetChildrenIdsByIndex(int index) { }

	[Address(RVA = "0x1B4372C", Offset = "0x1B4372C", Length = "0x28C")]
	[Token(Token = "0x60002BD")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void GetExpandedItemIds(List<Int32> list) { }

	[Address(RVA = "0x1B40A04", Offset = "0x1B40A04", Length = "0xA0")]
	[Token(Token = "0x60002C9")]
	internal HierarchyNode GetHierarchyNodeById(int id) { }

	[Address(RVA = "0x1B421F8", Offset = "0x1B421F8", Length = "0x40")]
	[Token(Token = "0x60002CA")]
	internal HierarchyNode GetHierarchyNodeByIndex(int index) { }

	[Address(RVA = "0x1B4273C", Offset = "0x1B4273C", Length = "0x170")]
	[Token(Token = "0x60002AC")]
	public virtual int GetIdForIndex(int index) { }

	[Address(RVA = "0x1B42A28", Offset = "0x1B42A28", Length = "0xB8")]
	[Token(Token = "0x60002B2")]
	public int GetIndentationDepth(int id) { }

	[Address(RVA = "0x1B4155C", Offset = "0x1B4155C", Length = "0x24")]
	[Token(Token = "0x60002B3")]
	public int GetIndentationDepthByIndex(int index) { }

	[Address(RVA = "0x1B42680", Offset = "0x1B42680", Length = "0xBC")]
	[Token(Token = "0x60002AB")]
	public virtual int GetIndexForId(int id) { }

	[Address(RVA = "0x1B40894", Offset = "0x1B40894", Length = "0x170")]
	[Token(Token = "0x60002A1")]
	public override int GetParentId(int id) { }

	[Address(RVA = "0x1B428D8", Offset = "0x1B428D8", Length = "0xB0")]
	[Token(Token = "0x60002AD")]
	public override bool HasChildren(int id) { }

	[Address(RVA = "0x1B41604", Offset = "0x1B41604", Length = "0x54")]
	[Token(Token = "0x60002AF")]
	public bool HasChildrenByIndex(int index) { }

	[Address(RVA = "0x1B41434", Offset = "0x1B41434", Length = "0x128")]
	[Token(Token = "0x60002A5")]
	internal virtual void InvokeBindItem(ReusableCollectionItem reusableItem, int index) { }

	[Address(RVA = "0x1B41670", Offset = "0x1B41670", Length = "0x12C")]
	[Token(Token = "0x60002A6")]
	internal virtual void InvokeDestroyItem(ReusableCollectionItem reusableItem) { }

	[Address(RVA = "0x1B412A8", Offset = "0x1B412A8", Length = "0xB0")]
	[Token(Token = "0x60002A4")]
	internal virtual void InvokeMakeItem(ReusableCollectionItem reusableItem) { }

	[Address(RVA = "0x1B40D0C", Offset = "0x1B40D0C", Length = "0x158")]
	[Token(Token = "0x60002C1")]
	private bool IsChildOf(int childId, int id) { }

	[Address(RVA = "0x1B42AE8", Offset = "0x1B42AE8", Length = "0x108")]
	[Token(Token = "0x60002B5")]
	public bool IsExpanded(int id) { }

	[Address(RVA = "0x1B41594", Offset = "0x1B41594", Length = "0x50")]
	[Token(Token = "0x60002B6")]
	public bool IsExpandedByIndex(int index) { }

	[Address(RVA = "0x1B428AC", Offset = "0x1B428AC", Length = "0x2C")]
	[Token(Token = "0x60002C0")]
	private bool IsIndexValid(int index) { }

	[Address(RVA = "0x1B42128", Offset = "0x1B42128", Length = "0x50")]
	[Token(Token = "0x60002BE")]
	internal bool IsViewDataKeyEnabled() { }

	[Address(RVA = "0x1B40B58", Offset = "0x1B40B58", Length = "0x1B4")]
	[Token(Token = "0x60002A3")]
	public override void Move(int id, int newParentId, int childIndex = -1, bool rebuildTree = true) { }

	[Address(RVA = "0x1B41A7C", Offset = "0x1B41A7C", Length = "0x6AC")]
	[Token(Token = "0x60002A8")]
	private void OnItemPointerUp(PointerUpEvent evt) { }

	[Address(RVA = "0x1B42368", Offset = "0x1B42368", Length = "0x14C")]
	[Token(Token = "0x60002AA")]
	private void OnToggleValueChanged(ChangeEvent<Boolean> evt) { }

	[Address(RVA = "0x1B43BD8", Offset = "0x1B43BD8", Length = "0x228")]
	[Token(Token = "0x60002C7")]
	internal void OnViewDataReadyUpdateNodes() { }

	[Address(RVA = "0x1B41358", Offset = "0x1B41358", Length = "0xDC")]
	[Token(Token = "0x60002A7")]
	internal void PostInitRegistration(ReusableTreeViewItem treeItem) { }

	[Address(RVA = "0x1B439B8", Offset = "0x1B439B8", Length = "0x10")]
	[Token(Token = "0x60002BF")]
	internal virtual void PreRefresh() { }

	[Address(RVA = "0x1B422BC", Offset = "0x1B422BC", Length = "0xAC")]
	[Token(Token = "0x60002A9")]
	private void RaiseItemExpandedChanged(int id, bool isExpanded, bool isAppliedToAllChildren) { }

	[Address(RVA = "0x1B41278", Offset = "0x1B41278", Length = "0x30")]
	[Token(Token = "0x60002C2")]
	internal void RaiseItemParentChanged(int id, int newParentId) { }

	[Address(RVA = "0x1B403F0", Offset = "0x1B403F0", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000298")]
	internal void remove_itemExpandedChanged(Action<TreeViewExpansionChangedArgs> value) { }

	[Address(RVA = "0x1B40550", Offset = "0x1B40550", Length = "0x128")]
	[Token(Token = "0x600029C")]
	 void set_hierarchy(Hierarchy value) { }

	[Address(RVA = "0x1B40798", Offset = "0x1B40798", Length = "0x4C")]
	[Token(Token = "0x600029F")]
	public virtual void set_itemsSource(IList value) { }

	[Address(RVA = "0x1B42238", Offset = "0x1B42238", Length = "0x84")]
	[Token(Token = "0x60002C8")]
	internal void UpdateHierarchy() { }

	[Address(RVA = "0x1B43A48", Offset = "0x1B43A48", Length = "0x140")]
	[Token(Token = "0x60002C4")]
	internal void UpdateIdToNodeDictionary(int id, in HierarchyNode node, bool isAdd = true) { }

	[Address(RVA = "0x1B41060", Offset = "0x1B41060", Length = "0x218")]
	[Token(Token = "0x60002C6")]
	internal void UpdateSortOrder(in HierarchyNode newParent, in HierarchyNode insertedNode, int insertedIndex) { }

}

