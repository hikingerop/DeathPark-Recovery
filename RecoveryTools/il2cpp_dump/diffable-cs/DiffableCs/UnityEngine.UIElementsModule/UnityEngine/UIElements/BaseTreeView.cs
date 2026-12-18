namespace UnityEngine.UIElements;

[Token(Token = "0x2000081")]
public abstract class BaseTreeView : BaseVerticalCollectionView
{
	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000082")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x40002D7")]
		private readonly UxmlBoolAttributeDescription m_AutoExpand; //Field offset: 0xC8

		[Address(RVA = "0x1C1C0E8", Offset = "0x1C1C0E8", Length = "0xB4")]
		[Token(Token = "0x60004EE")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C1BFDC", Offset = "0x1C1BFDC", Length = "0x10C")]
		[Token(Token = "0x60004ED")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40002CA")]
	internal static readonly BindingId autoExpandProperty; //Field offset: 0x0
	[Token(Token = "0x40002CB")]
	internal static CustomStyleProperty<Single> s_TreeViewIndentProperty; //Field offset: 0x98
	[Token(Token = "0x40002CC")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static readonly int invalidId; //Field offset: 0xA0
	[Token(Token = "0x40002CD")]
	public static readonly string ussClassName; //Field offset: 0xA8
	[Token(Token = "0x40002CE")]
	public static readonly string itemUssClassName; //Field offset: 0xB0
	[Token(Token = "0x40002CF")]
	public static readonly string itemToggleUssClassName; //Field offset: 0xB8
	[Obsolete("Individual item indents are no longer used, see itemIndentUssClassName instead", False)]
	[Token(Token = "0x40002D0")]
	public static readonly string itemIndentsContainerUssClassName; //Field offset: 0xC0
	[Token(Token = "0x40002D1")]
	public static readonly string itemIndentUssClassName; //Field offset: 0xC8
	[Token(Token = "0x40002D2")]
	public static readonly string itemContentContainerUssClassName; //Field offset: 0xD0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x5A0")]
	[Token(Token = "0x40002D3")]
	private Action<TreeViewExpansionChangedArgs> itemExpandedChanged; //Field offset: 0x5A0
	[FieldOffset(Offset = "0x5A8")]
	[Token(Token = "0x40002D4")]
	private bool m_AutoExpand; //Field offset: 0x5A8
	[DontCreateProperty]
	[FieldOffset(Offset = "0x5B0")]
	[SerializeField]
	[Token(Token = "0x40002D5")]
	private List<Int32> m_ExpandedItemIds; //Field offset: 0x5B0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x5B8")]
	[Token(Token = "0x40002D6")]
	private Nullable<Single> <customIdent>k__BackingField; //Field offset: 0x5B8

	[CreateProperty]
	[Token(Token = "0x170000BD")]
	public bool autoExpand
	{
		[Address(RVA = "0x1C1A88C", Offset = "0x1C1A88C", Length = "0x8")]
		[Token(Token = "0x60004D6")]
		 get { } //Length: 8
		[Address(RVA = "0x1C1A894", Offset = "0x1C1A894", Length = "0x88")]
		[Token(Token = "0x60004D7")]
		 set { } //Length: 136
	}

	[Token(Token = "0x170000BF")]
	internal Nullable<Single> customIdent
	{
		[Address(RVA = "0x1C1A92C", Offset = "0x1C1A92C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004DA")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C1A934", Offset = "0x1C1A934", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004DB")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000BE")]
	internal List<Int32> expandedItemIds
	{
		[Address(RVA = "0x1C1A91C", Offset = "0x1C1A91C", Length = "0x8")]
		[Token(Token = "0x60004D8")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C1A924", Offset = "0x1C1A924", Length = "0x8")]
		[Token(Token = "0x60004D9")]
		internal set { } //Length: 8
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170000BB")]
	public internal IList itemsSource
	{
		[Address(RVA = "0x1C1A204", Offset = "0x1C1A204", Length = "0x24")]
		[Token(Token = "0x60004CE")]
		 get { } //Length: 36
		[Address(RVA = "0x1C1A2A4", Offset = "0x1C1A2A4", Length = "0x68")]
		[Token(Token = "0x60004CF")]
		internal set { } //Length: 104
	}

	[Token(Token = "0x170000BC")]
	public BaseTreeViewController viewController
	{
		[Address(RVA = "0x1C1A228", Offset = "0x1C1A228", Length = "0x7C")]
		[Token(Token = "0x60004D0")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x1C1BDA4", Offset = "0x1C1BDA4", Length = "0x230")]
	[Token(Token = "0x60004EB")]
	private static BaseTreeView() { }

	[Address(RVA = "0x1C1A944", Offset = "0x1C1A944", Length = "0x160")]
	[Token(Token = "0x60004DD")]
	public BaseTreeView(int itemHeight) { }

	[Address(RVA = "0x1C1A93C", Offset = "0x1C1A93C", Length = "0x8")]
	[Token(Token = "0x60004DC")]
	public BaseTreeView() { }

	[Address(RVA = "0x1C1BFD4", Offset = "0x1C1BFD4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004EC")]
	private int <SetSelectionInternalById>b__60_0(int id) { }

	[Address(RVA = "0x1C1BD2C", Offset = "0x1C1BD2C", Length = "0x3C")]
	[Token(Token = "0x60004E6")]
	public void CollapseItem(int id, bool collapseAllChildren = false, bool refresh = true) { }

	[Address(RVA = "0x1C1B34C", Offset = "0x1C1B34C", Length = "0x78")]
	[Token(Token = "0x60004E9")]
	private void CollapseItemByIndex(int index, bool collapseAll) { }

	[Address(RVA = "0x1C1A830", Offset = "0x1C1A830", Length = "0x5C")]
	[Token(Token = "0x60004D5")]
	internal virtual ICollectionDragAndDropController CreateDragAndDropController() { }

	[Address(RVA = "0x1C1A354", Offset = "0x1C1A354", Length = "0x48")]
	[Token(Token = "0x60004D1")]
	virtual void CreateVirtualizationController() { }

	[Address(RVA = "0x1C1BD68", Offset = "0x1C1BD68", Length = "0x3C")]
	[Token(Token = "0x60004E7")]
	public void ExpandItem(int id, bool expandAllChildren = false, bool refresh = true) { }

	[Address(RVA = "0x1C1B2D4", Offset = "0x1C1B2D4", Length = "0x78")]
	[Token(Token = "0x60004EA")]
	private void ExpandItemByIndex(int index, bool expandAll) { }

	[Address(RVA = "0x1C1A88C", Offset = "0x1C1A88C", Length = "0x8")]
	[Token(Token = "0x60004D6")]
	public bool get_autoExpand() { }

	[Address(RVA = "0x1C1A92C", Offset = "0x1C1A92C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004DA")]
	internal Nullable<Single> get_customIdent() { }

	[Address(RVA = "0x1C1A91C", Offset = "0x1C1A91C", Length = "0x8")]
	[Token(Token = "0x60004D8")]
	internal List<Int32> get_expandedItemIds() { }

	[Address(RVA = "0x1C1A204", Offset = "0x1C1A204", Length = "0x24")]
	[Token(Token = "0x60004CE")]
	public IList get_itemsSource() { }

	[Address(RVA = "0x1C1A228", Offset = "0x1C1A228", Length = "0x7C")]
	[Token(Token = "0x60004D0")]
	public BaseTreeViewController get_viewController() { }

	[Address(RVA = "0x1C1BB68", Offset = "0x1C1BB68", Length = "0x1A0")]
	[Token(Token = "0x60004E4")]
	private int GetItemIndex(int id, bool expand = false) { }

	[Address(RVA = "0x1C1AD8C", Offset = "0x1C1AD8C", Length = "0x50C")]
	[Token(Token = "0x60004E0")]
	virtual bool HandleItemNavigation(bool moveIn, bool altPressed) { }

	[Address(RVA = "0x1C1BD08", Offset = "0x1C1BD08", Length = "0x24")]
	[Token(Token = "0x60004E5")]
	public bool IsExpanded(int id) { }

	[Address(RVA = "0x1C1B2B0", Offset = "0x1C1B2B0", Length = "0x24")]
	[Token(Token = "0x60004E8")]
	private bool IsExpandedByIndex(int index) { }

	[Address(RVA = "0x1C1AB58", Offset = "0x1C1AB58", Length = "0x178")]
	[Token(Token = "0x60004DE")]
	private void OnCustomStyleResolved(CustomStyleResolvedEvent evt) { }

	[Address(RVA = "0x1C1A814", Offset = "0x1C1A814", Length = "0x1C")]
	[Token(Token = "0x60004D4")]
	private void OnItemExpandedChanged(TreeViewExpansionChangedArgs arg) { }

	[Address(RVA = "0x1C1A618", Offset = "0x1C1A618", Length = "0x4")]
	[Token(Token = "0x60004D3")]
	private void OnItemIndexChanged(int srcIndex, int dstIndex) { }

	[Address(RVA = "0x1C1AD00", Offset = "0x1C1AD00", Length = "0x44")]
	[Token(Token = "0x60004DF")]
	internal virtual void OnViewDataReady() { }

	[Address(RVA = "0x1C1A894", Offset = "0x1C1A894", Length = "0x88")]
	[Token(Token = "0x60004D7")]
	public void set_autoExpand(bool value) { }

	[Address(RVA = "0x1C1A934", Offset = "0x1C1A934", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004DB")]
	private void set_customIdent(Nullable<Single> value) { }

	[Address(RVA = "0x1C1A924", Offset = "0x1C1A924", Length = "0x8")]
	[Token(Token = "0x60004D9")]
	internal void set_expandedItemIds(List<Int32> value) { }

	[Address(RVA = "0x1C1A2A4", Offset = "0x1C1A2A4", Length = "0x68")]
	[Token(Token = "0x60004CF")]
	internal void set_itemsSource(IList value) { }

	[Address(RVA = "0x1C1B608", Offset = "0x1C1B608", Length = "0x8")]
	[Token(Token = "0x60004E2")]
	public void SetSelectionById(IEnumerable<Int32> ids) { }

	[Address(RVA = "0x1C1B3FC", Offset = "0x1C1B3FC", Length = "0x7C")]
	[Token(Token = "0x60004E1")]
	public void SetSelectionById(int id) { }

	[Address(RVA = "0x1C1B610", Offset = "0x1C1B610", Length = "0xEC")]
	[Token(Token = "0x60004E3")]
	internal void SetSelectionInternalById(IEnumerable<Int32> ids, bool sendNotification) { }

	[Address(RVA = "0x1C1A39C", Offset = "0x1C1A39C", Length = "0x1D4")]
	[Token(Token = "0x60004D2")]
	public virtual void SetViewController(CollectionViewController controller) { }

}

