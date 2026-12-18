namespace UnityEngine.UIElements;

[Token(Token = "0x2000500")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class VisualTreeStyleUpdater : BaseVisualTreeUpdater
{
	[Token(Token = "0x400106C")]
	private static readonly string s_Description; //Field offset: 0x0
	[Token(Token = "0x400106D")]
	private static readonly ProfilerMarker s_ProfilerMarker; //Field offset: 0x8
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001066")]
	private HashSet<VisualElement> m_ApplyStyleUpdateList; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001067")]
	private HashSet<VisualElement> m_TransitionPropertyUpdateList; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001068")]
	private bool m_IsApplyingStyles; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4001069")]
	private uint m_Version; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400106A")]
	private uint m_LastVersion; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400106B")]
	private VisualTreeStyleUpdaterTraversal m_StyleContextHierarchyTraversal; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400106E")]
	private bool <disposed>k__BackingField; //Field offset: 0x50

	[Token(Token = "0x17000969")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BBFF28", Offset = "0x1BBFF28", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60023FA")]
		 get { } //Length: 8
		[Address(RVA = "0x1BBFF30", Offset = "0x1BBFF30", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60023FB")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000968")]
	public virtual ProfilerMarker profilerMarker
	{
		[Address(RVA = "0x1BBF450", Offset = "0x1BBF450", Length = "0x58")]
		[Token(Token = "0x60023F7")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1BC0258", Offset = "0x1BC0258", Length = "0x8C")]
	[Token(Token = "0x60023FF")]
	private static VisualTreeStyleUpdater() { }

	[Address(RVA = "0x1BBFF98", Offset = "0x1BBFF98", Length = "0xC4")]
	[Token(Token = "0x60023FE")]
	public VisualTreeStyleUpdater() { }

	[Address(RVA = "0x1BBF9E0", Offset = "0x1BBF9E0", Length = "0xF4")]
	[Token(Token = "0x60023FD")]
	private void ApplyStyles() { }

	[Address(RVA = "0x1BBFF38", Offset = "0x1BBFF38", Length = "0x34")]
	[Token(Token = "0x60023FC")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1BBFF28", Offset = "0x1BBFF28", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60023FA")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BBF450", Offset = "0x1BBF450", Length = "0x58")]
	[Token(Token = "0x60023F7")]
	public virtual ProfilerMarker get_profilerMarker() { }

	[Address(RVA = "0x1BBF4A8", Offset = "0x1BBF4A8", Length = "0xD0")]
	[Token(Token = "0x60023F8")]
	public virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1BBFF30", Offset = "0x1BBFF30", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60023FB")]
	private void set_disposed(bool value) { }

	[Address(RVA = "0x1BBF5F8", Offset = "0x1BBF5F8", Length = "0x3E8")]
	[Token(Token = "0x60023F9")]
	public virtual void Update() { }

}

