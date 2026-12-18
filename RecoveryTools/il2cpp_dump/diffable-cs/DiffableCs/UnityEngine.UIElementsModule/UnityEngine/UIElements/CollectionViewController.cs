namespace UnityEngine.UIElements;

[Token(Token = "0x2000058")]
public abstract class CollectionViewController : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001B7")]
	private BaseVerticalCollectionView m_View; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001B8")]
	private IList m_ItemsSource; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001B9")]
	private Action itemsSourceChanged; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001BA")]
	private Action<Int32, Int32> itemIndexChanged; //Field offset: 0x28

	[Token(Token = "0x1400000B")]
	public event Action<Int32, Int32> itemIndexChanged
	{
		[Address(RVA = "0x1B44F54", Offset = "0x1B44F54", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60002E7")]
		 add { } //Length: 176
		[Address(RVA = "0x1B45004", Offset = "0x1B45004", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60002E8")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x1400000A")]
	public event Action itemsSourceChanged
	{
		[Address(RVA = "0x1B44E1C", Offset = "0x1B44E1C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60002E5")]
		 add { } //Length: 156
		[Address(RVA = "0x1B44EB8", Offset = "0x1B44EB8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60002E6")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x17000061")]
	public override IList itemsSource
	{
		[Address(RVA = "0x1B450B4", Offset = "0x1B450B4", Length = "0x8")]
		[Token(Token = "0x60002E9")]
		 get { } //Length: 8
		[Address(RVA = "0x1B450BC", Offset = "0x1B450BC", Length = "0xB0")]
		[Token(Token = "0x60002EA")]
		 set { } //Length: 176
	}

	[Token(Token = "0x17000062")]
	protected BaseVerticalCollectionView view
	{
		[Address(RVA = "0x1B451F0", Offset = "0x1B451F0", Length = "0x8")]
		[Token(Token = "0x60002EC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B3FBC4", Offset = "0x1B3FBC4", Length = "0x8")]
	[Token(Token = "0x6000301")]
	protected CollectionViewController() { }

	[Address(RVA = "0x1B44F54", Offset = "0x1B44F54", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60002E7")]
	public void add_itemIndexChanged(Action<Int32, Int32> value) { }

	[Address(RVA = "0x1B44E1C", Offset = "0x1B44E1C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60002E5")]
	public void add_itemsSourceChanged(Action value) { }

	[Token(Token = "0x60002FC")]
	protected abstract void BindItem(VisualElement element, int index) { }

	[Token(Token = "0x60002FE")]
	protected abstract void DestroyItem(VisualElement element) { }

	[Address(RVA = "0x1B452A4", Offset = "0x1B452A4", Length = "0xC")]
	[Token(Token = "0x60002EF")]
	public override void Dispose() { }

	[Address(RVA = "0x1B450B4", Offset = "0x1B450B4", Length = "0x8")]
	[Token(Token = "0x60002E9")]
	public override IList get_itemsSource() { }

	[Address(RVA = "0x1B451F0", Offset = "0x1B451F0", Length = "0x8")]
	[Token(Token = "0x60002EC")]
	protected BaseVerticalCollectionView get_view() { }

	[Address(RVA = "0x1B45374", Offset = "0x1B45374", Length = "0x8")]
	[Token(Token = "0x60002F3")]
	public override int GetIdForIndex(int index) { }

	[Address(RVA = "0x1B4536C", Offset = "0x1B4536C", Length = "0x8")]
	[Token(Token = "0x60002F2")]
	public override int GetIndexForId(int id) { }

	[Address(RVA = "0x1B4537C", Offset = "0x1B4537C", Length = "0x13C")]
	[Token(Token = "0x60002F4")]
	public override object GetItemForIndex(int index) { }

	[Address(RVA = "0x1B452B0", Offset = "0x1B452B0", Length = "0xB0")]
	[Token(Token = "0x60002F0")]
	public override int GetItemsCount() { }

	[Address(RVA = "0x1B45360", Offset = "0x1B45360", Length = "0xC")]
	[Token(Token = "0x60002F1")]
	internal override int GetItemsMinCount() { }

	[Address(RVA = "0x1B3E528", Offset = "0x1B3E528", Length = "0xF8")]
	[Token(Token = "0x60002F7")]
	internal override void InvokeBindItem(ReusableCollectionItem reusableItem, int index) { }

	[Address(RVA = "0x1B418FC", Offset = "0x1B418FC", Length = "0x20")]
	[Token(Token = "0x60002F9")]
	internal override void InvokeDestroyItem(ReusableCollectionItem reusableItem) { }

	[Address(RVA = "0x1B454B8", Offset = "0x1B454B8", Length = "0x3C")]
	[Token(Token = "0x60002F5")]
	internal override void InvokeMakeItem(ReusableCollectionItem reusableItem) { }

	[Address(RVA = "0x1B454F4", Offset = "0x1B454F4", Length = "0x34")]
	[Token(Token = "0x60002F8")]
	internal override void InvokeUnbindItem(ReusableCollectionItem reusableItem, int index) { }

	[Token(Token = "0x60002FB")]
	protected abstract VisualElement MakeItem() { }

	[Address(RVA = "0x1B452A0", Offset = "0x1B452A0", Length = "0x4")]
	[Token(Token = "0x60002EE")]
	protected override void PrepareView() { }

	[Address(RVA = "0x1B45528", Offset = "0x1B45528", Length = "0x4")]
	[Token(Token = "0x60002FA")]
	internal override void PreRefresh() { }

	[Address(RVA = "0x1B3F28C", Offset = "0x1B3F28C", Length = "0x30")]
	[Token(Token = "0x6000300")]
	protected void RaiseItemIndexChanged(int srcIndex, int dstIndex) { }

	[Address(RVA = "0x1B4516C", Offset = "0x1B4516C", Length = "0x1C")]
	[Token(Token = "0x60002FF")]
	protected void RaiseItemsSourceChanged() { }

	[Address(RVA = "0x1B45004", Offset = "0x1B45004", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60002E8")]
	public void remove_itemIndexChanged(Action<Int32, Int32> value) { }

	[Address(RVA = "0x1B44EB8", Offset = "0x1B44EB8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60002E6")]
	public void remove_itemsSourceChanged(Action value) { }

	[Address(RVA = "0x1B450BC", Offset = "0x1B450BC", Length = "0xB0")]
	[Token(Token = "0x60002EA")]
	public override void set_itemsSource(IList value) { }

	[Address(RVA = "0x1B3E2E4", Offset = "0x1B3E2E4", Length = "0x4")]
	[Token(Token = "0x60002F6")]
	internal override void SetBindingContext(ReusableCollectionItem reusableItem, int index) { }

	[Address(RVA = "0x1B45188", Offset = "0x1B45188", Length = "0x68")]
	[Token(Token = "0x60002EB")]
	 void SetHierarchyViewModelWithoutNotify(HierarchyViewModel source) { }

	[Address(RVA = "0x1B451F8", Offset = "0x1B451F8", Length = "0xA8")]
	[Token(Token = "0x60002ED")]
	public void SetView(BaseVerticalCollectionView collectionView) { }

	[Token(Token = "0x60002FD")]
	protected abstract void UnbindItem(VisualElement element, int index) { }

}

