namespace UnityEngine.UIElements.Internal;

[Token(Token = "0x200060A")]
internal class MultiColumnHeaderColumn : VisualElement
{
	[Token(Token = "0x4001645")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x4001646")]
	public static readonly string sortableUssClassName; //Field offset: 0x8
	[Token(Token = "0x4001647")]
	public static readonly string sortedAscendingUssClassName; //Field offset: 0x10
	[Token(Token = "0x4001648")]
	public static readonly string sortedDescendingUssClassName; //Field offset: 0x18
	[Token(Token = "0x4001649")]
	public static readonly string movingUssClassName; //Field offset: 0x20
	[Token(Token = "0x400164A")]
	public static readonly string contentContainerUssClassName; //Field offset: 0x28
	[Token(Token = "0x400164B")]
	public static readonly string contentUssClassName; //Field offset: 0x30
	[Token(Token = "0x400164C")]
	public static readonly string defaultContentUssClassName; //Field offset: 0x38
	[Token(Token = "0x400164D")]
	public static readonly string hasIconUssClassName; //Field offset: 0x40
	[Token(Token = "0x400164E")]
	public static readonly string hasTitleUssClassName; //Field offset: 0x48
	[Token(Token = "0x400164F")]
	public static readonly string titleUssClassName; //Field offset: 0x50
	[Token(Token = "0x4001650")]
	public static readonly string iconElementName; //Field offset: 0x58
	[Token(Token = "0x4001651")]
	public static readonly string titleElementName; //Field offset: 0x60
	[Token(Token = "0x4001652")]
	private static readonly string s_BoundVEPropertyName; //Field offset: 0x68
	[Token(Token = "0x4001653")]
	private static readonly string s_BindingCallbackVEPropertyName; //Field offset: 0x70
	[Token(Token = "0x4001654")]
	private static readonly string s_UnbindingCallbackVEPropertyName; //Field offset: 0x78
	[Token(Token = "0x4001655")]
	private static readonly string s_DestroyCallbackVEPropertyName; //Field offset: 0x80
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x4001656")]
	private VisualElement m_ContentContainer; //Field offset: 0x4A8
	[FieldOffset(Offset = "0x4B0")]
	[Token(Token = "0x4001657")]
	private VisualElement m_Content; //Field offset: 0x4B0
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x4001658")]
	private MultiColumnHeaderColumnSortIndicator m_SortIndicatorContainer; //Field offset: 0x4B8
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x4001659")]
	private IVisualElementScheduledItem m_ScheduledHeaderTemplateUpdate; //Field offset: 0x4C0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4C8")]
	[Token(Token = "0x400165A")]
	private Clickable <clickable>k__BackingField; //Field offset: 0x4C8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4D0")]
	[Token(Token = "0x400165B")]
	private ColumnMover <mover>k__BackingField; //Field offset: 0x4D0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4D8")]
	[Token(Token = "0x400165C")]
	private Column <column>k__BackingField; //Field offset: 0x4D8

	[Token(Token = "0x17000ADA")]
	public private Clickable clickable
	{
		[Address(RVA = "0x1C17E78", Offset = "0x1C17E78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002A2D")]
		 get { } //Length: 8
		[Address(RVA = "0x1C17E80", Offset = "0x1C17E80", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002A2E")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000ADD")]
	public private Column column
	{
		[Address(RVA = "0x1C17E98", Offset = "0x1C17E98", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002A32")]
		 get { } //Length: 8
		[Address(RVA = "0x1C17EA0", Offset = "0x1C17EA0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002A33")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000ADE")]
	public VisualElement content
	{
		[Address(RVA = "0x1C17EA8", Offset = "0x1C17EA8", Length = "0x8")]
		[Token(Token = "0x6002A34")]
		 get { } //Length: 8
		[Address(RVA = "0x1C17EB0", Offset = "0x1C17EB0", Length = "0xCC")]
		[Token(Token = "0x6002A35")]
		 set { } //Length: 204
	}

	[Token(Token = "0x17000ADF")]
	private bool isContentBound
	{
		[Address(RVA = "0x1C18104", Offset = "0x1C18104", Length = "0xC0")]
		[Token(Token = "0x6002A36")]
		private get { } //Length: 192
		[Address(RVA = "0x1C181C4", Offset = "0x1C181C4", Length = "0xAC")]
		[Token(Token = "0x6002A37")]
		private set { } //Length: 172
	}

	[Token(Token = "0x17000ADB")]
	public private ColumnMover mover
	{
		[Address(RVA = "0x1C17E88", Offset = "0x1C17E88", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002A2F")]
		 get { } //Length: 8
		[Address(RVA = "0x1C17E90", Offset = "0x1C17E90", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002A30")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000ADC")]
	public string sortOrderLabel
	{
		[Address(RVA = "0x1C164EC", Offset = "0x1C164EC", Length = "0x2C")]
		[Token(Token = "0x6002A31")]
		 set { } //Length: 44
	}

	[Address(RVA = "0x1C18FF8", Offset = "0x1C18FF8", Length = "0x364")]
	[Token(Token = "0x6002A46")]
	private static MultiColumnHeaderColumn() { }

	[Address(RVA = "0x1C13D30", Offset = "0x1C13D30", Length = "0x784")]
	[Token(Token = "0x6002A38")]
	public MultiColumnHeaderColumn(Column column) { }

	[Address(RVA = "0x1C18A5C", Offset = "0x1C18A5C", Length = "0xD8")]
	[Token(Token = "0x6002A3E")]
	private void BindHeaderContent() { }

	[Address(RVA = "0x1C18B34", Offset = "0x1C18B34", Length = "0x18C")]
	[Token(Token = "0x6002A41")]
	private VisualElement CreateDefaultHeaderContent() { }

	[Address(RVA = "0x1C18CC0", Offset = "0x1C18CC0", Length = "0x338")]
	[Token(Token = "0x6002A42")]
	private void DefaultBindHeaderContent(VisualElement ve) { }

	[Address(RVA = "0x1C17F7C", Offset = "0x1C17F7C", Length = "0x188")]
	[Token(Token = "0x6002A40")]
	private void DestroyHeaderContent() { }

	[Address(RVA = "0x1C16FE4", Offset = "0x1C16FE4", Length = "0x178")]
	[Token(Token = "0x6002A45")]
	public void Dispose() { }

	[Address(RVA = "0x1C17E78", Offset = "0x1C17E78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002A2D")]
	public Clickable get_clickable() { }

	[Address(RVA = "0x1C17E98", Offset = "0x1C17E98", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002A32")]
	public Column get_column() { }

	[Address(RVA = "0x1C17EA8", Offset = "0x1C17EA8", Length = "0x8")]
	[Token(Token = "0x6002A34")]
	public VisualElement get_content() { }

	[Address(RVA = "0x1C18104", Offset = "0x1C18104", Length = "0xC0")]
	[Token(Token = "0x6002A36")]
	private bool get_isContentBound() { }

	[Address(RVA = "0x1C17E88", Offset = "0x1C17E88", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002A2F")]
	public ColumnMover get_mover() { }

	[Address(RVA = "0x1C18548", Offset = "0x1C18548", Length = "0x1B0")]
	[Token(Token = "0x6002A3B")]
	private void InitManipulators() { }

	[Address(RVA = "0x1C186F8", Offset = "0x1C186F8", Length = "0x1B4")]
	[Token(Token = "0x6002A39")]
	private void OnColumnChanged(Column c, ColumnDataType role) { }

	[Address(RVA = "0x1C188E0", Offset = "0x1C188E0", Length = "0x4")]
	[Token(Token = "0x6002A3A")]
	private void OnColumnResized(Column c) { }

	[Address(RVA = "0x1C188E4", Offset = "0x1C188E4", Length = "0xA0")]
	[Token(Token = "0x6002A3C")]
	private void OnMoverChanged(ColumnMover mv) { }

	[Address(RVA = "0x1C17E80", Offset = "0x1C17E80", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002A2E")]
	private void set_clickable(Clickable value) { }

	[Address(RVA = "0x1C17EA0", Offset = "0x1C17EA0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002A33")]
	private void set_column(Column value) { }

	[Address(RVA = "0x1C17EB0", Offset = "0x1C17EB0", Length = "0xCC")]
	[Token(Token = "0x6002A35")]
	public void set_content(VisualElement value) { }

	[Address(RVA = "0x1C181C4", Offset = "0x1C181C4", Length = "0xAC")]
	[Token(Token = "0x6002A37")]
	private void set_isContentBound(bool value) { }

	[Address(RVA = "0x1C17E90", Offset = "0x1C17E90", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002A30")]
	private void set_mover(ColumnMover value) { }

	[Address(RVA = "0x1C164EC", Offset = "0x1C164EC", Length = "0x2C")]
	[Token(Token = "0x6002A31")]
	public void set_sortOrderLabel(string value) { }

	[Address(RVA = "0x1C18984", Offset = "0x1C18984", Length = "0xD8")]
	[Token(Token = "0x6002A3F")]
	private void UnbindHeaderContent() { }

	[Address(RVA = "0x1C188AC", Offset = "0x1C188AC", Length = "0x34")]
	[Token(Token = "0x6002A3D")]
	private void UpdateDataFromColumn() { }

	[Address(RVA = "0x1C1844C", Offset = "0x1C1844C", Length = "0xFC")]
	[Token(Token = "0x6002A44")]
	private void UpdateGeometryFromColumn() { }

	[Address(RVA = "0x1C18270", Offset = "0x1C18270", Length = "0x1DC")]
	[Token(Token = "0x6002A43")]
	private void UpdateHeaderTemplate() { }

}

