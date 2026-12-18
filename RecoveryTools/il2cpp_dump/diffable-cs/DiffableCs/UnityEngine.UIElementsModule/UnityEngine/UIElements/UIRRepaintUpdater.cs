namespace UnityEngine.UIElements;

[Token(Token = "0x20002B4")]
internal class UIRRepaintUpdater : BaseVisualTreeUpdater, IPanelRenderer
{
	[Token(Token = "0x4000AEA")]
	private static readonly string s_Description; //Field offset: 0x0
	[Token(Token = "0x4000AEB")]
	private static readonly ProfilerMarker s_ProfilerMarker; //Field offset: 0x8
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AE8")]
	private BaseVisualElementPanel attachedPanel; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AE9")]
	internal RenderChain renderChain; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000AEC")]
	private bool m_ForceGammaRendering; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000AED")]
	private uint m_VertexBudget; //Field offset: 0x3C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000AEE")]
	private bool <drawStats>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x41")]
	[Token(Token = "0x4000AEF")]
	private bool <breakBatches>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x42")]
	[Token(Token = "0x4000AF0")]
	private bool <disposed>k__BackingField; //Field offset: 0x42

	[Token(Token = "0x1700039A")]
	public bool breakBatches
	{
		[Address(RVA = "0x1CC61C0", Offset = "0x1CC61C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60012D5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700039B")]
	protected private bool disposed
	{
		[Address(RVA = "0x1CC6F7C", Offset = "0x1CC6F7C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60012E7")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC6F84", Offset = "0x1CC6F84", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60012E8")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000399")]
	public bool drawStats
	{
		[Address(RVA = "0x1CC61B8", Offset = "0x1CC61B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60012D4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000397")]
	public override bool forceGammaRendering
	{
		[Address(RVA = "0x1CC6124", Offset = "0x1CC6124", Length = "0x8")]
		[Token(Token = "0x60012D0")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC612C", Offset = "0x1CC612C", Length = "0x1C")]
		[Token(Token = "0x60012D1")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000396")]
	public virtual ProfilerMarker profilerMarker
	{
		[Address(RVA = "0x1CC60CC", Offset = "0x1CC60CC", Length = "0x58")]
		[Token(Token = "0x60012CF")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000398")]
	public override uint vertexBudget
	{
		[Address(RVA = "0x1CC6198", Offset = "0x1CC6198", Length = "0x8")]
		[Token(Token = "0x60012D2")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC61A0", Offset = "0x1CC61A0", Length = "0x18")]
		[Token(Token = "0x60012D3")]
		 set { } //Length: 24
	}

	[Address(RVA = "0x1CC64E8", Offset = "0x1CC64E8", Length = "0x110")]
	[Token(Token = "0x60012DA")]
	private static UIRRepaintUpdater() { }

	[Address(RVA = "0x1CC603C", Offset = "0x1CC603C", Length = "0x90")]
	[Token(Token = "0x60012CE")]
	public UIRRepaintUpdater() { }

	[Address(RVA = "0x1CC6C34", Offset = "0x1CC6C34", Length = "0x274")]
	[Token(Token = "0x60012DD")]
	private void AttachToPanel() { }

	[Address(RVA = "0x1CC6478", Offset = "0x1CC6478", Length = "0x70")]
	[Token(Token = "0x60012D9")]
	protected override RenderChain CreateRenderChain() { }

	[Address(RVA = "0x1CC6148", Offset = "0x1CC6148", Length = "0x50")]
	[Token(Token = "0x60012E1")]
	private void DestroyRenderChain() { }

	[Address(RVA = "0x1CC6A08", Offset = "0x1CC6A08", Length = "0x22C")]
	[Token(Token = "0x60012DE")]
	private void DetachFromPanel() { }

	[Address(RVA = "0x1CC6F8C", Offset = "0x1CC6F8C", Length = "0x30")]
	[Token(Token = "0x60012E9")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1CC61C0", Offset = "0x1CC61C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60012D5")]
	public bool get_breakBatches() { }

	[Address(RVA = "0x1CC6F7C", Offset = "0x1CC6F7C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60012E7")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1CC61B8", Offset = "0x1CC61B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60012D4")]
	public bool get_drawStats() { }

	[Address(RVA = "0x1CC6124", Offset = "0x1CC6124", Length = "0x8")]
	[Token(Token = "0x60012D0")]
	public override bool get_forceGammaRendering() { }

	[Address(RVA = "0x1CC60CC", Offset = "0x1CC60CC", Length = "0x58")]
	[Token(Token = "0x60012CF")]
	public virtual ProfilerMarker get_profilerMarker() { }

	[Address(RVA = "0x1CC6198", Offset = "0x1CC6198", Length = "0x8")]
	[Token(Token = "0x60012D2")]
	public override uint get_vertexBudget() { }

	[Address(RVA = "0x1CC6340", Offset = "0x1CC6340", Length = "0xB0")]
	[Token(Token = "0x60012DF")]
	private void InitRenderChain() { }

	[Address(RVA = "0x1CC65F8", Offset = "0x1CC65F8", Length = "0x3F8")]
	[Token(Token = "0x60012DB")]
	private static void OnGraphicsResourcesRecreate(bool recreate) { }

	[Address(RVA = "0x1CC6F3C", Offset = "0x1CC6F3C", Length = "0x4")]
	[Token(Token = "0x60012E3")]
	private void OnPanelAtlasChanged() { }

	[Address(RVA = "0x1CC69F0", Offset = "0x1CC69F0", Length = "0x18")]
	[Token(Token = "0x60012DC")]
	private void OnPanelChanged(BaseVisualElementPanel obj) { }

	[Address(RVA = "0x1CC6F40", Offset = "0x1CC6F40", Length = "0x4")]
	[Token(Token = "0x60012E4")]
	private void OnPanelDrawsInCamerasChanged() { }

	[Address(RVA = "0x1CC6F44", Offset = "0x1CC6F44", Length = "0x38")]
	[Token(Token = "0x60012E5")]
	private void OnPanelHierarchyChanged(VisualElement ve, HierarchyChangeType changeType, IReadOnlyList<VisualElement> additionalContext = null) { }

	[Address(RVA = "0x1CC6F38", Offset = "0x1CC6F38", Length = "0x4")]
	[Token(Token = "0x60012E2")]
	private void OnPanelIsFlatChanged() { }

	[Address(RVA = "0x1CC61C8", Offset = "0x1CC61C8", Length = "0x11C")]
	[Token(Token = "0x60012D6")]
	public virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1CC63F0", Offset = "0x1CC63F0", Length = "0x88")]
	[Token(Token = "0x60012D8")]
	public override void Render() { }

	[Address(RVA = "0x1CC6EA8", Offset = "0x1CC6EA8", Length = "0x4")]
	[Token(Token = "0x60012E0")]
	public override void Reset() { }

	[Address(RVA = "0x1CC6EAC", Offset = "0x1CC6EAC", Length = "0x8C")]
	[Token(Token = "0x60012E6")]
	private void ResetAllElementsDataRecursive(VisualElement ve) { }

	[Address(RVA = "0x1CC6F84", Offset = "0x1CC6F84", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60012E8")]
	private void set_disposed(bool value) { }

	[Address(RVA = "0x1CC612C", Offset = "0x1CC612C", Length = "0x1C")]
	[Token(Token = "0x60012D1")]
	public override void set_forceGammaRendering(bool value) { }

	[Address(RVA = "0x1CC61A0", Offset = "0x1CC61A0", Length = "0x18")]
	[Token(Token = "0x60012D3")]
	public override void set_vertexBudget(uint value) { }

	[Address(RVA = "0x1CC62E4", Offset = "0x1CC62E4", Length = "0x5C")]
	[Token(Token = "0x60012D7")]
	public virtual void Update() { }

}

