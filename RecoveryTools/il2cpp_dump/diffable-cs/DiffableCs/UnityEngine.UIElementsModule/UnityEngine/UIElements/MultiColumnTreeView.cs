namespace UnityEngine.UIElements;

[Token(Token = "0x2000119")]
public class MultiColumnTreeView : BaseTreeView
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200011A")]
	internal class UxmlFactory : UxmlFactory<MultiColumnTreeView, UxmlTraits>
	{

		[Address(RVA = "0x1C4D828", Offset = "0x1C4D828", Length = "0x48")]
		[Token(Token = "0x60008F8")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200011B")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x400059E")]
		private readonly UxmlEnumAttributeDescription<ColumnSortingMode> m_SortingMode; //Field offset: 0xD0
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x400059F")]
		private readonly UxmlObjectAttributeDescription<Columns> m_Columns; //Field offset: 0xD8
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x40005A0")]
		private readonly UxmlObjectAttributeDescription<SortColumnDescriptions> m_SortColumnDescriptions; //Field offset: 0xE0

		[Address(RVA = "0x1C4DA94", Offset = "0x1C4DA94", Length = "0x184")]
		[Token(Token = "0x60008FA")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C4D870", Offset = "0x1C4D870", Length = "0x224")]
		[Token(Token = "0x60008F9")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000595")]
	private static readonly BindingId columnsProperty; //Field offset: 0x0
	[Token(Token = "0x4000596")]
	private static readonly BindingId sortColumnDescriptionsProperty; //Field offset: 0x98
	[Token(Token = "0x4000597")]
	private static readonly BindingId sortingModeProperty; //Field offset: 0x130
	[FieldOffset(Offset = "0x5C0")]
	[Token(Token = "0x4000598")]
	private Columns m_Columns; //Field offset: 0x5C0
	[FieldOffset(Offset = "0x5C8")]
	[Token(Token = "0x4000599")]
	private ColumnSortingMode m_SortingMode; //Field offset: 0x5C8
	[FieldOffset(Offset = "0x5D0")]
	[Token(Token = "0x400059A")]
	private SortColumnDescriptions m_SortColumnDescriptions; //Field offset: 0x5D0
	[FieldOffset(Offset = "0x5D8")]
	[Token(Token = "0x400059B")]
	private List<SortColumnDescription> m_SortedColumns; //Field offset: 0x5D8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x5E0")]
	[Token(Token = "0x400059C")]
	private Action columnSortingChanged; //Field offset: 0x5E0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x5E8")]
	[Token(Token = "0x400059D")]
	private Action<ContextualMenuPopulateEvent, Column> headerContextMenuPopulateEvent; //Field offset: 0x5E8

	[CreateProperty]
	[Token(Token = "0x17000180")]
	public private Columns columns
	{
		[Address(RVA = "0x1C4CF4C", Offset = "0x1C4CF4C", Length = "0x8")]
		[Token(Token = "0x60008E9")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4CF54", Offset = "0x1C4CF54", Length = "0x14C")]
		[Token(Token = "0x60008EA")]
		private set { } //Length: 332
	}

	[CreateProperty]
	[Token(Token = "0x17000181")]
	public private SortColumnDescriptions sortColumnDescriptions
	{
		[Address(RVA = "0x1C4D0A0", Offset = "0x1C4D0A0", Length = "0x8")]
		[Token(Token = "0x60008EB")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4D0A8", Offset = "0x1C4D0A8", Length = "0xD4")]
		[Token(Token = "0x60008EC")]
		private set { } //Length: 212
	}

	[CreateProperty]
	[Token(Token = "0x17000182")]
	public ColumnSortingMode sortingMode
	{
		[Address(RVA = "0x1C4D198", Offset = "0x1C4D198", Length = "0x8")]
		[Token(Token = "0x60008ED")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4D1A0", Offset = "0x1C4D1A0", Length = "0xB4")]
		[Token(Token = "0x60008EE")]
		 set { } //Length: 180
	}

	[Token(Token = "0x1700017F")]
	public MultiColumnTreeViewController viewController
	{
		[Address(RVA = "0x1C4CEC8", Offset = "0x1C4CEC8", Length = "0x84")]
		[Token(Token = "0x60008E8")]
		 get { } //Length: 132
	}

	[Address(RVA = "0x1C4D708", Offset = "0x1C4D708", Length = "0x120")]
	[Token(Token = "0x60008F7")]
	private static MultiColumnTreeView() { }

	[Address(RVA = "0x1C4D254", Offset = "0x1C4D254", Length = "0x5C")]
	[Token(Token = "0x60008EF")]
	public MultiColumnTreeView() { }

	[Address(RVA = "0x1C4D2B0", Offset = "0x1C4D2B0", Length = "0x138")]
	[Token(Token = "0x60008F0")]
	public MultiColumnTreeView(Columns columns) { }

	[Address(RVA = "0x1C4D6B4", Offset = "0x1C4D6B4", Length = "0x38")]
	[Token(Token = "0x60008F5")]
	private void ColumnsChanged(object sender, BindablePropertyChangedEventArgs args) { }

	[Address(RVA = "0x1C4D3E8", Offset = "0x1C4D3E8", Length = "0x8C")]
	[Token(Token = "0x60008F1")]
	protected virtual CollectionViewController CreateViewController() { }

	[Address(RVA = "0x1C4D66C", Offset = "0x1C4D66C", Length = "0x48")]
	[Token(Token = "0x60008F3")]
	virtual void CreateVirtualizationController() { }

	[Address(RVA = "0x1C4CF4C", Offset = "0x1C4CF4C", Length = "0x8")]
	[Token(Token = "0x60008E9")]
	public Columns get_columns() { }

	[Address(RVA = "0x1C4D0A0", Offset = "0x1C4D0A0", Length = "0x8")]
	[Token(Token = "0x60008EB")]
	public SortColumnDescriptions get_sortColumnDescriptions() { }

	[Address(RVA = "0x1C4D198", Offset = "0x1C4D198", Length = "0x8")]
	[Token(Token = "0x60008ED")]
	public ColumnSortingMode get_sortingMode() { }

	[Address(RVA = "0x1C4CEC8", Offset = "0x1C4CEC8", Length = "0x84")]
	[Token(Token = "0x60008E8")]
	public MultiColumnTreeViewController get_viewController() { }

	[Address(RVA = "0x1C4D17C", Offset = "0x1C4D17C", Length = "0x1C")]
	[Token(Token = "0x60008F4")]
	private void RaiseColumnSortingChanged() { }

	[Address(RVA = "0x1C4D6EC", Offset = "0x1C4D6EC", Length = "0x1C")]
	[Token(Token = "0x60008F6")]
	private void RaiseHeaderContextMenuPopulate(ContextualMenuPopulateEvent evt, Column column) { }

	[Address(RVA = "0x1C4CF54", Offset = "0x1C4CF54", Length = "0x14C")]
	[Token(Token = "0x60008EA")]
	private void set_columns(Columns value) { }

	[Address(RVA = "0x1C4D0A8", Offset = "0x1C4D0A8", Length = "0xD4")]
	[Token(Token = "0x60008EC")]
	private void set_sortColumnDescriptions(SortColumnDescriptions value) { }

	[Address(RVA = "0x1C4D1A0", Offset = "0x1C4D1A0", Length = "0xB4")]
	[Token(Token = "0x60008EE")]
	public void set_sortingMode(ColumnSortingMode value) { }

	[Address(RVA = "0x1C4D474", Offset = "0x1C4D474", Length = "0x1F8")]
	[Token(Token = "0x60008F2")]
	public virtual void SetViewController(CollectionViewController controller) { }

}

