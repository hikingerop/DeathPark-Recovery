namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002A1")]
public class DebugUIHandlerCanvas : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002A2")]
	private sealed class <>c
	{
		[Token(Token = "0x4000C1F")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000C20")]
		public static Func<Widget, Boolean> <>9__12_0; //Field offset: 0x8
		[Token(Token = "0x4000C21")]
		public static Action<DebugUIHandlerPanel> <>9__15_0; //Field offset: 0x10

		[Address(RVA = "0x198FE3C", Offset = "0x198FE3C", Length = "0x5C")]
		[Token(Token = "0x6001231")]
		private static <>c() { }

		[Address(RVA = "0x198FE98", Offset = "0x198FE98", Length = "0x8")]
		[Token(Token = "0x6001232")]
		public <>c() { }

		[Address(RVA = "0x198FEE4", Offset = "0x198FEE4", Length = "0x2C")]
		[Token(Token = "0x6001234")]
		internal void <ActivatePanel>b__15_0(DebugUIHandlerPanel p) { }

		[Address(RVA = "0x198FEA0", Offset = "0x198FEA0", Length = "0x44")]
		[Token(Token = "0x6001233")]
		internal bool <Rebuild>b__12_0(Widget x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002A3")]
	private sealed class <>c__DisplayClass14_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C22")]
		public string queryPath; //Field offset: 0x10

		[Address(RVA = "0x198F774", Offset = "0x198F774", Length = "0x8")]
		[Token(Token = "0x6001235")]
		public <>c__DisplayClass14_0() { }

		[Address(RVA = "0x198FF10", Offset = "0x198FF10", Length = "0x2C")]
		[Token(Token = "0x6001236")]
		internal bool <GetWidgetFromPath>b__0(DebugUIHandlerWidget w) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C17")]
	private int m_DebugTreeState; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C18")]
	private Dictionary<Type, Transform> m_PrefabsMap; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C19")]
	public Transform panelPrefab; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C1A")]
	public List<DebugUIPrefabBundle> prefabs; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C1B")]
	private List<DebugUIHandlerPanel> m_UIPanels; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C1C")]
	private int m_SelectedPanel; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000C1D")]
	private DebugUIHandlerWidget m_SelectedWidget; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000C1E")]
	private string m_CurrentQueryPath; //Field offset: 0x58

	[Address(RVA = "0x198FE34", Offset = "0x198FE34", Length = "0x8")]
	[Token(Token = "0x6001230")]
	public DebugUIHandlerCanvas() { }

	[Address(RVA = "0x198F430", Offset = "0x198F430", Length = "0x1F8")]
	[Token(Token = "0x6001226")]
	private void ActivatePanel(int index, DebugUIHandlerWidget selectedWidget = null) { }

	[Address(RVA = "0x198FDAC", Offset = "0x198FDAC", Length = "0x88")]
	[Token(Token = "0x600122D")]
	private void ActivateSelection() { }

	[Address(RVA = "0x198F7E4", Offset = "0x198F7E4", Length = "0x168")]
	[Token(Token = "0x6001227")]
	internal void ChangeSelection(DebugUIHandlerWidget widget, bool fromNext) { }

	[Address(RVA = "0x198FCA8", Offset = "0x198FCA8", Length = "0x104")]
	[Token(Token = "0x600122C")]
	private void ChangeSelectionValue(float multiplier) { }

	[Address(RVA = "0x198F628", Offset = "0x198F628", Length = "0x14C")]
	[Token(Token = "0x6001225")]
	private DebugUIHandlerWidget GetWidgetFromPath(string queryPath) { }

	[Address(RVA = "0x198E1FC", Offset = "0x198E1FC", Length = "0x214")]
	[Token(Token = "0x600122E")]
	private void HandleInput() { }

	[Address(RVA = "0x198DCA8", Offset = "0x198DCA8", Length = "0x140")]
	[Token(Token = "0x600121F")]
	private void OnEnable() { }

	[Address(RVA = "0x198E598", Offset = "0x198E598", Length = "0xA10")]
	[Token(Token = "0x6001223")]
	private void Rebuild() { }

	[Address(RVA = "0x198E58C", Offset = "0x198E58C", Length = "0xC")]
	[Token(Token = "0x6001221")]
	internal void RequestHierarchyReset() { }

	[Address(RVA = "0x198DF18", Offset = "0x198DF18", Length = "0x2E4")]
	[Token(Token = "0x6001222")]
	private void ResetAllHierarchy() { }

	[Address(RVA = "0x198FA2C", Offset = "0x198FA2C", Length = "0xC4")]
	[Token(Token = "0x600122B")]
	internal void SelectNextItem() { }

	[Address(RVA = "0x198FBB4", Offset = "0x198FBB4", Length = "0x74")]
	[Token(Token = "0x6001229")]
	internal void SelectNextPanel() { }

	[Address(RVA = "0x198FAF0", Offset = "0x198FAF0", Length = "0xC4")]
	[Token(Token = "0x6001228")]
	internal void SelectPreviousItem() { }

	[Address(RVA = "0x198FC28", Offset = "0x198FC28", Length = "0x80")]
	[Token(Token = "0x600122A")]
	internal void SelectPreviousPanel() { }

	[Address(RVA = "0x198F94C", Offset = "0x198F94C", Length = "0xE0")]
	[Token(Token = "0x600122F")]
	internal void SetScrollTarget(DebugUIHandlerWidget widget) { }

	[Address(RVA = "0x198EFD8", Offset = "0x198EFD8", Length = "0x458")]
	[Token(Token = "0x6001224")]
	private void Traverse(IContainer container, Transform parentTransform, DebugUIHandlerWidget parentUIHandler, ref DebugUIHandlerWidget selectedHandler) { }

	[Address(RVA = "0x198DDE8", Offset = "0x198DDE8", Length = "0x130")]
	[Token(Token = "0x6001220")]
	private void Update() { }

}

