namespace UnityEngine.UIElements;

[Token(Token = "0x2000087")]
public abstract class BaseVerticalCollectionView : BindableElement, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[Token(Token = "0x200008A")]
	private sealed class <>c
	{
		[Token(Token = "0x4000333")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000334")]
		public static Action <>9__179_1; //Field offset: 0x8

		[Address(RVA = "0x1C23490", Offset = "0x1C23490", Length = "0x5C")]
		[Token(Token = "0x600056A")]
		private static <>c() { }

		[Address(RVA = "0x1C234EC", Offset = "0x1C234EC", Length = "0x8")]
		[Token(Token = "0x600056B")]
		public <>c() { }

		[Address(RVA = "0x1C234F4", Offset = "0x1C234F4", Length = "0x4")]
		[Token(Token = "0x600056C")]
		internal void <.ctor>b__179_1() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200008B")]
	private sealed class <>c__DisplayClass182_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000335")]
		public int id; //Field offset: 0x10

		[Address(RVA = "0x1C1DE18", Offset = "0x1C1DE18", Length = "0x8")]
		[Token(Token = "0x600056D")]
		public <>c__DisplayClass182_0() { }

		[Address(RVA = "0x1C234F8", Offset = "0x1C234F8", Length = "0x20")]
		[Token(Token = "0x600056E")]
		internal bool <GetRootElementForId>b__0(ReusableCollectionItem t) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200008C")]
	private struct <>c__DisplayClass193_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000336")]
		public bool selectedIndicesChanged; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000337")]
		public BaseVerticalCollectionView <>4__this; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000338")]
		public int previousSelectionCount; //Field offset: 0x10

	}

	[CompilerGenerated]
	[Token(Token = "0x200008D")]
	private struct <>c__DisplayClass204_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000339")]
		public BaseVerticalCollectionView <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400033A")]
		public bool shiftKey; //Field offset: 0x8

	}

	[CompilerGenerated]
	[Token(Token = "0x200008E")]
	private sealed class <get_selectedItems>d__88 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400033B")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400033C")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400033D")]
		private int <>l__initialThreadId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400033E")]
		public BaseVerticalCollectionView <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400033F")]
		private Enumerator<Int32> <>s__1; //Field offset: 0x30
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000340")]
		private int <index>5__2; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000341")]
		private object <item>5__3; //Field offset: 0x50

		[Token(Token = "0x170000DB")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x1C23834", Offset = "0x1C23834", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000573")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170000DC")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1C23874", Offset = "0x1C23874", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000575")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1C1C7F8", Offset = "0x1C1C7F8", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x600056F")]
		public <get_selectedItems>d__88(int <>1__state) { }

		[Address(RVA = "0x1C237E4", Offset = "0x1C237E4", Length = "0x50")]
		[Token(Token = "0x6000572")]
		private void <>m__Finally1() { }

		[Address(RVA = "0x1C23544", Offset = "0x1C23544", Length = "0x2A0")]
		[Token(Token = "0x6000571")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1C2387C", Offset = "0x1C2387C", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x6000576")]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[Address(RVA = "0x1C23834", Offset = "0x1C23834", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000573")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1C23918", Offset = "0x1C23918", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000577")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x1C23874", Offset = "0x1C23874", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000575")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1C2383C", Offset = "0x1C2383C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000574")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1C23518", Offset = "0x1C23518", Length = "0x2C")]
		[DebuggerHidden]
		[Token(Token = "0x6000570")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000089")]
	private class Selection
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400032C")]
		private readonly HashSet<Int32> m_IndexLookup; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400032D")]
		private readonly HashSet<Int32> m_IdLookup; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400032E")]
		private int m_MinIndex; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400032F")]
		private int m_MaxIndex; //Field offset: 0x24
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000330")]
		private List<Int32> <selectedIds>k__BackingField; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000331")]
		public readonly List<Int32> indices; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000332")]
		public readonly Dictionary<Int32, Object> items; //Field offset: 0x38

		[Token(Token = "0x170000DA")]
		public int capacity
		{
			[Address(RVA = "0x1C22610", Offset = "0x1C22610", Length = "0x50")]
			[Token(Token = "0x600055B")]
			 get { } //Length: 80
			[Address(RVA = "0x1C22660", Offset = "0x1C22660", Length = "0xA4")]
			[Token(Token = "0x600055C")]
			 set { } //Length: 164
		}

		[Token(Token = "0x170000D7")]
		public int idCount
		{
			[Address(RVA = "0x1C1E7E4", Offset = "0x1C1E7E4", Length = "0x48")]
			[Token(Token = "0x6000558")]
			 get { } //Length: 72
		}

		[Token(Token = "0x170000D6")]
		public int indexCount
		{
			[Address(RVA = "0x1C1C628", Offset = "0x1C1C628", Length = "0x48")]
			[Token(Token = "0x6000557")]
			 get { } //Length: 72
		}

		[Token(Token = "0x170000D9")]
		public int maxIndex
		{
			[Address(RVA = "0x1C1FBD0", Offset = "0x1C1FBD0", Length = "0x2C")]
			[Token(Token = "0x600055A")]
			 get { } //Length: 44
		}

		[Token(Token = "0x170000D8")]
		public int minIndex
		{
			[Address(RVA = "0x1C1FBFC", Offset = "0x1C1FBFC", Length = "0x2C")]
			[Token(Token = "0x6000559")]
			 get { } //Length: 44
		}

		[Token(Token = "0x170000D5")]
		public List<Int32> selectedIds
		{
			[Address(RVA = "0x1C23370", Offset = "0x1C23370", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000555")]
			 get { } //Length: 8
			[Address(RVA = "0x1C23378", Offset = "0x1C23378", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000556")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x1C1DBE8", Offset = "0x1C1DBE8", Length = "0x12C")]
		[Token(Token = "0x6000569")]
		public Selection() { }

		[Address(RVA = "0x1C21924", Offset = "0x1C21924", Length = "0x94")]
		[Token(Token = "0x6000561")]
		public void AddId(int id) { }

		[Address(RVA = "0x1C1E898", Offset = "0x1C1E898", Length = "0xF0")]
		[Token(Token = "0x6000562")]
		public void AddIndex(int index, object obj) { }

		[Address(RVA = "0x1C22704", Offset = "0x1C22704", Length = "0x20")]
		[Token(Token = "0x6000568")]
		public void Clear() { }

		[Address(RVA = "0x1C233D0", Offset = "0x1C233D0", Length = "0xC0")]
		[Token(Token = "0x6000566")]
		public void ClearIds() { }

		[Address(RVA = "0x1C1E6D0", Offset = "0x1C1E6D0", Length = "0xC4")]
		[Token(Token = "0x6000567")]
		public void ClearIndices() { }

		[Address(RVA = "0x1C23380", Offset = "0x1C23380", Length = "0x50")]
		[Token(Token = "0x6000565")]
		public void ClearItems() { }

		[Address(RVA = "0x1C21084", Offset = "0x1C21084", Length = "0x6C")]
		[Token(Token = "0x6000560")]
		public bool ContainsId(int id) { }

		[Address(RVA = "0x1C1E82C", Offset = "0x1C1E82C", Length = "0x6C")]
		[Token(Token = "0x600055F")]
		public bool ContainsIndex(int index) { }

		[Address(RVA = "0x1C1C670", Offset = "0x1C1C670", Length = "0x80")]
		[Token(Token = "0x600055D")]
		public int FirstIndex() { }

		[Address(RVA = "0x1C1C704", Offset = "0x1C1C704", Length = "0x80")]
		[Token(Token = "0x600055E")]
		public object FirstObject() { }

		[Address(RVA = "0x1C22610", Offset = "0x1C22610", Length = "0x50")]
		[Token(Token = "0x600055B")]
		public int get_capacity() { }

		[Address(RVA = "0x1C1E7E4", Offset = "0x1C1E7E4", Length = "0x48")]
		[Token(Token = "0x6000558")]
		public int get_idCount() { }

		[Address(RVA = "0x1C1C628", Offset = "0x1C1C628", Length = "0x48")]
		[Token(Token = "0x6000557")]
		public int get_indexCount() { }

		[Address(RVA = "0x1C1FBD0", Offset = "0x1C1FBD0", Length = "0x2C")]
		[Token(Token = "0x600055A")]
		public int get_maxIndex() { }

		[Address(RVA = "0x1C1FBFC", Offset = "0x1C1FBFC", Length = "0x2C")]
		[Token(Token = "0x6000559")]
		public int get_minIndex() { }

		[Address(RVA = "0x1C23370", Offset = "0x1C23370", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000555")]
		public List<Int32> get_selectedIds() { }

		[Address(RVA = "0x1C221DC", Offset = "0x1C221DC", Length = "0x94")]
		[Token(Token = "0x6000564")]
		public void RemoveId(int id) { }

		[Address(RVA = "0x1C22660", Offset = "0x1C22660", Length = "0xA4")]
		[Token(Token = "0x600055C")]
		public void set_capacity(int value) { }

		[Address(RVA = "0x1C23378", Offset = "0x1C23378", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000556")]
		public void set_selectedIds(List<Int32> value) { }

		[Address(RVA = "0x1C220BC", Offset = "0x1C220BC", Length = "0x120")]
		[Token(Token = "0x6000563")]
		public bool TryRemove(int index) { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000088")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000325")]
		private readonly UxmlEnumAttributeDescription<CollectionVirtualizationMethod> m_VirtualizationMethod; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000326")]
		private readonly UxmlIntAttributeDescription m_FixedItemHeight; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000327")]
		private readonly UxmlBoolAttributeDescription m_ShowBorder; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000328")]
		private readonly UxmlEnumAttributeDescription<SelectionType> m_SelectionType; //Field offset: 0xA8
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000329")]
		private readonly UxmlEnumAttributeDescription<AlternatingRowBackground> m_ShowAlternatingRowBackgrounds; //Field offset: 0xB0
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x400032A")]
		private readonly UxmlBoolAttributeDescription m_Reorderable; //Field offset: 0xB8
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x400032B")]
		private readonly UxmlBoolAttributeDescription m_HorizontalScrollingEnabled; //Field offset: 0xC0

		[Address(RVA = "0x1C19DB4", Offset = "0x1C19DB4", Length = "0x408")]
		[Token(Token = "0x6000553")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C19744", Offset = "0x1C19744", Length = "0x2B4")]
		[Token(Token = "0x6000554")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40002E8")]
	internal static readonly BindingId itemsSourceProperty; //Field offset: 0x0
	[Token(Token = "0x40002E9")]
	internal static readonly BindingId selectionTypeProperty; //Field offset: 0x98
	[Token(Token = "0x40002EA")]
	internal static readonly BindingId selectedItemProperty; //Field offset: 0x130
	[Token(Token = "0x40002EB")]
	internal static readonly BindingId selectedItemsProperty; //Field offset: 0x1C8
	[Token(Token = "0x40002EC")]
	internal static readonly BindingId selectedIndexProperty; //Field offset: 0x260
	[Token(Token = "0x40002ED")]
	internal static readonly BindingId selectedIndicesProperty; //Field offset: 0x2F8
	[Token(Token = "0x40002EE")]
	internal static readonly BindingId showBorderProperty; //Field offset: 0x390
	[Token(Token = "0x40002EF")]
	internal static readonly BindingId reorderableProperty; //Field offset: 0x428
	[Token(Token = "0x40002F0")]
	internal static readonly BindingId horizontalScrollingEnabledProperty; //Field offset: 0x4C0
	[Token(Token = "0x40002F1")]
	internal static readonly BindingId showAlternatingRowBackgroundsProperty; //Field offset: 0x558
	[Token(Token = "0x40002F2")]
	internal static readonly BindingId virtualizationMethodProperty; //Field offset: 0x5F0
	[Token(Token = "0x40002F3")]
	internal static readonly BindingId fixedItemHeightProperty; //Field offset: 0x688
	[Token(Token = "0x40002F4")]
	private static readonly ProfilerMarker k_RefreshMarker; //Field offset: 0x720
	[Token(Token = "0x40002F5")]
	private static readonly ProfilerMarker k_RebuildMarker; //Field offset: 0x728
	[Token(Token = "0x4000301")]
	private static readonly List<ReusableCollectionItem> k_EmptyItems; //Field offset: 0x730
	[Token(Token = "0x4000305")]
	internal static readonly string k_InvalidTemplateError; //Field offset: 0x738
	[Token(Token = "0x4000313")]
	internal static CustomStyleProperty<Int32> s_ItemHeightProperty; //Field offset: 0x740
	[Token(Token = "0x4000317")]
	public static readonly string ussClassName; //Field offset: 0x748
	[Token(Token = "0x4000318")]
	public static readonly string borderUssClassName; //Field offset: 0x750
	[Token(Token = "0x4000319")]
	public static readonly string itemUssClassName; //Field offset: 0x758
	[Token(Token = "0x400031A")]
	public static readonly string dragHoverBarUssClassName; //Field offset: 0x760
	[Token(Token = "0x400031B")]
	public static readonly string dragHoverMarkerUssClassName; //Field offset: 0x768
	[Token(Token = "0x400031C")]
	public static readonly string itemDragHoverUssClassName; //Field offset: 0x770
	[Token(Token = "0x400031D")]
	public static readonly string itemSelectedVariantUssClassName; //Field offset: 0x778
	[Token(Token = "0x400031E")]
	public static readonly string itemAlternativeBackgroundUssClassName; //Field offset: 0x780
	[Token(Token = "0x400031F")]
	public static readonly string listScrollViewUssClassName; //Field offset: 0x788
	[Token(Token = "0x4000320")]
	internal static readonly string backgroundFillUssClassName; //Field offset: 0x790
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x40002F6")]
	private Action<IEnumerable`1<Object>> itemsChosen; //Field offset: 0x4B8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x40002F7")]
	private Action<IEnumerable`1<Object>> selectionChanged; //Field offset: 0x4C0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4C8")]
	[Token(Token = "0x40002F8")]
	private Action<IEnumerable`1<Int32>> selectedIndicesChanged; //Field offset: 0x4C8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4D0")]
	[Token(Token = "0x40002F9")]
	private Action<Int32, Int32> itemIndexChanged; //Field offset: 0x4D0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4D8")]
	[Token(Token = "0x40002FA")]
	private Action itemsSourceChanged; //Field offset: 0x4D8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4E0")]
	[Token(Token = "0x40002FB")]
	private Action m_SelectionNotChanged; //Field offset: 0x4E0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4E8")]
	[Token(Token = "0x40002FC")]
	private Func<CanStartDragArgs, Boolean> canStartDrag; //Field offset: 0x4E8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4F0")]
	[Token(Token = "0x40002FD")]
	private Func<SetupDragAndDropArgs, StartDragArgs> setupDragAndDrop; //Field offset: 0x4F0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4F8")]
	[Token(Token = "0x40002FE")]
	private Func<HandleDragAndDropArgs, DragVisualMode> dragAndDropUpdate; //Field offset: 0x4F8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x500")]
	[Token(Token = "0x40002FF")]
	private Func<HandleDragAndDropArgs, DragVisualMode> handleDrop; //Field offset: 0x500
	[FieldOffset(Offset = "0x508")]
	[Token(Token = "0x4000300")]
	private SelectionType m_SelectionType; //Field offset: 0x508
	[FieldOffset(Offset = "0x50C")]
	[Token(Token = "0x4000302")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool allowSingleClickChoice; //Field offset: 0x50C
	[FieldOffset(Offset = "0x50D")]
	[Token(Token = "0x4000303")]
	private bool m_HorizontalScrollingEnabled; //Field offset: 0x50D
	[DontCreateProperty]
	[FieldOffset(Offset = "0x510")]
	[SerializeField]
	[Token(Token = "0x4000304")]
	private AlternatingRowBackground m_ShowAlternatingRowBackgrounds; //Field offset: 0x510
	[FieldOffset(Offset = "0x514")]
	[Token(Token = "0x4000306")]
	internal float m_FixedItemHeight; //Field offset: 0x514
	[FieldOffset(Offset = "0x518")]
	[Token(Token = "0x4000307")]
	internal bool m_ItemHeightIsInline; //Field offset: 0x518
	[FieldOffset(Offset = "0x51C")]
	[Token(Token = "0x4000308")]
	private CollectionVirtualizationMethod m_VirtualizationMethod; //Field offset: 0x51C
	[FieldOffset(Offset = "0x520")]
	[Token(Token = "0x4000309")]
	private readonly ScrollView m_ScrollView; //Field offset: 0x520
	[FieldOffset(Offset = "0x528")]
	[Token(Token = "0x400030A")]
	private CollectionViewController m_ViewController; //Field offset: 0x528
	[FieldOffset(Offset = "0x530")]
	[Token(Token = "0x400030B")]
	private CollectionVirtualizationController m_VirtualizationController; //Field offset: 0x530
	[FieldOffset(Offset = "0x538")]
	[Token(Token = "0x400030C")]
	private KeyboardNavigationManipulator m_NavigationManipulator; //Field offset: 0x538
	[DontCreateProperty]
	[FieldOffset(Offset = "0x540")]
	[SerializeField]
	[Token(Token = "0x400030D")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal SerializedVirtualizationData serializedVirtualizationData; //Field offset: 0x540
	[DontCreateProperty]
	[FieldOffset(Offset = "0x548")]
	[SerializeField]
	[Token(Token = "0x400030E")]
	private List<Int32> m_SelectedIds; //Field offset: 0x548
	[FieldOffset(Offset = "0x550")]
	[Token(Token = "0x400030F")]
	private readonly Selection m_Selection; //Field offset: 0x550
	[FieldOffset(Offset = "0x558")]
	[Token(Token = "0x4000310")]
	private float m_LastHeight; //Field offset: 0x558
	[FieldOffset(Offset = "0x55C")]
	[Token(Token = "0x4000311")]
	private bool m_IsRangeSelectionDirectionUp; //Field offset: 0x55C
	[FieldOffset(Offset = "0x560")]
	[Token(Token = "0x4000312")]
	private ListViewDragger m_Dragger; //Field offset: 0x560
	[FieldOffset(Offset = "0x568")]
	[Token(Token = "0x4000314")]
	private readonly Action<Int32, Int32> m_ItemIndexChangedCallback; //Field offset: 0x568
	[FieldOffset(Offset = "0x570")]
	[Token(Token = "0x4000315")]
	private readonly Action m_ItemsSourceChangedCallback; //Field offset: 0x570
	[FieldOffset(Offset = "0x578")]
	[Token(Token = "0x4000316")]
	private IVisualElementScheduledItem m_RebuildScheduled; //Field offset: 0x578
	[FieldOffset(Offset = "0x580")]
	[Token(Token = "0x4000321")]
	internal int m_PreviousRefreshedCount; //Field offset: 0x580
	[FieldOffset(Offset = "0x584")]
	[Token(Token = "0x4000322")]
	private Vector3 m_TouchDownPosition; //Field offset: 0x584
	[FieldOffset(Offset = "0x590")]
	[Token(Token = "0x4000323")]
	private long m_LastPointerDownTimeStamp; //Field offset: 0x590
	[FieldOffset(Offset = "0x598")]
	[Token(Token = "0x4000324")]
	private int m_PointerDownCount; //Field offset: 0x598

	[Token(Token = "0x170000C8")]
	internal IEnumerable<ReusableCollectionItem> activeItems
	{
		[Address(RVA = "0x1C1C848", Offset = "0x1C1C848", Length = "0x78")]
		[Token(Token = "0x6000500")]
		internal get { } //Length: 120
	}

	[Token(Token = "0x170000C1")]
	public virtual VisualElement contentContainer
	{
		[Address(RVA = "0x1C1C4FC", Offset = "0x1C1C4FC", Length = "0x8")]
		[Token(Token = "0x60004F7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000CA")]
	internal ListViewDragger dragger
	{
		[Address(RVA = "0x1C1C8C8", Offset = "0x1C1C8C8", Length = "0x8")]
		[Token(Token = "0x6000502")]
		internal get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170000D2")]
	public float fixedItemHeight
	{
		[Address(RVA = "0x1C1D1FC", Offset = "0x1C1D1FC", Length = "0x8")]
		[Token(Token = "0x6000510")]
		 get { } //Length: 8
		[Address(RVA = "0x1C1D204", Offset = "0x1C1D204", Length = "0x134")]
		[Token(Token = "0x6000511")]
		 set { } //Length: 308
	}

	[CreateProperty]
	[Token(Token = "0x170000CF")]
	public bool horizontalScrollingEnabled
	{
		[Address(RVA = "0x1C1CFEC", Offset = "0x1C1CFEC", Length = "0x8")]
		[Token(Token = "0x600050A")]
		 get { } //Length: 8
		[Address(RVA = "0x1C1CFF4", Offset = "0x1C1CFF4", Length = "0xCC")]
		[Token(Token = "0x600050B")]
		 set { } //Length: 204
	}

	[Token(Token = "0x170000D4")]
	internal bool isRebuildScheduled
	{
		[Address(RVA = "0x1C1D340", Offset = "0x1C1D340", Length = "0xAC")]
		[Token(Token = "0x6000513")]
		internal get { } //Length: 172
	}

	[CreateProperty]
	[Token(Token = "0x170000C0")]
	public IList itemsSource
	{
		[Address(RVA = "0x1C1C47C", Offset = "0x1C1C47C", Length = "0x18")]
		[Token(Token = "0x60004F5")]
		 get { } //Length: 24
		[Address(RVA = "0x1C1C494", Offset = "0x1C1C494", Length = "0x68")]
		[Token(Token = "0x60004F6")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170000D3")]
	internal float lastHeight
	{
		[Address(RVA = "0x1C1D338", Offset = "0x1C1D338", Length = "0x8")]
		[Token(Token = "0x6000512")]
		internal get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170000CE")]
	public bool reorderable
	{
		[Address(RVA = "0x1C1CA68", Offset = "0x1C1CA68", Length = "0x184")]
		[Token(Token = "0x6000508")]
		 get { } //Length: 388
		[Address(RVA = "0x1C1CBEC", Offset = "0x1C1CBEC", Length = "0x224")]
		[Token(Token = "0x6000509")]
		 set { } //Length: 548
	}

	[Token(Token = "0x170000C9")]
	internal ScrollView scrollView
	{
		[Address(RVA = "0x1C1C8C0", Offset = "0x1C1C8C0", Length = "0x8")]
		[Token(Token = "0x6000501")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000C7")]
	public IEnumerable<Int32> selectedIds
	{
		[Address(RVA = "0x1C1B298", Offset = "0x1C1B298", Length = "0x18")]
		[Token(Token = "0x60004FF")]
		 get { } //Length: 24
	}

	[CreateProperty]
	[Token(Token = "0x170000C5")]
	public int selectedIndex
	{
		[Address(RVA = "0x1C1B3C4", Offset = "0x1C1B3C4", Length = "0x38")]
		[Token(Token = "0x60004FC")]
		 get { } //Length: 56
		[Address(RVA = "0x1C1C82C", Offset = "0x1C1C82C", Length = "0x4")]
		[Token(Token = "0x60004FD")]
		 set { } //Length: 4
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170000C6")]
	public IEnumerable<Int32> selectedIndices
	{
		[Address(RVA = "0x1C1C830", Offset = "0x1C1C830", Length = "0x18")]
		[Token(Token = "0x60004FE")]
		 get { } //Length: 24
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170000C3")]
	public object selectedItem
	{
		[Address(RVA = "0x1C1C6F0", Offset = "0x1C1C6F0", Length = "0x14")]
		[Token(Token = "0x60004FA")]
		 get { } //Length: 20
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170000C4")]
	public IEnumerable<Object> selectedItems
	{
		[Address(RVA = "0x1C1C784", Offset = "0x1C1C784", Length = "0x74")]
		[IteratorStateMachine(typeof(<get_selectedItems>d__88))]
		[Token(Token = "0x60004FB")]
		 get { } //Length: 116
	}

	[CreateProperty]
	[Token(Token = "0x170000C2")]
	public SelectionType selectionType
	{
		[Address(RVA = "0x1C1C504", Offset = "0x1C1C504", Length = "0x8")]
		[Token(Token = "0x60004F8")]
		 get { } //Length: 8
		[Address(RVA = "0x1C1C50C", Offset = "0x1C1C50C", Length = "0xD0")]
		[Token(Token = "0x60004F9")]
		 set { } //Length: 208
	}

	[CreateProperty]
	[Token(Token = "0x170000D0")]
	public AlternatingRowBackground showAlternatingRowBackgrounds
	{
		[Address(RVA = "0x1C1D0C0", Offset = "0x1C1D0C0", Length = "0x8")]
		[Token(Token = "0x600050C")]
		 get { } //Length: 8
		[Address(RVA = "0x1C1D0C8", Offset = "0x1C1D0C8", Length = "0x8C")]
		[Token(Token = "0x600050D")]
		 set { } //Length: 140
	}

	[CreateProperty]
	[Token(Token = "0x170000CD")]
	public bool showBorder
	{
		[Address(RVA = "0x1C1C918", Offset = "0x1C1C918", Length = "0x70")]
		[Token(Token = "0x6000506")]
		 get { } //Length: 112
		[Address(RVA = "0x1C1C988", Offset = "0x1C1C988", Length = "0xE0")]
		[Token(Token = "0x6000507")]
		 set { } //Length: 224
	}

	[Token(Token = "0x170000CC")]
	public CollectionViewController viewController
	{
		[Address(RVA = "0x1C1C900", Offset = "0x1C1C900", Length = "0x8")]
		[Token(Token = "0x6000504")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000CB")]
	internal CollectionVirtualizationController virtualizationController
	{
		[Address(RVA = "0x1C1ACD0", Offset = "0x1C1ACD0", Length = "0x30")]
		[Token(Token = "0x6000503")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 48
	}

	[CreateProperty]
	[Token(Token = "0x170000D1")]
	public CollectionVirtualizationMethod virtualizationMethod
	{
		[Address(RVA = "0x1C1D154", Offset = "0x1C1D154", Length = "0x8")]
		[Token(Token = "0x600050E")]
		 get { } //Length: 8
		[Address(RVA = "0x1C1D15C", Offset = "0x1C1D15C", Length = "0xA0")]
		[Token(Token = "0x600050F")]
		 set { } //Length: 160
	}

	[Address(RVA = "0x1C22CF4", Offset = "0x1C22CF4", Length = "0x670")]
	[Token(Token = "0x600054F")]
	private static BaseVerticalCollectionView() { }

	[Address(RVA = "0x1C1AAA4", Offset = "0x1C1AAA4", Length = "0xB4")]
	[Token(Token = "0x600051E")]
	public BaseVerticalCollectionView(IList itemsSource, float itemHeight = -1) { }

	[Address(RVA = "0x1C1D5AC", Offset = "0x1C1D5AC", Length = "0x63C")]
	[Token(Token = "0x600051D")]
	public BaseVerticalCollectionView() { }

	[Address(RVA = "0x1C23364", Offset = "0x1C23364", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000550")]
	private void <.ctor>b__179_0(float v) { }

	[Address(RVA = "0x1C1FAA0", Offset = "0x1C1FAA0", Length = "0x130")]
	[CompilerGenerated]
	[Token(Token = "0x6000552")]
	private void <Apply>g__HandleSelectionAndScroll|204_0(int index, ref <>c__DisplayClass204_0 unnamed_param_1) { }

	[Address(RVA = "0x1C1E794", Offset = "0x1C1E794", Length = "0x50")]
	[CompilerGenerated]
	[Token(Token = "0x6000551")]
	private void <RefreshSelection>g__NotifyIfChanged|193_0(ref <>c__DisplayClass193_0 unnamed_param_0) { }

	[Address(RVA = "0x1C2114C", Offset = "0x1C2114C", Length = "0x78")]
	[Token(Token = "0x600053B")]
	public void AddToSelection(int index) { }

	[Address(RVA = "0x1C215EC", Offset = "0x1C215EC", Length = "0x338")]
	[Token(Token = "0x600053C")]
	internal void AddToSelection(IList<Int32> indexes) { }

	[Address(RVA = "0x1C21A3C", Offset = "0x1C21A3C", Length = "0x360")]
	[Token(Token = "0x600053D")]
	private void AddToSelectionWithoutValidation(int index) { }

	[Address(RVA = "0x1C1F120", Offset = "0x1C1F120", Length = "0x528")]
	[Token(Token = "0x600052E")]
	private bool Apply(KeyboardNavigationOperation op, bool shiftKey, bool altKey) { }

	[Address(RVA = "0x1C1FC28", Offset = "0x1C1FC28", Length = "0x294")]
	[Token(Token = "0x600052F")]
	private void Apply(KeyboardNavigationOperation op, EventBase sourceEvent) { }

	[Address(RVA = "0x1C1C5DC", Offset = "0x1C1C5DC", Length = "0x4C")]
	[Token(Token = "0x6000546")]
	public void ClearSelection() { }

	[Address(RVA = "0x1C21328", Offset = "0x1C21328", Length = "0x2C4")]
	[Token(Token = "0x6000547")]
	private void ClearSelectionWithoutValidation() { }

	[Token(Token = "0x600051C")]
	internal abstract ICollectionDragAndDropController CreateDragAndDropController() { }

	[Address(RVA = "0x1C1D434", Offset = "0x1C1D434", Length = "0x5C")]
	[Token(Token = "0x600051A")]
	internal override ListViewDragger CreateDragger() { }

	[Token(Token = "0x6000518")]
	protected abstract CollectionViewController CreateViewController() { }

	[Address(RVA = "0xF030FC", Offset = "0xF030FC", Length = "0x11C")]
	[Token(Token = "0x6000516")]
	internal void CreateVirtualizationController() { }

	[Address(RVA = "0x1C1D3EC", Offset = "0x1C1D3EC", Length = "0x48")]
	[Token(Token = "0x6000514")]
	override void CreateVirtualizationController() { }

	[Address(RVA = "0x1C211C4", Offset = "0x1C211C4", Length = "0x164")]
	[Token(Token = "0x6000538")]
	internal void DoRangeSelection(int rangeSelectionFinalIndex) { }

	[Address(RVA = "0x1C20A54", Offset = "0x1C20A54", Length = "0x62C")]
	[Token(Token = "0x6000537")]
	private void DoSelect(Vector2 localPosition, int mouseButton, int clickCount, bool actionKey, bool shiftKey) { }

	[Address(RVA = "0x1C22A68", Offset = "0x1C22A68", Length = "0x4")]
	[EventInterest(EventInterestOptions::Inherit (0))]
	[Obsolete("ExecuteDefaultAction override has been removed because default event handling was migrated to HandleEventBubbleUp. Please use HandleEventBubbleUp.", False)]
	[Token(Token = "0x600054A")]
	protected virtual void ExecuteDefaultAction(EventBase evt) { }

	[Address(RVA = "0x1C1C848", Offset = "0x1C1C848", Length = "0x78")]
	[Token(Token = "0x6000500")]
	internal IEnumerable<ReusableCollectionItem> get_activeItems() { }

	[Address(RVA = "0x1C1C4FC", Offset = "0x1C1C4FC", Length = "0x8")]
	[Token(Token = "0x60004F7")]
	public virtual VisualElement get_contentContainer() { }

	[Address(RVA = "0x1C1C8C8", Offset = "0x1C1C8C8", Length = "0x8")]
	[Token(Token = "0x6000502")]
	internal ListViewDragger get_dragger() { }

	[Address(RVA = "0x1C1D1FC", Offset = "0x1C1D1FC", Length = "0x8")]
	[Token(Token = "0x6000510")]
	public float get_fixedItemHeight() { }

	[Address(RVA = "0x1C1CFEC", Offset = "0x1C1CFEC", Length = "0x8")]
	[Token(Token = "0x600050A")]
	public bool get_horizontalScrollingEnabled() { }

	[Address(RVA = "0x1C1D340", Offset = "0x1C1D340", Length = "0xAC")]
	[Token(Token = "0x6000513")]
	internal bool get_isRebuildScheduled() { }

	[Address(RVA = "0x1C1C47C", Offset = "0x1C1C47C", Length = "0x18")]
	[Token(Token = "0x60004F5")]
	public IList get_itemsSource() { }

	[Address(RVA = "0x1C1D338", Offset = "0x1C1D338", Length = "0x8")]
	[Token(Token = "0x6000512")]
	internal float get_lastHeight() { }

	[Address(RVA = "0x1C1CA68", Offset = "0x1C1CA68", Length = "0x184")]
	[Token(Token = "0x6000508")]
	public bool get_reorderable() { }

	[Address(RVA = "0x1C1C8C0", Offset = "0x1C1C8C0", Length = "0x8")]
	[Token(Token = "0x6000501")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal ScrollView get_scrollView() { }

	[Address(RVA = "0x1C1B298", Offset = "0x1C1B298", Length = "0x18")]
	[Token(Token = "0x60004FF")]
	public IEnumerable<Int32> get_selectedIds() { }

	[Address(RVA = "0x1C1B3C4", Offset = "0x1C1B3C4", Length = "0x38")]
	[Token(Token = "0x60004FC")]
	public int get_selectedIndex() { }

	[Address(RVA = "0x1C1C830", Offset = "0x1C1C830", Length = "0x18")]
	[Token(Token = "0x60004FE")]
	public IEnumerable<Int32> get_selectedIndices() { }

	[Address(RVA = "0x1C1C6F0", Offset = "0x1C1C6F0", Length = "0x14")]
	[Token(Token = "0x60004FA")]
	public object get_selectedItem() { }

	[Address(RVA = "0x1C1C784", Offset = "0x1C1C784", Length = "0x74")]
	[IteratorStateMachine(typeof(<get_selectedItems>d__88))]
	[Token(Token = "0x60004FB")]
	public IEnumerable<Object> get_selectedItems() { }

	[Address(RVA = "0x1C1C504", Offset = "0x1C1C504", Length = "0x8")]
	[Token(Token = "0x60004F8")]
	public SelectionType get_selectionType() { }

	[Address(RVA = "0x1C1D0C0", Offset = "0x1C1D0C0", Length = "0x8")]
	[Token(Token = "0x600050C")]
	public AlternatingRowBackground get_showAlternatingRowBackgrounds() { }

	[Address(RVA = "0x1C1C918", Offset = "0x1C1C918", Length = "0x70")]
	[Token(Token = "0x6000506")]
	public bool get_showBorder() { }

	[Address(RVA = "0x1C1C900", Offset = "0x1C1C900", Length = "0x8")]
	[Token(Token = "0x6000504")]
	public CollectionViewController get_viewController() { }

	[Address(RVA = "0x1C1ACD0", Offset = "0x1C1ACD0", Length = "0x30")]
	[Token(Token = "0x6000503")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal CollectionVirtualizationController get_virtualizationController() { }

	[Address(RVA = "0x1C1D154", Offset = "0x1C1D154", Length = "0x8")]
	[Token(Token = "0x600050E")]
	public CollectionVirtualizationMethod get_virtualizationMethod() { }

	[Address(RVA = "0x1C1A30C", Offset = "0x1C1A30C", Length = "0x48")]
	[Token(Token = "0x6000517")]
	internal CollectionViewController GetOrCreateViewController() { }

	[Address(RVA = "0x1C1C8D0", Offset = "0x1C1C8D0", Length = "0x30")]
	[Token(Token = "0x6000515")]
	internal CollectionVirtualizationController GetOrCreateVirtualizationController() { }

	[Address(RVA = "0x1C1DD14", Offset = "0x1C1DD14", Length = "0x104")]
	[Token(Token = "0x600051F")]
	public VisualElement GetRootElementForId(int id) { }

	[Address(RVA = "0x1C22724", Offset = "0x1C22724", Length = "0x344")]
	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(PointerUpEvent), typeof(FocusInEvent), typeof(FocusOutEvent), typeof(NavigationSubmitEvent)})]
	[Token(Token = "0x6000549")]
	protected virtual void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x1C1FEBC", Offset = "0x1C1FEBC", Length = "0x8")]
	[Token(Token = "0x6000530")]
	override bool HandleItemNavigation(bool moveIn, bool altKey) { }

	[Address(RVA = "0x1C1C1A4", Offset = "0x1C1C1A4", Length = "0x10")]
	[Token(Token = "0x60004F0")]
	internal bool HasCanStartDrag() { }

	[Address(RVA = "0x1C1DE20", Offset = "0x1C1DE20", Length = "0x28")]
	[Token(Token = "0x6000520")]
	internal override bool HasValidDataAndBindings() { }

	[Address(RVA = "0x1C1D490", Offset = "0x1C1D490", Length = "0x11C")]
	[Token(Token = "0x600051B")]
	internal void InitializeDragAndDropController(bool enableReordering) { }

	[Address(RVA = "0x1C22280", Offset = "0x1C22280", Length = "0x390")]
	[Token(Token = "0x6000544")]
	private bool MatchesExistingSelection(IEnumerable<Int32> indices) { }

	[Address(RVA = "0x1C219B8", Offset = "0x1C219B8", Length = "0x84")]
	[Token(Token = "0x6000545")]
	private void NotifyOfSelectionChange() { }

	[Address(RVA = "0x1C1EB24", Offset = "0x1C1EB24", Length = "0x344")]
	[Token(Token = "0x600052C")]
	private void OnAttachToPanel(AttachToPanelEvent evt) { }

	[Address(RVA = "0x1C22B6C", Offset = "0x1C22B6C", Length = "0x168")]
	[Token(Token = "0x600054C")]
	private void OnCustomStyleResolved(CustomStyleResolvedEvent e) { }

	[Address(RVA = "0x1C1EE68", Offset = "0x1C1EE68", Length = "0x2B8")]
	[Token(Token = "0x600052D")]
	private void OnDetachFromPanel(DetachFromPanelEvent evt) { }

	[Address(RVA = "0x1C1DE48", Offset = "0x1C1DE48", Length = "0x44")]
	[Token(Token = "0x6000521")]
	private void OnItemIndexChanged(int srcIndex, int dstIndex) { }

	[Address(RVA = "0x1C1DE8C", Offset = "0x1C1DE8C", Length = "0x78")]
	[Token(Token = "0x6000522")]
	private void OnItemsSourceChanged() { }

	[Address(RVA = "0x1C209DC", Offset = "0x1C209DC", Length = "0x74")]
	[Token(Token = "0x6000533")]
	private void OnPointerCancel(PointerCancelEvent evt) { }

	[Address(RVA = "0x1C209D8", Offset = "0x1C209D8", Length = "0x4")]
	[Token(Token = "0x6000532")]
	private void OnPointerDown(PointerDownEvent evt) { }

	[Address(RVA = "0x1C1FEC4", Offset = "0x1C1FEC4", Length = "0x88")]
	[Token(Token = "0x6000531")]
	private void OnPointerMove(PointerMoveEvent evt) { }

	[Address(RVA = "0x1C20A50", Offset = "0x1C20A50", Length = "0x4")]
	[Token(Token = "0x6000534")]
	private void OnPointerUp(PointerUpEvent evt) { }

	[Address(RVA = "0x1C1EAAC", Offset = "0x1C1EAAC", Length = "0x78")]
	[Token(Token = "0x600052A")]
	private void OnScroll(Vector2 offset) { }

	[Address(RVA = "0x1C22A6C", Offset = "0x1C22A6C", Length = "0x100")]
	[Token(Token = "0x600054B")]
	private void OnSizeChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C1AD44", Offset = "0x1C1AD44", Length = "0x48")]
	[Token(Token = "0x6000548")]
	internal virtual void OnViewDataReady() { }

	[Address(RVA = "0x1C1E988", Offset = "0x1C1E988", Length = "0x94")]
	[Token(Token = "0x6000527")]
	override void PostRefresh() { }

	[Address(RVA = "0x1C2052C", Offset = "0x1C2052C", Length = "0x4AC")]
	[Token(Token = "0x6000535")]
	private void ProcessPointerDown(IPointerEvent evt) { }

	[Address(RVA = "0x1C1FF4C", Offset = "0x1C1FF4C", Length = "0x5E0")]
	[Token(Token = "0x6000536")]
	private void ProcessPointerUp(IPointerEvent evt) { }

	[Address(RVA = "0x1C21080", Offset = "0x1C21080", Length = "0x4")]
	[Token(Token = "0x6000539")]
	private void ProcessSingleClick(int clickedIndex) { }

	[Address(RVA = "0x1C1C1B4", Offset = "0x1C1C1B4", Length = "0xF8")]
	[Token(Token = "0x60004F1")]
	internal bool RaiseCanStartDrag(ReusableCollectionItem item, IEnumerable<Int32> ids) { }

	[Address(RVA = "0x1C1C408", Offset = "0x1C1C408", Length = "0x74")]
	[Token(Token = "0x60004F4")]
	internal DragVisualMode RaiseDrop(Vector2 pointerPosition, DragAndDropArgs dragAndDropArgs) { }

	[Address(RVA = "0x1C1C394", Offset = "0x1C1C394", Length = "0x74")]
	[Token(Token = "0x60004F3")]
	internal DragVisualMode RaiseHandleDragAndDrop(Vector2 pointerPosition, DragAndDropArgs dragAndDropArgs) { }

	[Address(RVA = "0x1C1C2AC", Offset = "0x1C1C2AC", Length = "0xE8")]
	[Token(Token = "0x60004F2")]
	internal StartDragArgs RaiseSetupDragAndDrop(ReusableCollectionItem item, IEnumerable<Int32> ids, StartDragArgs args) { }

	[Address(RVA = "0x1C1CE10", Offset = "0x1C1CE10", Length = "0x1DC")]
	[Token(Token = "0x6000524")]
	public void Rebuild() { }

	[Address(RVA = "0x1C1A61C", Offset = "0x1C1A61C", Length = "0x1F8")]
	[Token(Token = "0x6000523")]
	public void RefreshItems() { }

	[Address(RVA = "0x1C1DF04", Offset = "0x1C1DF04", Length = "0x5E4")]
	[Token(Token = "0x6000526")]
	private void RefreshSelection() { }

	[Address(RVA = "0x1C210F0", Offset = "0x1C210F0", Length = "0x5C")]
	[Token(Token = "0x600053E")]
	public void RemoveFromSelection(int index) { }

	[Address(RVA = "0x1C21D9C", Offset = "0x1C21D9C", Length = "0x320")]
	[Token(Token = "0x600053F")]
	private void RemoveFromSelectionWithoutValidation(int index) { }

	[Address(RVA = "0x1C1EA1C", Offset = "0x1C1EA1C", Length = "0x90")]
	[Token(Token = "0x600052B")]
	private void Resize(Vector2 size) { }

	[Address(RVA = "0x1C1C908", Offset = "0x1C1C908", Length = "0x10")]
	[Token(Token = "0x6000505")]
	internal float ResolveItemHeight(float height = -1) { }

	[Address(RVA = "0x1C1E4E8", Offset = "0x1C1E4E8", Length = "0x1E8")]
	[Token(Token = "0x6000525")]
	internal void ScheduleRebuild() { }

	[Address(RVA = "0x1C1B594", Offset = "0x1C1B594", Length = "0x74")]
	[Token(Token = "0x6000528")]
	public void ScrollToItem(int index) { }

	[Address(RVA = "0x1C1B478", Offset = "0x1C1B478", Length = "0x94")]
	[Token(Token = "0x6000529")]
	public void ScrollToItemById(int id) { }

	[Address(RVA = "0x1C1F648", Offset = "0x1C1F648", Length = "0x458")]
	[Token(Token = "0x600053A")]
	internal void SelectAll() { }

	[Address(RVA = "0x1C1D204", Offset = "0x1C1D204", Length = "0x134")]
	[Token(Token = "0x6000511")]
	public void set_fixedItemHeight(float value) { }

	[Address(RVA = "0x1C1CFF4", Offset = "0x1C1CFF4", Length = "0xCC")]
	[Token(Token = "0x600050B")]
	public void set_horizontalScrollingEnabled(bool value) { }

	[Address(RVA = "0x1C1C494", Offset = "0x1C1C494", Length = "0x68")]
	[Token(Token = "0x60004F6")]
	public void set_itemsSource(IList value) { }

	[Address(RVA = "0x1C1CBEC", Offset = "0x1C1CBEC", Length = "0x224")]
	[Token(Token = "0x6000509")]
	public void set_reorderable(bool value) { }

	[Address(RVA = "0x1C1C82C", Offset = "0x1C1C82C", Length = "0x4")]
	[Token(Token = "0x60004FD")]
	public void set_selectedIndex(int value) { }

	[Address(RVA = "0x1C1C50C", Offset = "0x1C1C50C", Length = "0xD0")]
	[Token(Token = "0x60004F9")]
	public void set_selectionType(SelectionType value) { }

	[Address(RVA = "0x1C1D0C8", Offset = "0x1C1D0C8", Length = "0x8C")]
	[Token(Token = "0x600050D")]
	public void set_showAlternatingRowBackgrounds(AlternatingRowBackground value) { }

	[Address(RVA = "0x1C1C988", Offset = "0x1C1C988", Length = "0xE0")]
	[Token(Token = "0x6000507")]
	public void set_showBorder(bool value) { }

	[Address(RVA = "0x1C1D15C", Offset = "0x1C1D15C", Length = "0xA0")]
	[Token(Token = "0x600050F")]
	public void set_virtualizationMethod(CollectionVirtualizationMethod value) { }

	[Address(RVA = "0x1C1B50C", Offset = "0x1C1B50C", Length = "0x88")]
	[Token(Token = "0x6000540")]
	public void SetSelection(int index) { }

	[Address(RVA = "0x1C22270", Offset = "0x1C22270", Length = "0x8")]
	[Token(Token = "0x6000541")]
	public void SetSelection(IEnumerable<Int32> indices) { }

	[Address(RVA = "0x1C1B6FC", Offset = "0x1C1B6FC", Length = "0x46C")]
	[Token(Token = "0x6000543")]
	internal void SetSelectionInternal(IEnumerable<Int32> indices, bool sendNotification) { }

	[Address(RVA = "0x1C22278", Offset = "0x1C22278", Length = "0x8")]
	[Token(Token = "0x6000542")]
	public void SetSelectionWithoutNotify(IEnumerable<Int32> indices) { }

	[Address(RVA = "0x1C1A570", Offset = "0x1C1A570", Length = "0xA8")]
	[Token(Token = "0x6000519")]
	public override void SetViewController(CollectionViewController controller) { }

	[Address(RVA = "0x1C22CD8", Offset = "0x1C22CD8", Length = "0x1C")]
	[Token(Token = "0x600054E")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	[Address(RVA = "0x1C22CD4", Offset = "0x1C22CD4", Length = "0x4")]
	[Token(Token = "0x600054D")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

