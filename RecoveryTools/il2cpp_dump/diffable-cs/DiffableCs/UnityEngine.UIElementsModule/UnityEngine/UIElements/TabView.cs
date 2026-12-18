namespace UnityEngine.UIElements;

[Token(Token = "0x2000153")]
[UxmlElement(null, new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(Tab)})]
public class TabView : VisualElement
{
	[CompilerGenerated]
	[Token(Token = "0x2000157")]
	private sealed class <>c__DisplayClass56_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006D7")]
		public string key; //Field offset: 0x10

		[Address(RVA = "0x1C63B84", Offset = "0x1C63B84", Length = "0x8")]
		[Token(Token = "0x6000A76")]
		public <>c__DisplayClass56_0() { }

		[Address(RVA = "0x1C63FCC", Offset = "0x1C63FCC", Length = "0x20")]
		[Token(Token = "0x6000A77")]
		internal bool <FindTabByKey>b__0(Tab tab) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000154")]
	internal class UxmlFactory : UxmlFactory<TabView, UxmlTraits>
	{

		[Address(RVA = "0x1C63D28", Offset = "0x1C63D28", Length = "0x48")]
		[Token(Token = "0x6000A6E")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000155")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40006D3")]
		private readonly UxmlBoolAttributeDescription m_Reorderable; //Field offset: 0x88

