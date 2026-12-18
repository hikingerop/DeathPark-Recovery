namespace UnityEngine.UIElements;

[Token(Token = "0x2000116")]
public class MultiColumnListView : BaseListView
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000117")]
	internal class UxmlFactory : UxmlFactory<MultiColumnListView, UxmlTraits>
	{

		[Address(RVA = "0x1C4CAD8", Offset = "0x1C4CAD8", Length = "0x48")]
		[Token(Token = "0x60008E5")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000118")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x4000592")]
		private readonly UxmlEnumAttributeDescription<ColumnSortingMode> m_SortingMode; //Field offset: 0x108
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x4000593")]
		private readonly UxmlObjectAttributeDescription<Columns> m_Columns; //Field offset: 0x110
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x4000594")]
		private readonly UxmlObjectAttributeDescription<SortColumnDescriptions> m_SortColumnDescriptions; //Field offset: 0x118

		[Address(RVA = "0x1C4CD44", Offset = "0x1C4CD44", Length = "0x184")]
		[Token(Token = "0x60008E7")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C4CB20", Offset = "0x1C4CB20", Length = "0x224")]
		[Token(Token = "0x60008E6")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000589")]
	private static readonly BindingId columnsProperty; //Field offset: 0x0
	[Token(Token = "0x400058A")]
	private static readonly BindingId sortColumnDescriptionsProperty; //Field offset: 0x98
	[Token(Token = "0x400058B")]
	private static readonly BindingId sortingModeProperty; //Field offset: 0x130
	[FieldOffset(Offset = "0x6A8")]
	[Token(Token = "0x400058C")]
	private Columns m_Columns; //Field offset: 0x6A8
	[FieldOffset(Offset = "0x6B0")]
	[Token(Token = "0x400058D")]
	private ColumnSortingMode m_SortingMode; //Field offset: 0x6B0
	[FieldOffset(Offset = "0x6B8")]
	[Token(Token = "0x400058E")]
	private SortColumnDescriptions m_SortColumnDescriptions; //Field offset: 0x6B8
	[FieldOffset(Offset = "0x6C0")]
	[Token(Token = "0x400058F")]
	private List<SortColumnDescription> m_SortedColumns; //Field offset: 0x6C0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x6C8")]
	[Token(Token = "0x4000590")]
	private Action columnSortingChanged; //Field offset: 0x6C8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x6D0")]
	[Token(Token = "0x4000591")]
	private Action<ContextualMenuPopulateEvent, Column> headerContextMenuPopulateEvent; //Field offset: 0x6D0

	[CreateProperty]
	[Token(Token = "0x1700017C")]
	public private Columns columns
	{
		[Address(RVA = "0x1C4C054", Offset = "0x1C4C054", Length = "0x8")]
		[Token(Token = "0x60008D6")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4C05C", Offset = "0x1C4C05C", Length = "0x14C")]
		[Token(Token = "0x60008D7")]
		private set { } //Length: 332
	}

	[CreateProperty]
	[Token(Token = "0x1700017D")]
	public private SortColumnDescriptions sortColumnDescriptions
	{
		[Address(RVA = "0x1C4C1A8", Offset = "0x1C4C1A8", Length = "0x8")]
		[Token(Token = "0x60008D8")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4C1B0", Offset = "0x1C4C1B0", Length = "0xD4")]
		[Token(Token = "0x60008D9")]
		private set { } //Length: 212
	}

	[CreateProperty]
	[Token(Token = "0x1700017E")]
	public ColumnSortingMode sortingMode
	{
		[Address(RVA = "0x1C4C3E0", Offset = "0x1C4C3E0", Length = "0x8")]
		[Token(Token = "0x60008DA")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4C3E8", Offset = "0x1C4C3E8", Length = "0xB4")]
		[Token(Token = "0x60008DB")]
		 set { } //Length: 180
	}

	[Token(Token = "0x1700017B")]
	public MultiColumnListViewController viewController
	{
		[Address(RVA = "0x1C4BFD0", Offset = "0x1C4BFD0", Length = "0x84")]
		[Token(Token = "0x60008D5")]
		 get { } //Length: 132
	}

	[Address(RVA = "0x1C4C9B8", Offset = "0x1C4C9B8", Length = "0x120")]
	[Token(Token = "0x60008E4")]
	private static MultiColumnListView() { }

	[Address(RVA = "0x1C4C49C", Offset = "0x1C4C49C", Length = "0x5C")]
	[Token(Token = "0x60008DC")]
	public MultiColumnListView() { }

	[Address(RVA = "0x1C4C4F8", Offset = "0x1C4C4F8", Length = "0x138")]
	[Token(Token = "0x60008DD")]
	public MultiColumnListView(Columns columns) { }

	[Address(RVA = "0x1C4C964", Offset = "0x1C4C964", Length = "0x38")]
	[Token(Token = "0x60008E2")]
	private void ColumnsChanged(object sender, BindablePropertyChangedEventArgs args) { }

	[Address(RVA = "0x1C4C6AC", Offset = "0x1C4C6AC", Length = "0x78")]
	[Token(Token = "0x60008DE")]
	protected virtual CollectionViewController CreateViewController() { }

	[Address(RVA = "0x1C4C91C", Offset = "0x1C4C91C", Length = "0x48")]
	[Token(Token = "0x60008E0")]
	virtual void CreateVirtualizationController() { }

	[Address(RVA = "0x1C4C054", Offset = "0x1C4C054", Length = "0x8")]
	[Token(Token = "0x60008D6")]
	public Columns get_columns() { }

	[Address(RVA = "0x1C4C1A8", Offset = "0x1C4C1A8", Length = "0x8")]
	[Token(Token = "0x60008D8")]
	public SortColumnDescriptions get_sortColumnDescriptions() { }

	[Address(RVA = "0x1C4C3E0", Offset = "0x1C4C3E0", Length = "0x8")]
	[Token(Token = "0x60008DA")]
	public ColumnSortingMode get_sortingMode() { }

	[Address(RVA = "0x1C4BFD0", Offset = "0x1C4BFD0", Length = "0x84")]
	[Token(Token = "0x60008D5")]
	public MultiColumnListViewController get_viewController() { }

	[Address(RVA = "0x1C4C3C4", Offset = "0x1C4C3C4", Length = "0x1C")]
	[Token(Token = "0x60008E1")]
	private void RaiseColumnSortingChanged() { }

	[Address(RVA = "0x1C4C99C", Offset = "0x1C4C99C", Length = "0x1C")]
	[Token(Token = "0x60008E3")]
	private void RaiseHeaderContextMenuPopulate(ContextualMenuPopulateEvent evt, Column column) { }

	[Address(RVA = "0x1C4C05C", Offset = "0x1C4C05C", Length = "0x14C")]
	[Token(Token = "0x60008D7")]
	private void set_columns(Columns value) { }

	[Address(RVA = "0x1C4C1B0", Offset = "0x1C4C1B0", Length = "0xD4")]
	[Token(Token = "0x60008D9")]
	private void set_sortColumnDescriptions(SortColumnDescriptions value) { }

	[Address(RVA = "0x1C4C3E8", Offset = "0x1C4C3E8", Length = "0xB4")]
	[Token(Token = "0x60008DB")]
	public void set_sortingMode(ColumnSortingMode value) { }

	[Address(RVA = "0x1C4C724", Offset = "0x1C4C724", Length = "0x1F8")]
	[Token(Token = "0x60008DF")]
	public virtual void SetViewController(CollectionViewController controller) { }

}

