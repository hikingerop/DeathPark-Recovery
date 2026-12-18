namespace UnityEngine.UIElements;

[Token(Token = "0x200014B")]
public class Tab : VisualElement
{
	[CompilerGenerated]
	[Token(Token = "0x200014E")]
	private sealed class <>c
	{
		[Token(Token = "0x40006A6")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40006A7")]
		public static EventCallback<TooltipEvent> <>9__67_0; //Field offset: 0x8

		[Address(RVA = "0x1C604F4", Offset = "0x1C604F4", Length = "0x5C")]
		[Token(Token = "0x6000A33")]
		private static <>c() { }

		[Address(RVA = "0x1C60550", Offset = "0x1C60550", Length = "0x8")]
		[Token(Token = "0x6000A34")]
		public <>c() { }

		[Address(RVA = "0x1C60558", Offset = "0x1C60558", Length = "0x18")]
		[Token(Token = "0x6000A35")]
		internal void <.ctor>b__67_0(TooltipEvent evt) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200014C")]
	internal class UxmlFactory : UxmlFactory<Tab, UxmlTraits>
	{

		[Address(RVA = "0x1C601B8", Offset = "0x1C601B8", Length = "0x48")]
		[Token(Token = "0x6000A30")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200014D")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40006A3")]
		private readonly UxmlStringAttributeDescription m_Label; //Field offset: 0x88
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40006A4")]
		private readonly UxmlImageAttributeDescription m_IconImage; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40006A5")]
		private readonly UxmlBoolAttributeDescription m_Closeable; //Field offset: 0x98

		[Address(RVA = "0x1C603A4", Offset = "0x1C603A4", Length = "0x150")]
		[Token(Token = "0x6000A32")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C60200", Offset = "0x1C60200", Length = "0x1A4")]
		[Token(Token = "0x6000A31")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000683")]
	internal static readonly BindingId labelProperty; //Field offset: 0x0
	[Token(Token = "0x4000684")]
	internal static readonly BindingId iconImageProperty; //Field offset: 0x98
	[Token(Token = "0x4000685")]
	internal static readonly BindingId closeableProperty; //Field offset: 0x130
	[Token(Token = "0x4000686")]
	public static readonly string ussClassName; //Field offset: 0x1C8
	[Token(Token = "0x4000687")]
	public static readonly string tabHeaderUssClassName; //Field offset: 0x1D0
	[Token(Token = "0x4000688")]
	public static readonly string tabHeaderImageUssClassName; //Field offset: 0x1D8
	[Token(Token = "0x4000689")]
	public static readonly string tabHeaderEmptyImageUssClassName; //Field offset: 0x1E0
	[Token(Token = "0x400068A")]
	public static readonly string tabHeaderStandaloneImageUssClassName; //Field offset: 0x1E8
	[Token(Token = "0x400068B")]
	public static readonly string tabHeaderLabelUssClassName; //Field offset: 0x1F0
	[Token(Token = "0x400068C")]
	public static readonly string tabHeaderEmptyLabeUssClassName; //Field offset: 0x1F8
	[Token(Token = "0x400068D")]
	public static readonly string tabHeaderUnderlineUssClassName; //Field offset: 0x200
	[Token(Token = "0x400068E")]
	public static readonly string contentUssClassName; //Field offset: 0x208
	[Token(Token = "0x400068F")]
	public static readonly string draggingUssClassName; //Field offset: 0x210
	[Token(Token = "0x4000690")]
	public static readonly string reorderableUssClassName; //Field offset: 0x218
	[Token(Token = "0x4000691")]
	public static readonly string reorderableItemHandleUssClassName; //Field offset: 0x220
	[Token(Token = "0x4000692")]
	public static readonly string reorderableItemHandleBarUssClassName; //Field offset: 0x228
	[Token(Token = "0x4000693")]
	public static readonly string closeableUssClassName; //Field offset: 0x230
	[Token(Token = "0x4000694")]
	public static readonly string closeButtonUssClassName; //Field offset: 0x238
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x4000695")]
	private Action<Tab> selected; //Field offset: 0x4A8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4B0")]
	[Token(Token = "0x4000696")]
	private Func<Boolean> closing; //Field offset: 0x4B0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x4000697")]
	private Action<Tab> closed; //Field offset: 0x4B8
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x4000698")]
	private string m_Label; //Field offset: 0x4C0
	[FieldOffset(Offset = "0x4C8")]
	[Token(Token = "0x4000699")]
	private Background m_IconImage; //Field offset: 0x4C8
	[FieldOffset(Offset = "0x4E8")]
	[Token(Token = "0x400069A")]
	private bool m_Closeable; //Field offset: 0x4E8
	[FieldOffset(Offset = "0x4F0")]
	[Token(Token = "0x400069B")]
	private VisualElement m_ContentContainer; //Field offset: 0x4F0
	[FieldOffset(Offset = "0x4F8")]
	[Token(Token = "0x400069C")]
	private VisualElement m_DragHandle; //Field offset: 0x4F8
	[FieldOffset(Offset = "0x500")]
	[Token(Token = "0x400069D")]
	private VisualElement m_CloseButton; //Field offset: 0x500
	[FieldOffset(Offset = "0x508")]
	[Token(Token = "0x400069E")]
	private VisualElement m_TabHeader; //Field offset: 0x508
	[FieldOffset(Offset = "0x510")]
	[Token(Token = "0x400069F")]
	private Image m_TabHeaderImage; //Field offset: 0x510
	[FieldOffset(Offset = "0x518")]
	[Token(Token = "0x40006A0")]
	private Label m_TabHeaderLabel; //Field offset: 0x518
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x520")]
	[Token(Token = "0x40006A1")]
	private readonly TabDragger <dragger>k__BackingField; //Field offset: 0x520
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x528")]
	[Token(Token = "0x40006A2")]
	private int <index>k__BackingField; //Field offset: 0x528

	[Token(Token = "0x14000026")]
	public event Action<Tab> closed
	{
		[Address(RVA = "0x1C5EC74", Offset = "0x1C5EC74", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000A16")]
		 add { } //Length: 176
		[Address(RVA = "0x1C5ED24", Offset = "0x1C5ED24", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000A17")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000025")]
	public event Action<Tab> selected
	{
		[Address(RVA = "0x1C5EB14", Offset = "0x1C5EB14", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000A14")]
		 add { } //Length: 176
		[Address(RVA = "0x1C5EBC4", Offset = "0x1C5EBC4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000A15")]
		 remove { } //Length: 176
	}

	[CreateProperty]
	[Token(Token = "0x170001BC")]
	public bool closeable
	{
		[Address(RVA = "0x1C5F208", Offset = "0x1C5F208", Length = "0x8")]
		[Token(Token = "0x6000A1F")]
		 get { } //Length: 8
		[Address(RVA = "0x1C5F210", Offset = "0x1C5F210", Length = "0xD0")]
		[Token(Token = "0x6000A20")]
		 set { } //Length: 208
	}

	[Token(Token = "0x170001BD")]
	public virtual VisualElement contentContainer
	{
		[Address(RVA = "0x1C5F2EC", Offset = "0x1C5F2EC", Length = "0x8")]
		[Token(Token = "0x6000A21")]
		 get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170001BB")]
	public Background iconImage
	{
		[Address(RVA = "0x1C5EF10", Offset = "0x1C5EF10", Length = "0x10")]
		[Token(Token = "0x6000A1D")]
		 get { } //Length: 16
		[Address(RVA = "0x1C5EF20", Offset = "0x1C5EF20", Length = "0x2E8")]
		[Token(Token = "0x6000A1E")]
		 set { } //Length: 744
	}

	[Token(Token = "0x170001B9")]
	internal int index
	{
		[Address(RVA = "0x1C5EDDC", Offset = "0x1C5EDDC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A19")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C5EDE4", Offset = "0x1C5EDE4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A1A")]
		internal set { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170001BA")]
	public string label
	{
		[Address(RVA = "0x1C5EDEC", Offset = "0x1C5EDEC", Length = "0x8")]
		[Token(Token = "0x6000A1B")]
		 get { } //Length: 8
		[Address(RVA = "0x1C5EDF4", Offset = "0x1C5EDF4", Length = "0x11C")]
		[Token(Token = "0x6000A1C")]
		 set { } //Length: 284
	}

	[Token(Token = "0x170001B8")]
	public VisualElement tabHeader
	{
		[Address(RVA = "0x1C5EDD4", Offset = "0x1C5EDD4", Length = "0x8")]
		[Token(Token = "0x6000A18")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1C5FDCC", Offset = "0x1C5FDCC", Length = "0x3EC")]
	[Token(Token = "0x6000A2F")]
	private static Tab() { }

	[Address(RVA = "0x1C5F334", Offset = "0x1C5F334", Length = "0x780")]
	[Token(Token = "0x6000A23")]
	public Tab(string label, Background iconImage) { }

	[Address(RVA = "0x1C5F2F4", Offset = "0x1C5F2F4", Length = "0x40")]
	[Token(Token = "0x6000A22")]
	public Tab() { }

	[Address(RVA = "0x1C5EC74", Offset = "0x1C5EC74", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000A16")]
	public void add_closed(Action<Tab> value) { }

	[Address(RVA = "0x1C5EB14", Offset = "0x1C5EB14", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000A14")]
	public void add_selected(Action<Tab> value) { }

	[Address(RVA = "0x1C5FC14", Offset = "0x1C5FC14", Length = "0x20")]
	[Token(Token = "0x6000A28")]
	private void AddCloseButton() { }

	[Address(RVA = "0x1C5FBA0", Offset = "0x1C5FBA0", Length = "0x24")]
	[Token(Token = "0x6000A25")]
	private void AddDragHandles() { }

	[Address(RVA = "0x1C5F2E0", Offset = "0x1C5F2E0", Length = "0xC")]
	[Token(Token = "0x6000A2A")]
	internal void EnableTabCloseButton(bool enable) { }

	[Address(RVA = "0x1C5FC08", Offset = "0x1C5FC08", Length = "0xC")]
	[Token(Token = "0x6000A27")]
	internal void EnableTabDragHandles(bool enable) { }

	[Address(RVA = "0x1C5F208", Offset = "0x1C5F208", Length = "0x8")]
	[Token(Token = "0x6000A1F")]
	public bool get_closeable() { }

	[Address(RVA = "0x1C5F2EC", Offset = "0x1C5F2EC", Length = "0x8")]
	[Token(Token = "0x6000A21")]
	public virtual VisualElement get_contentContainer() { }

	[Address(RVA = "0x1C5EF10", Offset = "0x1C5EF10", Length = "0x10")]
	[Token(Token = "0x6000A1D")]
	public Background get_iconImage() { }

	[Address(RVA = "0x1C5EDDC", Offset = "0x1C5EDDC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A19")]
	internal int get_index() { }

	[Address(RVA = "0x1C5EDEC", Offset = "0x1C5EDEC", Length = "0x8")]
	[Token(Token = "0x6000A1B")]
	public string get_label() { }

	[Address(RVA = "0x1C5EDD4", Offset = "0x1C5EDD4", Length = "0x8")]
	[Token(Token = "0x6000A18")]
	public VisualElement get_tabHeader() { }

	[Address(RVA = "0x1C5FD50", Offset = "0x1C5FD50", Length = "0x7C")]
	[Token(Token = "0x6000A2E")]
	private void OnCloseButtonClicked(PointerDownEvent evt) { }

	[Address(RVA = "0x1C5FD30", Offset = "0x1C5FD30", Length = "0x20")]
	[Token(Token = "0x6000A2D")]
	private void OnTabClicked(PointerDownEvent _) { }

	[Address(RVA = "0x1C5ED24", Offset = "0x1C5ED24", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000A17")]
	public void remove_closed(Action<Tab> value) { }

	[Address(RVA = "0x1C5EBC4", Offset = "0x1C5EBC4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000A15")]
	public void remove_selected(Action<Tab> value) { }

	[Address(RVA = "0x1C5FC34", Offset = "0x1C5FC34", Length = "0x44")]
	[Token(Token = "0x6000A29")]
	private void RemoveCloseButton() { }

	[Address(RVA = "0x1C5FBC4", Offset = "0x1C5FBC4", Length = "0x44")]
	[Token(Token = "0x6000A26")]
	private void RemoveDragHandles() { }

	[Address(RVA = "0x1C5F210", Offset = "0x1C5F210", Length = "0xD0")]
	[Token(Token = "0x6000A20")]
	public void set_closeable(bool value) { }

	[Address(RVA = "0x1C5EF20", Offset = "0x1C5EF20", Length = "0x2E8")]
	[Token(Token = "0x6000A1E")]
	public void set_iconImage(Background value) { }

	[Address(RVA = "0x1C5EDE4", Offset = "0x1C5EDE4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A1A")]
	internal void set_index(int value) { }

	[Address(RVA = "0x1C5EDF4", Offset = "0x1C5EDF4", Length = "0x11C")]
	[Token(Token = "0x6000A1C")]
	public void set_label(string value) { }

	[Address(RVA = "0x1C5FC78", Offset = "0x1C5FC78", Length = "0x5C")]
	[Token(Token = "0x6000A2B")]
	internal void SetActive() { }

	[Address(RVA = "0x1C5FCD4", Offset = "0x1C5FCD4", Length = "0x5C")]
	[Token(Token = "0x6000A2C")]
	internal void SetInactive() { }

	[Address(RVA = "0x1C5FAB4", Offset = "0x1C5FAB4", Length = "0xEC")]
	[Token(Token = "0x6000A24")]
	private void UpdateTooltip(TooltipEvent evt) { }

}