		[Address(RVA = "0x1C63E80", Offset = "0x1C63E80", Length = "0xB8")]
		[Token(Token = "0x6000A70")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C63D70", Offset = "0x1C63D70", Length = "0x110")]
		[Token(Token = "0x6000A6F")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x2000156")]
	private class ViewState : ISerializationCallbackReceiver
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006D4")]
		private bool m_HasPersistedData; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		[Token(Token = "0x40006D5")]
		private List<String> m_TabOrder; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		[Token(Token = "0x40006D6")]
		private string m_ActiveTabKey; //Field offset: 0x20

		[Address(RVA = "0x1C63F50", Offset = "0x1C63F50", Length = "0x7C")]
		[Token(Token = "0x6000A75")]
		public ViewState() { }

		[Address(RVA = "0x1C63258", Offset = "0x1C63258", Length = "0x188")]
		[Token(Token = "0x6000A72")]
		internal void Apply(TabView tabView) { }

		[Address(RVA = "0x1C63F44", Offset = "0x1C63F44", Length = "0xC")]
		[Token(Token = "0x6000A74")]
		public override void OnAfterDeserialize() { }

		[Address(RVA = "0x1C63F38", Offset = "0x1C63F38", Length = "0xC")]
		[Token(Token = "0x6000A73")]
		public override void OnBeforeSerialize() { }

		[Address(RVA = "0x1C633E0", Offset = "0x1C633E0", Length = "0x270")]
		[Token(Token = "0x6000A71")]
		internal void Save(TabView tabView) { }

	}

	[Token(Token = "0x40006C1")]
	internal static readonly BindingId reorderableProperty; //Field offset: 0x0
	[Token(Token = "0x40006C2")]
	public static readonly string ussClassName; //Field offset: 0x98
	[Token(Token = "0x40006C3")]
	public static readonly string headerContainerClassName; //Field offset: 0xA0
	[Token(Token = "0x40006C4")]
	public static readonly string contentContainerUssClassName; //Field offset: 0xA8
	[Token(Token = "0x40006C5")]
	public static readonly string reorderableUssClassName; //Field offset: 0xB0
	[Token(Token = "0x40006C6")]
	public static readonly string verticalUssClassName; //Field offset: 0xB8
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x40006C7")]
	private VisualElement m_HeaderContainer; //Field offset: 0x4A8
	[FieldOffset(Offset = "0x4B0")]
	[Token(Token = "0x40006C8")]
	private VisualElement m_ContentContainer; //Field offset: 0x4B0
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x40006C9")]
	private List<Tab> m_Tabs; //Field offset: 0x4B8
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x40006CA")]
	private List<VisualElement> m_TabHeaders; //Field offset: 0x4C0
	[FieldOffset(Offset = "0x4C8")]
	[Token(Token = "0x40006CB")]
	private Tab m_ActiveTab; //Field offset: 0x4C8
	[FieldOffset(Offset = "0x4D0")]
	[Token(Token = "0x40006CC")]
	private ViewState m_ViewState; //Field offset: 0x4D0
	[FieldOffset(Offset = "0x4D8")]
	[Token(Token = "0x40006CD")]
	private bool m_ApplyingViewState; //Field offset: 0x4D8
	[FieldOffset(Offset = "0x4D9")]
	[Token(Token = "0x40006CE")]
	private bool m_Reordering; //Field offset: 0x4D9
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4E0")]
	[Token(Token = "0x40006CF")]
	private Action<Tab, Tab> activeTabChanged; //Field offset: 0x4E0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4E8")]
	[Token(Token = "0x40006D0")]
	private Action<Int32, Int32> tabReordered; //Field offset: 0x4E8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4F0")]
	[Token(Token = "0x40006D1")]
	private Action<Tab, Int32> tabClosed; //Field offset: 0x4F0
	[FieldOffset(Offset = "0x4F8")]
	[Token(Token = "0x40006D2")]
	private bool m_Reorderable; //Field offset: 0x4F8

	[Token(Token = "0x170001C7")]
	public Tab activeTab
	{
		[Address(RVA = "0x1C62C14", Offset = "0x1C62C14", Length = "0x8")]
		[Token(Token = "0x6000A5F")]
		 get { } //Length: 8
		[Address(RVA = "0x1C622CC", Offset = "0x1C622CC", Length = "0x16C")]
		[Token(Token = "0x6000A60")]
		 set { } //Length: 364
	}

	[Token(Token = "0x170001C3")]
	public virtual VisualElement contentContainer
	{
		[Address(RVA = "0x1C62BF4", Offset = "0x1C62BF4", Length = "0x8")]
		[Token(Token = "0x6000A5B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001C4")]
	internal VisualElement header
	{
		[Address(RVA = "0x1C62BFC", Offset = "0x1C62BFC", Length = "0x8")]
		[Token(Token = "0x6000A5C")]
		internal get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170001C8")]
	public bool reorderable
	{
		[Address(RVA = "0x1C62C50", Offset = "0x1C62C50", Length = "0x8")]
		[Token(Token = "0x6000A61")]
		 get { } //Length: 8
		[Address(RVA = "0x1C62C58", Offset = "0x1C62C58", Length = "0x240")]
		[Token(Token = "0x6000A62")]
		 set { } //Length: 576
	}

	[Token(Token = "0x170001C6")]
	internal List<VisualElement> tabHeaders
	{
		[Address(RVA = "0x1C62C0C", Offset = "0x1C62C0C", Length = "0x8")]
		[Token(Token = "0x6000A5E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001C5")]
	internal List<Tab> tabs
	{
		[Address(RVA = "0x1C62C04", Offset = "0x1C62C04", Length = "0x8")]
		[Token(Token = "0x6000A5D")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1C63B8C", Offset = "0x1C63B8C", Length = "0x19C")]
	[Token(Token = "0x6000A6D")]
	private static TabView() { }

	[Address(RVA = "0x1C62E98", Offset = "0x1C62E98", Length = "0x2E4")]
	[Token(Token = "0x6000A63")]
	public TabView() { }

	[Address(RVA = "0x1C63AA0", Offset = "0x1C63AA0", Length = "0xE4")]
	[Token(Token = "0x6000A6C")]
	internal Tab FindTabByKey(string key) { }

	[Address(RVA = "0x1C62C14", Offset = "0x1C62C14", Length = "0x8")]
	[Token(Token = "0x6000A5F")]
	public Tab get_activeTab() { }

	[Address(RVA = "0x1C62BF4", Offset = "0x1C62BF4", Length = "0x8")]
	[Token(Token = "0x6000A5B")]
	public virtual VisualElement get_contentContainer() { }

	[Address(RVA = "0x1C62BFC", Offset = "0x1C62BFC", Length = "0x8")]
	[Token(Token = "0x6000A5C")]
	internal VisualElement get_header() { }

	[Address(RVA = "0x1C62C50", Offset = "0x1C62C50", Length = "0x8")]
	[Token(Token = "0x6000A61")]
	public bool get_reorderable() { }

	[Address(RVA = "0x1C62C0C", Offset = "0x1C62C0C", Length = "0x8")]
	[Token(Token = "0x6000A5E")]
	internal List<VisualElement> get_tabHeaders() { }

	[Address(RVA = "0x1C62C04", Offset = "0x1C62C04", Length = "0x8")]
	[Token(Token = "0x6000A5D")]
	internal List<Tab> get_tabs() { }

	[Address(RVA = "0x1C636E8", Offset = "0x1C636E8", Length = "0x1D8")]
	[Token(Token = "0x6000A67")]
	private void OnElementAdded(VisualElement ve, int index) { }

	[Address(RVA = "0x1C638C0", Offset = "0x1C638C0", Length = "0x1A4")]
	[Token(Token = "0x6000A68")]
	private void OnElementRemoved(VisualElement ve) { }

	[Address(RVA = "0x1C63A68", Offset = "0x1C63A68", Length = "0x38")]
	[Token(Token = "0x6000A6A")]
	private void OnTabClosed(Tab tab) { }

	[Address(RVA = "0x1C63A64", Offset = "0x1C63A64", Length = "0x4")]
	[Token(Token = "0x6000A69")]
	private void OnTabSelected(Tab tab) { }

	[Address(RVA = "0x1C6317C", Offset = "0x1C6317C", Length = "0xDC")]
	[Token(Token = "0x6000A64")]
	internal virtual void OnViewDataReady() { }

	[Address(RVA = "0x1C60B60", Offset = "0x1C60B60", Length = "0x1EC")]
	[Token(Token = "0x6000A6B")]
	public void ReorderTab(int from, int to) { }

	[Address(RVA = "0x1C62C1C", Offset = "0x1C62C1C", Length = "0x34")]
	[Token(Token = "0x6000A65")]
	private void SaveViewState() { }

	[Address(RVA = "0x1C622CC", Offset = "0x1C622CC", Length = "0x16C")]
	[Token(Token = "0x6000A60")]
	public void set_activeTab(Tab value) { }

	[Address(RVA = "0x1C62C58", Offset = "0x1C62C58", Length = "0x240")]
	[Token(Token = "0x6000A62")]
	public void set_reorderable(bool value) { }

	[Address(RVA = "0x1C63650", Offset = "0x1C63650", Length = "0x98")]
	[Token(Token = "0x6000A66")]
	private void UpdateIndexes() { }

}

