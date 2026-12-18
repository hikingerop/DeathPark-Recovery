namespace UnityEngine.UIElements;

[Token(Token = "0x2000502")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class VisualTreeStyleUpdaterTraversal : HierarchyTraversal
{
	[CompilerGenerated]
	[Token(Token = "0x2000503")]
	private sealed class <>c
	{
		[Token(Token = "0x400107D")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400107E")]
		public static Comparison<SelectorMatchRecord> <>9__28_0; //Field offset: 0x8

		[Address(RVA = "0x1BC1C14", Offset = "0x1BC1C14", Length = "0x5C")]
		[Token(Token = "0x6002417")]
		private static <>c() { }

		[Address(RVA = "0x1BC1C70", Offset = "0x1BC1C70", Length = "0x8")]
		[Token(Token = "0x6002418")]
		public <>c() { }

		[Address(RVA = "0x1BC1C78", Offset = "0x1BC1C78", Length = "0x44")]
		[Token(Token = "0x6002419")]
		internal int <ProcessMatchedRules>b__28_0(SelectorMatchRecord a, SelectorMatchRecord b) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001074")]
	private StyleVariableContext m_ProcessVarContext; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001075")]
	private HashSet<VisualElement> m_UpdateList; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001076")]
	private HashSet<VisualElement> m_ParentList; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001077")]
	private List<SelectorMatchRecord> m_TempMatchResults; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001078")]
	private float <currentPixelsPerPoint>k__BackingField; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001079")]
	private StyleMatchingContext m_StyleMatchingContext; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400107A")]
	private StylePropertyReader m_StylePropertyReader; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400107B")]
	private BaseVisualElementPanel <currentPanel>k__BackingField; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400107C")]
	private readonly List<StylePropertyId> m_AnimatedProperties; //Field offset: 0x50

	[Token(Token = "0x1700096C")]
	private BaseVisualElementPanel currentPanel
	{
		[Address(RVA = "0x1BC05A8", Offset = "0x1BC05A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002407")]
		private get { } //Length: 8
		[Address(RVA = "0x1BC05B0", Offset = "0x1BC05B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002408")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700096B")]
	private float currentPixelsPerPoint
	{
		[Address(RVA = "0x1BC0598", Offset = "0x1BC0598", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002405")]
		private get { } //Length: 8
		[Address(RVA = "0x1BC05A0", Offset = "0x1BC05A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002406")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BC005C", Offset = "0x1BC005C", Length = "0x1FC")]
	[Token(Token = "0x6002416")]
	public VisualTreeStyleUpdaterTraversal() { }

	[Address(RVA = "0x1BBF578", Offset = "0x1BBF578", Length = "0x80")]
	[Token(Token = "0x600240A")]
	public void AddChangedElement(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1BBFBA4", Offset = "0x1BBFBA4", Length = "0x384")]
	[Token(Token = "0x6002412")]
	internal void CancelAnimationsWithNoTransitionProperty(VisualElement element, ref ComputedStyle newStyle) { }

	[Address(RVA = "0x1BBFAD4", Offset = "0x1BBFAD4", Length = "0xD0")]
	[Token(Token = "0x600240B")]
	public void Clear() { }

	[Address(RVA = "0x1BC17D8", Offset = "0x1BC17D8", Length = "0x350")]
	[Token(Token = "0x6002411")]
	private void ForceUpdateTransitions(VisualElement element) { }

	[Address(RVA = "0x1BC05A8", Offset = "0x1BC05A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002407")]
	private BaseVisualElementPanel get_currentPanel() { }

	[Address(RVA = "0x1BC0598", Offset = "0x1BC0598", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002405")]
	private float get_currentPixelsPerPoint() { }

	[Address(RVA = "0x1BC0734", Offset = "0x1BC0734", Length = "0x2C")]
	[Token(Token = "0x600240E")]
	private static void OnProcessMatchResult(VisualElement current, MatchResultInfo info) { }

	[Address(RVA = "0x1BBFF8C", Offset = "0x1BBFF8C", Length = "0xC")]
	[Token(Token = "0x6002409")]
	public void PrepareTraversal(BaseVisualElementPanel panel, float pixelsPerPoint) { }

	[Address(RVA = "0x1BC0E1C", Offset = "0x1BC0E1C", Length = "0x8D8")]
	[Token(Token = "0x6002414")]
	private ComputedStyle ProcessMatchedRules(VisualElement element, List<SelectorMatchRecord> matchingSelectors) { }

	[Address(RVA = "0x1BC1B28", Offset = "0x1BC1B28", Length = "0xEC")]
	[Token(Token = "0x6002415")]
	private void ProcessMatchedVariables(StyleSheet sheet, StyleRule rule) { }

	[Address(RVA = "0x1BC16F4", Offset = "0x1BC16F4", Length = "0xE4")]
	[Token(Token = "0x6002410")]
	private void ProcessTransitions(VisualElement element, ref ComputedStyle oldStyle, ref ComputedStyle newStyle) { }

	[Address(RVA = "0x1BC05B8", Offset = "0x1BC05B8", Length = "0xD4")]
	[Token(Token = "0x600240C")]
	private void PropagateToChildren(VisualElement ve) { }

	[Address(RVA = "0x1BC068C", Offset = "0x1BC068C", Length = "0xA8")]
	[Token(Token = "0x600240D")]
	private void PropagateToParents(VisualElement ve) { }

	[Address(RVA = "0x1BC05B0", Offset = "0x1BC05B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002408")]
	private void set_currentPanel(BaseVisualElementPanel value) { }

	[Address(RVA = "0x1BC05A0", Offset = "0x1BC05A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002406")]
	private void set_currentPixelsPerPoint(float value) { }

	[Address(RVA = "0x1BC0D98", Offset = "0x1BC0D98", Length = "0x84")]
	[Token(Token = "0x6002413")]
	protected bool ShouldSkipElement(VisualElement element) { }

	[Address(RVA = "0x1BC0760", Offset = "0x1BC0760", Length = "0x638")]
	[Token(Token = "0x600240F")]
	public virtual void TraverseRecursive(VisualElement element, int depth) { }

}

