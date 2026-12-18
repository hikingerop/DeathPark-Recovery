namespace UnityEngine.UIElements;

[Token(Token = "0x20002A5")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class UIRLayoutUpdater : BaseVisualTreeUpdater
{
	[Token(Token = "0x4000AA2")]
	private static readonly string s_Description; //Field offset: 0x0
	[Token(Token = "0x4000AA3")]
	private static readonly ProfilerMarker s_ProfilerMarker; //Field offset: 0x8
	[Token(Token = "0x4000AA4")]
	private static readonly ProfilerMarker k_ComputeLayoutMarker; //Field offset: 0x10
	[Token(Token = "0x4000AA5")]
	private static readonly ProfilerMarker k_UpdateSubTreeMarker; //Field offset: 0x18
	[Token(Token = "0x4000AA6")]
	private static readonly ProfilerMarker k_DispatchChangeEventsMarker; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AA7")]
	private List<ValueTuple`3<Rect, Rect, VisualElement>> changeEventsList; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AA8")]
	private List<VisualElement> missedHierarchyChangeEventsList; //Field offset: 0x30

	[Token(Token = "0x17000389")]
	public virtual ProfilerMarker profilerMarker
	{
		[Address(RVA = "0x1CC2C08", Offset = "0x1CC2C08", Length = "0x58")]
		[Token(Token = "0x600127E")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1CC41E0", Offset = "0x1CC41E0", Length = "0x150")]
	[Token(Token = "0x6001286")]
	private static UIRLayoutUpdater() { }

	[Address(RVA = "0x1CC411C", Offset = "0x1CC411C", Length = "0xC4")]
	[Token(Token = "0x6001285")]
	public UIRLayoutUpdater() { }

	[Address(RVA = "0x1CC3754", Offset = "0x1CC3754", Length = "0x384")]
	[Token(Token = "0x6001283")]
	private void DispatchChangeEvents(List<ValueTuple`3<Rect, Rect, VisualElement>> changeEvents, int currentLayoutPass) { }

	[Address(RVA = "0x1CC3AD8", Offset = "0x1CC3AD8", Length = "0x3AC")]
	[Token(Token = "0x6001284")]
	private void DispatchMissedHierarchyChangeEvents(List<VisualElement> missedHierarchyChangeEvents, int currentLayoutPass) { }

	[Address(RVA = "0x1CC2C08", Offset = "0x1CC2C08", Length = "0x58")]
	[Token(Token = "0x600127E")]
	public virtual ProfilerMarker get_profilerMarker() { }

	[Address(RVA = "0x1CC2C60", Offset = "0x1CC2C60", Length = "0x68")]
	[Token(Token = "0x600127F")]
	public virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1CC2CC8", Offset = "0x1CC2CC8", Length = "0x348")]
	[Token(Token = "0x6001280")]
	public virtual void Update() { }

	[Address(RVA = "0x1CC3E84", Offset = "0x1CC3E84", Length = "0x298")]
	[Token(Token = "0x6001281")]
	private static bool UpdateHierarchyDisplayed(VisualElement ve, List<ValueTuple`3<Rect, Rect, VisualElement>> changeEvents, bool inheritedDisplayed = true) { }

	[Address(RVA = "0x1CC3010", Offset = "0x1CC3010", Length = "0x744")]
	[Token(Token = "0x6001282")]
	private void UpdateSubTree(VisualElement ve, List<ValueTuple`3<Rect, Rect, VisualElement>> changeEvents) { }

}

