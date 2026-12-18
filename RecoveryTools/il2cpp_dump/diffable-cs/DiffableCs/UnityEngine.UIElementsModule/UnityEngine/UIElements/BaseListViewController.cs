namespace UnityEngine.UIElements;

[Token(Token = "0x2000051")]
public abstract class BaseListViewController : CollectionViewController
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000187")]
	private Action itemsSourceSizeChanged; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000188")]
	private Action<IEnumerable`1<Int32>> itemsAdded; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000189")]
	private Action<IEnumerable`1<Int32>> itemsRemoved; //Field offset: 0x40

	[Token(Token = "0x14000007")]
	public event Action<IEnumerable`1<Int32>> itemsAdded
	{
		[Address(RVA = "0x1B3D8A4", Offset = "0x1B3D8A4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000268")]
		 add { } //Length: 176
		[Address(RVA = "0x1B3D954", Offset = "0x1B3D954", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000269")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000008")]
	public event Action<IEnumerable`1<Int32>> itemsRemoved
	{
		[Address(RVA = "0x1B3DA04", Offset = "0x1B3DA04", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600026A")]
		 add { } //Length: 176
		[Address(RVA = "0x1B3DAB4", Offset = "0x1B3DAB4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600026B")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000006")]
	public event Action itemsSourceSizeChanged
	{
		[Address(RVA = "0x1B3D76C", Offset = "0x1B3D76C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000266")]
		 add { } //Length: 156
		[Address(RVA = "0x1B3D808", Offset = "0x1B3D808", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000267")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x17000050")]
	protected BaseListView baseListView
	{
		[Address(RVA = "0x1B3DB64", Offset = "0x1B3DB64", Length = "0x7C")]
		[Token(Token = "0x600026C")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x1B3FBBC", Offset = "0x1B3FBBC", Length = "0x8")]
	[Token(Token = "0x600027F")]
	protected BaseListViewController() { }

	[Address(RVA = "0x1B3FBCC", Offset = "0x1B3FBCC", Length = "0xC0")]
	[CompilerGenerated]
	[Token(Token = "0x6000280")]
	internal static bool <AddItems>g__IsGenericList|19_0(Type t) { }

	[Address(RVA = "0x1B3D8A4", Offset = "0x1B3D8A4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000268")]
	public void add_itemsAdded(Action<IEnumerable`1<Int32>> value) { }

	[Address(RVA = "0x1B3DA04", Offset = "0x1B3DA04", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600026A")]
	public void add_itemsRemoved(Action<IEnumerable`1<Int32>> value) { }

	[Address(RVA = "0x1B3D76C", Offset = "0x1B3D76C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000266")]
	public void add_itemsSourceSizeChanged(Action value) { }

	[Address(RVA = "0x1B3E628", Offset = "0x1B3E628", Length = "0x618")]
	[Token(Token = "0x6000272")]
	public override void AddItems(int itemCount) { }

	[Address(RVA = "0x1B3EDA4", Offset = "0x1B3EDA4", Length = "0x100")]
	[Token(Token = "0x600027B")]
	private static Array AddToArray(Array source, int itemCount) { }

	[Address(RVA = "0x1B3FA10", Offset = "0x1B3FA10", Length = "0x1AC")]
	[Token(Token = "0x6000277")]
	public override void ClearItems() { }

	[Address(RVA = "0x1B3EC40", Offset = "0x1B3EC40", Length = "0x164")]
	[Token(Token = "0x600027E")]
	private void EnsureItemSourceCanBeResized() { }

	[Address(RVA = "0x1B3DB64", Offset = "0x1B3DB64", Length = "0x7C")]
	[Token(Token = "0x600026C")]
	protected BaseListView get_baseListView() { }

	[Address(RVA = "0x1B3E2F8", Offset = "0x1B3E2F8", Length = "0xEC")]
	[Token(Token = "0x6000270")]
	internal virtual void InvokeBindItem(ReusableCollectionItem reusableItem, int index) { }

	[Address(RVA = "0x1B3DBE0", Offset = "0x1B3DBE0", Length = "0xE4")]
	[Token(Token = "0x600026D")]
	internal virtual void InvokeMakeItem(ReusableCollectionItem reusableItem) { }

	[Address(RVA = "0x1B3EEDC", Offset = "0x1B3EEDC", Length = "0x170")]
	[Token(Token = "0x6000273")]
	public override void Move(int index, int newIndex) { }

	[Address(RVA = "0x1B3E620", Offset = "0x1B3E620", Length = "0x8")]
	[Token(Token = "0x6000271")]
	public override bool NeedsDragHandle(int index) { }

	[Address(RVA = "0x1B3DD88", Offset = "0x1B3DD88", Length = "0x44C")]
	[Token(Token = "0x600026E")]
	internal void PostInitRegistration(ReusableListViewItem listItem) { }

	[Address(RVA = "0x1B3EEA4", Offset = "0x1B3EEA4", Length = "0x1C")]
	[Token(Token = "0x6000279")]
	protected void RaiseItemsAdded(IEnumerable<Int32> indices) { }

	[Address(RVA = "0x1B3F680", Offset = "0x1B3F680", Length = "0x1C")]
	[Token(Token = "0x600027A")]
	protected void RaiseItemsRemoved(IEnumerable<Int32> indices) { }

	[Address(RVA = "0x1B3EEC0", Offset = "0x1B3EEC0", Length = "0x1C")]
	[Token(Token = "0x6000278")]
	protected void RaiseOnSizeChanged() { }

	[Address(RVA = "0x1B3D954", Offset = "0x1B3D954", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000269")]
	public void remove_itemsAdded(Action<IEnumerable`1<Int32>> value) { }

	[Address(RVA = "0x1B3DAB4", Offset = "0x1B3DAB4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600026B")]
	public void remove_itemsRemoved(Action<IEnumerable`1<Int32>> value) { }

	[Address(RVA = "0x1B3D808", Offset = "0x1B3D808", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000267")]
	public void remove_itemsSourceSizeChanged(Action value) { }

	[Address(RVA = "0x1B3F69C", Offset = "0x1B3F69C", Length = "0x1CC")]
	[Token(Token = "0x600027C")]
	private static Array RemoveFromArray(Array source, List<Int32> indicesToRemove) { }

	[Address(RVA = "0x1B3F2BC", Offset = "0x1B3F2BC", Length = "0x158")]
	[Token(Token = "0x6000274")]
	public override void RemoveItem(int index) { }

	[Address(RVA = "0x1B3F868", Offset = "0x1B3F868", Length = "0x1A8")]
	[Token(Token = "0x6000276")]
	internal override void RemoveItems(int itemCount) { }

	[Address(RVA = "0x1B3F414", Offset = "0x1B3F414", Length = "0x26C")]
	[Token(Token = "0x6000275")]
	public override void RemoveItems(List<Int32> indices) { }

	[Address(RVA = "0x1B3E1D4", Offset = "0x1B3E1D4", Length = "0x110")]
	[Token(Token = "0x600026F")]
	internal virtual void SetBindingContext(ReusableCollectionItem reusableItem, int index) { }

	[Address(RVA = "0x1B3F04C", Offset = "0x1B3F04C", Length = "0x240")]
	[Token(Token = "0x600027D")]
	private void Swap(int lhs, int rhs) { }

}

