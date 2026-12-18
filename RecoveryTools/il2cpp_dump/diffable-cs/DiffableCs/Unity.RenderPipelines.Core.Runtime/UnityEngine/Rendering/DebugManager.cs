namespace UnityEngine.Rendering;

[Token(Token = "0x200008A")]
public sealed class DebugManager
{
	[CompilerGenerated]
	[Token(Token = "0x200008D")]
	private sealed class <>c
	{
		[Token(Token = "0x40001DB")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40001DC")]
		public static Action<Boolean> <>9__48_0; //Field offset: 0x8
		[Token(Token = "0x40001DD")]
		public static Action <>9__48_1; //Field offset: 0x10
		[Token(Token = "0x40001DE")]
		public static Func<Widget, Int32> <>9__59_0; //Field offset: 0x18

		[Address(RVA = "0x18F29A8", Offset = "0x18F29A8", Length = "0x5C")]
		[Token(Token = "0x60005C1")]
		private static <>c() { }

		[Address(RVA = "0x18F2A04", Offset = "0x18F2A04", Length = "0x8")]
		[Token(Token = "0x60005C2")]
		public <>c() { }

		[Address(RVA = "0x18F2A90", Offset = "0x18F2A90", Length = "0x50")]
		[Token(Token = "0x60005C6")]
		internal DebugManager <.cctor>b__94_0() { }

		[Address(RVA = "0x18F2A0C", Offset = "0x18F2A0C", Length = "0x4")]
		[Token(Token = "0x60005C3")]
		internal void <.ctor>b__48_0(bool <p0>) { }

		[Address(RVA = "0x18F2A10", Offset = "0x18F2A10", Length = "0x4")]
		[Token(Token = "0x60005C4")]
		internal void <.ctor>b__48_1() { }

		[Address(RVA = "0x18F2A14", Offset = "0x18F2A14", Length = "0x7C")]
		[Token(Token = "0x60005C5")]
		internal int <TogglePersistent>b__59_0(Widget w) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200008E")]
	private sealed class <>c__DisplayClass66_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001DF")]
		public string displayName; //Field offset: 0x10

		[Address(RVA = "0x18F12C0", Offset = "0x18F12C0", Length = "0x8")]
		[Token(Token = "0x60005C7")]
		public <>c__DisplayClass66_0() { }

		[Address(RVA = "0x18F2AE0", Offset = "0x18F2AE0", Length = "0x20")]
		[Token(Token = "0x60005C8")]
		internal bool <FindPanelIndex>b__0(Panel p) { }

	}

	[Token(Token = "0x200008B")]
	internal enum UIMode
	{
		EditorMode = 0,
		RuntimeMode = 1,
	}

	[Token(Token = "0x200008C")]
	private class UIState
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001D9")]
		public UIMode mode; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		[Token(Token = "0x40001DA")]
		private bool m_Open; //Field offset: 0x14

		[Token(Token = "0x1700005C")]
		public bool open
		{
			[Address(RVA = "0x18F29A0", Offset = "0x18F29A0", Length = "0x8")]
			[Token(Token = "0x60005BE")]
			 get { } //Length: 8
			[Address(RVA = "0x18F23C8", Offset = "0x18F23C8", Length = "0xA4")]
			[Token(Token = "0x60005BF")]
			 set { } //Length: 164
		}

		[Address(RVA = "0x18F00C4", Offset = "0x18F00C4", Length = "0x8")]
		[Token(Token = "0x60005C0")]
		public UIState() { }

		[Address(RVA = "0x18F29A0", Offset = "0x18F29A0", Length = "0x8")]
		[Token(Token = "0x60005BE")]
		public bool get_open() { }

		[Address(RVA = "0x18F23C8", Offset = "0x18F23C8", Length = "0xA4")]
		[Token(Token = "0x60005BF")]
		public void set_open(bool value) { }

	}

