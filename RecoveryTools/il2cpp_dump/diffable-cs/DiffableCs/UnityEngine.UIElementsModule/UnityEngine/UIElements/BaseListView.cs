namespace UnityEngine.UIElements;

[Token(Token = "0x2000076")]
public abstract class BaseListView : BaseVerticalCollectionView
{
	[CompilerGenerated]
	[Token(Token = "0x2000078")]
	private sealed class <>c__DisplayClass82_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000281")]
		public BaseListView <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000282")]
		public int itemsCountPreCallback; //Field offset: 0x18

		[Address(RVA = "0x1C1A1BC", Offset = "0x1C1A1BC", Length = "0x8")]
		[Token(Token = "0x6000461")]
		public <>c__DisplayClass82_0() { }

		[Address(RVA = "0x1C1A1C4", Offset = "0x1C1A1C4", Length = "0x20")]
		[Token(Token = "0x6000462")]
		internal void <OnAddClicked>b__0() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000077")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000279")]
		private readonly UxmlBoolAttributeDescription m_ShowFoldoutHeader; //Field offset: 0xC8
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x400027A")]
		private readonly UxmlStringAttributeDescription m_HeaderTitle; //Field offset: 0xD0
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x400027B")]
		private readonly UxmlBoolAttributeDescription m_ShowAddRemoveFooter; //Field offset: 0xD8
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x400027C")]
		private readonly UxmlBoolAttributeDescription m_AllowAdd; //Field offset: 0xE0
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x400027D")]
		private readonly UxmlBoolAttributeDescription m_AllowRemove; //Field offset: 0xE8
		[FieldOffset(Offset = "0xF0")]
		[Token(Token = "0x400027E")]
		private readonly UxmlEnumAttributeDescription<ListViewReorderMode> m_ReorderMode; //Field offset: 0xF0
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x400027F")]
		private readonly UxmlBoolAttributeDescription m_ShowBoundCollectionSize; //Field offset: 0xF8
		[FieldOffset(Offset = "0x100")]
		[Token(Token = "0x4000280")]
		private readonly UxmlEnumAttributeDescription<BindingSourceSelectionMode> m_BindingSourceSelectionMode; //Field offset: 0x100

		[Address(RVA = "0x1C199F8", Offset = "0x1C199F8", Length = "0x3BC")]
		[Token(Token = "0x6000460")]
		protected UxmlTraits() { }

		[Address(RVA = "0x1C1943C", Offset = "0x1C1943C", Length = "0x308")]
		[Token(Token = "0x600045F")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000233")]
	private static readonly string k_SizeFieldLabel; //Field offset: 0x0
	[Token(Token = "0x4000234")]
	internal static readonly BindingId showBoundCollectionSizeProperty; //Field offset: 0x8
	[Token(Token = "0x4000235")]
	internal static readonly BindingId showFoldoutHeaderProperty; //Field offset: 0xA0
	[Token(Token = "0x4000236")]
	internal static readonly BindingId headerTitleProperty; //Field offset: 0x138
	[Token(Token = "0x4000237")]
	internal static readonly BindingId makeHeaderProperty; //Field offset: 0x1D0
	[Token(Token = "0x4000238")]
	internal static readonly BindingId makeFooterProperty; //Field offset: 0x268
	[Token(Token = "0x4000239")]
	internal static readonly BindingId showAddRemoveFooterProperty; //Field offset: 0x300
	[Token(Token = "0x400023A")]
	internal static readonly BindingId bindingSourceSelectionModeProperty; //Field offset: 0x398
	[Token(Token = "0x400023B")]
	internal static readonly BindingId reorderModeProperty; //Field offset: 0x430
	[Token(Token = "0x400023C")]
	internal static readonly BindingId makeNoneElementProperty; //Field offset: 0x4C8
	[Token(Token = "0x400023D")]
	internal static readonly BindingId allowAddProperty; //Field offset: 0x560
	[Token(Token = "0x400023E")]
	internal static readonly BindingId overridingAddButtonBehaviorProperty; //Field offset: 0x5F8
	[Token(Token = "0x400023F")]
	internal static readonly BindingId onAddProperty; //Field offset: 0x690
	[Token(Token = "0x4000240")]
	internal static readonly BindingId allowRemoveProperty; //Field offset: 0x728
	[Token(Token = "0x4000241")]
	internal static readonly BindingId onRemoveProperty; //Field offset: 0x7C0
	[Token(Token = "0x4000264")]
	public static readonly string ussClassName; //Field offset: 0x858
	[Token(Token = "0x4000265")]
	public static readonly string itemUssClassName; //Field offset: 0x860
	[Token(Token = "0x4000266")]
	public static readonly string emptyLabelUssClassName; //Field offset: 0x868
	[Token(Token = "0x4000267")]
	public static readonly string overMaxMultiEditLimitClassName; //Field offset: 0x870
	[Token(Token = "0x4000268")]
	public static readonly string reorderableUssClassName; //Field offset: 0x878
	[Token(Token = "0x4000269")]
	public static readonly string reorderableItemUssClassName; //Field offset: 0x880
	[Token(Token = "0x400026A")]
	public static readonly string reorderableItemContainerUssClassName; //Field offset: 0x888
	[Token(Token = "0x400026B")]
	public static readonly string reorderableItemHandleUssClassName; //Field offset: 0x890
	[Token(Token = "0x400026C")]
	public static readonly string reorderableItemHandleBarUssClassName; //Field offset: 0x898
	[Token(Token = "0x400026D")]
	public static readonly string footerUssClassName; //Field offset: 0x8A0
	[Token(Token = "0x400026E")]
	public static readonly string foldoutHeaderUssClassName; //Field offset: 0x8A8
	[Token(Token = "0x400026F")]
	public static readonly string arraySizeFieldUssClassName; //Field offset: 0x8B0
	[Token(Token = "0x4000270")]
	public static readonly string arraySizeFieldWithHeaderUssClassName; //Field offset: 0x8B8
	[Token(Token = "0x4000271")]
	public static readonly string arraySizeFieldWithFooterUssClassName; //Field offset: 0x8C0
	[Token(Token = "0x4000272")]
	public static readonly string listViewWithHeaderUssClassName; //Field offset: 0x8C8
	[Token(Token = "0x4000273")]
	public static readonly string listViewWithFooterUssClassName; //Field offset: 0x8D0
	[Token(Token = "0x4000274")]
	public static readonly string scrollViewWithFooterUssClassName; //Field offset: 0x8D8
	[Token(Token = "0x4000275")]
	public static readonly string footerAddButtonName; //Field offset: 0x8E0
	[Token(Token = "0x4000276")]
	public static readonly string footerRemoveButtonName; //Field offset: 0x8E8
	[Token(Token = "0x4000278")]
	private static readonly string k_EmptyListStr; //Field offset: 0x8F0
	[FieldOffset(Offset = "0x59C")]
	[Token(Token = "0x4000242")]
	private bool m_ShowBoundCollectionSize; //Field offset: 0x59C
	[FieldOffset(Offset = "0x59D")]
	[Token(Token = "0x4000243")]
	private bool m_ShowFoldoutHeader; //Field offset: 0x59D
	[FieldOffset(Offset = "0x5A0")]
	[Token(Token = "0x4000244")]
	private string m_HeaderTitle; //Field offset: 0x5A0
	[FieldOffset(Offset = "0x5A8")]
	[Token(Token = "0x4000245")]
	private VisualElement drawnHeader; //Field offset: 0x5A8
	[FieldOffset(Offset = "0x5B0")]
	[Token(Token = "0x4000246")]
	private Func<VisualElement> m_MakeHeader; //Field offset: 0x5B0
	[FieldOffset(Offset = "0x5B8")]
	[Token(Token = "0x4000247")]
	private VisualElement drawnFooter; //Field offset: 0x5B8
	[FieldOffset(Offset = "0x5C0")]
	[Token(Token = "0x4000248")]
	private Func<VisualElement> m_MakeFooter; //Field offset: 0x5C0
	[FieldOffset(Offset = "0x5C8")]
	[Token(Token = "0x4000249")]
	private bool m_ShowAddRemoveFooter; //Field offset: 0x5C8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x5D0")]
	[Token(Token = "0x400024A")]
	private Action<IEnumerable`1<Int32>> itemsAdded; //Field offset: 0x5D0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x5D8")]
	[Token(Token = "0x400024B")]
	private Action<IEnumerable`1<Int32>> itemsRemoved; //Field offset: 0x5D8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x5E0")]
	[Token(Token = "0x400024C")]
	private Action itemsSourceSizeChanged; //Field offset: 0x5E0
	[FieldOffset(Offset = "0x5E8")]
	[Token(Token = "0x400024D")]
	private IVisualElementScheduledItem m_TrackedItem; //Field offset: 0x5E8
	[FieldOffset(Offset = "0x5F0")]
	[Token(Token = "0x400024E")]
	private Action m_TrackCount; //Field offset: 0x5F0
	[FieldOffset(Offset = "0x5F8")]
	[Token(Token = "0x400024F")]
	private Func<Boolean> m_WhileAutoAssign; //Field offset: 0x5F8
	[FieldOffset(Offset = "0x600")]
	[Token(Token = "0x4000250")]
	private BindingSourceSelectionMode m_BindingSourceSelectionMode; //Field offset: 0x600
	[FieldOffset(Offset = "0x608")]
	[Token(Token = "0x4000251")]
	private Label m_ListViewLabel; //Field offset: 0x608
	[FieldOffset(Offset = "0x610")]
	[Token(Token = "0x4000252")]
	private Foldout m_Foldout; //Field offset: 0x610
	[FieldOffset(Offset = "0x618")]
	[Token(Token = "0x4000253")]
	private TextField m_ArraySizeField; //Field offset: 0x618
	[FieldOffset(Offset = "0x620")]
	[Token(Token = "0x4000254")]
	private bool m_IsOverMultiEditLimit; //Field offset: 0x620
	[FieldOffset(Offset = "0x628")]
	[Token(Token = "0x4000255")]
	private VisualElement m_Footer; //Field offset: 0x628
	[FieldOffset(Offset = "0x630")]
	[Token(Token = "0x4000256")]
	private Button m_AddButton; //Field offset: 0x630
	[FieldOffset(Offset = "0x638")]
	[Token(Token = "0x4000257")]
	private Button m_RemoveButton; //Field offset: 0x638
	[FieldOffset(Offset = "0x640")]
	[Token(Token = "0x4000258")]
	private Action<IEnumerable`1<Int32>> m_ItemAddedCallback; //Field offset: 0x640
	[FieldOffset(Offset = "0x648")]
	[Token(Token = "0x4000259")]
	private Action<IEnumerable`1<Int32>> m_ItemRemovedCallback; //Field offset: 0x648
	[FieldOffset(Offset = "0x650")]
	[Token(Token = "0x400025A")]
	private Action m_ItemsSourceSizeChangedCallback; //Field offset: 0x650
	[FieldOffset(Offset = "0x658")]
	[Token(Token = "0x400025B")]
	private ListViewReorderMode m_ReorderMode; //Field offset: 0x658
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x660")]
	[Token(Token = "0x400025C")]
	private Action reorderModeChanged; //Field offset: 0x660
	[FieldOffset(Offset = "0x668")]
	[Token(Token = "0x400025D")]
	private VisualElement m_NoneElement; //Field offset: 0x668
	[FieldOffset(Offset = "0x670")]
	[Token(Token = "0x400025E")]
	private Func<VisualElement> m_MakeNoneElement; //Field offset: 0x670
	[FieldOffset(Offset = "0x678")]
	[Token(Token = "0x400025F")]
	private bool m_AllowAdd; //Field offset: 0x678
	[FieldOffset(Offset = "0x680")]
	[Token(Token = "0x4000260")]
	private Action<BaseListView, Button> m_OverridingAddButtonBehavior; //Field offset: 0x680
	[FieldOffset(Offset = "0x688")]
	[Token(Token = "0x4000261")]
	private Action<BaseListView> m_OnAdd; //Field offset: 0x688
	[FieldOffset(Offset = "0x690")]
	[Token(Token = "0x4000262")]
	private bool m_AllowRemove; //Field offset: 0x690
	[FieldOffset(Offset = "0x698")]
	[Token(Token = "0x4000263")]
	private Action<BaseListView> m_OnRemove; //Field offset: 0x698
	[FieldOffset(Offset = "0x6A0")]
	[Token(Token = "0x4000277")]
	private string m_MaxMultiEditStr; //Field offset: 0x6A0

	[Token(Token = "0x14000010")]
	internal event Action reorderModeChanged
	{
		[Address(RVA = "0x1B46320", Offset = "0x1B46320", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000446")]
		internal add { } //Length: 156
		[Address(RVA = "0x1B46474", Offset = "0x1B46474", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000447")]
		internal remove { } //Length: 156
	}

	[CreateProperty]
	[Token(Token = "0x1700009E")]
	public bool allowAdd
	{
		[Address(RVA = "0x1B4D1C8", Offset = "0x1B4D1C8", Length = "0x8")]
		[Token(Token = "0x600044C")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4D1D0", Offset = "0x1B4D1D0", Length = "0xA8")]
		[Token(Token = "0x600044D")]
		 set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x170000A1")]
	public bool allowRemove
	{
		[Address(RVA = "0x1B4D3B8", Offset = "0x1B4D3B8", Length = "0x8")]
		[Token(Token = "0x6000452")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4D3C0", Offset = "0x1B4D3C0", Length = "0x8C")]
		[Token(Token = "0x6000453")]
		 set { } //Length: 140
	}

	[Token(Token = "0x17000099")]
	internal bool autoAssignSource
	{
		[Address(RVA = "0x1B3E2E8", Offset = "0x1B3E2E8", Length = "0x10")]
		[Token(Token = "0x6000436")]
		internal get { } //Length: 16
	}

	[CreateProperty]
	[Token(Token = "0x17000098")]
	public BindingSourceSelectionMode bindingSourceSelectionMode
	{
		[Address(RVA = "0x1B4C1B4", Offset = "0x1B4C1B4", Length = "0x8")]
		[Token(Token = "0x6000434")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4C1BC", Offset = "0x1B4C1BC", Length = "0x120")]
		[Token(Token = "0x6000435")]
		 set { } //Length: 288
	}

	[Token(Token = "0x1700009A")]
	internal VisualElement footer
	{
		[Address(RVA = "0x1B4CE00", Offset = "0x1B4CE00", Length = "0x8")]
		[Token(Token = "0x600043F")]
		internal get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x17000091")]
	public string headerTitle
	{
		[Address(RVA = "0x1B4B9E0", Offset = "0x1B4B9E0", Length = "0x8")]
		[Token(Token = "0x6000428")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4B9E8", Offset = "0x1B4B9E8", Length = "0xA8")]
		[Token(Token = "0x6000429")]
		 set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x17000093")]
	public Func<VisualElement> makeFooter
	{
		[Address(RVA = "0x1B4BC6C", Offset = "0x1B4BC6C", Length = "0x8")]
		[Token(Token = "0x600042C")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4BC74", Offset = "0x1B4BC74", Length = "0x1A8")]
		[Token(Token = "0x600042D")]
		 set { } //Length: 424
	}

	[CreateProperty]
	[Token(Token = "0x17000092")]
	public Func<VisualElement> makeHeader
	{
		[Address(RVA = "0x1B4BA90", Offset = "0x1B4BA90", Length = "0x8")]
		[Token(Token = "0x600042A")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4BA98", Offset = "0x1B4BA98", Length = "0x1D4")]
		[Token(Token = "0x600042B")]
		 set { } //Length: 468
	}

	[CreateProperty]
	[Token(Token = "0x1700009D")]
	public Func<VisualElement> makeNoneElement
	{
		[Address(RVA = "0x1B4D114", Offset = "0x1B4D114", Length = "0x8")]
		[Token(Token = "0x600044A")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4D11C", Offset = "0x1B4D11C", Length = "0xAC")]
		[Token(Token = "0x600044B")]
		 set { } //Length: 172
	}

	[CreateProperty]
	[Token(Token = "0x170000A0")]
	public Action<BaseListView> onAdd
	{
		[Address(RVA = "0x1B4D318", Offset = "0x1B4D318", Length = "0x8")]
		[Token(Token = "0x6000450")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4D320", Offset = "0x1B4D320", Length = "0x98")]
		[Token(Token = "0x6000451")]
		 set { } //Length: 152
	}

	[CreateProperty]
	[Token(Token = "0x170000A2")]
	public Action<BaseListView> onRemove
	{
		[Address(RVA = "0x1B4D44C", Offset = "0x1B4D44C", Length = "0x8")]
		[Token(Token = "0x6000454")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4D454", Offset = "0x1B4D454", Length = "0x98")]
		[Token(Token = "0x6000455")]
		 set { } //Length: 152
	}

	[CreateProperty]
	[Token(Token = "0x1700009F")]
	public Action<BaseListView, Button> overridingAddButtonBehavior
	{
		[Address(RVA = "0x1B4D278", Offset = "0x1B4D278", Length = "0x8")]
		[Token(Token = "0x600044E")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4D280", Offset = "0x1B4D280", Length = "0x98")]
		[Token(Token = "0x600044F")]
		 set { } //Length: 152
	}

	[CreateProperty]
	[Token(Token = "0x1700009C")]
	public ListViewReorderMode reorderMode
	{
		[Address(RVA = "0x1B4D048", Offset = "0x1B4D048", Length = "0x8")]
		[Token(Token = "0x6000448")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4D050", Offset = "0x1B4D050", Length = "0xC4")]
		[Token(Token = "0x6000449")]
		 set { } //Length: 196
	}

	[CreateProperty]
	[Token(Token = "0x17000094")]
	public bool showAddRemoveFooter
	{
		[Address(RVA = "0x1B4B59C", Offset = "0x1B4B59C", Length = "0x10")]
		[Token(Token = "0x600042E")]
		 get { } //Length: 16
		[Address(RVA = "0x1B4BE1C", Offset = "0x1B4BE1C", Length = "0xF0")]
		[Token(Token = "0x600042F")]
		 set { } //Length: 240
	}

	[CreateProperty]
	[Token(Token = "0x1700008F")]
	public bool showBoundCollectionSize
	{
		[Address(RVA = "0x1B4AB14", Offset = "0x1B4AB14", Length = "0x8")]
		[Token(Token = "0x6000421")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4AB1C", Offset = "0x1B4AB1C", Length = "0x8C")]
		[Token(Token = "0x6000422")]
		 set { } //Length: 140
	}

	[CreateProperty]
	[Token(Token = "0x17000090")]
	public bool showFoldoutHeader
	{
		[Address(RVA = "0x1B4AEB4", Offset = "0x1B4AEB4", Length = "0x8")]
		[Token(Token = "0x6000423")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4AEBC", Offset = "0x1B4AEBC", Length = "0x278")]
		[Token(Token = "0x6000424")]
		 set { } //Length: 632
	}

	[Token(Token = "0x17000096")]
	private Action trackCount
	{
		[Address(RVA = "0x1B4C0B4", Offset = "0x1B4C0B4", Length = "0x80")]
		[Token(Token = "0x6000432")]
		private get { } //Length: 128
	}

	[Token(Token = "0x17000095")]
	private IVisualElementScheduledItem trackItemCount
	{
		[Address(RVA = "0x1B4BF5C", Offset = "0x1B4BF5C", Length = "0x158")]
		[Token(Token = "0x6000431")]
		private get { } //Length: 344
	}

	[Token(Token = "0x17000097")]
	private Func<Boolean> untilManualBindingSourceSelectionMode
	{
		[Address(RVA = "0x1B4C134", Offset = "0x1B4C134", Length = "0x80")]
		[Token(Token = "0x6000433")]
		private get { } //Length: 128
	}

	[Token(Token = "0x1700009B")]
	public BaseListViewController viewController
	{
		[Address(RVA = "0x1B4C618", Offset = "0x1B4C618", Length = "0x7C")]
		[Token(Token = "0x6000440")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x1B4DD08", Offset = "0x1B4DD08", Length = "0x798")]
	[Token(Token = "0x600045C")]
	private static BaseListView() { }

	[Address(RVA = "0x1B4D5E8", Offset = "0x1B4D5E8", Length = "0xF0")]
	[Token(Token = "0x6000459")]
	public BaseListView(IList itemsSource, float itemHeight = -1) { }

	[Address(RVA = "0x1B4D5DC", Offset = "0x1B4D5DC", Length = "0xC")]
	[Token(Token = "0x6000458")]
	public BaseListView() { }

	[Address(RVA = "0x1B4E4A0", Offset = "0x1B4E4A0", Length = "0x1EC")]
	[CompilerGenerated]
	[Token(Token = "0x600045D")]
	private void <get_trackCount>b__65_0() { }

	[Address(RVA = "0x1B4E68C", Offset = "0x1B4E68C", Length = "0xF8")]
	[CompilerGenerated]
	[Token(Token = "0x600045E")]
	private bool <get_untilManualBindingSourceSelectionMode>b__68_0() { }

	[Address(RVA = "0x1B46320", Offset = "0x1B46320", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000446")]
	internal void add_reorderModeChanged(Action value) { }

	[Address(RVA = "0x1B4B134", Offset = "0x1B4B134", Length = "0x13C")]
	[Token(Token = "0x6000425")]
	private void AddFoldout() { }

	[Address(RVA = "0x1B4C2DC", Offset = "0x1B4C2DC", Length = "0x98")]
	[Token(Token = "0x6000437")]
	private void AddItems(int itemCount) { }

	[Address(RVA = "0x1B4D580", Offset = "0x1B4D580", Length = "0x5C")]
	[Token(Token = "0x6000457")]
	internal virtual ICollectionDragAndDropController CreateDragAndDropController() { }

	[Address(RVA = "0x1B4D4EC", Offset = "0x1B4D4EC", Length = "0x94")]
	[Token(Token = "0x6000456")]
	internal virtual ListViewDragger CreateDragger() { }

	[Address(RVA = "0x1B4CE08", Offset = "0x1B4CE08", Length = "0x48")]
	[Token(Token = "0x6000441")]
	virtual void CreateVirtualizationController() { }

	[Address(RVA = "0x1B4B5AC", Offset = "0x1B4B5AC", Length = "0x344")]
	[Token(Token = "0x6000430")]
	private void EnableFooter(bool enabled) { }

	[Address(RVA = "0x1B4D1C8", Offset = "0x1B4D1C8", Length = "0x8")]
	[Token(Token = "0x600044C")]
	public bool get_allowAdd() { }

	[Address(RVA = "0x1B4D3B8", Offset = "0x1B4D3B8", Length = "0x8")]
	[Token(Token = "0x6000452")]
	public bool get_allowRemove() { }

	[Address(RVA = "0x1B3E2E8", Offset = "0x1B3E2E8", Length = "0x10")]
	[Token(Token = "0x6000436")]
	internal bool get_autoAssignSource() { }

	[Address(RVA = "0x1B4C1B4", Offset = "0x1B4C1B4", Length = "0x8")]
	[Token(Token = "0x6000434")]
	public BindingSourceSelectionMode get_bindingSourceSelectionMode() { }

	[Address(RVA = "0x1B4CE00", Offset = "0x1B4CE00", Length = "0x8")]
	[Token(Token = "0x600043F")]
	internal VisualElement get_footer() { }

	[Address(RVA = "0x1B4B9E0", Offset = "0x1B4B9E0", Length = "0x8")]
	[Token(Token = "0x6000428")]
	public string get_headerTitle() { }

	[Address(RVA = "0x1B4BC6C", Offset = "0x1B4BC6C", Length = "0x8")]
	[Token(Token = "0x600042C")]
	public Func<VisualElement> get_makeFooter() { }

	[Address(RVA = "0x1B4BA90", Offset = "0x1B4BA90", Length = "0x8")]
	[Token(Token = "0x600042A")]
	public Func<VisualElement> get_makeHeader() { }

	[Address(RVA = "0x1B4D114", Offset = "0x1B4D114", Length = "0x8")]
	[Token(Token = "0x600044A")]
	public Func<VisualElement> get_makeNoneElement() { }

	[Address(RVA = "0x1B4D318", Offset = "0x1B4D318", Length = "0x8")]
	[Token(Token = "0x6000450")]
	public Action<BaseListView> get_onAdd() { }

	[Address(RVA = "0x1B4D44C", Offset = "0x1B4D44C", Length = "0x8")]
	[Token(Token = "0x6000454")]
	public Action<BaseListView> get_onRemove() { }

	[Address(RVA = "0x1B4D278", Offset = "0x1B4D278", Length = "0x8")]
	[Token(Token = "0x600044E")]
	public Action<BaseListView, Button> get_overridingAddButtonBehavior() { }

	[Address(RVA = "0x1B4D048", Offset = "0x1B4D048", Length = "0x8")]
	[Token(Token = "0x6000448")]
	public ListViewReorderMode get_reorderMode() { }

	[Address(RVA = "0x1B4B59C", Offset = "0x1B4B59C", Length = "0x10")]
	[Token(Token = "0x600042E")]
	public bool get_showAddRemoveFooter() { }

	[Address(RVA = "0x1B4AB14", Offset = "0x1B4AB14", Length = "0x8")]
	[Token(Token = "0x6000421")]
	public bool get_showBoundCollectionSize() { }

	[Address(RVA = "0x1B4AEB4", Offset = "0x1B4AEB4", Length = "0x8")]
	[Token(Token = "0x6000423")]
	public bool get_showFoldoutHeader() { }

	[Address(RVA = "0x1B4C0B4", Offset = "0x1B4C0B4", Length = "0x80")]
	[Token(Token = "0x6000432")]
	private Action get_trackCount() { }

	[Address(RVA = "0x1B4BF5C", Offset = "0x1B4BF5C", Length = "0x158")]
	[Token(Token = "0x6000431")]
	private IVisualElementScheduledItem get_trackItemCount() { }

	[Address(RVA = "0x1B4C134", Offset = "0x1B4C134", Length = "0x80")]
	[Token(Token = "0x6000433")]
	private Func<Boolean> get_untilManualBindingSourceSelectionMode() { }

	[Address(RVA = "0x1B4C618", Offset = "0x1B4C618", Length = "0x7C")]
	[Token(Token = "0x6000440")]
	public BaseListViewController get_viewController() { }

	[Address(RVA = "0x1B4D704", Offset = "0x1B4D704", Length = "0x604")]
	[Token(Token = "0x600045B")]
	virtual bool HandleItemNavigation(bool moveIn, bool altPressed) { }

	[Address(RVA = "0x1B4C694", Offset = "0x1B4C694", Length = "0x320")]
	[Token(Token = "0x600043C")]
	private void OnAddClicked() { }

	[Address(RVA = "0x1B4C9B4", Offset = "0x1B4C9B4", Length = "0x17C")]
	[Token(Token = "0x600043D")]
	private void OnAfterAddClicked(int itemsCountPreCallback) { }

	[Address(RVA = "0x1B4C374", Offset = "0x1B4C374", Length = "0x2A4")]
	[Token(Token = "0x6000438")]
	private void OnArraySizeFieldChanged(ChangeEvent<String> evt) { }

	[Address(RVA = "0x1B4D010", Offset = "0x1B4D010", Length = "0x1C")]
	[Token(Token = "0x6000443")]
	private void OnItemAdded(IEnumerable<Int32> indices) { }

	[Address(RVA = "0x1B4D02C", Offset = "0x1B4D02C", Length = "0x1C")]
	[Token(Token = "0x6000444")]
	private void OnItemsRemoved(IEnumerable<Int32> indices) { }

	[Address(RVA = "0x1B4CB30", Offset = "0x1B4CB30", Length = "0x8C")]
	[Token(Token = "0x6000445")]
	private void OnItemsSourceSizeChanged() { }

	[Address(RVA = "0x1B4CBBC", Offset = "0x1B4CBBC", Length = "0x244")]
	[Token(Token = "0x600043E")]
	private void OnRemoveClicked() { }

	[Address(RVA = "0x1B4D6D8", Offset = "0x1B4D6D8", Length = "0x2C")]
	[Token(Token = "0x600045A")]
	virtual void PostRefresh() { }

	[Address(RVA = "0x1B46474", Offset = "0x1B46474", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000447")]
	internal void remove_reorderModeChanged(Action value) { }

	[Address(RVA = "0x1B4B270", Offset = "0x1B4B270", Length = "0x48")]
	[Token(Token = "0x6000426")]
	private void RemoveFoldout() { }

	[Address(RVA = "0x1B4D1D0", Offset = "0x1B4D1D0", Length = "0xA8")]
	[Token(Token = "0x600044D")]
	public void set_allowAdd(bool value) { }

	[Address(RVA = "0x1B4D3C0", Offset = "0x1B4D3C0", Length = "0x8C")]
	[Token(Token = "0x6000453")]
	public void set_allowRemove(bool value) { }

	[Address(RVA = "0x1B4C1BC", Offset = "0x1B4C1BC", Length = "0x120")]
	[Token(Token = "0x6000435")]
	public void set_bindingSourceSelectionMode(BindingSourceSelectionMode value) { }

	[Address(RVA = "0x1B4B9E8", Offset = "0x1B4B9E8", Length = "0xA8")]
	[Token(Token = "0x6000429")]
	public void set_headerTitle(string value) { }

	[Address(RVA = "0x1B4BC74", Offset = "0x1B4BC74", Length = "0x1A8")]
	[Token(Token = "0x600042D")]
	public void set_makeFooter(Func<VisualElement> value) { }

	[Address(RVA = "0x1B4BA98", Offset = "0x1B4BA98", Length = "0x1D4")]
	[Token(Token = "0x600042B")]
	public void set_makeHeader(Func<VisualElement> value) { }

	[Address(RVA = "0x1B4D11C", Offset = "0x1B4D11C", Length = "0xAC")]
	[Token(Token = "0x600044B")]
	public void set_makeNoneElement(Func<VisualElement> value) { }

	[Address(RVA = "0x1B4D320", Offset = "0x1B4D320", Length = "0x98")]
	[Token(Token = "0x6000451")]
	public void set_onAdd(Action<BaseListView> value) { }

	[Address(RVA = "0x1B4D454", Offset = "0x1B4D454", Length = "0x98")]
	[Token(Token = "0x6000455")]
	public void set_onRemove(Action<BaseListView> value) { }

	[Address(RVA = "0x1B4D280", Offset = "0x1B4D280", Length = "0x98")]
	[Token(Token = "0x600044F")]
	public void set_overridingAddButtonBehavior(Action<BaseListView, Button> value) { }

	[Address(RVA = "0x1B4D050", Offset = "0x1B4D050", Length = "0xC4")]
	[Token(Token = "0x6000449")]
	public void set_reorderMode(ListViewReorderMode value) { }

	[Address(RVA = "0x1B4BE1C", Offset = "0x1B4BE1C", Length = "0xF0")]
	[Token(Token = "0x600042F")]
	public void set_showAddRemoveFooter(bool value) { }

	[Address(RVA = "0x1B4AB1C", Offset = "0x1B4AB1C", Length = "0x8C")]
	[Token(Token = "0x6000422")]
	public void set_showBoundCollectionSize(bool value) { }

	[Address(RVA = "0x1B4AEBC", Offset = "0x1B4AEBC", Length = "0x278")]
	[Token(Token = "0x6000424")]
	public void set_showFoldoutHeader(bool value) { }

	[Address(RVA = "0x1B4ABA8", Offset = "0x1B4ABA8", Length = "0x30C")]
	[Token(Token = "0x6000427")]
	internal void SetupArraySizeField() { }

	[Address(RVA = "0x1B4CE50", Offset = "0x1B4CE50", Length = "0x1C0")]
	[Token(Token = "0x6000442")]
	public virtual void SetViewController(CollectionViewController controller) { }

	[Address(RVA = "0x1B4B8F0", Offset = "0x1B4B8F0", Length = "0xF0")]
	[Token(Token = "0x600043A")]
	internal void UpdateArraySizeField() { }

	[Address(RVA = "0x1B4B2B8", Offset = "0x1B4B2B8", Length = "0x2E4")]
	[Token(Token = "0x600043B")]
	internal void UpdateListViewLabel() { }

	[Address(RVA = "0x1B4BF0C", Offset = "0x1B4BF0C", Length = "0x50")]
	[Token(Token = "0x6000439")]
	private void UpdateRemoveButton() { }

}

