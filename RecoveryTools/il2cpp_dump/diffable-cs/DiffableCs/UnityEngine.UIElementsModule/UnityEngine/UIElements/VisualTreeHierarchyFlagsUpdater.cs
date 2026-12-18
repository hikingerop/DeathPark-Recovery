namespace UnityEngine.UIElements;

[Token(Token = "0x20004FA")]
internal class VisualTreeHierarchyFlagsUpdater : BaseVisualTreeUpdater
{
	[Token(Token = "0x4001054")]
	private static readonly string s_Description; //Field offset: 0x0
	[Token(Token = "0x4001055")]
	private static readonly ProfilerMarker s_ProfilerMarker; //Field offset: 0x8
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001052")]
	private uint m_Version; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4001053")]
	private uint m_LastVersion; //Field offset: 0x2C

	[Token(Token = "0x17000967")]
	public virtual ProfilerMarker profilerMarker
	{
		[Address(RVA = "0x1BBE708", Offset = "0x1BBE708", Length = "0x58")]
		[Token(Token = "0x60023DC")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1BBEAB4", Offset = "0x1BBEAB4", Length = "0x8C")]
	[Token(Token = "0x60023E4")]
	private static VisualTreeHierarchyFlagsUpdater() { }

	[Address(RVA = "0x1BBEAA8", Offset = "0x1BBEAA8", Length = "0xC")]
	[Token(Token = "0x60023E3")]
	public VisualTreeHierarchyFlagsUpdater() { }

	[Address(RVA = "0x1BBE930", Offset = "0x1BBE930", Length = "0x9C")]
	[Token(Token = "0x60023E0")]
	private static void DirtyBoundingBoxHierarchy(VisualElement ve) { }

	[Address(RVA = "0x1BBE844", Offset = "0x1BBE844", Length = "0xEC")]
	[Token(Token = "0x60023DF")]
	protected static void DirtyHierarchy(VisualElement ve, VisualElementFlags mustDirtyFlags) { }

	[Address(RVA = "0x1BBEA00", Offset = "0x1BBEA00", Length = "0x4C")]
	[Token(Token = "0x60023E1")]
	protected static void DirtyParentHierarchy(VisualElement ve, VisualElementFlags flags) { }

	[Address(RVA = "0x1BBE708", Offset = "0x1BBE708", Length = "0x58")]
	[Token(Token = "0x60023DC")]
	public virtual ProfilerMarker get_profilerMarker() { }

	[Address(RVA = "0x1BBE9CC", Offset = "0x1BBE9CC", Length = "0x34")]
	[Token(Token = "0x60023DE")]
	protected static VisualElementFlags GetChildrenMustDirtyFlags(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1BBE760", Offset = "0x1BBE760", Length = "0xE4")]
	[Token(Token = "0x60023DD")]
	public virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1BBEA4C", Offset = "0x1BBEA4C", Length = "0x5C")]
	[Token(Token = "0x60023E2")]
	public virtual void Update() { }

}