	[Token(Token = "0x40001B9")]
	private const string kEnableDebugBtn1 = "Enable Debug Button 1"; //Field offset: 0x0
	[Token(Token = "0x40001BA")]
	private const string kEnableDebugBtn2 = "Enable Debug Button 2"; //Field offset: 0x0
	[Token(Token = "0x40001BB")]
	private const string kDebugPreviousBtn = "Debug Previous"; //Field offset: 0x0
	[Token(Token = "0x40001BC")]
	private const string kDebugNextBtn = "Debug Next"; //Field offset: 0x0
	[Token(Token = "0x40001BD")]
	private const string kValidateBtn = "Debug Validate"; //Field offset: 0x0
	[Token(Token = "0x40001BE")]
	private const string kPersistentBtn = "Debug Persistent"; //Field offset: 0x0
	[Token(Token = "0x40001BF")]
	private const string kDPadVertical = "Debug Vertical"; //Field offset: 0x0
	[Token(Token = "0x40001C0")]
	private const string kDPadHorizontal = "Debug Horizontal"; //Field offset: 0x0
	[Token(Token = "0x40001C1")]
	private const string kMultiplierBtn = "Debug Multiplier"; //Field offset: 0x0
	[Token(Token = "0x40001C2")]
	private const string kResetBtn = "Debug Reset"; //Field offset: 0x0
	[Token(Token = "0x40001C3")]
	private const string kEnableDebug = "Enable Debug"; //Field offset: 0x0
	[Token(Token = "0x40001C6")]
	private static readonly Lazy<DebugManager> s_Instance; //Field offset: 0x0
	[CompilerGenerated]
	[Token(Token = "0x40001D2")]
	private static Action<UIMode, Boolean> windowStateChanged; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001C4")]
	private DebugActionDesc[] m_DebugActions; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001C5")]
	private DebugActionState[] m_DebugActionStates; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001C7")]
	private ReadOnlyCollection<Panel> m_ReadOnlyPanels; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001C8")]
	private readonly List<Panel> m_Panels; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001C9")]
	private Action<Boolean> onDisplayRuntimeUIChanged; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001CA")]
	private Action onSetDirty; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001CB")]
	private Action resetData; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001CC")]
	public bool refreshEditorRequested; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40001CD")]
	private Nullable<Int32> m_RequestedPanelIndex; //Field offset: 0x4C
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40001CE")]
	private GameObject m_Root; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40001CF")]
	private DebugUIHandlerCanvas m_RootUICanvas; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40001D0")]
	private GameObject m_PersistentRoot; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40001D1")]
	private DebugUIHandlerPersistentCanvas m_RootUIPersistentCanvas; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40001D3")]
	private UIState editorUIState; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40001D4")]
	private bool m_EnableRuntimeUI; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40001D5")]
	private UIState runtimeUIState; //Field offset: 0x88

