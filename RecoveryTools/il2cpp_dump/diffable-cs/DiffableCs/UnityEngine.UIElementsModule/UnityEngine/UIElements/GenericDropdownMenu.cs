namespace UnityEngine.UIElements;

[Token(Token = "0x20000CF")]
public class GenericDropdownMenu : IGenericMenu
{
	[CompilerGenerated]
	[Token(Token = "0x20000D1")]
	private struct <>c__DisplayClass48_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000413")]
		public GenericDropdownMenu <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000414")]
		public int selectedIndex; //Field offset: 0x8

	}

	[Token(Token = "0x20000D0")]
	public class MenuItem
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400040F")]
		public string name; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000410")]
		public VisualElement element; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000411")]
		public Action action; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000412")]
		public Action<Object> actionUserData; //Field offset: 0x28

		[Address(RVA = "0x1C32EF4", Offset = "0x1C32EF4", Length = "0x8")]
		[Token(Token = "0x600068F")]
		public MenuItem() { }

	}

	[Token(Token = "0x40003F6")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40003F7")]
	public static readonly string itemUssClassName; //Field offset: 0x8
	[Token(Token = "0x40003F8")]
	public static readonly string itemContentUssClassName; //Field offset: 0x10
	[Token(Token = "0x40003F9")]
	public static readonly string labelUssClassName; //Field offset: 0x18
	[Token(Token = "0x40003FA")]
	public static readonly string containerInnerUssClassName; //Field offset: 0x20
	[Token(Token = "0x40003FB")]
	public static readonly string containerOuterUssClassName; //Field offset: 0x28
	[Token(Token = "0x40003FC")]
	public static readonly string checkmarkUssClassName; //Field offset: 0x30
	[Token(Token = "0x40003FD")]
	public static readonly string separatorUssClassName; //Field offset: 0x38
	[Token(Token = "0x40003FE")]
	public static readonly string contentWidthUssClassName; //Field offset: 0x40
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003FF")]
	private List<MenuItem> m_Items; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000400")]
	private VisualElement m_MenuContainer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000401")]
	private VisualElement m_OuterContainer; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000402")]
	private ScrollView m_ScrollView; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000403")]
	private VisualElement m_PanelRootVisualContainer; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000404")]
	private VisualElement m_TargetElement; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000405")]
	private Rect m_DesiredRect; //Field offset: 0x40
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000406")]
	private KeyboardNavigationManipulator m_NavigationManipulator; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000407")]
	private float m_PositionTop; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000408")]
	private float m_PositionLeft; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000409")]
	private float m_ContentWidth; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400040A")]
	private bool m_FitContentWidth; //Field offset: 0x64
	[FieldOffset(Offset = "0x65")]
	[Token(Token = "0x400040B")]
	private bool m_ShownAboveTarget; //Field offset: 0x65
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x66")]
	[Token(Token = "0x400040C")]
	private bool <isSingleSelectionDropdown>k__BackingField; //Field offset: 0x66
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x67")]
	[Token(Token = "0x400040D")]
	private bool <closeOnParentResize>k__BackingField; //Field offset: 0x67
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400040E")]
	private Vector2 m_MousePosition; //Field offset: 0x68

	[Token(Token = "0x170000F1")]
	internal bool closeOnParentResize
	{
		[Address(RVA = "0x1C2F5B0", Offset = "0x1C2F5B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000671")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C2F5B8", Offset = "0x1C2F5B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000672")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170000F2")]
	public VisualElement contentContainer
	{
		[Address(RVA = "0x1C2F5C0", Offset = "0x1C2F5C0", Length = "0x20")]
		[Token(Token = "0x6000673")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170000F0")]
	internal bool isSingleSelectionDropdown
	{
		[Address(RVA = "0x1C2F5A0", Offset = "0x1C2F5A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600066F")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C2F5A8", Offset = "0x1C2F5A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000670")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1C32CD0", Offset = "0x1C32CD0", Length = "0x224")]
	[Token(Token = "0x600068C")]
	private static GenericDropdownMenu() { }

	[Address(RVA = "0x1C2F5E0", Offset = "0x1C2F5E0", Length = "0x308")]
	[Token(Token = "0x6000674")]
	public GenericDropdownMenu() { }

	[Address(RVA = "0x1C3057C", Offset = "0x1C3057C", Length = "0xB8")]
	[CompilerGenerated]
	[Token(Token = "0x600068D")]
	private void <Apply>g__UpdateSelectionDown|48_0(int newIndex, ref <>c__DisplayClass48_0 unnamed_param_1) { }

	[Address(RVA = "0x1C304D4", Offset = "0x1C304D4", Length = "0xA8")]
	[CompilerGenerated]
	[Token(Token = "0x600068E")]
	private void <Apply>g__UpdateSelectionUp|48_1(int newIndex, ref <>c__DisplayClass48_0 unnamed_param_1) { }

	[Address(RVA = "0x1C30D3C", Offset = "0x1C30D3C", Length = "0x344")]
	[Token(Token = "0x6000685")]
	private MenuItem AddItem(string itemName, bool isChecked, bool isEnabled, object data = null) { }

	[Address(RVA = "0x1C31080", Offset = "0x1C31080", Length = "0x20")]
	[Token(Token = "0x6000683")]
	public override void AddItem(string itemName, bool isChecked, Action<Object> action, object data) { }

	[Address(RVA = "0x1C30D18", Offset = "0x1C30D18", Length = "0x24")]
	[Token(Token = "0x6000682")]
	public override void AddItem(string itemName, bool isChecked, Action action) { }

	[Address(RVA = "0x1C310A0", Offset = "0x1C310A0", Length = "0xC0")]
	[Token(Token = "0x6000684")]
	public override void AddSeparator(string path) { }

	[Address(RVA = "0x1C3021C", Offset = "0x1C3021C", Length = "0x30")]
	[Token(Token = "0x6000678")]
	private void Apply(KeyboardNavigationOperation op, EventBase sourceEvent) { }

	[Address(RVA = "0x1C3024C", Offset = "0x1C3024C", Length = "0x1D8")]
	[Token(Token = "0x6000679")]
	private bool Apply(KeyboardNavigationOperation op) { }

	[Address(RVA = "0x1C30BD0", Offset = "0x1C30BD0", Length = "0x148")]
	[Token(Token = "0x6000680")]
	private void ChangeSelectedIndex(int newIndex, int previousIndex) { }

	[Address(RVA = "0x1C31160", Offset = "0x1C31160", Length = "0xA34")]
	[Token(Token = "0x6000686")]
	public override void DropDown(Rect position, VisualElement targetElement = null, bool anchored = false) { }

	[Address(RVA = "0x1C31B94", Offset = "0x1C31B94", Length = "0x9DC")]
	[Token(Token = "0x600068A")]
	private void EnsureVisibilityInParent() { }

	[Address(RVA = "0x1C2F5B0", Offset = "0x1C2F5B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000671")]
	internal bool get_closeOnParentResize() { }

	[Address(RVA = "0x1C2F5C0", Offset = "0x1C2F5C0", Length = "0x20")]
	[Token(Token = "0x6000673")]
	public VisualElement get_contentContainer() { }

	[Address(RVA = "0x1C2F5A0", Offset = "0x1C2F5A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600066F")]
	internal bool get_isSingleSelectionDropdown() { }

	[Address(RVA = "0x1C3259C", Offset = "0x1C3259C", Length = "0x734")]
	[Token(Token = "0x600068B")]
	private float GetLargestItemWidth() { }

	[Address(RVA = "0x1C30424", Offset = "0x1C30424", Length = "0xB0")]
	[Token(Token = "0x6000681")]
	private int GetSelectedIndex() { }

	[Address(RVA = "0x1C300FC", Offset = "0x1C300FC", Length = "0x120")]
	[Token(Token = "0x6000677")]
	private void Hide(bool giveFocusBack = false) { }

	[Address(RVA = "0x1C2F8E8", Offset = "0x1C2F8E8", Length = "0x47C")]
	[Token(Token = "0x6000675")]
	private void OnAttachToPanel(AttachToPanelEvent evt) { }

	[Address(RVA = "0x1C32578", Offset = "0x1C32578", Length = "0x4")]
	[Token(Token = "0x6000688")]
	private void OnContainerGeometryChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C2FD64", Offset = "0x1C2FD64", Length = "0x398")]
	[Token(Token = "0x6000676")]
	private void OnDetachFromPanel(DetachFromPanelEvent evt) { }

	[Address(RVA = "0x1C30A74", Offset = "0x1C30A74", Length = "0x148")]
	[Token(Token = "0x600067D")]
	private void OnFocusOut(FocusOutEvent evt) { }

	[Address(RVA = "0x1C3257C", Offset = "0x1C3257C", Length = "0x20")]
	[Token(Token = "0x6000689")]
	private void OnInitialDisplay(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C30BBC", Offset = "0x1C30BBC", Length = "0x14")]
	[Token(Token = "0x600067E")]
	private void OnParentResized(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C30634", Offset = "0x1C30634", Length = "0xD8")]
	[Token(Token = "0x600067A")]
	private void OnPointerDown(PointerDownEvent evt) { }

	[Address(RVA = "0x1C3084C", Offset = "0x1C3084C", Length = "0xD8")]
	[Token(Token = "0x600067B")]
	private void OnPointerMove(PointerMoveEvent evt) { }

	[Address(RVA = "0x1C30924", Offset = "0x1C30924", Length = "0x150")]
	[Token(Token = "0x600067C")]
	private void OnPointerUp(PointerUpEvent evt) { }

	[Address(RVA = "0x1C32570", Offset = "0x1C32570", Length = "0x8")]
	[Token(Token = "0x6000687")]
	private void OnTargetElementDetachFromPanel(DetachFromPanelEvent evt) { }

	[Address(RVA = "0x1C2F5B8", Offset = "0x1C2F5B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000672")]
	internal void set_closeOnParentResize(bool value) { }

	[Address(RVA = "0x1C2F5A8", Offset = "0x1C2F5A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000670")]
	internal void set_isSingleSelectionDropdown(bool value) { }

	[Address(RVA = "0x1C3070C", Offset = "0x1C3070C", Length = "0x140")]
	[Token(Token = "0x600067F")]
	private void UpdateSelection(VisualElement target) { }

}