	[Token(Token = "0x14000005")]
	public event Action<Boolean> onDisplayRuntimeUIChanged
	{
		[Address(RVA = "0x18EF9B8", Offset = "0x18EF9B8", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000592")]
		 add { } //Length: 176
		[Address(RVA = "0x18EFA68", Offset = "0x18EFA68", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000593")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000006")]
	public event Action onSetDirty
	{
		[Address(RVA = "0x18EFB18", Offset = "0x18EFB18", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000594")]
		 add { } //Length: 156
		[Address(RVA = "0x18EFBB4", Offset = "0x18EFBB4", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000595")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000007")]
	private event Action resetData
	{
		[Address(RVA = "0x18EFC50", Offset = "0x18EFC50", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000596")]
		private add { } //Length: 156
		[Address(RVA = "0x18EFCEC", Offset = "0x18EFCEC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000597")]
		private remove { } //Length: 156
	}

	[Token(Token = "0x14000008")]
	public static event Action<UIMode, Boolean> windowStateChanged
	{
		[Address(RVA = "0x18F21B0", Offset = "0x18F21B0", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x60005B2")]
		 add { } //Length: 244
		[Address(RVA = "0x18F22A4", Offset = "0x18F22A4", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x60005B3")]
		 remove { } //Length: 244
	}

	[Token(Token = "0x17000058")]
	public bool displayEditorUI
	{
		[Address(RVA = "0x18F2398", Offset = "0x18F2398", Length = "0x18")]
		[Token(Token = "0x60005B4")]
		 get { } //Length: 24
		[Address(RVA = "0x18F23B0", Offset = "0x18F23B0", Length = "0x18")]
		[Token(Token = "0x60005B5")]
		 set { } //Length: 24
	}

	[Token(Token = "0x1700005B")]
	public bool displayPersistentRuntimeUI
	{
		[Address(RVA = "0x18EFE38", Offset = "0x18EFE38", Length = "0x88")]
		[Token(Token = "0x60005BA")]
		 get { } //Length: 136
		[Address(RVA = "0x18F2800", Offset = "0x18F2800", Length = "0x7C")]
		[Token(Token = "0x60005BB")]
		 set { } //Length: 124
	}

	[Token(Token = "0x1700005A")]
	public bool displayRuntimeUI
	{
		[Address(RVA = "0x18EFDB0", Offset = "0x18EFDB0", Length = "0x88")]
		[Token(Token = "0x60005B8")]
		 get { } //Length: 136
		[Address(RVA = "0x18F24A4", Offset = "0x18F24A4", Length = "0x294")]
		[Token(Token = "0x60005B9")]
		 set { } //Length: 660
	}

	[Token(Token = "0x17000059")]
	public bool enableRuntimeUI
	{
		[Address(RVA = "0x18F246C", Offset = "0x18F246C", Length = "0x8")]
		[Token(Token = "0x60005B6")]
		 get { } //Length: 8
		[Address(RVA = "0x18F2474", Offset = "0x18F2474", Length = "0x24")]
		[Token(Token = "0x60005B7")]
		 set { } //Length: 36
	}

	[Token(Token = "0x17000055")]
	public static DebugManager instance
	{
		[Address(RVA = "0x18EC3F8", Offset = "0x18EC3F8", Length = "0x84")]
		[Token(Token = "0x600058F")]
		 get { } //Length: 132
	}

	[Token(Token = "0x17000057")]
	public bool isAnyDebugUIActive
	{
		[Address(RVA = "0x18EFD88", Offset = "0x18EFD88", Length = "0x28")]
		[Token(Token = "0x6000598")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000056")]
	public ReadOnlyCollection<Panel> panels
	{
		[Address(RVA = "0x18EF994", Offset = "0x18EF994", Length = "0x24")]
		[Token(Token = "0x6000591")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x18F2894", Offset = "0x18F2894", Length = "0x10C")]
	[Token(Token = "0x60005BD")]
	private static DebugManager() { }

	[Address(RVA = "0x18EFEC0", Offset = "0x18EFEC0", Length = "0x204")]
	[Token(Token = "0x6000599")]
	private DebugManager() { }

	[Address(RVA = "0x18EF9B8", Offset = "0x18EF9B8", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000592")]
	public void add_onDisplayRuntimeUIChanged(Action<Boolean> value) { }

	[Address(RVA = "0x18EFB18", Offset = "0x18EFB18", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000594")]
	public void add_onSetDirty(Action value) { }

	[Address(RVA = "0x18EFC50", Offset = "0x18EFC50", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000596")]
	private void add_resetData(Action value) { }

	[Address(RVA = "0x18F21B0", Offset = "0x18F21B0", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x60005B2")]
	public static void add_windowStateChanged(Action<UIMode, Boolean> value) { }

	[Address(RVA = "0x18EED88", Offset = "0x18EED88", Length = "0xE0")]
	[Token(Token = "0x6000587")]
	private void AddAction(DebugAction action, DebugActionDesc desc) { }

	[Address(RVA = "0x18F0454", Offset = "0x18F0454", Length = "0x1C")]
	[Token(Token = "0x60005A1")]
	internal void ChangeSelection(DebugUIHandlerWidget widget, bool fromNext) { }

	[Address(RVA = "0x18EEE68", Offset = "0x18EEE68", Length = "0x4")]
	[Token(Token = "0x6000586")]
	internal void EnableInputActions() { }

	[Address(RVA = "0x18F0508", Offset = "0x18F0508", Length = "0x1F8")]
	[Token(Token = "0x60005A3")]
	private void EnsurePersistentCanvas() { }

	[Address(RVA = "0x18F11E8", Offset = "0x18F11E8", Length = "0xD8")]
	[Token(Token = "0x60005AB")]
	public int FindPanelIndex(string displayName) { }

	[Address(RVA = "0x18F2398", Offset = "0x18F2398", Length = "0x18")]
	[Token(Token = "0x60005B4")]
	public bool get_displayEditorUI() { }

	[Address(RVA = "0x18EFE38", Offset = "0x18EFE38", Length = "0x88")]
	[Token(Token = "0x60005BA")]
	public bool get_displayPersistentRuntimeUI() { }

	[Address(RVA = "0x18EFDB0", Offset = "0x18EFDB0", Length = "0x88")]
	[Token(Token = "0x60005B8")]
	public bool get_displayRuntimeUI() { }

	[Address(RVA = "0x18F246C", Offset = "0x18F246C", Length = "0x8")]
	[Token(Token = "0x60005B6")]
	public bool get_enableRuntimeUI() { }

	[Address(RVA = "0x18EC3F8", Offset = "0x18EC3F8", Length = "0x84")]
	[Token(Token = "0x600058F")]
	public static DebugManager get_instance() { }

	[Address(RVA = "0x18EFD88", Offset = "0x18EFD88", Length = "0x28")]
	[Token(Token = "0x6000598")]
	public bool get_isAnyDebugUIActive() { }

	[Address(RVA = "0x18EF994", Offset = "0x18EF994", Length = "0x24")]
	[Token(Token = "0x6000591")]
	public ReadOnlyCollection<Panel> get_panels() { }

	[Address(RVA = "0x18EF6B8", Offset = "0x18EF6B8", Length = "0x38")]
	[Token(Token = "0x600058B")]
	internal float GetAction(DebugAction action) { }

	[Address(RVA = "0x18EF888", Offset = "0x18EF888", Length = "0x8C")]
	[Token(Token = "0x600058D")]
	internal bool GetActionReleaseScrollTarget() { }

	[Address(RVA = "0x18EF6F0", Offset = "0x18EF6F0", Length = "0x198")]
	[Token(Token = "0x600058C")]
	internal bool GetActionToggleDebugMenuWithTouch() { }

	[Address(RVA = "0x18F1CB8", Offset = "0x18F1CB8", Length = "0x1CC")]
	[Token(Token = "0x60005B0")]
	public Widget GetItem(string queryPath) { }

	[Address(RVA = "0x18F1E84", Offset = "0x18F1E84", Length = "0x32C")]
	[Token(Token = "0x60005B1")]
	private Widget GetItem(string queryPath, IContainer container) { }

	[Address(RVA = "0x18F14FC", Offset = "0x18F14FC", Length = "0x314")]
	[Token(Token = "0x60005AE")]
	public Widget[] GetItems(Flags flags) { }

	[Address(RVA = "0x18F1810", Offset = "0x18F1810", Length = "0x4A8")]
	[Token(Token = "0x60005AF")]
	internal Widget[] GetItemsFromContainer(Flags flags, IContainer container) { }

	[Address(RVA = "0x18EC47C", Offset = "0x18EC47C", Length = "0x19C")]
	[Token(Token = "0x60005AA")]
	public Panel GetPanel(string displayName, bool createIfNull = false, int groupIndex = 0, bool overrideIfExist = false) { }

	[Address(RVA = "0x18F0E3C", Offset = "0x18F0E3C", Length = "0x10")]
	[Token(Token = "0x60005A9")]
	internal Nullable<Int32> GetRequestedEditorWindowPanelIndex() { }

	[Address(RVA = "0x18F025C", Offset = "0x18F025C", Length = "0x1C4")]
	[Token(Token = "0x600059F")]
	public int GetState() { }

	[Address(RVA = "0x18F0C2C", Offset = "0x18F0C2C", Length = "0x20")]
	[Token(Token = "0x60005A5")]
	private void OnPanelDirty(Panel panel) { }

	[Address(RVA = "0x18F0D20", Offset = "0x18F0D20", Length = "0xAC")]
	[Token(Token = "0x60005A7")]
	public string PanelDiplayName(int panelIndex) { }

	[Address(RVA = "0x18F0C4C", Offset = "0x18F0C4C", Length = "0xD4")]
	[Token(Token = "0x60005A6")]
	public int PanelIndex(string displayName) { }

	[Address(RVA = "0x18EC618", Offset = "0x18EC618", Length = "0x2C")]
	[Token(Token = "0x600059C")]
	public void ReDrawOnScreenDebug() { }

	[Address(RVA = "0x18F00CC", Offset = "0x18F00CC", Length = "0xC")]
	[Token(Token = "0x600059A")]
	public void RefreshEditor() { }

	[Address(RVA = "0x18EE720", Offset = "0x18EE720", Length = "0x588")]
	[Token(Token = "0x6000585")]
	private void RegisterActions() { }

	[Address(RVA = "0x18F0104", Offset = "0x18F0104", Length = "0xAC")]
	[Token(Token = "0x600059D")]
	public void RegisterData(IDebugData data) { }

	[Address(RVA = "0x18EF914", Offset = "0x18EF914", Length = "0x4")]
	[Token(Token = "0x600058E")]
	private void RegisterInputs() { }

	[Address(RVA = "0x18F0420", Offset = "0x18F0420", Length = "0x34")]
	[Token(Token = "0x60005A0")]
	internal void RegisterRootCanvas(DebugUIHandlerCanvas root) { }

	[Address(RVA = "0x18EFA68", Offset = "0x18EFA68", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000593")]
	public void remove_onDisplayRuntimeUIChanged(Action<Boolean> value) { }

	[Address(RVA = "0x18EFBB4", Offset = "0x18EFBB4", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000595")]
	public void remove_onSetDirty(Action value) { }

	[Address(RVA = "0x18EFCEC", Offset = "0x18EFCEC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000597")]
	private void remove_resetData(Action value) { }

	[Address(RVA = "0x18F22A4", Offset = "0x18F22A4", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x60005B3")]
	public static void remove_windowStateChanged(Action<UIMode, Boolean> value) { }

	[Address(RVA = "0x18F12C8", Offset = "0x18F12C8", Length = "0x234")]
	[Token(Token = "0x60005AC")]
	public void RemovePanel(string displayName) { }

	[Address(RVA = "0x18F0EFC", Offset = "0x18F0EFC", Length = "0x70")]
	[Token(Token = "0x60005AD")]
	public void RemovePanel(Panel panel) { }

	[Address(RVA = "0x18F0DCC", Offset = "0x18F0DCC", Length = "0x70")]
	[Token(Token = "0x60005A8")]
	public void RequestEditorWindowPanelIndex(int index) { }

	[Address(RVA = "0x18F00D8", Offset = "0x18F00D8", Length = "0x2C")]
	[Token(Token = "0x600059B")]
	public void Reset() { }

	[Address(RVA = "0x18EEEBC", Offset = "0x18EEEBC", Length = "0x43C")]
	[Token(Token = "0x6000588")]
	private void SampleAction(int actionIndex) { }

	[Address(RVA = "0x18F23B0", Offset = "0x18F23B0", Length = "0x18")]
	[Token(Token = "0x60005B5")]
	public void set_displayEditorUI(bool value) { }

	[Address(RVA = "0x18F2800", Offset = "0x18F2800", Length = "0x7C")]
	[Token(Token = "0x60005BB")]
	public void set_displayPersistentRuntimeUI(bool value) { }

	[Address(RVA = "0x18F24A4", Offset = "0x18F24A4", Length = "0x294")]
	[Token(Token = "0x60005B9")]
	public void set_displayRuntimeUI(bool value) { }

	[Address(RVA = "0x18F2474", Offset = "0x18F2474", Length = "0x24")]
	[Token(Token = "0x60005B7")]
	public void set_enableRuntimeUI(bool value) { }

	[Address(RVA = "0x18F0470", Offset = "0x18F0470", Length = "0x98")]
	[Token(Token = "0x60005A2")]
	internal void SetScrollTarget(DebugUIHandlerWidget widget) { }

	[Address(RVA = "0x18F287C", Offset = "0x18F287C", Length = "0x18")]
	[Obsolete("Use DebugManager.instance.displayEditorUI property instead. #from(23.1)")]
	[Token(Token = "0x60005BC")]
	public void ToggleEditorUI(bool open) { }

	[Address(RVA = "0x18F0700", Offset = "0x18F0700", Length = "0x52C")]
	[Token(Token = "0x60005A4")]
	internal void TogglePersistent(Widget widget, Nullable<Int32> forceTupleIndex = null) { }

	[Address(RVA = "0x18F01B0", Offset = "0x18F01B0", Length = "0xAC")]
	[Token(Token = "0x600059E")]
	public void UnregisterData(IDebugData data) { }

	[Address(RVA = "0x18EF404", Offset = "0x18EF404", Length = "0x64")]
	[Token(Token = "0x6000589")]
	private void UpdateAction(int actionIndex) { }

	[Address(RVA = "0x18EF660", Offset = "0x18EF660", Length = "0x58")]
	[Token(Token = "0x600058A")]
	internal void UpdateActions() { }

	[Address(RVA = "0x18EF918", Offset = "0x18EF918", Length = "0x7C")]
	[Token(Token = "0x6000590")]
	private void UpdateReadOnlyCollection() { }

}

