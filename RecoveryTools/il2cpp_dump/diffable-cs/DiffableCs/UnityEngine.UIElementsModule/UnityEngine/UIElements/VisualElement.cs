namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[Token(Token = "0x200034D")]
public class VisualElement : Focusable, IResolvedStyle, IStylePropertyAnimations, ITransform, ITransitionAnimations, IExperimentalFeatures, IVisualElementScheduler
{
	[CompilerGenerated]
	[Token(Token = "0x2000359")]
	private sealed class <>c__DisplayClass524_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C3E")]
		public VisualElement <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C3F")]
		public StyleValues to; //Field offset: 0x18

		[Address(RVA = "0x1B74630", Offset = "0x1B74630", Length = "0x8")]
		[Token(Token = "0x6001A80")]
		public <>c__DisplayClass524_0() { }

		[Address(RVA = "0x1B74638", Offset = "0x1B74638", Length = "0x20")]
		[Token(Token = "0x6001A81")]
		internal StyleValues <UnityEngine.UIElements.Experimental.ITransitionAnimations.Start>b__0(VisualElement e) { }

	}

	[Token(Token = "0x2000353")]
	private abstract class BaseVisualElementScheduledItem : ScheduledItem, IVisualElementScheduledItem
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C32")]
		private VisualElement <element>k__BackingField; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000C33")]
		public IScheduler scheduler; //Field offset: 0x40
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000C34")]
		private bool <isActive>k__BackingField; //Field offset: 0x48
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x49")]
		[Token(Token = "0x4000C35")]
		private bool <isDetaching>k__BackingField; //Field offset: 0x49
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000C36")]
		private readonly EventCallback<AttachToPanelEvent> m_OnAttachToPanelCallback; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000C37")]
		private readonly EventCallback<DetachFromPanelEvent> m_OnDetachFromPanelCallback; //Field offset: 0x58

		[Token(Token = "0x1700071B")]
		public private override VisualElement element
		{
			[Address(RVA = "0x1B73448", Offset = "0x1B73448", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001A55")]
			 get { } //Length: 8
			[Address(RVA = "0x1B73450", Offset = "0x1B73450", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001A56")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700071D")]
		public private override bool isActive
		{
			[Address(RVA = "0x1B73468", Offset = "0x1B73468", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001A58")]
			 get { } //Length: 8
			[Address(RVA = "0x1B73470", Offset = "0x1B73470", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001A59")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700071E")]
		public private bool isDetaching
		{
			[Address(RVA = "0x1B73478", Offset = "0x1B73478", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001A5A")]
			 get { } //Length: 8
			[Address(RVA = "0x1B73480", Offset = "0x1B73480", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001A5B")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700071C")]
		public bool isScheduled
		{
			[Address(RVA = "0x1B73458", Offset = "0x1B73458", Length = "0x10")]
			[Token(Token = "0x6001A57")]
			 get { } //Length: 16
		}

		[Address(RVA = "0x1B73488", Offset = "0x1B73488", Length = "0x108")]
		[Token(Token = "0x6001A5C")]
		protected BaseVisualElementScheduledItem(VisualElement handler) { }

		[Address(RVA = "0x1B73730", Offset = "0x1B73730", Length = "0x3C")]
		[Token(Token = "0x6001A6B")]
		public bool CanBeActivated() { }

		[Address(RVA = "0x1B73A5C", Offset = "0x1B73A5C", Length = "0xA4")]
		[Token(Token = "0x6001A64")]
		public override IVisualElementScheduledItem Every(long intervalMs) { }

		[Address(RVA = "0x1B73B44", Offset = "0x1B73B44", Length = "0x40")]
		[Token(Token = "0x6001A68")]
		public override void ExecuteLater(long delayMs) { }

		[Address(RVA = "0x1B73448", Offset = "0x1B73448", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001A55")]
		public override VisualElement get_element() { }

		[Address(RVA = "0x1B73468", Offset = "0x1B73468", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001A58")]
		public override bool get_isActive() { }

		[Address(RVA = "0x1B73478", Offset = "0x1B73478", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001A5A")]
		public bool get_isDetaching() { }

		[Address(RVA = "0x1B73458", Offset = "0x1B73458", Length = "0x10")]
		[Token(Token = "0x6001A57")]
		public bool get_isScheduled() { }

		[Address(RVA = "0x1B73908", Offset = "0x1B73908", Length = "0x6C")]
		[Token(Token = "0x6001A60")]
		private void OnElementAttachToPanelCallback(AttachToPanelEvent evt) { }

		[Address(RVA = "0x1B73974", Offset = "0x1B73974", Length = "0x74")]
		[Token(Token = "0x6001A61")]
		private void OnElementDetachFromPanelCallback(DetachFromPanelEvent evt) { }

		[Address(RVA = "0x1B73B00", Offset = "0x1B73B00", Length = "0x34")]
		[Token(Token = "0x6001A65")]
		internal virtual void OnItemUnscheduled() { }

		[Address(RVA = "0x1B7376C", Offset = "0x1B7376C", Length = "0xEC")]
		[Token(Token = "0x6001A69")]
		public void OnPanelActivate() { }

		[Address(RVA = "0x1B73858", Offset = "0x1B73858", Length = "0xB0")]
		[Token(Token = "0x6001A6A")]
		public void OnPanelDeactivate() { }

		[Address(RVA = "0x1B73B3C", Offset = "0x1B73B3C", Length = "0x8")]
		[Token(Token = "0x6001A67")]
		public override void Pause() { }

		[Address(RVA = "0x1B73B34", Offset = "0x1B73B34", Length = "0x8")]
		[Token(Token = "0x6001A66")]
		public override void Resume() { }

		[Address(RVA = "0x1B736B0", Offset = "0x1B736B0", Length = "0x40")]
		[Token(Token = "0x6001A5E")]
		private void SendActivation() { }

		[Address(RVA = "0x1B736F0", Offset = "0x1B736F0", Length = "0x40")]
		[Token(Token = "0x6001A5F")]
		private void SendDeactivation() { }

		[Address(RVA = "0x1B73450", Offset = "0x1B73450", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001A56")]
		private void set_element(VisualElement value) { }

		[Address(RVA = "0x1B73470", Offset = "0x1B73470", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001A59")]
		private void set_isActive(bool value) { }

		[Address(RVA = "0x1B73480", Offset = "0x1B73480", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001A5B")]
		private void set_isDetaching(bool value) { }

		[Address(RVA = "0x1B73590", Offset = "0x1B73590", Length = "0x120")]
		[Token(Token = "0x6001A5D")]
		private void SetActive(bool action) { }

		[Address(RVA = "0x1B739E8", Offset = "0x1B739E8", Length = "0x8")]
		[Token(Token = "0x6001A62")]
		public override IVisualElementScheduledItem StartingIn(long delayMs) { }

		[Address(RVA = "0x1B739F0", Offset = "0x1B739F0", Length = "0x6C")]
		[Token(Token = "0x6001A63")]
		public override IVisualElementScheduledItem Until(Func<Boolean> stopCondition) { }

	}

	[Token(Token = "0x2000357")]
	public class CustomStyleAccess : ICustomStyle
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C39")]
		private Dictionary<String, StylePropertyValue> m_CustomProperties; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C3A")]
		private float m_DpiScaling; //Field offset: 0x18

		[Address(RVA = "0x1B744FC", Offset = "0x1B744FC", Length = "0x8")]
		[Token(Token = "0x6001A7B")]
		public CustomStyleAccess() { }

		[Address(RVA = "0x1B74020", Offset = "0x1B74020", Length = "0x100")]
		[Token(Token = "0x6001A7A")]
		private static void LogCustomPropertyWarning(string propertyName, StyleValueType valueType, StylePropertyValue customProp) { }

		[Address(RVA = "0x1B73CB4", Offset = "0x1B73CB4", Length = "0xC")]
		[Token(Token = "0x6001A71")]
		public void SetContext(Dictionary<String, StylePropertyValue> customProperties, float dpiScaling) { }

		[Address(RVA = "0x1B73CC0", Offset = "0x1B73CC0", Length = "0x9C")]
		[Token(Token = "0x6001A72")]
		public override bool TryGetValue(CustomStyleProperty<Single> property, out float value) { }

		[Address(RVA = "0x1B73E14", Offset = "0x1B73E14", Length = "0xC0")]
		[Token(Token = "0x6001A73")]
		public override bool TryGetValue(CustomStyleProperty<Int32> property, out int value) { }

		[Address(RVA = "0x1B73ED4", Offset = "0x1B73ED4", Length = "0x14C")]
		[Token(Token = "0x6001A74")]
		public override bool TryGetValue(CustomStyleProperty<Color> property, out Color value) { }

		[Address(RVA = "0x1B74120", Offset = "0x1B74120", Length = "0x10C")]
		[Token(Token = "0x6001A75")]
		public override bool TryGetValue(CustomStyleProperty<Texture2D> property, out Texture2D value) { }

		[Address(RVA = "0x1B7422C", Offset = "0x1B7422C", Length = "0x10C")]
		[Token(Token = "0x6001A76")]
		public override bool TryGetValue(CustomStyleProperty<Sprite> property, out Sprite value) { }

		[Address(RVA = "0x1B74338", Offset = "0x1B74338", Length = "0x10C")]
		[Token(Token = "0x6001A77")]
		public override bool TryGetValue(CustomStyleProperty<VectorImage> property, out VectorImage value) { }

		[Address(RVA = "0x1B74444", Offset = "0x1B74444", Length = "0xB8")]
		[Token(Token = "0x6001A78")]
		public override bool TryGetValue(CustomStyleProperty<String> property, out string value) { }

		[Address(RVA = "0x1B73D5C", Offset = "0x1B73D5C", Length = "0xB8")]
		[Token(Token = "0x6001A79")]
		private bool TryGetValue(string propertyName, StyleValueType valueType, out StylePropertyValue customProp) { }

	}

	[DefaultMember("Item")]
	[Token(Token = "0x2000352")]
	internal struct Hierarchy
	{
		[Token(Token = "0x4000C30")]
		private const string k_InvalidHierarchyChangeMsg = "Cannot modify VisualElement hierarchy during layout calculation"; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C31")]
		private readonly VisualElement m_Owner; //Field offset: 0x0

		[Token(Token = "0x17000719")]
		public int childCount
		{
			[Address(RVA = "0x1B721C0", Offset = "0x1B721C0", Length = "0x50")]
			[Token(Token = "0x6001A48")]
			 get { } //Length: 80
		}

		[Token(Token = "0x17000718")]
		internal List<VisualElement> children
		{
			[Address(RVA = "0x1B72128", Offset = "0x1B72128", Length = "0x18")]
			[Token(Token = "0x6001A3D")]
			internal get { } //Length: 24
		}

		[Token(Token = "0x1700071A")]
		public VisualElement Item
		{
			[Address(RVA = "0x1B732AC", Offset = "0x1B732AC", Length = "0x74")]
			[Token(Token = "0x6001A49")]
			 get { } //Length: 116
		}

		[Token(Token = "0x17000717")]
		public VisualElement parent
		{
			[Address(RVA = "0x1B72110", Offset = "0x1B72110", Length = "0x18")]
			[Token(Token = "0x6001A3C")]
			 get { } //Length: 24
		}

		[Address(RVA = "0x1B72140", Offset = "0x1B72140", Length = "0x8")]
		[Token(Token = "0x6001A3E")]
		internal Hierarchy(VisualElement element) { }

		[Address(RVA = "0x1B72148", Offset = "0x1B72148", Length = "0x78")]
		[Token(Token = "0x6001A3F")]
		public void Add(VisualElement child) { }

		[Address(RVA = "0x1B72FA8", Offset = "0x1B72FA8", Length = "0xB4")]
		[Token(Token = "0x6001A44")]
		internal void BringToFront(VisualElement child) { }

		[Address(RVA = "0x1B73384", Offset = "0x1B73384", Length = "0x18")]
		[Token(Token = "0x6001A4C")]
		public IEnumerable<VisualElement> Children() { }

		[Address(RVA = "0x1B72C10", Offset = "0x1B72C10", Length = "0x398")]
		[Token(Token = "0x6001A43")]
		public void Clear() { }

		[Address(RVA = "0x1B73380", Offset = "0x1B73380", Length = "0x4")]
		[Token(Token = "0x6001A4B")]
		public VisualElement ElementAt(int index) { }

		[Address(RVA = "0x1B733B8", Offset = "0x1B733B8", Length = "0x78")]
		[Token(Token = "0x6001A52")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x1B7339C", Offset = "0x1B7339C", Length = "0x10")]
		[Token(Token = "0x6001A51")]
		public bool Equals(Hierarchy other) { }

		[Address(RVA = "0x1B721C0", Offset = "0x1B721C0", Length = "0x50")]
		[Token(Token = "0x6001A48")]
		public int get_childCount() { }

		[Address(RVA = "0x1B72128", Offset = "0x1B72128", Length = "0x18")]
		[Token(Token = "0x6001A3D")]
		internal List<VisualElement> get_children() { }

		[Address(RVA = "0x1B732AC", Offset = "0x1B732AC", Length = "0x74")]
		[Token(Token = "0x6001A49")]
		public VisualElement get_Item(int key) { }

		[Address(RVA = "0x1B72110", Offset = "0x1B72110", Length = "0x18")]
		[Token(Token = "0x6001A3C")]
		public VisualElement get_parent() { }

		[Address(RVA = "0x1B73430", Offset = "0x1B73430", Length = "0x18")]
		[Token(Token = "0x6001A53")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x1B73320", Offset = "0x1B73320", Length = "0x60")]
		[Token(Token = "0x6001A4A")]
		public int IndexOf(VisualElement element) { }

		[Address(RVA = "0x1B72210", Offset = "0x1B72210", Length = "0x334")]
		[Token(Token = "0x6001A40")]
		public void Insert(int index, VisualElement child) { }

		[Address(RVA = "0x1B7305C", Offset = "0x1B7305C", Length = "0xE8")]
		[Token(Token = "0x6001A47")]
		private void MoveChildElement(VisualElement child, int currentIndex, int nextIndex) { }

		[Address(RVA = "0x1B733AC", Offset = "0x1B733AC", Length = "0xC")]
		[Token(Token = "0x6001A54")]
		public static bool op_Equality(Hierarchy x, Hierarchy y) { }

		[Address(RVA = "0x1B731DC", Offset = "0x1B731DC", Length = "0xD0")]
		[Token(Token = "0x6001A46")]
		internal void PlaceBehind(VisualElement child, VisualElement over) { }

		[Address(RVA = "0x1B72544", Offset = "0x1B72544", Length = "0x164")]
		[Token(Token = "0x6001A4E")]
		private void PutChildAtIndex(VisualElement child, int index) { }

		[Address(RVA = "0x1B72B30", Offset = "0x1B72B30", Length = "0xE0")]
		[Token(Token = "0x6001A50")]
		private void ReleaseChildList() { }

		[Address(RVA = "0x1B72778", Offset = "0x1B72778", Length = "0xEC")]
		[Token(Token = "0x6001A41")]
		public void Remove(VisualElement child) { }

		[Address(RVA = "0x1B72864", Offset = "0x1B72864", Length = "0x250")]
		[Token(Token = "0x6001A42")]
		public void RemoveAt(int index) { }

		[Address(RVA = "0x1B72AB4", Offset = "0x1B72AB4", Length = "0x7C")]
		[Token(Token = "0x6001A4F")]
		private void RemoveChildAtIndex(int index) { }

		[Address(RVA = "0x1B73144", Offset = "0x1B73144", Length = "0x98")]
		[Token(Token = "0x6001A45")]
		internal void SendToBack(VisualElement child) { }

		[Address(RVA = "0x1B726A8", Offset = "0x1B726A8", Length = "0xD0")]
		[Token(Token = "0x6001A4D")]
		private void SetParent(VisualElement value) { }

	}

	[Token(Token = "0x2000350")]
	internal enum MeasureMode
	{
		Undefined = 0,
		Exactly = 1,
		AtMost = 2,
	}

	[Token(Token = "0x2000351")]
	public enum RenderTargetMode
	{
		None = 0,
		NoColorConversion = 1,
		LinearToGamma = 2,
		GammaToLinear = 3,
	}

	[Token(Token = "0x2000356")]
	private class SimpleScheduledItem : VisualElementScheduledItem<Action>
	{

		[Address(RVA = "0x1B73C28", Offset = "0x1B73C28", Length = "0x60")]
		[Token(Token = "0x6001A6F")]
		public SimpleScheduledItem(VisualElement handler, Action updateEvent) { }

		[Address(RVA = "0x1B73C88", Offset = "0x1B73C88", Length = "0x2C")]
		[Token(Token = "0x6001A70")]
		public virtual void PerformTimerUpdate(TimerState state) { }

	}

	[Token(Token = "0x2000355")]
	private class TimerStateScheduledItem : VisualElementScheduledItem<Action`1<TimerState>>
	{

		[Address(RVA = "0x1B73B84", Offset = "0x1B73B84", Length = "0x60")]
		[Token(Token = "0x6001A6D")]
		public TimerStateScheduledItem(VisualElement handler, Action<TimerState> updateEvent) { }

		[Address(RVA = "0x1B73BE4", Offset = "0x1B73BE4", Length = "0x44")]
		[Token(Token = "0x6001A6E")]
		public virtual void PerformTimerUpdate(TimerState state) { }

	}

	[Token(Token = "0x2000358")]
	public class TypeData
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C3B")]
		private readonly Type <type>k__BackingField; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C3C")]
		private string m_FullTypeName; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C3D")]
		private string m_TypeName; //Field offset: 0x20

		[Token(Token = "0x17000720")]
		public string fullTypeName
		{
			[Address(RVA = "0x1B7454C", Offset = "0x1B7454C", Length = "0x48")]
			[Token(Token = "0x6001A7E")]
			 get { } //Length: 72
		}

		[Token(Token = "0x1700071F")]
		public Type type
		{
			[Address(RVA = "0x1B74504", Offset = "0x1B74504", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001A7C")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000721")]
		public string typeName
		{
			[Address(RVA = "0x1B74594", Offset = "0x1B74594", Length = "0x9C")]
			[Token(Token = "0x6001A7F")]
			 get { } //Length: 156
		}

		[Address(RVA = "0x1B7450C", Offset = "0x1B7450C", Length = "0x40")]
		[Token(Token = "0x6001A7D")]
		public TypeData(Type type) { }

		[Address(RVA = "0x1B7454C", Offset = "0x1B7454C", Length = "0x48")]
		[Token(Token = "0x6001A7E")]
		public string get_fullTypeName() { }

		[Address(RVA = "0x1B74504", Offset = "0x1B74504", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001A7C")]
		public Type get_type() { }

		[Address(RVA = "0x1B74594", Offset = "0x1B74594", Length = "0x9C")]
		[Token(Token = "0x6001A7F")]
		public string get_typeName() { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200034E")]
	internal class UxmlFactory : UxmlFactory<VisualElement, UxmlTraits>
	{

		[Address(RVA = "0x1B71700", Offset = "0x1B71700", Length = "0x48")]
		[Token(Token = "0x6001A37")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200034F")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C19")]
		protected UxmlStringAttributeDescription m_Name; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C1A")]
		private UxmlBoolAttributeDescription m_EnabledSelf; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C1B")]
		private UxmlStringAttributeDescription m_ViewDataKey; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C1C")]
		protected UxmlEnumAttributeDescription<PickingMode> m_PickingMode; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C1D")]
		private UxmlStringAttributeDescription m_Tooltip; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000C1E")]
		private UxmlEnumAttributeDescription<UsageHints> m_UsageHints; //Field offset: 0x40
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000C1F")]
		private UxmlIntAttributeDescription <focusIndex>k__BackingField; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000C20")]
		private UxmlIntAttributeDescription m_TabIndex; //Field offset: 0x50
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000C21")]
		private UxmlBoolAttributeDescription <focusable>k__BackingField; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000C22")]
		private UxmlStringAttributeDescription m_Class; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000C23")]
		private UxmlStringAttributeDescription m_ContentContainer; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000C24")]
		private UxmlStringAttributeDescription m_Style; //Field offset: 0x70
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000C25")]
		private UxmlAssetAttributeDescription<Object> m_DataSource; //Field offset: 0x78
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000C26")]
		private UxmlStringAttributeDescription m_DataSourcePath; //Field offset: 0x80

		[Token(Token = "0x17000716")]
		protected UxmlBoolAttributeDescription focusable
		{
			[Address(RVA = "0x1B71750", Offset = "0x1B71750", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001A39")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000715")]
		protected UxmlIntAttributeDescription focusIndex
		{
			[Address(RVA = "0x1B71748", Offset = "0x1B71748", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001A38")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1B71B80", Offset = "0x1B71B80", Length = "0x590")]
		[Token(Token = "0x6001A3B")]
		public UxmlTraits() { }

		[Address(RVA = "0x1B71750", Offset = "0x1B71750", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001A39")]
		protected UxmlBoolAttributeDescription get_focusable() { }

		[Address(RVA = "0x1B71748", Offset = "0x1B71748", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001A38")]
		protected UxmlIntAttributeDescription get_focusIndex() { }

		[Address(RVA = "0x1B71758", Offset = "0x1B71758", Length = "0x428")]
		[Token(Token = "0x6001A3A")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x2000354")]
	private abstract class VisualElementScheduledItem : BaseVisualElementScheduledItem
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C38")]
		public ActionType updateEvent; //Field offset: 0x0

		[Address(RVA = "0x10C26DC", Offset = "0x10C26DC", Length = "0xCC")]
		[Token(Token = "0x6001A6C")]
		public VisualElementScheduledItem`1(VisualElement handler, ActionType upEvent) { }

	}

	[Token(Token = "0x4000BB3")]
	private static uint s_NextId; //Field offset: 0x0
	[Token(Token = "0x4000C05")]
	internal const string k_RootVisualContainerName = "rootVisualContainer"; //Field offset: 0x0
	[Token(Token = "0x4000BC6")]
	private const VisualElementFlags worldTransformInverseDirtyDependencies = 3; //Field offset: 0x0
	[Token(Token = "0x4000BC4")]
	private const VisualElementFlags worldBoundingBoxDirtyDependencies = 25; //Field offset: 0x0
	[Token(Token = "0x4000BB4")]
	private static List<String> s_EmptyClassList; //Field offset: 0x8
	[Token(Token = "0x4000BB5")]
	internal static readonly PropertyName userDataPropertyKey; //Field offset: 0x10
	[Token(Token = "0x4000BB6")]
	public static readonly string disabledUssClassName; //Field offset: 0x18
	[Token(Token = "0x4000BCC")]
	internal static readonly Rect s_InfiniteRect; //Field offset: 0x20
	[Token(Token = "0x4000BDC")]
	private static readonly ProfilerMarker k_GenerateVisualContentMarker; //Field offset: 0x30
	[Token(Token = "0x4000BDE")]
	private static Material s_runtimeMaterial; //Field offset: 0x38
	[Token(Token = "0x4000BE1")]
	internal static readonly BindingId childCountProperty; //Field offset: 0x40
	[Token(Token = "0x4000BE2")]
	internal static readonly BindingId contentRectProperty; //Field offset: 0xD8
	[Token(Token = "0x4000BE3")]
	internal static readonly BindingId dataSourcePathProperty; //Field offset: 0x170
	[Token(Token = "0x4000BE4")]
	internal static readonly BindingId dataSourceProperty; //Field offset: 0x208
	[Token(Token = "0x4000BE5")]
	internal static readonly BindingId disablePlayModeTintProperty; //Field offset: 0x2A0
	[Token(Token = "0x4000BE6")]
	internal static readonly BindingId enabledInHierarchyProperty; //Field offset: 0x338
	[Token(Token = "0x4000BE7")]
	internal static readonly BindingId enabledSelfProperty; //Field offset: 0x3D0
	[Token(Token = "0x4000BE8")]
	internal static readonly BindingId layoutProperty; //Field offset: 0x468
	[Token(Token = "0x4000BE9")]
	internal static readonly BindingId languageDirectionProperty; //Field offset: 0x500
	[Token(Token = "0x4000BEA")]
	internal static readonly BindingId localBoundProperty; //Field offset: 0x598
	[Token(Token = "0x4000BEB")]
	internal static readonly BindingId nameProperty; //Field offset: 0x630
	[Token(Token = "0x4000BEC")]
	internal static readonly BindingId panelProperty; //Field offset: 0x6C8
	[Token(Token = "0x4000BED")]
	internal static readonly BindingId pickingModeProperty; //Field offset: 0x760
	[Token(Token = "0x4000BEE")]
	internal static readonly BindingId styleSheetsProperty; //Field offset: 0x7F8
	[Token(Token = "0x4000BEF")]
	internal static readonly BindingId tooltipProperty; //Field offset: 0x890
	[Token(Token = "0x4000BF0")]
	internal static readonly BindingId usageHintsProperty; //Field offset: 0x928
	[Token(Token = "0x4000BF1")]
	internal static readonly BindingId userDataProperty; //Field offset: 0x9C0
	[Token(Token = "0x4000BF2")]
	internal static readonly BindingId viewDataKeyProperty; //Field offset: 0xA58
	[Token(Token = "0x4000BF3")]
	internal static readonly BindingId visibleProperty; //Field offset: 0xAF0
	[Token(Token = "0x4000BF4")]
	internal static readonly BindingId visualTreeAssetSourceProperty; //Field offset: 0xB88
	[Token(Token = "0x4000BF5")]
	internal static readonly BindingId worldBoundProperty; //Field offset: 0xC20
	[Token(Token = "0x4000BF6")]
	internal static readonly BindingId worldTransformProperty; //Field offset: 0xCB8
	[Token(Token = "0x4000C01")]
	private static uint s_NextParentVersion; //Field offset: 0xD50
	[Token(Token = "0x4000C0D")]
	private static readonly List<VisualElement> s_EmptyList; //Field offset: 0xD58
	[Token(Token = "0x4000C11")]
	internal static CustomStyleAccess s_CustomStyleAccess; //Field offset: 0xD60
	[Token(Token = "0x4000C15")]
	private static readonly Regex s_InternalStyleSheetPath; //Field offset: 0xD68
	[Token(Token = "0x4000C16")]
	internal static readonly PropertyName tooltipPropertyKey; //Field offset: 0xD70
	[Token(Token = "0x4000C17")]
	private static readonly Dictionary<Type, TypeData> s_TypeData; //Field offset: 0xD78
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000BB1")]
	private int <UnityEngine.UIElements.IStylePropertyAnimations.runningAnimationCount>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000BB2")]
	private int <UnityEngine.UIElements.IStylePropertyAnimations.completedAnimationCount>k__BackingField; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000BB7")]
	private string m_Name; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000BB8")]
	private List<String> m_ClassList; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000BB9")]
	private Dictionary<PropertyName, Object> m_PropertyBag; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BBA")]
	internal VisualElementFlags m_Flags; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000BBB")]
	private string m_ViewDataKey; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000BBC")]
	private RenderHints m_RenderHints; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000BBD")]
	internal Rect lastLayout; //Field offset: 0x64
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000BBE")]
	internal Rect lastPseudoPadding; //Field offset: 0x74
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000BBF")]
	internal RenderChainVEData renderChainData; //Field offset: 0x88
	[FieldOffset(Offset = "0x1B8")]
	[Token(Token = "0x4000BC0")]
	internal bool shouldCutRenderChain; //Field offset: 0x1B8
	[FieldOffset(Offset = "0x1C0")]
	[Token(Token = "0x4000BC1")]
	internal UIRenderer uiRenderer; //Field offset: 0x1C0
	[FieldOffset(Offset = "0x1C8")]
	[Token(Token = "0x4000BC2")]
	private Rect m_Layout; //Field offset: 0x1C8
	[FieldOffset(Offset = "0x1D8")]
	[Token(Token = "0x4000BC3")]
	private Rect m_BoundingBox; //Field offset: 0x1D8
	[FieldOffset(Offset = "0x1E8")]
	[Token(Token = "0x4000BC5")]
	private Rect m_WorldBoundingBox; //Field offset: 0x1E8
	[FieldOffset(Offset = "0x1F8")]
	[Token(Token = "0x4000BC7")]
	private Matrix4x4 m_WorldTransformCache; //Field offset: 0x1F8
	[FieldOffset(Offset = "0x238")]
	[Token(Token = "0x4000BC8")]
	private Matrix4x4 m_WorldTransformInverseCache; //Field offset: 0x238
	[FieldOffset(Offset = "0x278")]
	[Token(Token = "0x4000BC9")]
	private Rect m_WorldClip; //Field offset: 0x278
	[FieldOffset(Offset = "0x288")]
	[Token(Token = "0x4000BCA")]
	private Rect m_WorldClipMinusGroup; //Field offset: 0x288
	[FieldOffset(Offset = "0x298")]
	[Token(Token = "0x4000BCB")]
	private bool m_WorldClipIsInfinite; //Field offset: 0x298
	[FieldOffset(Offset = "0x29C")]
	[Token(Token = "0x4000BCD")]
	internal PseudoStates triggerPseudoMask; //Field offset: 0x29C
	[FieldOffset(Offset = "0x2A0")]
	[Token(Token = "0x4000BCE")]
	internal PseudoStates dependencyPseudoMask; //Field offset: 0x2A0
	[FieldOffset(Offset = "0x2A4")]
	[Token(Token = "0x4000BCF")]
	private PseudoStates m_PseudoStates; //Field offset: 0x2A4
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x2A8")]
	[Token(Token = "0x4000BD0")]
	private int <containedPointerIds>k__BackingField; //Field offset: 0x2A8
	[FieldOffset(Offset = "0x2AC")]
	[Token(Token = "0x4000BD1")]
	private PickingMode m_PickingMode; //Field offset: 0x2AC
	[FieldOffset(Offset = "0x2B0")]
	[Token(Token = "0x4000BD2")]
	private LayoutNode m_LayoutNode; //Field offset: 0x2B0
	[FieldOffset(Offset = "0x2E0")]
	[Token(Token = "0x4000BD3")]
	internal ComputedStyle m_Style; //Field offset: 0x2E0
	[FieldOffset(Offset = "0x330")]
	[Token(Token = "0x4000BD4")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleVariableContext variableContext; //Field offset: 0x330
	[FieldOffset(Offset = "0x338")]
	[Token(Token = "0x4000BD5")]
	internal int inheritedStylesHash; //Field offset: 0x338
	[FieldOffset(Offset = "0x33C")]
	[Token(Token = "0x4000BD6")]
	internal readonly uint controlid; //Field offset: 0x33C
	[FieldOffset(Offset = "0x340")]
	[Token(Token = "0x4000BD7")]
	internal int imguiContainerDescendantCount; //Field offset: 0x340
	[FieldOffset(Offset = "0x344")]
	[Token(Token = "0x4000BD8")]
	private bool m_EnabledSelf; //Field offset: 0x344
	[FieldOffset(Offset = "0x348")]
	[Token(Token = "0x4000BD9")]
	private LanguageDirection m_LanguageDirection; //Field offset: 0x348
	[FieldOffset(Offset = "0x34C")]
	[Token(Token = "0x4000BDA")]
	private LanguageDirection m_LocalLanguageDirection; //Field offset: 0x34C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x350")]
	[Token(Token = "0x4000BDB")]
	private Action<MeshGenerationContext> <generateVisualContent>k__BackingField; //Field offset: 0x350
	[FieldOffset(Offset = "0x358")]
	[Token(Token = "0x4000BDD")]
	private RenderTargetMode m_SubRenderTargetMode; //Field offset: 0x358
	[FieldOffset(Offset = "0x360")]
	[Token(Token = "0x4000BDF")]
	private Material m_defaultMaterial; //Field offset: 0x360
	[FieldOffset(Offset = "0x368")]
	[Token(Token = "0x4000BE0")]
	private List<IValueAnimationUpdate> m_RunningAnimations; //Field offset: 0x368
	[FieldOffset(Offset = "0x370")]
	[Token(Token = "0x4000BF7")]
	private object m_DataSource; //Field offset: 0x370
	[FieldOffset(Offset = "0x378")]
	[Token(Token = "0x4000BF8")]
	private PropertyPath m_DataSourcePath; //Field offset: 0x378
	[FieldOffset(Offset = "0x408")]
	[Token(Token = "0x4000BF9")]
	private List<Binding> m_Bindings; //Field offset: 0x408
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x410")]
	[Token(Token = "0x4000BFA")]
	private Type <dataSourceType>k__BackingField; //Field offset: 0x410
	[FieldOffset(Offset = "0x418")]
	[Token(Token = "0x4000BFB")]
	private readonly int m_TrickleDownHandleEventCategories; //Field offset: 0x418
	[FieldOffset(Offset = "0x41C")]
	[Token(Token = "0x4000BFC")]
	private readonly int m_BubbleUpHandleEventCategories; //Field offset: 0x41C
	[FieldOffset(Offset = "0x420")]
	[Token(Token = "0x4000BFD")]
	private int m_BubbleUpEventCallbackCategories; //Field offset: 0x420
	[FieldOffset(Offset = "0x424")]
	[Token(Token = "0x4000BFE")]
	private int m_TrickleDownEventCallbackCategories; //Field offset: 0x424
	[FieldOffset(Offset = "0x428")]
	[Token(Token = "0x4000BFF")]
	private int m_EventInterestSelfCategories; //Field offset: 0x428
	[FieldOffset(Offset = "0x42C")]
	[Token(Token = "0x4000C00")]
	private int m_CachedEventInterestParentCategories; //Field offset: 0x42C
	[FieldOffset(Offset = "0x430")]
	[Token(Token = "0x4000C02")]
	private uint m_NextParentCachedVersion; //Field offset: 0x430
	[FieldOffset(Offset = "0x434")]
	[Token(Token = "0x4000C03")]
	private uint m_NextParentRequiredVersion; //Field offset: 0x434
	[FieldOffset(Offset = "0x438")]
	[Token(Token = "0x4000C04")]
	private VisualElement m_CachedNextParentWithEventInterests; //Field offset: 0x438
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x440")]
	[Token(Token = "0x4000C06")]
	private readonly Hierarchy <hierarchy>k__BackingField; //Field offset: 0x440
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x448")]
	[Token(Token = "0x4000C07")]
	private bool <isRootVisualContainer>k__BackingField; //Field offset: 0x448
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x449")]
	[Token(Token = "0x4000C08")]
	private bool <cacheAsBitmap>k__BackingField; //Field offset: 0x449
	[FieldOffset(Offset = "0x450")]
	[Token(Token = "0x4000C09")]
	private VisualElement m_PhysicalParent; //Field offset: 0x450
	[FieldOffset(Offset = "0x458")]
	[Token(Token = "0x4000C0A")]
	private VisualElement m_LogicalParent; //Field offset: 0x458
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x460")]
	[Token(Token = "0x4000C0B")]
	private Action<VisualElement, Int32> elementAdded; //Field offset: 0x460
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x468")]
	[Token(Token = "0x4000C0C")]
	private Action<VisualElement> elementRemoved; //Field offset: 0x468
	[FieldOffset(Offset = "0x470")]
	[Token(Token = "0x4000C0E")]
	private List<VisualElement> m_Children; //Field offset: 0x470
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x478")]
	[Token(Token = "0x4000C0F")]
	private BaseVisualElementPanel <elementPanel>k__BackingField; //Field offset: 0x478
	[FieldOffset(Offset = "0x480")]
	[Token(Token = "0x4000C10")]
	private VisualTreeAsset m_VisualTreeAssetSource; //Field offset: 0x480
	[FieldOffset(Offset = "0x488")]
	[Token(Token = "0x4000C12")]
	internal InlineStyleAccess inlineStyleAccess; //Field offset: 0x488
	[FieldOffset(Offset = "0x490")]
	[Token(Token = "0x4000C13")]
	internal ResolvedStyleAccess resolvedStyleAccess; //Field offset: 0x490
	[FieldOffset(Offset = "0x498")]
	[Token(Token = "0x4000C14")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<StyleSheet> styleSheetList; //Field offset: 0x498
	[FieldOffset(Offset = "0x4A0")]
	[Token(Token = "0x4000C18")]
	private TypeData m_TypeData; //Field offset: 0x4A0

	[Token(Token = "0x1400002D")]
	internal event Action<VisualElement, Int32> elementAdded
	{
		[Address(RVA = "0x1B6E4AC", Offset = "0x1B6E4AC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60019EB")]
		internal add { } //Length: 176
		[Address(RVA = "0x1B6E55C", Offset = "0x1B6E55C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60019EC")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x1400002E")]
	internal event Action<VisualElement> elementRemoved
	{
		[Address(RVA = "0x1B6E60C", Offset = "0x1B6E60C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60019ED")]
		internal add { } //Length: 176
		[Address(RVA = "0x1B6E6BC", Offset = "0x1B6E6BC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60019EE")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x170006B7")]
	internal bool areAncestorsAndSelfDisplayed
	{
		[Address(RVA = "0x1B62B68", Offset = "0x1B62B68", Length = "0xC")]
		[Token(Token = "0x6001922")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B62B74", Offset = "0x1B62B74", Length = "0x64")]
		[Token(Token = "0x6001923")]
		internal set { } //Length: 100
	}

	[Token(Token = "0x170006CF")]
	internal Rect boundingBox
	{
		[Address(RVA = "0x1B64B04", Offset = "0x1B64B04", Length = "0x3C")]
		[Token(Token = "0x6001947")]
		internal get { } //Length: 60
	}

	[Token(Token = "0x170006E1")]
	internal bool boundingBoxDirtiedSinceLastLayoutPass
	{
		[Address(RVA = "0x1B668AC", Offset = "0x1B668AC", Length = "0xC")]
		[Token(Token = "0x6001966")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B668B8", Offset = "0x1B668B8", Length = "0x20")]
		[Token(Token = "0x6001967")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x170006D1")]
	private Rect boundingBoxInParentSpace
	{
		[Address(RVA = "0x1B64F40", Offset = "0x1B64F40", Length = "0x40")]
		[Token(Token = "0x6001949")]
		private get { } //Length: 64
	}

	[Token(Token = "0x170006BB")]
	public virtual bool canGrabFocus
	{
		[Address(RVA = "0x1B62EF8", Offset = "0x1B62EF8", Length = "0x124")]
		[Token(Token = "0x6001929")]
		 get { } //Length: 292
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x17000708")]
	public int childCount
	{
		[Address(RVA = "0x1B6EA38", Offset = "0x1B6EA38", Length = "0x6C")]
		[Token(Token = "0x60019FC")]
		 get { } //Length: 108
	}

	[Token(Token = "0x170006E6")]
	internal List<String> classList
	{
		[Address(RVA = "0x1B66D40", Offset = "0x1B66D40", Length = "0xB4")]
		[Token(Token = "0x6001973")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 180
	}

	[Token(Token = "0x170006EA")]
	internal ComputedStyle computedStyle
	{
		[Address(RVA = "0x1B5C208", Offset = "0x1B5C208", Length = "0x8")]
		[Token(Token = "0x6001977")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170006E3")]
	internal int containedPointerIds
	{
		[Address(RVA = "0x1B66950", Offset = "0x1B66950", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600196A")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B66958", Offset = "0x1B66958", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600196B")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000705")]
	public override VisualElement contentContainer
	{
		[Address(RVA = "0x1B6E77C", Offset = "0x1B6E77C", Length = "0x4")]
		[Token(Token = "0x60019F3")]
		 get { } //Length: 4
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170006C8")]
	public Rect contentRect
	{
		[Address(RVA = "0x1B645AC", Offset = "0x1B645AC", Length = "0x250")]
		[Token(Token = "0x600193E")]
		 get { } //Length: 592
	}

	[Token(Token = "0x17000711")]
	public ICustomStyle customStyle
	{
		[Address(RVA = "0x1B70798", Offset = "0x1B70798", Length = "0x80")]
		[Token(Token = "0x6001A2A")]
		 get { } //Length: 128
	}

	[CreateProperty]
	[Token(Token = "0x170006F7")]
	public object dataSource
	{
		[Address(RVA = "0x1B6DCD8", Offset = "0x1B6DCD8", Length = "0x8")]
		[Token(Token = "0x60019C2")]
		 get { } //Length: 8
		[Address(RVA = "0x1B6DCE0", Offset = "0x1B6DCE0", Length = "0xB0")]
		[Token(Token = "0x60019C3")]
		 set { } //Length: 176
	}

	[CreateProperty]
	[Token(Token = "0x170006F8")]
	public PropertyPath dataSourcePath
	{
		[Address(RVA = "0x1B6DE0C", Offset = "0x1B6DE0C", Length = "0x10")]
		[Token(Token = "0x60019C4")]
		 get { } //Length: 16
		[Address(RVA = "0x1B6DE1C", Offset = "0x1B6DE1C", Length = "0xE0")]
		[Token(Token = "0x60019C5")]
		 set { } //Length: 224
	}

	[Token(Token = "0x170006F6")]
	internal Material defaultMaterial
	{
		[Address(RVA = "0x1B6AC10", Offset = "0x1B6AC10", Length = "0x8")]
		[Token(Token = "0x60019B7")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000700")]
	internal bool disableClipping
	{
		[Address(RVA = "0x1B6E428", Offset = "0x1B6E428", Length = "0xC")]
		[Token(Token = "0x60019E6")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B6E434", Offset = "0x1B6E434", Length = "0x20")]
		[Token(Token = "0x60019E7")]
		internal set { } //Length: 32
	}

	[CreateProperty]
	[Token(Token = "0x170006BD")]
	public bool disablePlayModeTint
	{
		[Address(RVA = "0x1B631A4", Offset = "0x1B631A4", Length = "0x8")]
		[Token(Token = "0x600192B")]
		 get { } //Length: 8
		[Address(RVA = "0x1B631AC", Offset = "0x1B631AC", Length = "0x4")]
		[Token(Token = "0x600192C")]
		 set { } //Length: 4
	}

	[Token(Token = "0x17000701")]
	internal bool disableRendering
	{
		[Address(RVA = "0x1B6E454", Offset = "0x1B6E454", Length = "0xC")]
		[Token(Token = "0x60019E9")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B6E460", Offset = "0x1B6E460", Length = "0x4C")]
		[Token(Token = "0x60019EA")]
		internal set { } //Length: 76
	}

	[Token(Token = "0x17000703")]
	internal BaseVisualElementPanel elementPanel
	{
		[Address(RVA = "0x1B6E76C", Offset = "0x1B6E76C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60019F0")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
		[Address(RVA = "0x1B6E774", Offset = "0x1B6E774", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60019F1")]
		private set { } //Length: 8
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170006EE")]
	public bool enabledInHierarchy
	{
		[Address(RVA = "0x1B630DC", Offset = "0x1B630DC", Length = "0x10")]
		[Token(Token = "0x600198A")]
		 get { } //Length: 16
	}

	[CreateProperty]
	[Token(Token = "0x170006EF")]
	public bool enabledSelf
	{
		[Address(RVA = "0x1B691D4", Offset = "0x1B691D4", Length = "0x8")]
		[Token(Token = "0x600198B")]
		 get { } //Length: 8
		[Address(RVA = "0x1B67324", Offset = "0x1B67324", Length = "0xA0")]
		[Token(Token = "0x600198C")]
		 set { } //Length: 160
	}

	[Token(Token = "0x170006B9")]
	internal bool enableViewDataPersistence
	{
		[Address(RVA = "0x1B62CC4", Offset = "0x1B62CC4", Length = "0xC")]
		[Token(Token = "0x6001926")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x170006FA")]
	internal int eventInterestParentCategories
	{
		[Address(RVA = "0x1B6E240", Offset = "0x1B6E240", Length = "0x40")]
		[Token(Token = "0x60019D2")]
		internal get { } //Length: 64
	}

	[Token(Token = "0x170006FC")]
	public IExperimentalFeatures experimental
	{
		[Address(RVA = "0x1B6E408", Offset = "0x1B6E408", Length = "0x4")]
		[Token(Token = "0x60019E1")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170006BC")]
	public virtual FocusController focusController
	{
		[Address(RVA = "0x1B630EC", Offset = "0x1B630EC", Length = "0xB0")]
		[Token(Token = "0x600192A")]
		 get { } //Length: 176
	}

	[Token(Token = "0x170006E7")]
	internal string fullTypeName
	{
		[Address(RVA = "0x1B66DF4", Offset = "0x1B66DF4", Length = "0x1C")]
		[Token(Token = "0x6001974")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 28
	}

	[Token(Token = "0x170006F3")]
	public Action<MeshGenerationContext> generateVisualContent
	{
		[Address(RVA = "0x1B695C0", Offset = "0x1B695C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001996")]
		 get { } //Length: 8
		[Address(RVA = "0x1B695C8", Offset = "0x1B695C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001997")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700070D")]
	private bool has3DRotation
	{
		[Address(RVA = "0x1B6F9C4", Offset = "0x1B6F9C4", Length = "0xC0")]
		[Token(Token = "0x6001A15")]
		private get { } //Length: 192
	}

	[Token(Token = "0x1700070B")]
	internal bool has3DTransform
	{
		[Address(RVA = "0x1B6F94C", Offset = "0x1B6F94C", Length = "0x48")]
		[Token(Token = "0x6001A13")]
		internal get { } //Length: 72
	}

	[Token(Token = "0x1700070C")]
	private bool has3DTranslation
	{
		[Address(RVA = "0x1B6F994", Offset = "0x1B6F994", Length = "0x30")]
		[Token(Token = "0x6001A14")]
		private get { } //Length: 48
	}

	[Token(Token = "0x170006B2")]
	internal bool hasCompletedAnimations
	{
		[Address(RVA = "0x1B60A78", Offset = "0x1B60A78", Length = "0xAC")]
		[Token(Token = "0x6001900")]
		internal get { } //Length: 172
	}

	[Token(Token = "0x1700070A")]
	internal bool hasDefaultRotationAndScale
	{
		[Address(RVA = "0x1B6F87C", Offset = "0x1B6F87C", Length = "0xD0")]
		[Token(Token = "0x6001A12")]
		internal get { } //Length: 208
	}

	[Token(Token = "0x170006EB")]
	internal bool hasInlineStyle
	{
		[Address(RVA = "0x1B66F58", Offset = "0x1B66F58", Length = "0x10")]
		[Token(Token = "0x6001978")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x170006B1")]
	internal bool hasRunningAnimations
	{
		[Address(RVA = "0x1B609C8", Offset = "0x1B609C8", Length = "0xAC")]
		[Token(Token = "0x60018FF")]
		internal get { } //Length: 172
	}

	[Token(Token = "0x170006FE")]
	public Hierarchy hierarchy
	{
		[Address(RVA = "0x1B6E410", Offset = "0x1B6E410", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60019E3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006CC")]
	internal bool isBoundingBoxDirty
	{
		[Address(RVA = "0x1B64AA4", Offset = "0x1B64AA4", Length = "0xC")]
		[Token(Token = "0x6001943")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B64AB0", Offset = "0x1B64AB0", Length = "0x20")]
		[Token(Token = "0x6001944")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x170006B6")]
	internal bool isCompositeRoot
	{
		[Address(RVA = "0x1B62B3C", Offset = "0x1B62B3C", Length = "0xC")]
		[Token(Token = "0x6001920")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B62B48", Offset = "0x1B62B48", Length = "0x20")]
		[Token(Token = "0x6001921")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x170006FB")]
	internal bool isEventInterestParentCategoriesDirty
	{
		[Address(RVA = "0x1B6E280", Offset = "0x1B6E280", Length = "0xC")]
		[Token(Token = "0x60019D3")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B6E330", Offset = "0x1B6E330", Length = "0x20")]
		[Token(Token = "0x60019D4")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x170006C4")]
	internal bool isLayoutManual
	{
		[Address(RVA = "0x1B63664", Offset = "0x1B63664", Length = "0xC")]
		[Token(Token = "0x6001937")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B63670", Offset = "0x1B63670", Length = "0x20")]
		[Token(Token = "0x6001938")]
		private set { } //Length: 32
	}

	[Token(Token = "0x170006CB")]
	internal bool isLocalBounds3DDirty
	{
		[Address(RVA = "0x1B64A78", Offset = "0x1B64A78", Length = "0xC")]
		[Token(Token = "0x6001941")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B64A84", Offset = "0x1B64A84", Length = "0x20")]
		[Token(Token = "0x6001942")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x170006ED")]
	private bool isParentEnabledInHierarchy
	{
		[Address(RVA = "0x1B68E80", Offset = "0x1B68E80", Length = "0x60")]
		[Token(Token = "0x6001989")]
		private get { } //Length: 96
	}

	[Token(Token = "0x170006FF")]
	internal bool isRootVisualContainer
	{
		[Address(RVA = "0x1B6E418", Offset = "0x1B6E418", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60019E4")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B6E420", Offset = "0x1B6E420", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60019E5")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170006CD")]
	internal bool isWorldBoundingBoxDirty
	{
		[Address(RVA = "0x1B64AD0", Offset = "0x1B64AD0", Length = "0x20")]
		[Token(Token = "0x6001945")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x170006CE")]
	internal bool isWorldBoundingBoxOrDependenciesDirty
	{
		[Address(RVA = "0x1B64AF0", Offset = "0x1B64AF0", Length = "0x14")]
		[Token(Token = "0x6001946")]
		internal get { } //Length: 20
	}

	[Token(Token = "0x170006DC")]
	internal bool isWorldClipDirty
	{
		[Address(RVA = "0x1B65C74", Offset = "0x1B65C74", Length = "0xC")]
		[Token(Token = "0x600195A")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B65C80", Offset = "0x1B65C80", Length = "0x20")]
		[Token(Token = "0x600195B")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x170006D6")]
	internal bool isWorldTransformDirty
	{
		[Address(RVA = "0x1B654CC", Offset = "0x1B654CC", Length = "0xC")]
		[Token(Token = "0x6001951")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B654D8", Offset = "0x1B654D8", Length = "0x10")]
		[Token(Token = "0x6001952")]
		internal set { } //Length: 16
	}

	[Token(Token = "0x170006D7")]
	internal bool isWorldTransformInverseDirty
	{
		[Address(RVA = "0x1B654E8", Offset = "0x1B654E8", Length = "0x20")]
		[Token(Token = "0x6001953")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x170006D8")]
	internal bool isWorldTransformInverseOrDependenciesDirty
	{
		[Address(RVA = "0x1B65508", Offset = "0x1B65508", Length = "0x10")]
		[Token(Token = "0x6001954")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000707")]
	public VisualElement Item
	{
		[Address(RVA = "0x1B6E9BC", Offset = "0x1B6E9BC", Length = "0x7C")]
		[Token(Token = "0x60019FB")]
		 get { } //Length: 124
	}

	[CreateProperty]
	[Token(Token = "0x170006F0")]
	public LanguageDirection languageDirection
	{
		[Address(RVA = "0x1B692A0", Offset = "0x1B692A0", Length = "0x8")]
		[Token(Token = "0x600198F")]
		 get { } //Length: 8
		[Address(RVA = "0x1B692A8", Offset = "0x1B692A8", Length = "0x90")]
		[Token(Token = "0x6001990")]
		 set { } //Length: 144
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170006C7")]
	public internal Rect layout
	{
		[Address(RVA = "0x1B637AC", Offset = "0x1B637AC", Length = "0x98")]
		[Token(Token = "0x600193B")]
		 get { } //Length: 152
		[Address(RVA = "0x1B63844", Offset = "0x1B63844", Length = "0x7A0")]
		[Token(Token = "0x600193C")]
		internal set { } //Length: 1952
	}

	[Token(Token = "0x170006E9")]
	internal LayoutNode layoutNode
	{
		[Address(RVA = "0x1B5C3D8", Offset = "0x1B5C3D8", Length = "0x8")]
		[Token(Token = "0x6001976")]
		internal get { } //Length: 8
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170006D4")]
	public Rect localBound
	{
		[Address(RVA = "0x1B6548C", Offset = "0x1B6548C", Length = "0x40")]
		[Token(Token = "0x600194F")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170006D2")]
	internal Bounds localBounds3D
	{
		[Address(RVA = "0x1B64FD0", Offset = "0x1B64FD0", Length = "0xA4")]
		[Token(Token = "0x600194C")]
		internal get { } //Length: 164
	}

	[Token(Token = "0x170006F1")]
	internal LanguageDirection localLanguageDirection
	{
		[Address(RVA = "0x1B69438", Offset = "0x1B69438", Length = "0x8")]
		[Token(Token = "0x6001991")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B69338", Offset = "0x1B69338", Length = "0x100")]
		[Token(Token = "0x6001992")]
		internal set { } //Length: 256
	}

	[CreateProperty]
	[Token(Token = "0x170006E5")]
	public string name
	{
		[Address(RVA = "0x1B66C8C", Offset = "0x1B66C8C", Length = "0x8")]
		[Token(Token = "0x6001971")]
		 get { } //Length: 8
		[Address(RVA = "0x1B66C94", Offset = "0x1B66C94", Length = "0xAC")]
		[Token(Token = "0x6001972")]
		 set { } //Length: 172
	}

	[Token(Token = "0x170006CA")]
	internal bool needs3DBounds
	{
		[Address(RVA = "0x1B64A6C", Offset = "0x1B64A6C", Length = "0xC")]
		[Token(Token = "0x6001940")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x170006F9")]
	internal VisualElement nextParentWithEventInterests
	{
		[Address(RVA = "0x1B6E0F0", Offset = "0x1B6E0F0", Length = "0xCC")]
		[Token(Token = "0x60019CF")]
		internal get { } //Length: 204
	}

	[Token(Token = "0x170006C9")]
	protected Rect paddingRect
	{
		[Address(RVA = "0x1B647FC", Offset = "0x1B647FC", Length = "0x258")]
		[Token(Token = "0x600193F")]
		 get { } //Length: 600
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x17000704")]
	public IPanel panel
	{
		[Address(RVA = "0x1B6319C", Offset = "0x1B6319C", Length = "0x8")]
		[Token(Token = "0x60019F2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000702")]
	public VisualElement parent
	{
		[Address(RVA = "0x1B6301C", Offset = "0x1B6301C", Length = "0x8")]
		[Token(Token = "0x60019EF")]
		 get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170006E4")]
	public PickingMode pickingMode
	{
		[Address(RVA = "0x1B66BE0", Offset = "0x1B66BE0", Length = "0x8")]
		[Token(Token = "0x600196F")]
		 get { } //Length: 8
		[Address(RVA = "0x1B66BE8", Offset = "0x1B66BE8", Length = "0xA4")]
		[Token(Token = "0x6001970")]
		 set { } //Length: 164
	}

	[Token(Token = "0x170006BE")]
	internal Color playModeTintColor
	{
		[Address(RVA = "0x1B631B0", Offset = "0x1B631B0", Length = "0x3C")]
		[Token(Token = "0x600192D")]
		internal get { } //Length: 60
	}

	[Token(Token = "0x17000709")]
	private Vector3 positionWithLayout
	{
		[Address(RVA = "0x1B658CC", Offset = "0x1B658CC", Length = "0x48")]
		[Token(Token = "0x6001A10")]
		private get { } //Length: 72
	}

	[Token(Token = "0x170006E2")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal PseudoStates pseudoStates
	{
		[Address(RVA = "0x1B668D8", Offset = "0x1B668D8", Length = "0x8")]
		[Token(Token = "0x6001968")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B668E0", Offset = "0x1B668E0", Length = "0x70")]
		[Token(Token = "0x6001969")]
		internal set { } //Length: 112
	}

	[Token(Token = "0x170006E0")]
	internal bool receivesHierarchyGeometryChangedEvents
	{
		[Address(RVA = "0x1B66880", Offset = "0x1B66880", Length = "0xC")]
		[Token(Token = "0x6001964")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B6688C", Offset = "0x1B6688C", Length = "0x20")]
		[Token(Token = "0x6001965")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x170006D5")]
	internal Rect rect
	{
		[Address(RVA = "0x1B64A54", Offset = "0x1B64A54", Length = "0x18")]
		[Token(Token = "0x6001950")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170006C0")]
	internal RenderHints renderHints
	{
		[Address(RVA = "0x1B63204", Offset = "0x1B63204", Length = "0x8")]
		[Token(Token = "0x6001930")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B632C4", Offset = "0x1B632C4", Length = "0x48")]
		[Token(Token = "0x6001931")]
		internal set { } //Length: 72
	}

	[Token(Token = "0x170006F4")]
	internal bool requireMeasureFunction
	{
		[Address(RVA = "0x1B69C90", Offset = "0x1B69C90", Length = "0xC")]
		[Token(Token = "0x60019A0")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B69C9C", Offset = "0x1B69C9C", Length = "0x88")]
		[Token(Token = "0x60019A1")]
		internal set { } //Length: 136
	}

	[CreateProperty]
	[Token(Token = "0x17000710")]
	public IResolvedStyle resolvedStyle
	{
		[Address(RVA = "0x1B5D3D8", Offset = "0x1B5D3D8", Length = "0x68")]
		[Token(Token = "0x6001A29")]
		 get { } //Length: 104
	}

	[Token(Token = "0x170006C5")]
	public float scaledPixelsPerPoint
	{
		[Address(RVA = "0x1B63690", Offset = "0x1B63690", Length = "0xB0")]
		[Token(Token = "0x6001939")]
		 get { } //Length: 176
	}

	[Obsolete("scaledPixelsPerPoint_noChecks is deprecated. Use scaledPixelsPerPoint instead.")]
	[Token(Token = "0x170006C6")]
	internal float scaledPixelsPerPoint_noChecks
	{
		[Address(RVA = "0x1B63740", Offset = "0x1B63740", Length = "0x6C")]
		[Token(Token = "0x600193A")]
		internal get { } //Length: 108
	}

	[Token(Token = "0x1700070E")]
	public IVisualElementScheduler schedule
	{
		[Address(RVA = "0x1B7062C", Offset = "0x1B7062C", Length = "0x4")]
		[Token(Token = "0x6001A25")]
		 get { } //Length: 4
	}

	[CreateProperty]
	[Token(Token = "0x1700070F")]
	public IStyle style
	{
		[Address(RVA = "0x1B63524", Offset = "0x1B63524", Length = "0x68")]
		[Token(Token = "0x6001A28")]
		 get { } //Length: 104
	}

	[Token(Token = "0x170006B5")]
	internal IStylePropertyAnimations styleAnimation
	{
		[Address(RVA = "0x1B60A74", Offset = "0x1B60A74", Length = "0x4")]
		[Token(Token = "0x6001906")]
		internal get { } //Length: 4
	}

	[Token(Token = "0x170006EC")]
	internal bool styleInitialized
	{
		[Address(RVA = "0x1B66F68", Offset = "0x1B66F68", Length = "0xC")]
		[Token(Token = "0x6001979")]
		internal get { } //Length: 12
		[Address(RVA = "0x1B66F74", Offset = "0x1B66F74", Length = "0x20")]
		[Token(Token = "0x600197A")]
		internal set { } //Length: 32
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x17000712")]
	public VisualElementStyleSheetSet styleSheets
	{
		[Address(RVA = "0x1B70818", Offset = "0x1B70818", Length = "0x20")]
		[Token(Token = "0x6001A2B")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170006F5")]
	internal RenderTargetMode subRenderTargetMode
	{
		[Address(RVA = "0x1B6AC08", Offset = "0x1B6AC08", Length = "0x8")]
		[Token(Token = "0x60019B6")]
		internal get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x17000713")]
	public string tooltip
	{
		[Address(RVA = "0x1B67650", Offset = "0x1B67650", Length = "0x88")]
		[Token(Token = "0x6001A32")]
		 get { } //Length: 136
		[Address(RVA = "0x1B70A70", Offset = "0x1B70A70", Length = "0x18C")]
		[Token(Token = "0x6001A33")]
		 set { } //Length: 396
	}

	[Token(Token = "0x170006C1")]
	public ITransform transform
	{
		[Address(RVA = "0x1B6331C", Offset = "0x1B6331C", Length = "0x4")]
		[Token(Token = "0x6001933")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000714")]
	private TypeData typeData
	{
		[Address(RVA = "0x1B66E10", Offset = "0x1B66E10", Length = "0x12C")]
		[Token(Token = "0x6001A34")]
		private get { } //Length: 300
	}

	[Token(Token = "0x170006E8")]
	internal string typeName
	{
		[Address(RVA = "0x1B66F3C", Offset = "0x1B66F3C", Length = "0x1C")]
		[Token(Token = "0x6001975")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 28
	}

	[Token(Token = "0x170006FD")]
	private override ITransitionAnimations UnityEngine.UIElements.IExperimentalFeatures.animation
	{
		[Address(RVA = "0x1B6E40C", Offset = "0x1B6E40C", Length = "0x4")]
		[Token(Token = "0x60019E2")]
		private get { } //Length: 4
	}

	[Token(Token = "0x17000661")]
	private override Align UnityEngine.UIElements.IResolvedStyle.alignContent
	{
		[Address(RVA = "0x1B5D330", Offset = "0x1B5D330", Length = "0xA8")]
		[Token(Token = "0x60018AF")]
		private get { } //Length: 168
	}

	[Token(Token = "0x17000662")]
	private override Align UnityEngine.UIElements.IResolvedStyle.alignItems
	{
		[Address(RVA = "0x1B5D440", Offset = "0x1B5D440", Length = "0xAC")]
		[Token(Token = "0x60018B0")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000663")]
	private override Align UnityEngine.UIElements.IResolvedStyle.alignSelf
	{
		[Address(RVA = "0x1B5D4EC", Offset = "0x1B5D4EC", Length = "0xAC")]
		[Token(Token = "0x60018B1")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000664")]
	private override Color UnityEngine.UIElements.IResolvedStyle.backgroundColor
	{
		[Address(RVA = "0x1B5D598", Offset = "0x1B5D598", Length = "0xAC")]
		[Token(Token = "0x60018B2")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000665")]
	private override Background UnityEngine.UIElements.IResolvedStyle.backgroundImage
	{
		[Address(RVA = "0x1B5D644", Offset = "0x1B5D644", Length = "0xC8")]
		[Token(Token = "0x60018B3")]
		private get { } //Length: 200
	}

	[Token(Token = "0x17000666")]
	private override BackgroundPosition UnityEngine.UIElements.IResolvedStyle.backgroundPositionX
	{
		[Address(RVA = "0x1B5D70C", Offset = "0x1B5D70C", Length = "0xB4")]
		[Token(Token = "0x60018B4")]
		private get { } //Length: 180
	}

	[Token(Token = "0x17000667")]
	private override BackgroundPosition UnityEngine.UIElements.IResolvedStyle.backgroundPositionY
	{
		[Address(RVA = "0x1B5D7C0", Offset = "0x1B5D7C0", Length = "0xB4")]
		[Token(Token = "0x60018B5")]
		private get { } //Length: 180
	}

	[Token(Token = "0x17000668")]
	private override BackgroundRepeat UnityEngine.UIElements.IResolvedStyle.backgroundRepeat
	{
		[Address(RVA = "0x1B5D874", Offset = "0x1B5D874", Length = "0xAC")]
		[Token(Token = "0x60018B6")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000669")]
	private override BackgroundSize UnityEngine.UIElements.IResolvedStyle.backgroundSize
	{
		[Address(RVA = "0x1B5D920", Offset = "0x1B5D920", Length = "0xD0")]
		[Token(Token = "0x60018B7")]
		private get { } //Length: 208
	}

	[Token(Token = "0x1700066A")]
	private override Color UnityEngine.UIElements.IResolvedStyle.borderBottomColor
	{
		[Address(RVA = "0x1B5D9F0", Offset = "0x1B5D9F0", Length = "0xAC")]
		[Token(Token = "0x60018B8")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700066B")]
	private override float UnityEngine.UIElements.IResolvedStyle.borderBottomLeftRadius
	{
		[Address(RVA = "0x1B5DA9C", Offset = "0x1B5DA9C", Length = "0xAC")]
		[Token(Token = "0x60018B9")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700066C")]
	private override float UnityEngine.UIElements.IResolvedStyle.borderBottomRightRadius
	{
		[Address(RVA = "0x1B5DB48", Offset = "0x1B5DB48", Length = "0xAC")]
		[Token(Token = "0x60018BA")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700066D")]
	private override float UnityEngine.UIElements.IResolvedStyle.borderBottomWidth
	{
		[Address(RVA = "0x1B5DBF4", Offset = "0x1B5DBF4", Length = "0xAC")]
		[Token(Token = "0x60018BB")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700066E")]
	private override Color UnityEngine.UIElements.IResolvedStyle.borderLeftColor
	{
		[Address(RVA = "0x1B5DCA0", Offset = "0x1B5DCA0", Length = "0xAC")]
		[Token(Token = "0x60018BC")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700066F")]
	private override float UnityEngine.UIElements.IResolvedStyle.borderLeftWidth
	{
		[Address(RVA = "0x1B5DD4C", Offset = "0x1B5DD4C", Length = "0xAC")]
		[Token(Token = "0x60018BD")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000670")]
	private override Color UnityEngine.UIElements.IResolvedStyle.borderRightColor
	{
		[Address(RVA = "0x1B5DDF8", Offset = "0x1B5DDF8", Length = "0xAC")]
		[Token(Token = "0x60018BE")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000671")]
	private override float UnityEngine.UIElements.IResolvedStyle.borderRightWidth
	{
		[Address(RVA = "0x1B5DEA4", Offset = "0x1B5DEA4", Length = "0xAC")]
		[Token(Token = "0x60018BF")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000672")]
	private override Color UnityEngine.UIElements.IResolvedStyle.borderTopColor
	{
		[Address(RVA = "0x1B5DF50", Offset = "0x1B5DF50", Length = "0xAC")]
		[Token(Token = "0x60018C0")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000673")]
	private override float UnityEngine.UIElements.IResolvedStyle.borderTopLeftRadius
	{
		[Address(RVA = "0x1B5DFFC", Offset = "0x1B5DFFC", Length = "0xAC")]
		[Token(Token = "0x60018C1")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000674")]
	private override float UnityEngine.UIElements.IResolvedStyle.borderTopRightRadius
	{
		[Address(RVA = "0x1B5E0A8", Offset = "0x1B5E0A8", Length = "0xAC")]
		[Token(Token = "0x60018C2")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000675")]
	private override float UnityEngine.UIElements.IResolvedStyle.borderTopWidth
	{
		[Address(RVA = "0x1B5E154", Offset = "0x1B5E154", Length = "0xAC")]
		[Token(Token = "0x60018C3")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000676")]
	private override float UnityEngine.UIElements.IResolvedStyle.bottom
	{
		[Address(RVA = "0x1B5E200", Offset = "0x1B5E200", Length = "0xAC")]
		[Token(Token = "0x60018C4")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000677")]
	private override Color UnityEngine.UIElements.IResolvedStyle.color
	{
		[Address(RVA = "0x1B5E2AC", Offset = "0x1B5E2AC", Length = "0xAC")]
		[Token(Token = "0x60018C5")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000678")]
	private override DisplayStyle UnityEngine.UIElements.IResolvedStyle.display
	{
		[Address(RVA = "0x1B5E358", Offset = "0x1B5E358", Length = "0xAC")]
		[Token(Token = "0x60018C6")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000679")]
	private override StyleFloat UnityEngine.UIElements.IResolvedStyle.flexBasis
	{
		[Address(RVA = "0x1B5E404", Offset = "0x1B5E404", Length = "0xAC")]
		[Token(Token = "0x60018C7")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700067A")]
	private override FlexDirection UnityEngine.UIElements.IResolvedStyle.flexDirection
	{
		[Address(RVA = "0x1B5E4B0", Offset = "0x1B5E4B0", Length = "0xAC")]
		[Token(Token = "0x60018C8")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700067B")]
	private override float UnityEngine.UIElements.IResolvedStyle.flexGrow
	{
		[Address(RVA = "0x1B5E55C", Offset = "0x1B5E55C", Length = "0xAC")]
		[Token(Token = "0x60018C9")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700067C")]
	private override float UnityEngine.UIElements.IResolvedStyle.flexShrink
	{
		[Address(RVA = "0x1B5E608", Offset = "0x1B5E608", Length = "0xAC")]
		[Token(Token = "0x60018CA")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700067D")]
	private override Wrap UnityEngine.UIElements.IResolvedStyle.flexWrap
	{
		[Address(RVA = "0x1B5E6B4", Offset = "0x1B5E6B4", Length = "0xAC")]
		[Token(Token = "0x60018CB")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700067E")]
	private override float UnityEngine.UIElements.IResolvedStyle.fontSize
	{
		[Address(RVA = "0x1B5E760", Offset = "0x1B5E760", Length = "0xAC")]
		[Token(Token = "0x60018CC")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700067F")]
	private override float UnityEngine.UIElements.IResolvedStyle.height
	{
		[Address(RVA = "0x1B5E80C", Offset = "0x1B5E80C", Length = "0xAC")]
		[Token(Token = "0x60018CD")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000680")]
	private override Justify UnityEngine.UIElements.IResolvedStyle.justifyContent
	{
		[Address(RVA = "0x1B5E8B8", Offset = "0x1B5E8B8", Length = "0xAC")]
		[Token(Token = "0x60018CE")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000681")]
	private override float UnityEngine.UIElements.IResolvedStyle.left
	{
		[Address(RVA = "0x1B5E964", Offset = "0x1B5E964", Length = "0xAC")]
		[Token(Token = "0x60018CF")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000682")]
	private override float UnityEngine.UIElements.IResolvedStyle.letterSpacing
	{
		[Address(RVA = "0x1B5EA10", Offset = "0x1B5EA10", Length = "0xAC")]
		[Token(Token = "0x60018D0")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000683")]
	private override float UnityEngine.UIElements.IResolvedStyle.marginBottom
	{
		[Address(RVA = "0x1B5EABC", Offset = "0x1B5EABC", Length = "0xAC")]
		[Token(Token = "0x60018D1")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000684")]
	private override float UnityEngine.UIElements.IResolvedStyle.marginLeft
	{
		[Address(RVA = "0x1B5EB68", Offset = "0x1B5EB68", Length = "0xAC")]
		[Token(Token = "0x60018D2")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000685")]
	private override float UnityEngine.UIElements.IResolvedStyle.marginRight
	{
		[Address(RVA = "0x1B5EC14", Offset = "0x1B5EC14", Length = "0xAC")]
		[Token(Token = "0x60018D3")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000686")]
	private override float UnityEngine.UIElements.IResolvedStyle.marginTop
	{
		[Address(RVA = "0x1B5ECC0", Offset = "0x1B5ECC0", Length = "0xAC")]
		[Token(Token = "0x60018D4")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000687")]
	private override StyleFloat UnityEngine.UIElements.IResolvedStyle.maxHeight
	{
		[Address(RVA = "0x1B5ED6C", Offset = "0x1B5ED6C", Length = "0xAC")]
		[Token(Token = "0x60018D5")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000688")]
	private override StyleFloat UnityEngine.UIElements.IResolvedStyle.maxWidth
	{
		[Address(RVA = "0x1B5EE18", Offset = "0x1B5EE18", Length = "0xAC")]
		[Token(Token = "0x60018D6")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000689")]
	private override StyleFloat UnityEngine.UIElements.IResolvedStyle.minHeight
	{
		[Address(RVA = "0x1B5EEC4", Offset = "0x1B5EEC4", Length = "0xAC")]
		[Token(Token = "0x60018D7")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700068A")]
	private override StyleFloat UnityEngine.UIElements.IResolvedStyle.minWidth
	{
		[Address(RVA = "0x1B5EF70", Offset = "0x1B5EF70", Length = "0xAC")]
		[Token(Token = "0x60018D8")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700068B")]
	private override float UnityEngine.UIElements.IResolvedStyle.opacity
	{
		[Address(RVA = "0x1B5F01C", Offset = "0x1B5F01C", Length = "0xAC")]
		[Token(Token = "0x60018D9")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700068C")]
	private override float UnityEngine.UIElements.IResolvedStyle.paddingBottom
	{
		[Address(RVA = "0x1B5F0C8", Offset = "0x1B5F0C8", Length = "0xAC")]
		[Token(Token = "0x60018DA")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700068D")]
	private override float UnityEngine.UIElements.IResolvedStyle.paddingLeft
	{
		[Address(RVA = "0x1B5F174", Offset = "0x1B5F174", Length = "0xAC")]
		[Token(Token = "0x60018DB")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700068E")]
	private override float UnityEngine.UIElements.IResolvedStyle.paddingRight
	{
		[Address(RVA = "0x1B5F220", Offset = "0x1B5F220", Length = "0xAC")]
		[Token(Token = "0x60018DC")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700068F")]
	private override float UnityEngine.UIElements.IResolvedStyle.paddingTop
	{
		[Address(RVA = "0x1B5F2CC", Offset = "0x1B5F2CC", Length = "0xAC")]
		[Token(Token = "0x60018DD")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000690")]
	private override Position UnityEngine.UIElements.IResolvedStyle.position
	{
		[Address(RVA = "0x1B5F378", Offset = "0x1B5F378", Length = "0xAC")]
		[Token(Token = "0x60018DE")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000691")]
	private override float UnityEngine.UIElements.IResolvedStyle.right
	{
		[Address(RVA = "0x1B5F424", Offset = "0x1B5F424", Length = "0xAC")]
		[Token(Token = "0x60018DF")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000692")]
	private override Rotate UnityEngine.UIElements.IResolvedStyle.rotate
	{
		[Address(RVA = "0x1B5F4D0", Offset = "0x1B5F4D0", Length = "0xD0")]
		[Token(Token = "0x60018E0")]
		private get { } //Length: 208
	}

	[Token(Token = "0x17000693")]
	private override Scale UnityEngine.UIElements.IResolvedStyle.scale
	{
		[Address(RVA = "0x1B5F5A0", Offset = "0x1B5F5A0", Length = "0xAC")]
		[Token(Token = "0x60018E1")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000694")]
	private override TextOverflow UnityEngine.UIElements.IResolvedStyle.textOverflow
	{
		[Address(RVA = "0x1B5F64C", Offset = "0x1B5F64C", Length = "0xAC")]
		[Token(Token = "0x60018E2")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000695")]
	private override float UnityEngine.UIElements.IResolvedStyle.top
	{
		[Address(RVA = "0x1B5F6F8", Offset = "0x1B5F6F8", Length = "0xAC")]
		[Token(Token = "0x60018E3")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000696")]
	private override Vector3 UnityEngine.UIElements.IResolvedStyle.transformOrigin
	{
		[Address(RVA = "0x1B5F7A4", Offset = "0x1B5F7A4", Length = "0xAC")]
		[Token(Token = "0x60018E4")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000697")]
	private override IEnumerable<TimeValue> UnityEngine.UIElements.IResolvedStyle.transitionDelay
	{
		[Address(RVA = "0x1B5F850", Offset = "0x1B5F850", Length = "0xAC")]
		[Token(Token = "0x60018E5")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000698")]
	private override IEnumerable<TimeValue> UnityEngine.UIElements.IResolvedStyle.transitionDuration
	{
		[Address(RVA = "0x1B5F8FC", Offset = "0x1B5F8FC", Length = "0xAC")]
		[Token(Token = "0x60018E6")]
		private get { } //Length: 172
	}

	[Token(Token = "0x17000699")]
	private override IEnumerable<StylePropertyName> UnityEngine.UIElements.IResolvedStyle.transitionProperty
	{
		[Address(RVA = "0x1B5F9A8", Offset = "0x1B5F9A8", Length = "0xAC")]
		[Token(Token = "0x60018E7")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700069A")]
	private override IEnumerable<EasingFunction> UnityEngine.UIElements.IResolvedStyle.transitionTimingFunction
	{
		[Address(RVA = "0x1B5FA54", Offset = "0x1B5FA54", Length = "0xAC")]
		[Token(Token = "0x60018E8")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700069B")]
	private override Vector3 UnityEngine.UIElements.IResolvedStyle.translate
	{
		[Address(RVA = "0x1B5FB00", Offset = "0x1B5FB00", Length = "0xAC")]
		[Token(Token = "0x60018E9")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700069C")]
	private override Color UnityEngine.UIElements.IResolvedStyle.unityBackgroundImageTintColor
	{
		[Address(RVA = "0x1B5FBAC", Offset = "0x1B5FBAC", Length = "0xAC")]
		[Token(Token = "0x60018EA")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700069D")]
	private override EditorTextRenderingMode UnityEngine.UIElements.IResolvedStyle.unityEditorTextRenderingMode
	{
		[Address(RVA = "0x1B5FC58", Offset = "0x1B5FC58", Length = "0xAC")]
		[Token(Token = "0x60018EB")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700069E")]
	private override Font UnityEngine.UIElements.IResolvedStyle.unityFont
	{
		[Address(RVA = "0x1B5FD04", Offset = "0x1B5FD04", Length = "0xAC")]
		[Token(Token = "0x60018EC")]
		private get { } //Length: 172
	}

	[Token(Token = "0x1700069F")]
	private override FontDefinition UnityEngine.UIElements.IResolvedStyle.unityFontDefinition
	{
		[Address(RVA = "0x1B5FDB0", Offset = "0x1B5FDB0", Length = "0xAC")]
		[Token(Token = "0x60018ED")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006A0")]
	private override FontStyle UnityEngine.UIElements.IResolvedStyle.unityFontStyleAndWeight
	{
		[Address(RVA = "0x1B5FE5C", Offset = "0x1B5FE5C", Length = "0xAC")]
		[Token(Token = "0x60018EE")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006A1")]
	private override float UnityEngine.UIElements.IResolvedStyle.unityParagraphSpacing
	{
		[Address(RVA = "0x1B5FF08", Offset = "0x1B5FF08", Length = "0xAC")]
		[Token(Token = "0x60018EF")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006A2")]
	private override int UnityEngine.UIElements.IResolvedStyle.unitySliceBottom
	{
		[Address(RVA = "0x1B5FFB4", Offset = "0x1B5FFB4", Length = "0xAC")]
		[Token(Token = "0x60018F0")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006A3")]
	private override int UnityEngine.UIElements.IResolvedStyle.unitySliceLeft
	{
		[Address(RVA = "0x1B60060", Offset = "0x1B60060", Length = "0xAC")]
		[Token(Token = "0x60018F1")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006A4")]
	private override int UnityEngine.UIElements.IResolvedStyle.unitySliceRight
	{
		[Address(RVA = "0x1B6010C", Offset = "0x1B6010C", Length = "0xAC")]
		[Token(Token = "0x60018F2")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006A5")]
	private override float UnityEngine.UIElements.IResolvedStyle.unitySliceScale
	{
		[Address(RVA = "0x1B601B8", Offset = "0x1B601B8", Length = "0xAC")]
		[Token(Token = "0x60018F3")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006A6")]
	private override int UnityEngine.UIElements.IResolvedStyle.unitySliceTop
	{
		[Address(RVA = "0x1B60264", Offset = "0x1B60264", Length = "0xAC")]
		[Token(Token = "0x60018F4")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006A7")]
	private override SliceType UnityEngine.UIElements.IResolvedStyle.unitySliceType
	{
		[Address(RVA = "0x1B60310", Offset = "0x1B60310", Length = "0xAC")]
		[Token(Token = "0x60018F5")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006A8")]
	private override TextAnchor UnityEngine.UIElements.IResolvedStyle.unityTextAlign
	{
		[Address(RVA = "0x1B603BC", Offset = "0x1B603BC", Length = "0xAC")]
		[Token(Token = "0x60018F6")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006A9")]
	private override TextGeneratorType UnityEngine.UIElements.IResolvedStyle.unityTextGenerator
	{
		[Address(RVA = "0x1B60468", Offset = "0x1B60468", Length = "0xAC")]
		[Token(Token = "0x60018F7")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006AA")]
	private override Color UnityEngine.UIElements.IResolvedStyle.unityTextOutlineColor
	{
		[Address(RVA = "0x1B60514", Offset = "0x1B60514", Length = "0xAC")]
		[Token(Token = "0x60018F8")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006AB")]
	private override float UnityEngine.UIElements.IResolvedStyle.unityTextOutlineWidth
	{
		[Address(RVA = "0x1B605C0", Offset = "0x1B605C0", Length = "0xAC")]
		[Token(Token = "0x60018F9")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006AC")]
	private override TextOverflowPosition UnityEngine.UIElements.IResolvedStyle.unityTextOverflowPosition
	{
		[Address(RVA = "0x1B6066C", Offset = "0x1B6066C", Length = "0xAC")]
		[Token(Token = "0x60018FA")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006AD")]
	private override Visibility UnityEngine.UIElements.IResolvedStyle.visibility
	{
		[Address(RVA = "0x1B60718", Offset = "0x1B60718", Length = "0xAC")]
		[Token(Token = "0x60018FB")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006AE")]
	private override WhiteSpace UnityEngine.UIElements.IResolvedStyle.whiteSpace
	{
		[Address(RVA = "0x1B607C4", Offset = "0x1B607C4", Length = "0xAC")]
		[Token(Token = "0x60018FC")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006AF")]
	private override float UnityEngine.UIElements.IResolvedStyle.width
	{
		[Address(RVA = "0x1B60870", Offset = "0x1B60870", Length = "0xAC")]
		[Token(Token = "0x60018FD")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006B0")]
	private override float UnityEngine.UIElements.IResolvedStyle.wordSpacing
	{
		[Address(RVA = "0x1B6091C", Offset = "0x1B6091C", Length = "0xAC")]
		[Token(Token = "0x60018FE")]
		private get { } //Length: 172
	}

	[Token(Token = "0x170006B4")]
	private override int UnityEngine.UIElements.IStylePropertyAnimations.completedAnimationCount
	{
		[Address(RVA = "0x1B60B34", Offset = "0x1B60B34", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001903")]
		private get { } //Length: 8
		[Address(RVA = "0x1B60B3C", Offset = "0x1B60B3C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001904")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170006B3")]
	private override int UnityEngine.UIElements.IStylePropertyAnimations.runningAnimationCount
	{
		[Address(RVA = "0x1B60B24", Offset = "0x1B60B24", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001901")]
		private get { } //Length: 8
		[Address(RVA = "0x1B60B2C", Offset = "0x1B60B2C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001902")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170006C2")]
	private override Vector3 UnityEngine.UIElements.ITransform.position
	{
		[Address(RVA = "0x1B63320", Offset = "0x1B63320", Length = "0xAC")]
		[Token(Token = "0x6001934")]
		private get { } //Length: 172
		[Address(RVA = "0x1B633CC", Offset = "0x1B633CC", Length = "0x158")]
		[Token(Token = "0x6001935")]
		private set { } //Length: 344
	}

	[Token(Token = "0x170006C3")]
	private override Vector3 UnityEngine.UIElements.ITransform.scale
	{
		[Address(RVA = "0x1B6358C", Offset = "0x1B6358C", Length = "0xD8")]
		[Token(Token = "0x6001936")]
		private get { } //Length: 216
	}

	[CreateProperty]
	[Token(Token = "0x170006BF")]
	public UsageHints usageHints
	{
		[Address(RVA = "0x1B631EC", Offset = "0x1B631EC", Length = "0x18")]
		[Token(Token = "0x600192E")]
		 get { } //Length: 24
		[Address(RVA = "0x1B6320C", Offset = "0x1B6320C", Length = "0xB8")]
		[Token(Token = "0x600192F")]
		 set { } //Length: 184
	}

	[CreateProperty]
	[Token(Token = "0x170006BA")]
	public object userData
	{
		[Address(RVA = "0x1B62CD0", Offset = "0x1B62CD0", Length = "0xA8")]
		[Token(Token = "0x6001927")]
		 get { } //Length: 168
		[Address(RVA = "0x1B62D78", Offset = "0x1B62D78", Length = "0xC8")]
		[Token(Token = "0x6001928")]
		 set { } //Length: 200
	}

	[CreateProperty]
	[Token(Token = "0x170006B8")]
	public string viewDataKey
	{
		[Address(RVA = "0x1B62C00", Offset = "0x1B62C00", Length = "0x8")]
		[Token(Token = "0x6001924")]
		 get { } //Length: 8
		[Address(RVA = "0x1B62C08", Offset = "0x1B62C08", Length = "0xBC")]
		[Token(Token = "0x6001925")]
		 set { } //Length: 188
	}

	[CreateProperty]
	[Token(Token = "0x170006F2")]
	public bool visible
	{
		[Address(RVA = "0x1B63024", Offset = "0x1B63024", Length = "0xB8")]
		[Token(Token = "0x6001993")]
		 get { } //Length: 184
		[Address(RVA = "0x1B69440", Offset = "0x1B69440", Length = "0x15C")]
		[Token(Token = "0x6001994")]
		 set { } //Length: 348
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x17000706")]
	public internal VisualTreeAsset visualTreeAssetSource
	{
		[Address(RVA = "0x1B6E780", Offset = "0x1B6E780", Length = "0x8")]
		[Token(Token = "0x60019F4")]
		 get { } //Length: 8
		[Address(RVA = "0x1B6E788", Offset = "0x1B6E788", Length = "0x8")]
		[Token(Token = "0x60019F5")]
		internal set { } //Length: 8
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170006D3")]
	public Rect worldBound
	{
		[Address(RVA = "0x1B653D0", Offset = "0x1B653D0", Length = "0xBC")]
		[Token(Token = "0x600194E")]
		 get { } //Length: 188
	}

	[Token(Token = "0x170006D0")]
	internal Rect worldBoundingBox
	{
		[Address(RVA = "0x1B64E0C", Offset = "0x1B64E0C", Length = "0x44")]
		[Token(Token = "0x6001948")]
		internal get { } //Length: 68
	}

	[Token(Token = "0x170006DD")]
	internal Rect worldClip
	{
		[Address(RVA = "0x1B65CA0", Offset = "0x1B65CA0", Length = "0x3C")]
		[Token(Token = "0x600195C")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 60
	}

	[Token(Token = "0x170006DF")]
	internal bool worldClipIsInfinite
	{
		[Address(RVA = "0x1B66010", Offset = "0x1B66010", Length = "0x30")]
		[Token(Token = "0x600195E")]
		internal get { } //Length: 48
	}

	[Token(Token = "0x170006DE")]
	internal Rect worldClipMinusGroup
	{
		[Address(RVA = "0x1B65FD4", Offset = "0x1B65FD4", Length = "0x3C")]
		[Token(Token = "0x600195D")]
		internal get { } //Length: 60
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170006D9")]
	public Matrix4x4 worldTransform
	{
		[Address(RVA = "0x1B65518", Offset = "0x1B65518", Length = "0x40")]
		[Token(Token = "0x6001955")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170006DB")]
	internal Matrix4x4 worldTransformInverse
	{
		[Address(RVA = "0x1B6584C", Offset = "0x1B6584C", Length = "0x28")]
		[Token(Token = "0x6001957")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x170006DA")]
	internal Matrix4x4 worldTransformRef
	{
		[Address(RVA = "0x1B64FAC", Offset = "0x1B64FAC", Length = "0x24")]
		[Token(Token = "0x6001956")]
		internal get { } //Length: 36
	}

	[Address(RVA = "0x1B70BFC", Offset = "0x1B70BFC", Length = "0xB04")]
	[Token(Token = "0x6001A35")]
	private static VisualElement() { }

	[Address(RVA = "0x1B66FD8", Offset = "0x1B66FD8", Length = "0x34C")]
	[Token(Token = "0x600197C")]
	public VisualElement() { }

	[Address(RVA = "0x1B70318", Offset = "0x1B70318", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6001A36")]
	internal static bool <CalculateConservativeBounds>g__IsNaN|732_0(Vector3 v) { }

	[Address(RVA = "0x1B6E790", Offset = "0x1B6E790", Length = "0xB0")]
	[Token(Token = "0x60019F6")]
	public void Add(VisualElement child) { }

	[Address(RVA = "0x1B6E4AC", Offset = "0x1B6E4AC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60019EB")]
	internal void add_elementAdded(Action<VisualElement, Int32> value) { }

	[Address(RVA = "0x1B6E60C", Offset = "0x1B6E60C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60019ED")]
	internal void add_elementRemoved(Action<VisualElement> value) { }

	[Address(RVA = "0x1B6E218", Offset = "0x1B6E218", Length = "0x28")]
	[Token(Token = "0x60019D1")]
	internal void AddEventCallbackCategories(int eventCategories, TrickleDown trickleDown) { }

	[Address(RVA = "0x1B70838", Offset = "0x1B70838", Length = "0x238")]
	[Token(Token = "0x6001A2C")]
	internal void AddStyleSheetPath(string sheetPath) { }

	[Address(RVA = "0x1B68FFC", Offset = "0x1B68FFC", Length = "0x1CC")]
	[Token(Token = "0x60019AB")]
	public void AddToClassList(string className) { }

	[Address(RVA = "0x1B69D24", Offset = "0x1B69D24", Length = "0x94")]
	[Token(Token = "0x60019A2")]
	private void AssignMeasureFunction() { }

	[Address(RVA = "0x1B6ADE8", Offset = "0x1B6ADE8", Length = "0x18E4")]
	[Token(Token = "0x60019BE")]
	private static void AssignStyleValues(VisualElement ve, StyleValues src) { }

	[Address(RVA = "0x1B68AF4", Offset = "0x1B68AF4", Length = "0x18")]
	[Token(Token = "0x60019CB")]
	private void AttachDataSource() { }

	[Address(RVA = "0x1B6EF54", Offset = "0x1B6EF54", Length = "0x64")]
	[Token(Token = "0x6001A01")]
	public void BringToFront() { }

	[Address(RVA = "0x1B6FC5C", Offset = "0x1B6FC5C", Length = "0x2D4")]
	[Token(Token = "0x6001A1B")]
	internal static Bounds CalculateConservativeBounds(ref Matrix4x4 matrix, Bounds bounds) { }

	[Address(RVA = "0x1B700B0", Offset = "0x1B700B0", Length = "0x224")]
	[Token(Token = "0x6001A1A")]
	internal static Rect CalculateConservativeRect(ref Matrix4x4 matrix, Rect rect) { }

	[Address(RVA = "0x1B66F94", Offset = "0x1B66F94", Length = "0x44")]
	[Token(Token = "0x600197B")]
	private void ChangeIMGUIContainerCount(int delta) { }

	[Address(RVA = "0x1B6A4CC", Offset = "0x1B6A4CC", Length = "0x158")]
	[Token(Token = "0x60019B3")]
	private static void CheckUserKeyArgument(PropertyName key) { }

	[Address(RVA = "0x1B6EEA0", Offset = "0x1B6EEA0", Length = "0xB4")]
	[Token(Token = "0x6001A00")]
	public IEnumerable<VisualElement> Children() { }

	[Address(RVA = "0x1B6A36C", Offset = "0x1B6A36C", Length = "0xBC")]
	[Token(Token = "0x60019AE")]
	public bool ClassListContains(string cls) { }

	[Address(RVA = "0x1B6E94C", Offset = "0x1B6E94C", Length = "0x6C")]
	[Token(Token = "0x60019F9")]
	public void Clear() { }

	[Address(RVA = "0x1B63FE4", Offset = "0x1B63FE4", Length = "0x5C8")]
	[Token(Token = "0x600193D")]
	internal void ClearManualLayout() { }

	[Address(RVA = "0x1B6A72C", Offset = "0x1B6A72C", Length = "0x94")]
	[Token(Token = "0x60019B2")]
	internal bool ClearProperty(PropertyName key) { }

	[Address(RVA = "0x1B66724", Offset = "0x1B66724", Length = "0x48")]
	[Token(Token = "0x6001961")]
	private Rect CombineClipRects(Rect rect, Rect parentRect) { }

	[Address(RVA = "0x1B6676C", Offset = "0x1B6676C", Length = "0x114")]
	[Token(Token = "0x6001963")]
	internal static Rect ComputeAAAlignedBound(Rect position, Matrix4x4 mat) { }

	[Address(RVA = "0x1B66B04", Offset = "0x1B66B04", Length = "0x74")]
	[Token(Token = "0x6001A08")]
	public bool Contains(VisualElement child) { }

	[Address(RVA = "0x1B69C3C", Offset = "0x1B69C3C", Length = "0x54")]
	[Token(Token = "0x600199F")]
	public override bool ContainsPoint(Vector2 localPoint) { }

	[Address(RVA = "0x1B688FC", Offset = "0x1B688FC", Length = "0x90")]
	[Token(Token = "0x60019C8")]
	private void CreateBindingRequests() { }

	[Address(RVA = "0x1B6898C", Offset = "0x1B6898C", Length = "0x28")]
	[Token(Token = "0x60019CA")]
	private void DetachDataSource() { }

	[Address(RVA = "0x1B6DF98", Offset = "0x1B6DF98", Length = "0x80")]
	[Token(Token = "0x60019CC")]
	private void DirtyNextParentWithEventInterests() { }

	[Address(RVA = "0x1B69DE4", Offset = "0x1B69DE4", Length = "0x10")]
	[Token(Token = "0x60019A4")]
	protected private override Vector2 DoMeasure(float desiredWidth, MeasureMode widthMode, float desiredHeight, MeasureMode heightMode) { }

	[Address(RVA = "0x1B6E9B8", Offset = "0x1B6E9B8", Length = "0x4")]
	[Token(Token = "0x60019FA")]
	public VisualElement ElementAt(int index) { }

	[Address(RVA = "0x1B6EB28", Offset = "0x1B6EB28", Length = "0x224")]
	[Token(Token = "0x60019FE")]
	internal VisualElement ElementAtTreePath(List<Int32> childIndexes) { }

	[Address(RVA = "0x1B691C8", Offset = "0x1B691C8", Length = "0xC")]
	[Token(Token = "0x60019AD")]
	public void EnableInClassList(string className, bool enable) { }

	[Address(RVA = "0x1B66040", Offset = "0x1B66040", Length = "0x3C")]
	[Token(Token = "0x600195F")]
	internal void EnsureWorldTransformAndClipUpToDate() { }

	[Address(RVA = "0x1B67450", Offset = "0x1B67450", Length = "0x11C")]
	[Token(Token = "0x600197D")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1B69F68", Offset = "0x1B69F68", Length = "0x38")]
	[Token(Token = "0x60019A6")]
	private void FinalizeLayout() { }

	[Address(RVA = "0x1B6F220", Offset = "0x1B6F220", Length = "0x188")]
	[Token(Token = "0x6001A0A")]
	public VisualElement FindCommonAncestor(VisualElement other) { }

	[Address(RVA = "0x1B6ED4C", Offset = "0x1B6ED4C", Length = "0x154")]
	[Token(Token = "0x60019FF")]
	internal bool FindElementInTree(VisualElement element, List<Int32> outChildIndexes) { }

	[Address(RVA = "0x1B676D8", Offset = "0x1B676D8", Length = "0x84")]
	[Token(Token = "0x6001980")]
	public virtual void Focus() { }

	[Address(RVA = "0x1B68208", Offset = "0x1B68208", Length = "0xE0")]
	[Token(Token = "0x6001A09")]
	private void GatherAllChildren(List<VisualElement> elements) { }

	[Address(RVA = "0x1B62B68", Offset = "0x1B62B68", Length = "0xC")]
	[Token(Token = "0x6001922")]
	internal bool get_areAncestorsAndSelfDisplayed() { }

	[Address(RVA = "0x1B64B04", Offset = "0x1B64B04", Length = "0x3C")]
	[Token(Token = "0x6001947")]
	internal Rect get_boundingBox() { }

	[Address(RVA = "0x1B668AC", Offset = "0x1B668AC", Length = "0xC")]
	[Token(Token = "0x6001966")]
	internal bool get_boundingBoxDirtiedSinceLastLayoutPass() { }

	[Address(RVA = "0x1B64F40", Offset = "0x1B64F40", Length = "0x40")]
	[Token(Token = "0x6001949")]
	private Rect get_boundingBoxInParentSpace() { }

	[Address(RVA = "0x1B62EF8", Offset = "0x1B62EF8", Length = "0x124")]
	[Token(Token = "0x6001929")]
	public virtual bool get_canGrabFocus() { }

	[Address(RVA = "0x1B6EA38", Offset = "0x1B6EA38", Length = "0x6C")]
	[Token(Token = "0x60019FC")]
	public int get_childCount() { }

	[Address(RVA = "0x1B66D40", Offset = "0x1B66D40", Length = "0xB4")]
	[Token(Token = "0x6001973")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<String> get_classList() { }

	[Address(RVA = "0x1B5C208", Offset = "0x1B5C208", Length = "0x8")]
	[Token(Token = "0x6001977")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal ComputedStyle get_computedStyle() { }

	[Address(RVA = "0x1B66950", Offset = "0x1B66950", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600196A")]
	internal int get_containedPointerIds() { }

	[Address(RVA = "0x1B6E77C", Offset = "0x1B6E77C", Length = "0x4")]
	[Token(Token = "0x60019F3")]
	public override VisualElement get_contentContainer() { }

	[Address(RVA = "0x1B645AC", Offset = "0x1B645AC", Length = "0x250")]
	[Token(Token = "0x600193E")]
	public Rect get_contentRect() { }

	[Address(RVA = "0x1B70798", Offset = "0x1B70798", Length = "0x80")]
	[Token(Token = "0x6001A2A")]
	public ICustomStyle get_customStyle() { }

	[Address(RVA = "0x1B6DCD8", Offset = "0x1B6DCD8", Length = "0x8")]
	[Token(Token = "0x60019C2")]
	public object get_dataSource() { }

	[Address(RVA = "0x1B6DE0C", Offset = "0x1B6DE0C", Length = "0x10")]
	[Token(Token = "0x60019C4")]
	public PropertyPath get_dataSourcePath() { }

	[Address(RVA = "0x1B6AC10", Offset = "0x1B6AC10", Length = "0x8")]
	[Token(Token = "0x60019B7")]
	internal Material get_defaultMaterial() { }

	[Address(RVA = "0x1B6E428", Offset = "0x1B6E428", Length = "0xC")]
	[Token(Token = "0x60019E6")]
	internal bool get_disableClipping() { }

	[Address(RVA = "0x1B631A4", Offset = "0x1B631A4", Length = "0x8")]
	[Token(Token = "0x600192B")]
	public bool get_disablePlayModeTint() { }

	[Address(RVA = "0x1B6E454", Offset = "0x1B6E454", Length = "0xC")]
	[Token(Token = "0x60019E9")]
	internal bool get_disableRendering() { }

	[Address(RVA = "0x1B6E76C", Offset = "0x1B6E76C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60019F0")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal BaseVisualElementPanel get_elementPanel() { }

	[Address(RVA = "0x1B630DC", Offset = "0x1B630DC", Length = "0x10")]
	[Token(Token = "0x600198A")]
	public bool get_enabledInHierarchy() { }

	[Address(RVA = "0x1B691D4", Offset = "0x1B691D4", Length = "0x8")]
	[Token(Token = "0x600198B")]
	public bool get_enabledSelf() { }

	[Address(RVA = "0x1B62CC4", Offset = "0x1B62CC4", Length = "0xC")]
	[Token(Token = "0x6001926")]
	internal bool get_enableViewDataPersistence() { }

	[Address(RVA = "0x1B6E240", Offset = "0x1B6E240", Length = "0x40")]
	[Token(Token = "0x60019D2")]
	internal int get_eventInterestParentCategories() { }

	[Address(RVA = "0x1B6E408", Offset = "0x1B6E408", Length = "0x4")]
	[Token(Token = "0x60019E1")]
	public IExperimentalFeatures get_experimental() { }

	[Address(RVA = "0x1B630EC", Offset = "0x1B630EC", Length = "0xB0")]
	[Token(Token = "0x600192A")]
	public virtual FocusController get_focusController() { }

	[Address(RVA = "0x1B66DF4", Offset = "0x1B66DF4", Length = "0x1C")]
	[Token(Token = "0x6001974")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string get_fullTypeName() { }

	[Address(RVA = "0x1B695C0", Offset = "0x1B695C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001996")]
	public Action<MeshGenerationContext> get_generateVisualContent() { }

	[Address(RVA = "0x1B6F9C4", Offset = "0x1B6F9C4", Length = "0xC0")]
	[Token(Token = "0x6001A15")]
	private bool get_has3DRotation() { }

	[Address(RVA = "0x1B6F94C", Offset = "0x1B6F94C", Length = "0x48")]
	[Token(Token = "0x6001A13")]
	internal bool get_has3DTransform() { }

	[Address(RVA = "0x1B6F994", Offset = "0x1B6F994", Length = "0x30")]
	[Token(Token = "0x6001A14")]
	private bool get_has3DTranslation() { }

	[Address(RVA = "0x1B60A78", Offset = "0x1B60A78", Length = "0xAC")]
	[Token(Token = "0x6001900")]
	internal bool get_hasCompletedAnimations() { }

	[Address(RVA = "0x1B6F87C", Offset = "0x1B6F87C", Length = "0xD0")]
	[Token(Token = "0x6001A12")]
	internal bool get_hasDefaultRotationAndScale() { }

	[Address(RVA = "0x1B66F58", Offset = "0x1B66F58", Length = "0x10")]
	[Token(Token = "0x6001978")]
	internal bool get_hasInlineStyle() { }

	[Address(RVA = "0x1B609C8", Offset = "0x1B609C8", Length = "0xAC")]
	[Token(Token = "0x60018FF")]
	internal bool get_hasRunningAnimations() { }

	[Address(RVA = "0x1B6E410", Offset = "0x1B6E410", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60019E3")]
	public Hierarchy get_hierarchy() { }

	[Address(RVA = "0x1B64AA4", Offset = "0x1B64AA4", Length = "0xC")]
	[Token(Token = "0x6001943")]
	internal bool get_isBoundingBoxDirty() { }

	[Address(RVA = "0x1B62B3C", Offset = "0x1B62B3C", Length = "0xC")]
	[Token(Token = "0x6001920")]
	internal bool get_isCompositeRoot() { }

	[Address(RVA = "0x1B6E280", Offset = "0x1B6E280", Length = "0xC")]
	[Token(Token = "0x60019D3")]
	internal bool get_isEventInterestParentCategoriesDirty() { }

	[Address(RVA = "0x1B63664", Offset = "0x1B63664", Length = "0xC")]
	[Token(Token = "0x6001937")]
	internal bool get_isLayoutManual() { }

	[Address(RVA = "0x1B64A78", Offset = "0x1B64A78", Length = "0xC")]
	[Token(Token = "0x6001941")]
	internal bool get_isLocalBounds3DDirty() { }

	[Address(RVA = "0x1B68E80", Offset = "0x1B68E80", Length = "0x60")]
	[Token(Token = "0x6001989")]
	private bool get_isParentEnabledInHierarchy() { }

	[Address(RVA = "0x1B6E418", Offset = "0x1B6E418", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60019E4")]
	internal bool get_isRootVisualContainer() { }

	[Address(RVA = "0x1B64AF0", Offset = "0x1B64AF0", Length = "0x14")]
	[Token(Token = "0x6001946")]
	internal bool get_isWorldBoundingBoxOrDependenciesDirty() { }

	[Address(RVA = "0x1B65C74", Offset = "0x1B65C74", Length = "0xC")]
	[Token(Token = "0x600195A")]
	internal bool get_isWorldClipDirty() { }

	[Address(RVA = "0x1B654CC", Offset = "0x1B654CC", Length = "0xC")]
	[Token(Token = "0x6001951")]
	internal bool get_isWorldTransformDirty() { }

	[Address(RVA = "0x1B65508", Offset = "0x1B65508", Length = "0x10")]
	[Token(Token = "0x6001954")]
	internal bool get_isWorldTransformInverseOrDependenciesDirty() { }

	[Address(RVA = "0x1B6E9BC", Offset = "0x1B6E9BC", Length = "0x7C")]
	[Token(Token = "0x60019FB")]
	public VisualElement get_Item(int key) { }

	[Address(RVA = "0x1B692A0", Offset = "0x1B692A0", Length = "0x8")]
	[Token(Token = "0x600198F")]
	public LanguageDirection get_languageDirection() { }

	[Address(RVA = "0x1B637AC", Offset = "0x1B637AC", Length = "0x98")]
	[Token(Token = "0x600193B")]
	public Rect get_layout() { }

	[Address(RVA = "0x1B5C3D8", Offset = "0x1B5C3D8", Length = "0x8")]
	[Token(Token = "0x6001976")]
	internal LayoutNode get_layoutNode() { }

	[Address(RVA = "0x1B6548C", Offset = "0x1B6548C", Length = "0x40")]
	[Token(Token = "0x600194F")]
	public Rect get_localBound() { }

	[Address(RVA = "0x1B64FD0", Offset = "0x1B64FD0", Length = "0xA4")]
	[Token(Token = "0x600194C")]
	internal Bounds get_localBounds3D() { }

	[Address(RVA = "0x1B69438", Offset = "0x1B69438", Length = "0x8")]
	[Token(Token = "0x6001991")]
	internal LanguageDirection get_localLanguageDirection() { }

	[Address(RVA = "0x1B66C8C", Offset = "0x1B66C8C", Length = "0x8")]
	[Token(Token = "0x6001971")]
	public string get_name() { }

	[Address(RVA = "0x1B64A6C", Offset = "0x1B64A6C", Length = "0xC")]
	[Token(Token = "0x6001940")]
	internal bool get_needs3DBounds() { }

	[Address(RVA = "0x1B6E0F0", Offset = "0x1B6E0F0", Length = "0xCC")]
	[Token(Token = "0x60019CF")]
	internal VisualElement get_nextParentWithEventInterests() { }

	[Address(RVA = "0x1B647FC", Offset = "0x1B647FC", Length = "0x258")]
	[Token(Token = "0x600193F")]
	protected Rect get_paddingRect() { }

	[Address(RVA = "0x1B6319C", Offset = "0x1B6319C", Length = "0x8")]
	[Token(Token = "0x60019F2")]
	public IPanel get_panel() { }

	[Address(RVA = "0x1B6301C", Offset = "0x1B6301C", Length = "0x8")]
	[Token(Token = "0x60019EF")]
	public VisualElement get_parent() { }

	[Address(RVA = "0x1B66BE0", Offset = "0x1B66BE0", Length = "0x8")]
	[Token(Token = "0x600196F")]
	public PickingMode get_pickingMode() { }

	[Address(RVA = "0x1B631B0", Offset = "0x1B631B0", Length = "0x3C")]
	[Token(Token = "0x600192D")]
	internal Color get_playModeTintColor() { }

	[Address(RVA = "0x1B658CC", Offset = "0x1B658CC", Length = "0x48")]
	[Token(Token = "0x6001A10")]
	private Vector3 get_positionWithLayout() { }

	[Address(RVA = "0x1B668D8", Offset = "0x1B668D8", Length = "0x8")]
	[Token(Token = "0x6001968")]
	internal PseudoStates get_pseudoStates() { }

	[Address(RVA = "0x1B66880", Offset = "0x1B66880", Length = "0xC")]
	[Token(Token = "0x6001964")]
	internal bool get_receivesHierarchyGeometryChangedEvents() { }

	[Address(RVA = "0x1B64A54", Offset = "0x1B64A54", Length = "0x18")]
	[Token(Token = "0x6001950")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Rect get_rect() { }

	[Address(RVA = "0x1B63204", Offset = "0x1B63204", Length = "0x8")]
	[Token(Token = "0x6001930")]
	internal RenderHints get_renderHints() { }

	[Address(RVA = "0x1B69C90", Offset = "0x1B69C90", Length = "0xC")]
	[Token(Token = "0x60019A0")]
	internal bool get_requireMeasureFunction() { }

	[Address(RVA = "0x1B5D3D8", Offset = "0x1B5D3D8", Length = "0x68")]
	[Token(Token = "0x6001A29")]
	public IResolvedStyle get_resolvedStyle() { }

	[Address(RVA = "0x1B63690", Offset = "0x1B63690", Length = "0xB0")]
	[Token(Token = "0x6001939")]
	public float get_scaledPixelsPerPoint() { }

	[Address(RVA = "0x1B63740", Offset = "0x1B63740", Length = "0x6C")]
	[Token(Token = "0x600193A")]
	internal float get_scaledPixelsPerPoint_noChecks() { }

	[Address(RVA = "0x1B7062C", Offset = "0x1B7062C", Length = "0x4")]
	[Token(Token = "0x6001A25")]
	public IVisualElementScheduler get_schedule() { }

	[Address(RVA = "0x1B63524", Offset = "0x1B63524", Length = "0x68")]
	[Token(Token = "0x6001A28")]
	public IStyle get_style() { }

	[Address(RVA = "0x1B60A74", Offset = "0x1B60A74", Length = "0x4")]
	[Token(Token = "0x6001906")]
	internal IStylePropertyAnimations get_styleAnimation() { }

	[Address(RVA = "0x1B66F68", Offset = "0x1B66F68", Length = "0xC")]
	[Token(Token = "0x6001979")]
	internal bool get_styleInitialized() { }

	[Address(RVA = "0x1B70818", Offset = "0x1B70818", Length = "0x20")]
	[Token(Token = "0x6001A2B")]
	public VisualElementStyleSheetSet get_styleSheets() { }

	[Address(RVA = "0x1B6AC08", Offset = "0x1B6AC08", Length = "0x8")]
	[Token(Token = "0x60019B6")]
	internal RenderTargetMode get_subRenderTargetMode() { }

	[Address(RVA = "0x1B67650", Offset = "0x1B67650", Length = "0x88")]
	[Token(Token = "0x6001A32")]
	public string get_tooltip() { }

	[Address(RVA = "0x1B6331C", Offset = "0x1B6331C", Length = "0x4")]
	[Token(Token = "0x6001933")]
	public ITransform get_transform() { }

	[Address(RVA = "0x1B66E10", Offset = "0x1B66E10", Length = "0x12C")]
	[Token(Token = "0x6001A34")]
	private TypeData get_typeData() { }

	[Address(RVA = "0x1B66F3C", Offset = "0x1B66F3C", Length = "0x1C")]
	[Token(Token = "0x6001975")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string get_typeName() { }

	[Address(RVA = "0x1B631EC", Offset = "0x1B631EC", Length = "0x18")]
	[Token(Token = "0x600192E")]
	public UsageHints get_usageHints() { }

	[Address(RVA = "0x1B62CD0", Offset = "0x1B62CD0", Length = "0xA8")]
	[Token(Token = "0x6001927")]
	public object get_userData() { }

	[Address(RVA = "0x1B62C00", Offset = "0x1B62C00", Length = "0x8")]
	[Token(Token = "0x6001924")]
	public string get_viewDataKey() { }

	[Address(RVA = "0x1B63024", Offset = "0x1B63024", Length = "0xB8")]
	[Token(Token = "0x6001993")]
	public bool get_visible() { }

	[Address(RVA = "0x1B6E780", Offset = "0x1B6E780", Length = "0x8")]
	[Token(Token = "0x60019F4")]
	public VisualTreeAsset get_visualTreeAssetSource() { }

	[Address(RVA = "0x1B653D0", Offset = "0x1B653D0", Length = "0xBC")]
	[Token(Token = "0x600194E")]
	public Rect get_worldBound() { }

	[Address(RVA = "0x1B64E0C", Offset = "0x1B64E0C", Length = "0x44")]
	[Token(Token = "0x6001948")]
	internal Rect get_worldBoundingBox() { }

	[Address(RVA = "0x1B65CA0", Offset = "0x1B65CA0", Length = "0x3C")]
	[Token(Token = "0x600195C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Rect get_worldClip() { }

	[Address(RVA = "0x1B66010", Offset = "0x1B66010", Length = "0x30")]
	[Token(Token = "0x600195E")]
	internal bool get_worldClipIsInfinite() { }

	[Address(RVA = "0x1B65FD4", Offset = "0x1B65FD4", Length = "0x3C")]
	[Token(Token = "0x600195D")]
	internal Rect get_worldClipMinusGroup() { }

	[Address(RVA = "0x1B65518", Offset = "0x1B65518", Length = "0x40")]
	[Token(Token = "0x6001955")]
	public Matrix4x4 get_worldTransform() { }

	[Address(RVA = "0x1B6584C", Offset = "0x1B6584C", Length = "0x28")]
	[Token(Token = "0x6001957")]
	internal Matrix4x4 get_worldTransformInverse() { }

	[Address(RVA = "0x1B64FAC", Offset = "0x1B64FAC", Length = "0x24")]
	[Token(Token = "0x6001956")]
	internal Matrix4x4 get_worldTransformRef() { }

	[Address(RVA = "0x1B6AC18", Offset = "0x1B6AC18", Length = "0x94")]
	[Token(Token = "0x60019B8")]
	private VisualElementAnimationSystem GetAnimationSystem() { }

	[Address(RVA = "0x1B6E0C8", Offset = "0x1B6E0C8", Length = "0x28")]
	[Token(Token = "0x60019CE")]
	internal bool GetCachedNextParentWithEventInterests(out VisualElement nextParent) { }

	[Address(RVA = "0x1B6A364", Offset = "0x1B6A364", Length = "0x8")]
	[Token(Token = "0x60019AA")]
	internal List<String> GetClassesForIteration() { }

	[Address(RVA = "0xF5E730", Offset = "0xF5E730", Length = "0x90")]
	[Token(Token = "0x6001A06")]
	public T GetFirstAncestorOfType() { }

	[Address(RVA = "0x1B6F1AC", Offset = "0x1B6F1AC", Length = "0x74")]
	[Token(Token = "0x6001A07")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal VisualElement GetFirstAncestorWhere(Predicate<VisualElement> predicate) { }

	[Address(RVA = "0xF5E7C0", Offset = "0xF5E7C0", Length = "0x70")]
	[Token(Token = "0x6001A05")]
	public T GetFirstOfType() { }

	[Address(RVA = "0x1B697A4", Offset = "0x1B697A4", Length = "0x94")]
	[Token(Token = "0x6001999")]
	internal void GetFullHierarchicalViewDataKey(StringBuilder key) { }

	[Address(RVA = "0x1B69838", Offset = "0x1B69838", Length = "0x74")]
	[Token(Token = "0x600199A")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal string GetFullHierarchicalViewDataKey() { }

	[Address(RVA = "0x1B6F4C0", Offset = "0x1B6F4C0", Length = "0x108")]
	[Token(Token = "0x6001A0D")]
	internal VisualElement GetNextElementDepthFirst() { }

	[Address(RVA = "0xF5E830", Offset = "0xF5E830", Length = "0x358")]
	[Token(Token = "0x600199B")]
	internal T GetOrCreateViewData(object existing, string key) { }

	[Address(RVA = "0x1B625A0", Offset = "0x1B625A0", Length = "0x388")]
	[Token(Token = "0x600191F")]
	private Nullable<Single> GetParentSizeForLengthConversion(StylePropertyId id, int subPropertyIndex = 0) { }

	[Address(RVA = "0x1B65914", Offset = "0x1B65914", Length = "0x198")]
	[Token(Token = "0x6001A11")]
	internal void GetPivotedMatrixWithLayout(out Matrix4x4 result) { }

	[Address(RVA = "0x1B6F5C8", Offset = "0x1B6F5C8", Length = "0xF8")]
	[Token(Token = "0x6001A0E")]
	internal VisualElement GetPreviousElementDepthFirst() { }

	[Address(RVA = "0x1B6A428", Offset = "0x1B6A428", Length = "0xA4")]
	[Token(Token = "0x60019AF")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal object GetProperty(PropertyName key) { }

	[Address(RVA = "0x1B6F3A8", Offset = "0x1B6F3A8", Length = "0xB4")]
	[Token(Token = "0x6001A0B")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal VisualElement GetRoot() { }

	[Address(RVA = "0x1B6F45C", Offset = "0x1B6F45C", Length = "0x64")]
	[Token(Token = "0x6001A0C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal VisualElement GetRootVisualContainer(bool stopAtNearestRoot = false) { }

	[Address(RVA = "0x1B60B44", Offset = "0x1B60B44", Length = "0x1C")]
	[Token(Token = "0x6001905")]
	private IStylePropertyAnimationSystem GetStylePropertyAnimationSystem() { }

	[Address(RVA = "0x1B6756C", Offset = "0x1B6756C", Length = "0x4")]
	[Token(Token = "0x600197E")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal override Rect GetTooltipRect() { }

	[Address(RVA = "0x1B6E3D8", Offset = "0x1B6E3D8", Length = "0x10")]
	[Token(Token = "0x60019DE")]
	internal bool HasBubbleUpEventCallbacks(int eventCategories) { }

	[Address(RVA = "0x1B6E3B0", Offset = "0x1B6E3B0", Length = "0x18")]
	[Token(Token = "0x60019DC")]
	internal bool HasBubbleUpEventInterests(int eventCategories) { }

	[Address(RVA = "0x1B6E3F8", Offset = "0x1B6E3F8", Length = "0x10")]
	[Token(Token = "0x60019E0")]
	internal bool HasBubbleUpHandleEvent(int eventCategories) { }

	[Address(RVA = "0x1B684F8", Offset = "0x1B684F8", Length = "0x334")]
	[Token(Token = "0x6001983")]
	private void HasChangedPanel(BaseVisualElementPanel prevPanel) { }

	[Address(RVA = "0x1B6E36C", Offset = "0x1B6E36C", Length = "0x1C")]
	[Token(Token = "0x60019D8")]
	internal bool HasParentEventInterests(int eventCategories) { }

	[Address(RVA = "0x1B6E350", Offset = "0x1B6E350", Length = "0x1C")]
	[Token(Token = "0x60019D7")]
	internal bool HasParentEventInterests(EventCategory eventCategory) { }

	[Address(RVA = "0x1B6A698", Offset = "0x1B6A698", Length = "0x94")]
	[Token(Token = "0x60019B1")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool HasProperty(PropertyName key) { }

	[Address(RVA = "0x1B689B4", Offset = "0x1B689B4", Length = "0x10")]
	[Token(Token = "0x60019D9")]
	internal bool HasSelfEventInterests(EventCategory eventCategory) { }

	[Address(RVA = "0x1B6E388", Offset = "0x1B6E388", Length = "0x10")]
	[Token(Token = "0x60019DA")]
	internal bool HasSelfEventInterests(int eventCategories) { }

	[Address(RVA = "0x1B6E3C8", Offset = "0x1B6E3C8", Length = "0x10")]
	[Token(Token = "0x60019DD")]
	internal bool HasTrickleDownEventCallbacks(int eventCategories) { }

	[Address(RVA = "0x1B6E398", Offset = "0x1B6E398", Length = "0x18")]
	[Token(Token = "0x60019DB")]
	internal bool HasTrickleDownEventInterests(int eventCategories) { }

	[Address(RVA = "0x1B6E3E8", Offset = "0x1B6E3E8", Length = "0x10")]
	[Token(Token = "0x60019DF")]
	internal bool HasTrickleDownHandleEvent(int eventCategories) { }

	[Address(RVA = "0x1B62BD8", Offset = "0x1B62BD8", Length = "0x28")]
	[Token(Token = "0x6001986")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void IncrementVersion(VersionChangeType changeType) { }

	[Address(RVA = "0x1B6EAA4", Offset = "0x1B6EAA4", Length = "0x84")]
	[Token(Token = "0x60019FD")]
	public int IndexOf(VisualElement element) { }

	[Address(RVA = "0x1B6E840", Offset = "0x1B6E840", Length = "0x90")]
	[Token(Token = "0x60019F7")]
	public void Insert(int index, VisualElement element) { }

	[Address(RVA = "0x1B695D0", Offset = "0x1B695D0", Length = "0x1D4")]
	[Token(Token = "0x6001998")]
	internal void InvokeGenerateVisualContent(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1B684D4", Offset = "0x1B684D4", Length = "0x24")]
	[Token(Token = "0x6001987")]
	internal void InvokeHierarchyChanged(HierarchyChangeType changeType, IReadOnlyList<VisualElement> additionalContext = null) { }

	[Address(RVA = "0x1B66A60", Offset = "0x1B66A60", Length = "0xA4")]
	[Token(Token = "0x600196D")]
	private static bool IsPartOfCapturedChain(VisualElement self, in IEventHandler capturingElement) { }

	[Address(RVA = "0x1B6959C", Offset = "0x1B6959C", Length = "0x24")]
	[Token(Token = "0x6001995")]
	public void MarkDirtyRepaint() { }

	[Address(RVA = "0x1B6330C", Offset = "0x1B6330C", Length = "0x10")]
	[Token(Token = "0x6001932")]
	internal void MarkRenderHintsClean() { }

	[Address(RVA = "0x1B6FAA0", Offset = "0x1B6FAA0", Length = "0x1C")]
	[Token(Token = "0x6001A17")]
	internal static float Max(float a, float b, float c, float d) { }

	[Address(RVA = "0x1B69DF4", Offset = "0x1B69DF4", Length = "0x174")]
	[Token(Token = "0x60019A5")]
	internal static void Measure(VisualElement ve, ref LayoutNode node, float width, LayoutMeasureMode widthMode, float height, LayoutMeasureMode heightMode, out LayoutSize result) { }

	[Address(RVA = "0x1B6FA84", Offset = "0x1B6FA84", Length = "0x1C")]
	[Token(Token = "0x6001A16")]
	internal static float Min(float a, float b, float c, float d) { }

	[Address(RVA = "0x1B65AAC", Offset = "0x1B65AAC", Length = "0x1C8")]
	[Token(Token = "0x6001A22")]
	internal static void MultiplyMatrix34(ref Matrix4x4 lhs, ref Matrix4x4 rhs, out Matrix4x4 res) { }

	[Address(RVA = "0x1B704A4", Offset = "0x1B704A4", Length = "0x24")]
	[Token(Token = "0x6001A20")]
	internal static Vector2 MultiplyMatrix44Point2(ref Matrix4x4 lhs, Vector2 point) { }

	[Address(RVA = "0x1B704C8", Offset = "0x1B704C8", Length = "0x1C")]
	[Token(Token = "0x6001A21")]
	internal static Vector2 MultiplyVector2(ref Matrix4x4 lhs, Vector2 vector) { }

	[Address(RVA = "0x1B69C38", Offset = "0x1B69C38", Length = "0x4")]
	[Token(Token = "0x600199E")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal override void OnViewDataReady() { }

	[Address(RVA = "0x1B70360", Offset = "0x1B70360", Length = "0x1C")]
	[Token(Token = "0x6001A1F")]
	internal static void OrderMinMaxBounds(ref Bounds bounds) { }

	[Address(RVA = "0x1B702D4", Offset = "0x1B702D4", Length = "0x44")]
	[Token(Token = "0x6001A1E")]
	internal static void OrderMinMaxRect(ref Rect rect) { }

	[Address(RVA = "0x1B698AC", Offset = "0x1B698AC", Length = "0x310")]
	[Token(Token = "0x600199C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void OverwriteFromViewData(object obj, string key) { }

	[Address(RVA = "0x1B6F01C", Offset = "0x1B6F01C", Length = "0x12C")]
	[Token(Token = "0x6001A03")]
	public void PlaceBehind(VisualElement sibling) { }

	[Address(RVA = "0x1B68A30", Offset = "0x1B68A30", Length = "0xC4")]
	[Token(Token = "0x60019C7")]
	private void ProcessBindingRequests() { }

	[Address(RVA = "0x1B6E1BC", Offset = "0x1B6E1BC", Length = "0x5C")]
	[Token(Token = "0x60019D0")]
	private void PropagateCachedNextParentWithEventInterests(VisualElement nextParent, VisualElement stopParent) { }

	[Address(RVA = "0x1B691DC", Offset = "0x1B691DC", Length = "0xC0")]
	[Token(Token = "0x600198E")]
	private void PropagateEnabledToChildren(bool value) { }

	[Address(RVA = "0x1B6C6CC", Offset = "0x1B6C6CC", Length = "0x139C")]
	[Token(Token = "0x60019BF")]
	private StyleValues ReadCurrentValues(VisualElement ve, StyleValues targetValuesToRead) { }

	[Address(RVA = "0x1B6ACAC", Offset = "0x1B6ACAC", Length = "0xC4")]
	[Token(Token = "0x60019B9")]
	internal void RegisterAnimation(IValueAnimationUpdate anim) { }

	[Address(RVA = "0x1B689C4", Offset = "0x1B689C4", Length = "0x6C")]
	[Token(Token = "0x60019BC")]
	private void RegisterRunningAnimations() { }

	[Address(RVA = "0x1B6E8D0", Offset = "0x1B6E8D0", Length = "0x7C")]
	[Token(Token = "0x60019F8")]
	public void Remove(VisualElement element) { }

	[Address(RVA = "0x1B6E55C", Offset = "0x1B6E55C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60019EC")]
	internal void remove_elementAdded(Action<VisualElement, Int32> value) { }

	[Address(RVA = "0x1B6E6BC", Offset = "0x1B6E6BC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60019EE")]
	internal void remove_elementRemoved(Action<VisualElement> value) { }

	[Address(RVA = "0x1B68EE0", Offset = "0x1B68EE0", Length = "0x11C")]
	[Token(Token = "0x60019AC")]
	public void RemoveFromClassList(string className) { }

	[Address(RVA = "0x1B6F148", Offset = "0x1B6F148", Length = "0x64")]
	[Token(Token = "0x6001A04")]
	public void RemoveFromHierarchy() { }

	[Address(RVA = "0x1B69DB8", Offset = "0x1B69DB8", Length = "0x2C")]
	[Token(Token = "0x60019A3")]
	private void RemoveMeasureFunction() { }

	[Address(RVA = "0x1B5C718", Offset = "0x1B5C718", Length = "0x1C4")]
	[Token(Token = "0x6001A2D")]
	internal StyleFloat ResolveLengthValue(Length length, bool isRow) { }

	[Address(RVA = "0x1B6F724", Offset = "0x1B6F724", Length = "0xAC")]
	[Token(Token = "0x6001A30")]
	private Quaternion ResolveRotation() { }

	[Address(RVA = "0x1B6F7D0", Offset = "0x1B6F7D0", Length = "0xAC")]
	[Token(Token = "0x6001A31")]
	private Vector3 ResolveScale() { }

	[Address(RVA = "0x1B5CADC", Offset = "0x1B5CADC", Length = "0x330")]
	[Token(Token = "0x6001A2F")]
	internal Vector3 ResolveTransformOrigin() { }

	[Address(RVA = "0x1B5CE90", Offset = "0x1B5CE90", Length = "0x20C")]
	[Token(Token = "0x6001A2E")]
	internal Vector3 ResolveTranslate() { }

	[Address(RVA = "0x1B6F6C0", Offset = "0x1B6F6C0", Length = "0x64")]
	[Token(Token = "0x6001A0F")]
	internal VisualElement RetargetElement(VisualElement retargetAgainst) { }

	[Address(RVA = "0x1B69BBC", Offset = "0x1B69BBC", Length = "0x7C")]
	[Token(Token = "0x600199D")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void SaveViewData() { }

	[Address(RVA = "0x1B68B24", Offset = "0x1B68B24", Length = "0x14")]
	[Token(Token = "0x6001985")]
	internal virtual void SendEvent(EventBase e, DispatchMode dispatchMode) { }

	[Address(RVA = "0x1B68B0C", Offset = "0x1B68B0C", Length = "0x18")]
	[Token(Token = "0x6001984")]
	public virtual void SendEvent(EventBase e) { }

	[Address(RVA = "0x1B6EFB8", Offset = "0x1B6EFB8", Length = "0x64")]
	[Token(Token = "0x6001A02")]
	public void SendToBack() { }

	[Address(RVA = "0x1B62B74", Offset = "0x1B62B74", Length = "0x64")]
	[Token(Token = "0x6001923")]
	internal void set_areAncestorsAndSelfDisplayed(bool value) { }

	[Address(RVA = "0x1B668B8", Offset = "0x1B668B8", Length = "0x20")]
	[Token(Token = "0x6001967")]
	internal void set_boundingBoxDirtiedSinceLastLayoutPass(bool value) { }

	[Address(RVA = "0x1B66958", Offset = "0x1B66958", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600196B")]
	internal void set_containedPointerIds(int value) { }

	[Address(RVA = "0x1B6DCE0", Offset = "0x1B6DCE0", Length = "0xB0")]
	[Token(Token = "0x60019C3")]
	public void set_dataSource(object value) { }

	[Address(RVA = "0x1B6DE1C", Offset = "0x1B6DE1C", Length = "0xE0")]
	[Token(Token = "0x60019C5")]
	public void set_dataSourcePath(PropertyPath value) { }

	[Address(RVA = "0x1B6E434", Offset = "0x1B6E434", Length = "0x20")]
	[Token(Token = "0x60019E7")]
	internal void set_disableClipping(bool value) { }

	[Address(RVA = "0x1B631AC", Offset = "0x1B631AC", Length = "0x4")]
	[Token(Token = "0x600192C")]
	public void set_disablePlayModeTint(bool value) { }

	[Address(RVA = "0x1B6E460", Offset = "0x1B6E460", Length = "0x4C")]
	[Token(Token = "0x60019EA")]
	internal void set_disableRendering(bool value) { }

	[Address(RVA = "0x1B6E774", Offset = "0x1B6E774", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60019F1")]
	private void set_elementPanel(BaseVisualElementPanel value) { }

	[Address(RVA = "0x1B67324", Offset = "0x1B67324", Length = "0xA0")]
	[Token(Token = "0x600198C")]
	public void set_enabledSelf(bool value) { }

	[Address(RVA = "0x1B695C8", Offset = "0x1B695C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001997")]
	public void set_generateVisualContent(Action<MeshGenerationContext> value) { }

	[Address(RVA = "0x1B64AB0", Offset = "0x1B64AB0", Length = "0x20")]
	[Token(Token = "0x6001944")]
	internal void set_isBoundingBoxDirty(bool value) { }

	[Address(RVA = "0x1B62B48", Offset = "0x1B62B48", Length = "0x20")]
	[Token(Token = "0x6001921")]
	internal void set_isCompositeRoot(bool value) { }

	[Address(RVA = "0x1B6E330", Offset = "0x1B6E330", Length = "0x20")]
	[Token(Token = "0x60019D4")]
	internal void set_isEventInterestParentCategoriesDirty(bool value) { }

	[Address(RVA = "0x1B63670", Offset = "0x1B63670", Length = "0x20")]
	[Token(Token = "0x6001938")]
	private void set_isLayoutManual(bool value) { }

	[Address(RVA = "0x1B64A84", Offset = "0x1B64A84", Length = "0x20")]
	[Token(Token = "0x6001942")]
	internal void set_isLocalBounds3DDirty(bool value) { }

	[Address(RVA = "0x1B6E420", Offset = "0x1B6E420", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60019E5")]
	internal void set_isRootVisualContainer(bool value) { }

	[Address(RVA = "0x1B64AD0", Offset = "0x1B64AD0", Length = "0x20")]
	[Token(Token = "0x6001945")]
	internal void set_isWorldBoundingBoxDirty(bool value) { }

	[Address(RVA = "0x1B65C80", Offset = "0x1B65C80", Length = "0x20")]
	[Token(Token = "0x600195B")]
	internal void set_isWorldClipDirty(bool value) { }

	[Address(RVA = "0x1B654D8", Offset = "0x1B654D8", Length = "0x10")]
	[Token(Token = "0x6001952")]
	internal void set_isWorldTransformDirty(bool value) { }

	[Address(RVA = "0x1B654E8", Offset = "0x1B654E8", Length = "0x20")]
	[Token(Token = "0x6001953")]
	internal void set_isWorldTransformInverseDirty(bool value) { }

	[Address(RVA = "0x1B692A8", Offset = "0x1B692A8", Length = "0x90")]
	[Token(Token = "0x6001990")]
	public void set_languageDirection(LanguageDirection value) { }

	[Address(RVA = "0x1B63844", Offset = "0x1B63844", Length = "0x7A0")]
	[Token(Token = "0x600193C")]
	internal void set_layout(Rect value) { }

	[Address(RVA = "0x1B69338", Offset = "0x1B69338", Length = "0x100")]
	[Token(Token = "0x6001992")]
	internal void set_localLanguageDirection(LanguageDirection value) { }

	[Address(RVA = "0x1B66C94", Offset = "0x1B66C94", Length = "0xAC")]
	[Token(Token = "0x6001972")]
	public void set_name(string value) { }

	[Address(RVA = "0x1B66BE8", Offset = "0x1B66BE8", Length = "0xA4")]
	[Token(Token = "0x6001970")]
	public void set_pickingMode(PickingMode value) { }

	[Address(RVA = "0x1B668E0", Offset = "0x1B668E0", Length = "0x70")]
	[Token(Token = "0x6001969")]
	internal void set_pseudoStates(PseudoStates value) { }

	[Address(RVA = "0x1B6688C", Offset = "0x1B6688C", Length = "0x20")]
	[Token(Token = "0x6001965")]
	internal void set_receivesHierarchyGeometryChangedEvents(bool value) { }

	[Address(RVA = "0x1B632C4", Offset = "0x1B632C4", Length = "0x48")]
	[Token(Token = "0x6001931")]
	internal void set_renderHints(RenderHints value) { }

	[Address(RVA = "0x1B69C9C", Offset = "0x1B69C9C", Length = "0x88")]
	[Token(Token = "0x60019A1")]
	internal void set_requireMeasureFunction(bool value) { }

	[Address(RVA = "0x1B66F74", Offset = "0x1B66F74", Length = "0x20")]
	[Token(Token = "0x600197A")]
	internal void set_styleInitialized(bool value) { }

	[Address(RVA = "0x1B70A70", Offset = "0x1B70A70", Length = "0x18C")]
	[Token(Token = "0x6001A33")]
	public void set_tooltip(string value) { }

	[Address(RVA = "0x1B6320C", Offset = "0x1B6320C", Length = "0xB8")]
	[Token(Token = "0x600192F")]
	public void set_usageHints(UsageHints value) { }

	[Address(RVA = "0x1B62D78", Offset = "0x1B62D78", Length = "0xC8")]
	[Token(Token = "0x6001928")]
	public void set_userData(object value) { }

	[Address(RVA = "0x1B62C08", Offset = "0x1B62C08", Length = "0xBC")]
	[Token(Token = "0x6001925")]
	public void set_viewDataKey(string value) { }

	[Address(RVA = "0x1B69440", Offset = "0x1B69440", Length = "0x15C")]
	[Token(Token = "0x6001994")]
	public void set_visible(bool value) { }

	[Address(RVA = "0x1B6E788", Offset = "0x1B6E788", Length = "0x8")]
	[Token(Token = "0x60019F5")]
	internal void set_visualTreeAssetSource(VisualTreeAsset value) { }

	[Address(RVA = "0x1B6E018", Offset = "0x1B6E018", Length = "0xB0")]
	[Token(Token = "0x60019CD")]
	internal void SetAsNextParentWithEventInterests() { }

	[Address(RVA = "0x1B6A02C", Offset = "0x1B6A02C", Length = "0x1CC")]
	[Token(Token = "0x60019A8")]
	internal void SetComputedStyle(ref ComputedStyle newStyle) { }

	[Address(RVA = "0x1B6929C", Offset = "0x1B6929C", Length = "0x4")]
	[Token(Token = "0x600198D")]
	public void SetEnabled(bool value) { }

	[Address(RVA = "0x1B68B38", Offset = "0x1B68B38", Length = "0x348")]
	[Token(Token = "0x6001988")]
	private bool SetEnabledFromHierarchyPrivate(bool state) { }

	[Address(RVA = "0x1B69FA0", Offset = "0x1B69FA0", Length = "0x8C")]
	[Token(Token = "0x60019A7")]
	internal void SetInlineRule(StyleSheet sheet, StyleRule rule) { }

	[Address(RVA = "0x1B6775C", Offset = "0x1B6775C", Length = "0xAAC")]
	[Token(Token = "0x6001981")]
	internal void SetPanel(BaseVisualElementPanel p) { }

	[Address(RVA = "0x1B6A624", Offset = "0x1B6A624", Length = "0x74")]
	[Token(Token = "0x60019B0")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void SetProperty(PropertyName key, object value) { }

	[Address(RVA = "0x1B62E40", Offset = "0x1B62E40", Length = "0xB8")]
	[Token(Token = "0x60019B4")]
	private void SetPropertyInternal(PropertyName key, object value) { }

	[Address(RVA = "0x1B67570", Offset = "0x1B67570", Length = "0xE0")]
	[Token(Token = "0x600197F")]
	internal void SetTooltip(TooltipEvent e) { }

	[Address(RVA = "0x1B64F80", Offset = "0x1B64F80", Length = "0x2C")]
	[Token(Token = "0x60019E8")]
	internal bool ShouldClip() { }

	[Address(RVA = "0x1B6DB48", Offset = "0x1B6DB48", Length = "0x190")]
	[Token(Token = "0x60019C1")]
	private ValueAnimation<StyleValues> Start(Func<VisualElement, StyleValues> fromValueGetter, StyleValues to, int durationMs) { }

	[Address(RVA = "0xF5EB88", Offset = "0xF5EB88", Length = "0x18C")]
	[Token(Token = "0x60019BD")]
	private static ValueAnimation<T> StartAnimation(ValueAnimation<T> anim, Func<VisualElement, T> fromValueGetter, T to, int durationMs, Action<VisualElement, T> onValueChanged) { }

	[Address(RVA = "0x1B6607C", Offset = "0x1B6607C", Length = "0x6A8")]
	[Token(Token = "0x6001962")]
	private Rect SubstractBorderPadding(Rect worldRect) { }

	[Address(RVA = "0x1B6A1F8", Offset = "0x1B6A1F8", Length = "0x16C")]
	[Token(Token = "0x60019A9")]
	public virtual string ToString() { }

	[Address(RVA = "0x1B6DD90", Offset = "0x1B6DD90", Length = "0x7C")]
	[Token(Token = "0x60019C9")]
	private void TrackSource(object previous, object current) { }

	[Address(RVA = "0x1B70410", Offset = "0x1B70410", Length = "0x94")]
	[Token(Token = "0x6001A1D")]
	internal static void TransformAlignedBounds(ref Matrix4x4 matrix, ref Bounds bounds) { }

	[Address(RVA = "0x1B6FABC", Offset = "0x1B6FABC", Length = "0x1A0")]
	[Token(Token = "0x6001A18")]
	internal void TransformAlignedBoundsToParentSpace(ref Bounds bounds) { }

	[Address(RVA = "0x1B7037C", Offset = "0x1B7037C", Length = "0x94")]
	[Token(Token = "0x6001A1C")]
	internal static void TransformAlignedRect(ref Matrix4x4 matrix, ref Rect rect) { }

	[Address(RVA = "0x1B6FF30", Offset = "0x1B6FF30", Length = "0x180")]
	[Token(Token = "0x6001A19")]
	private void TransformAlignedRectToParentSpace(ref Rect rect) { }

	[Address(RVA = "0x1B704E4", Offset = "0x1B704E4", Length = "0xEC")]
	[Token(Token = "0x6001A23")]
	private static void TranslateMatrix34(ref Matrix4x4 lhs, Vector3 rhs, out Matrix4x4 res) { }

	[Address(RVA = "0x1B705D0", Offset = "0x1B705D0", Length = "0x5C")]
	[Token(Token = "0x6001A24")]
	private static void TranslateMatrix34InPlace(ref Matrix4x4 lhs, Vector3 rhs) { }

	[Address(RVA = "0x1B62A58", Offset = "0x1B62A58", Length = "0xE4")]
	[Token(Token = "0x600191E")]
	internal bool TryConvertBackgroundSizeUnits(ref BackgroundSize from, ref BackgroundSize to) { }

	[Address(RVA = "0x1B62254", Offset = "0x1B62254", Length = "0x34C")]
	[Token(Token = "0x600191B")]
	internal bool TryConvertLengthUnits(StylePropertyId id, ref Length from, ref Length to, int subPropertyIndex = 0) { }

	[Address(RVA = "0x1B62928", Offset = "0x1B62928", Length = "0x98")]
	[Token(Token = "0x600191C")]
	internal bool TryConvertTransformOriginUnits(ref TransformOrigin from, ref TransformOrigin to) { }

	[Address(RVA = "0x1B629C0", Offset = "0x1B629C0", Length = "0x98")]
	[Token(Token = "0x600191D")]
	internal bool TryConvertTranslateUnits(ref Translate from, ref Translate to) { }

	[Address(RVA = "0x1B6DEFC", Offset = "0x1B6DEFC", Length = "0x9C")]
	[Token(Token = "0x60019C6")]
	public bool TryGetBinding(BindingId bindingId, out Binding binding) { }

	[Address(RVA = "0x1B6DA68", Offset = "0x1B6DA68", Length = "0xE0")]
	[Token(Token = "0x60019C0")]
	private override ValueAnimation<StyleValues> UnityEngine.UIElements.Experimental.ITransitionAnimations.Start(StyleValues to, int durationMs) { }

	[Address(RVA = "0x1B6E40C", Offset = "0x1B6E40C", Length = "0x4")]
	[Token(Token = "0x60019E2")]
	private override ITransitionAnimations UnityEngine.UIElements.IExperimentalFeatures.get_animation() { }

	[Address(RVA = "0x1B5D330", Offset = "0x1B5D330", Length = "0xA8")]
	[Token(Token = "0x60018AF")]
	private override Align UnityEngine.UIElements.IResolvedStyle.get_alignContent() { }

	[Address(RVA = "0x1B5D440", Offset = "0x1B5D440", Length = "0xAC")]
	[Token(Token = "0x60018B0")]
	private override Align UnityEngine.UIElements.IResolvedStyle.get_alignItems() { }

	[Address(RVA = "0x1B5D4EC", Offset = "0x1B5D4EC", Length = "0xAC")]
	[Token(Token = "0x60018B1")]
	private override Align UnityEngine.UIElements.IResolvedStyle.get_alignSelf() { }

	[Address(RVA = "0x1B5D598", Offset = "0x1B5D598", Length = "0xAC")]
	[Token(Token = "0x60018B2")]
	private override Color UnityEngine.UIElements.IResolvedStyle.get_backgroundColor() { }

	[Address(RVA = "0x1B5D644", Offset = "0x1B5D644", Length = "0xC8")]
	[Token(Token = "0x60018B3")]
	private override Background UnityEngine.UIElements.IResolvedStyle.get_backgroundImage() { }

	[Address(RVA = "0x1B5D70C", Offset = "0x1B5D70C", Length = "0xB4")]
	[Token(Token = "0x60018B4")]
	private override BackgroundPosition UnityEngine.UIElements.IResolvedStyle.get_backgroundPositionX() { }

	[Address(RVA = "0x1B5D7C0", Offset = "0x1B5D7C0", Length = "0xB4")]
	[Token(Token = "0x60018B5")]
	private override BackgroundPosition UnityEngine.UIElements.IResolvedStyle.get_backgroundPositionY() { }

	[Address(RVA = "0x1B5D874", Offset = "0x1B5D874", Length = "0xAC")]
	[Token(Token = "0x60018B6")]
	private override BackgroundRepeat UnityEngine.UIElements.IResolvedStyle.get_backgroundRepeat() { }

	[Address(RVA = "0x1B5D920", Offset = "0x1B5D920", Length = "0xD0")]
	[Token(Token = "0x60018B7")]
	private override BackgroundSize UnityEngine.UIElements.IResolvedStyle.get_backgroundSize() { }

	[Address(RVA = "0x1B5D9F0", Offset = "0x1B5D9F0", Length = "0xAC")]
	[Token(Token = "0x60018B8")]
	private override Color UnityEngine.UIElements.IResolvedStyle.get_borderBottomColor() { }

	[Address(RVA = "0x1B5DA9C", Offset = "0x1B5DA9C", Length = "0xAC")]
	[Token(Token = "0x60018B9")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_borderBottomLeftRadius() { }

	[Address(RVA = "0x1B5DB48", Offset = "0x1B5DB48", Length = "0xAC")]
	[Token(Token = "0x60018BA")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_borderBottomRightRadius() { }

	[Address(RVA = "0x1B5DBF4", Offset = "0x1B5DBF4", Length = "0xAC")]
	[Token(Token = "0x60018BB")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_borderBottomWidth() { }

	[Address(RVA = "0x1B5DCA0", Offset = "0x1B5DCA0", Length = "0xAC")]
	[Token(Token = "0x60018BC")]
	private override Color UnityEngine.UIElements.IResolvedStyle.get_borderLeftColor() { }

	[Address(RVA = "0x1B5DD4C", Offset = "0x1B5DD4C", Length = "0xAC")]
	[Token(Token = "0x60018BD")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_borderLeftWidth() { }

	[Address(RVA = "0x1B5DDF8", Offset = "0x1B5DDF8", Length = "0xAC")]
	[Token(Token = "0x60018BE")]
	private override Color UnityEngine.UIElements.IResolvedStyle.get_borderRightColor() { }

	[Address(RVA = "0x1B5DEA4", Offset = "0x1B5DEA4", Length = "0xAC")]
	[Token(Token = "0x60018BF")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_borderRightWidth() { }

	[Address(RVA = "0x1B5DF50", Offset = "0x1B5DF50", Length = "0xAC")]
	[Token(Token = "0x60018C0")]
	private override Color UnityEngine.UIElements.IResolvedStyle.get_borderTopColor() { }

	[Address(RVA = "0x1B5DFFC", Offset = "0x1B5DFFC", Length = "0xAC")]
	[Token(Token = "0x60018C1")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_borderTopLeftRadius() { }

	[Address(RVA = "0x1B5E0A8", Offset = "0x1B5E0A8", Length = "0xAC")]
	[Token(Token = "0x60018C2")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_borderTopRightRadius() { }

	[Address(RVA = "0x1B5E154", Offset = "0x1B5E154", Length = "0xAC")]
	[Token(Token = "0x60018C3")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_borderTopWidth() { }

	[Address(RVA = "0x1B5E200", Offset = "0x1B5E200", Length = "0xAC")]
	[Token(Token = "0x60018C4")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_bottom() { }

	[Address(RVA = "0x1B5E2AC", Offset = "0x1B5E2AC", Length = "0xAC")]
	[Token(Token = "0x60018C5")]
	private override Color UnityEngine.UIElements.IResolvedStyle.get_color() { }

	[Address(RVA = "0x1B5E358", Offset = "0x1B5E358", Length = "0xAC")]
	[Token(Token = "0x60018C6")]
	private override DisplayStyle UnityEngine.UIElements.IResolvedStyle.get_display() { }

	[Address(RVA = "0x1B5E404", Offset = "0x1B5E404", Length = "0xAC")]
	[Token(Token = "0x60018C7")]
	private override StyleFloat UnityEngine.UIElements.IResolvedStyle.get_flexBasis() { }

	[Address(RVA = "0x1B5E4B0", Offset = "0x1B5E4B0", Length = "0xAC")]
	[Token(Token = "0x60018C8")]
	private override FlexDirection UnityEngine.UIElements.IResolvedStyle.get_flexDirection() { }

	[Address(RVA = "0x1B5E55C", Offset = "0x1B5E55C", Length = "0xAC")]
	[Token(Token = "0x60018C9")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_flexGrow() { }

	[Address(RVA = "0x1B5E608", Offset = "0x1B5E608", Length = "0xAC")]
	[Token(Token = "0x60018CA")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_flexShrink() { }

	[Address(RVA = "0x1B5E6B4", Offset = "0x1B5E6B4", Length = "0xAC")]
	[Token(Token = "0x60018CB")]
	private override Wrap UnityEngine.UIElements.IResolvedStyle.get_flexWrap() { }

	[Address(RVA = "0x1B5E760", Offset = "0x1B5E760", Length = "0xAC")]
	[Token(Token = "0x60018CC")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_fontSize() { }

	[Address(RVA = "0x1B5E80C", Offset = "0x1B5E80C", Length = "0xAC")]
	[Token(Token = "0x60018CD")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_height() { }

	[Address(RVA = "0x1B5E8B8", Offset = "0x1B5E8B8", Length = "0xAC")]
	[Token(Token = "0x60018CE")]
	private override Justify UnityEngine.UIElements.IResolvedStyle.get_justifyContent() { }

	[Address(RVA = "0x1B5E964", Offset = "0x1B5E964", Length = "0xAC")]
	[Token(Token = "0x60018CF")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_left() { }

	[Address(RVA = "0x1B5EA10", Offset = "0x1B5EA10", Length = "0xAC")]
	[Token(Token = "0x60018D0")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_letterSpacing() { }

	[Address(RVA = "0x1B5EABC", Offset = "0x1B5EABC", Length = "0xAC")]
	[Token(Token = "0x60018D1")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_marginBottom() { }

	[Address(RVA = "0x1B5EB68", Offset = "0x1B5EB68", Length = "0xAC")]
	[Token(Token = "0x60018D2")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_marginLeft() { }

	[Address(RVA = "0x1B5EC14", Offset = "0x1B5EC14", Length = "0xAC")]
	[Token(Token = "0x60018D3")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_marginRight() { }

	[Address(RVA = "0x1B5ECC0", Offset = "0x1B5ECC0", Length = "0xAC")]
	[Token(Token = "0x60018D4")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_marginTop() { }

	[Address(RVA = "0x1B5ED6C", Offset = "0x1B5ED6C", Length = "0xAC")]
	[Token(Token = "0x60018D5")]
	private override StyleFloat UnityEngine.UIElements.IResolvedStyle.get_maxHeight() { }

	[Address(RVA = "0x1B5EE18", Offset = "0x1B5EE18", Length = "0xAC")]
	[Token(Token = "0x60018D6")]
	private override StyleFloat UnityEngine.UIElements.IResolvedStyle.get_maxWidth() { }

	[Address(RVA = "0x1B5EEC4", Offset = "0x1B5EEC4", Length = "0xAC")]
	[Token(Token = "0x60018D7")]
	private override StyleFloat UnityEngine.UIElements.IResolvedStyle.get_minHeight() { }

	[Address(RVA = "0x1B5EF70", Offset = "0x1B5EF70", Length = "0xAC")]
	[Token(Token = "0x60018D8")]
	private override StyleFloat UnityEngine.UIElements.IResolvedStyle.get_minWidth() { }

	[Address(RVA = "0x1B5F01C", Offset = "0x1B5F01C", Length = "0xAC")]
	[Token(Token = "0x60018D9")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_opacity() { }

	[Address(RVA = "0x1B5F0C8", Offset = "0x1B5F0C8", Length = "0xAC")]
	[Token(Token = "0x60018DA")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_paddingBottom() { }

	[Address(RVA = "0x1B5F174", Offset = "0x1B5F174", Length = "0xAC")]
	[Token(Token = "0x60018DB")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_paddingLeft() { }

	[Address(RVA = "0x1B5F220", Offset = "0x1B5F220", Length = "0xAC")]
	[Token(Token = "0x60018DC")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_paddingRight() { }

	[Address(RVA = "0x1B5F2CC", Offset = "0x1B5F2CC", Length = "0xAC")]
	[Token(Token = "0x60018DD")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_paddingTop() { }

	[Address(RVA = "0x1B5F378", Offset = "0x1B5F378", Length = "0xAC")]
	[Token(Token = "0x60018DE")]
	private override Position UnityEngine.UIElements.IResolvedStyle.get_position() { }

	[Address(RVA = "0x1B5F424", Offset = "0x1B5F424", Length = "0xAC")]
	[Token(Token = "0x60018DF")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_right() { }

	[Address(RVA = "0x1B5F4D0", Offset = "0x1B5F4D0", Length = "0xD0")]
	[Token(Token = "0x60018E0")]
	private override Rotate UnityEngine.UIElements.IResolvedStyle.get_rotate() { }

	[Address(RVA = "0x1B5F5A0", Offset = "0x1B5F5A0", Length = "0xAC")]
	[Token(Token = "0x60018E1")]
	private override Scale UnityEngine.UIElements.IResolvedStyle.get_scale() { }

	[Address(RVA = "0x1B5F64C", Offset = "0x1B5F64C", Length = "0xAC")]
	[Token(Token = "0x60018E2")]
	private override TextOverflow UnityEngine.UIElements.IResolvedStyle.get_textOverflow() { }

	[Address(RVA = "0x1B5F6F8", Offset = "0x1B5F6F8", Length = "0xAC")]
	[Token(Token = "0x60018E3")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_top() { }

	[Address(RVA = "0x1B5F7A4", Offset = "0x1B5F7A4", Length = "0xAC")]
	[Token(Token = "0x60018E4")]
	private override Vector3 UnityEngine.UIElements.IResolvedStyle.get_transformOrigin() { }

	[Address(RVA = "0x1B5F850", Offset = "0x1B5F850", Length = "0xAC")]
	[Token(Token = "0x60018E5")]
	private override IEnumerable<TimeValue> UnityEngine.UIElements.IResolvedStyle.get_transitionDelay() { }

	[Address(RVA = "0x1B5F8FC", Offset = "0x1B5F8FC", Length = "0xAC")]
	[Token(Token = "0x60018E6")]
	private override IEnumerable<TimeValue> UnityEngine.UIElements.IResolvedStyle.get_transitionDuration() { }

	[Address(RVA = "0x1B5F9A8", Offset = "0x1B5F9A8", Length = "0xAC")]
	[Token(Token = "0x60018E7")]
	private override IEnumerable<StylePropertyName> UnityEngine.UIElements.IResolvedStyle.get_transitionProperty() { }

	[Address(RVA = "0x1B5FA54", Offset = "0x1B5FA54", Length = "0xAC")]
	[Token(Token = "0x60018E8")]
	private override IEnumerable<EasingFunction> UnityEngine.UIElements.IResolvedStyle.get_transitionTimingFunction() { }

	[Address(RVA = "0x1B5FB00", Offset = "0x1B5FB00", Length = "0xAC")]
	[Token(Token = "0x60018E9")]
	private override Vector3 UnityEngine.UIElements.IResolvedStyle.get_translate() { }

	[Address(RVA = "0x1B5FBAC", Offset = "0x1B5FBAC", Length = "0xAC")]
	[Token(Token = "0x60018EA")]
	private override Color UnityEngine.UIElements.IResolvedStyle.get_unityBackgroundImageTintColor() { }

	[Address(RVA = "0x1B5FC58", Offset = "0x1B5FC58", Length = "0xAC")]
	[Token(Token = "0x60018EB")]
	private override EditorTextRenderingMode UnityEngine.UIElements.IResolvedStyle.get_unityEditorTextRenderingMode() { }

	[Address(RVA = "0x1B5FD04", Offset = "0x1B5FD04", Length = "0xAC")]
	[Token(Token = "0x60018EC")]
	private override Font UnityEngine.UIElements.IResolvedStyle.get_unityFont() { }

	[Address(RVA = "0x1B5FDB0", Offset = "0x1B5FDB0", Length = "0xAC")]
	[Token(Token = "0x60018ED")]
	private override FontDefinition UnityEngine.UIElements.IResolvedStyle.get_unityFontDefinition() { }

	[Address(RVA = "0x1B5FE5C", Offset = "0x1B5FE5C", Length = "0xAC")]
	[Token(Token = "0x60018EE")]
	private override FontStyle UnityEngine.UIElements.IResolvedStyle.get_unityFontStyleAndWeight() { }

	[Address(RVA = "0x1B5FF08", Offset = "0x1B5FF08", Length = "0xAC")]
	[Token(Token = "0x60018EF")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_unityParagraphSpacing() { }

	[Address(RVA = "0x1B5FFB4", Offset = "0x1B5FFB4", Length = "0xAC")]
	[Token(Token = "0x60018F0")]
	private override int UnityEngine.UIElements.IResolvedStyle.get_unitySliceBottom() { }

	[Address(RVA = "0x1B60060", Offset = "0x1B60060", Length = "0xAC")]
	[Token(Token = "0x60018F1")]
	private override int UnityEngine.UIElements.IResolvedStyle.get_unitySliceLeft() { }

	[Address(RVA = "0x1B6010C", Offset = "0x1B6010C", Length = "0xAC")]
	[Token(Token = "0x60018F2")]
	private override int UnityEngine.UIElements.IResolvedStyle.get_unitySliceRight() { }

	[Address(RVA = "0x1B601B8", Offset = "0x1B601B8", Length = "0xAC")]
	[Token(Token = "0x60018F3")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_unitySliceScale() { }

	[Address(RVA = "0x1B60264", Offset = "0x1B60264", Length = "0xAC")]
	[Token(Token = "0x60018F4")]
	private override int UnityEngine.UIElements.IResolvedStyle.get_unitySliceTop() { }

	[Address(RVA = "0x1B60310", Offset = "0x1B60310", Length = "0xAC")]
	[Token(Token = "0x60018F5")]
	private override SliceType UnityEngine.UIElements.IResolvedStyle.get_unitySliceType() { }

	[Address(RVA = "0x1B603BC", Offset = "0x1B603BC", Length = "0xAC")]
	[Token(Token = "0x60018F6")]
	private override TextAnchor UnityEngine.UIElements.IResolvedStyle.get_unityTextAlign() { }

	[Address(RVA = "0x1B60468", Offset = "0x1B60468", Length = "0xAC")]
	[Token(Token = "0x60018F7")]
	private override TextGeneratorType UnityEngine.UIElements.IResolvedStyle.get_unityTextGenerator() { }

	[Address(RVA = "0x1B60514", Offset = "0x1B60514", Length = "0xAC")]
	[Token(Token = "0x60018F8")]
	private override Color UnityEngine.UIElements.IResolvedStyle.get_unityTextOutlineColor() { }

	[Address(RVA = "0x1B605C0", Offset = "0x1B605C0", Length = "0xAC")]
	[Token(Token = "0x60018F9")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_unityTextOutlineWidth() { }

	[Address(RVA = "0x1B6066C", Offset = "0x1B6066C", Length = "0xAC")]
	[Token(Token = "0x60018FA")]
	private override TextOverflowPosition UnityEngine.UIElements.IResolvedStyle.get_unityTextOverflowPosition() { }

	[Address(RVA = "0x1B60718", Offset = "0x1B60718", Length = "0xAC")]
	[Token(Token = "0x60018FB")]
	private override Visibility UnityEngine.UIElements.IResolvedStyle.get_visibility() { }

	[Address(RVA = "0x1B607C4", Offset = "0x1B607C4", Length = "0xAC")]
	[Token(Token = "0x60018FC")]
	private override WhiteSpace UnityEngine.UIElements.IResolvedStyle.get_whiteSpace() { }

	[Address(RVA = "0x1B60870", Offset = "0x1B60870", Length = "0xAC")]
	[Token(Token = "0x60018FD")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_width() { }

	[Address(RVA = "0x1B6091C", Offset = "0x1B6091C", Length = "0xAC")]
	[Token(Token = "0x60018FE")]
	private override float UnityEngine.UIElements.IResolvedStyle.get_wordSpacing() { }

	[Address(RVA = "0x1B61FC0", Offset = "0x1B61FC0", Length = "0xE0")]
	[Token(Token = "0x6001918")]
	private override void UnityEngine.UIElements.IStylePropertyAnimations.CancelAllAnimations() { }

	[Address(RVA = "0x1B61EF0", Offset = "0x1B61EF0", Length = "0xD0")]
	[Token(Token = "0x6001917")]
	private override void UnityEngine.UIElements.IStylePropertyAnimations.CancelAnimation(StylePropertyId id) { }

	[Address(RVA = "0x1B60B34", Offset = "0x1B60B34", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001903")]
	private override int UnityEngine.UIElements.IStylePropertyAnimations.get_completedAnimationCount() { }

	[Address(RVA = "0x1B60B24", Offset = "0x1B60B24", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001901")]
	private override int UnityEngine.UIElements.IStylePropertyAnimations.get_runningAnimationCount() { }

	[Address(RVA = "0x1B62168", Offset = "0x1B62168", Length = "0xEC")]
	[Token(Token = "0x600191A")]
	private override void UnityEngine.UIElements.IStylePropertyAnimations.GetAllAnimations(List<StylePropertyId> outPropertyIds) { }

	[Address(RVA = "0x1B60B3C", Offset = "0x1B60B3C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001904")]
	private override void UnityEngine.UIElements.IStylePropertyAnimations.set_completedAnimationCount(int value) { }

	[Address(RVA = "0x1B60B2C", Offset = "0x1B60B2C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001902")]
	private override void UnityEngine.UIElements.IStylePropertyAnimations.set_runningAnimationCount(int value) { }

	[Address(RVA = "0x1B61D90", Offset = "0x1B61D90", Length = "0x160")]
	[Token(Token = "0x6001916")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, BackgroundSize from, BackgroundSize to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B61494", Offset = "0x1B61494", Length = "0x160")]
	[Token(Token = "0x600190F")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, TextShadow from, TextShadow to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B61724", Offset = "0x1B61724", Length = "0x160")]
	[Token(Token = "0x6001911")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Translate from, Translate to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B61C74", Offset = "0x1B61C74", Length = "0x11C")]
	[Token(Token = "0x6001915")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, BackgroundRepeat from, BackgroundRepeat to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B61378", Offset = "0x1B61378", Length = "0x11C")]
	[Token(Token = "0x600190E")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Font from, Font to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B61248", Offset = "0x1B61248", Length = "0x130")]
	[Token(Token = "0x600190D")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, FontDefinition from, FontDefinition to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B61108", Offset = "0x1B61108", Length = "0x140")]
	[Token(Token = "0x600190C")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Background from, Background to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B60E9C", Offset = "0x1B60E9C", Length = "0x150")]
	[Token(Token = "0x600190A")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Color from, Color to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B615F4", Offset = "0x1B615F4", Length = "0x130")]
	[Token(Token = "0x6001910")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Scale from, Scale to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B61884", Offset = "0x1B61884", Length = "0x160")]
	[Token(Token = "0x6001912")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Rotate from, Rotate to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B60C64", Offset = "0x1B60C64", Length = "0x11C")]
	[Token(Token = "0x6001908")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, int from, int to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B60B60", Offset = "0x1B60B60", Length = "0x104")]
	[Token(Token = "0x6001907")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, float from, float to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B619E4", Offset = "0x1B619E4", Length = "0x160")]
	[Token(Token = "0x6001913")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, TransformOrigin from, TransformOrigin to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B61B44", Offset = "0x1B61B44", Length = "0x130")]
	[Token(Token = "0x6001914")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, BackgroundPosition from, BackgroundPosition to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B60D80", Offset = "0x1B60D80", Length = "0x11C")]
	[Token(Token = "0x6001909")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.Start(StylePropertyId id, Length from, Length to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B60FEC", Offset = "0x1B60FEC", Length = "0x11C")]
	[Token(Token = "0x600190B")]
	private override bool UnityEngine.UIElements.IStylePropertyAnimations.StartEnum(StylePropertyId id, int from, int to, int durationMs, int delayMs, Func<Single, Single> easingCurve) { }

	[Address(RVA = "0x1B620A0", Offset = "0x1B620A0", Length = "0xC8")]
	[Token(Token = "0x6001919")]
	private override void UnityEngine.UIElements.IStylePropertyAnimations.UpdateAnimation(StylePropertyId id) { }

	[Address(RVA = "0x1B63320", Offset = "0x1B63320", Length = "0xAC")]
	[Token(Token = "0x6001934")]
	private override Vector3 UnityEngine.UIElements.ITransform.get_position() { }

	[Address(RVA = "0x1B6358C", Offset = "0x1B6358C", Length = "0xD8")]
	[Token(Token = "0x6001936")]
	private override Vector3 UnityEngine.UIElements.ITransform.get_scale() { }

	[Address(RVA = "0x1B633CC", Offset = "0x1B633CC", Length = "0x158")]
	[Token(Token = "0x6001935")]
	private override void UnityEngine.UIElements.ITransform.set_position(Vector3 value) { }

	[Address(RVA = "0x1B706E4", Offset = "0x1B706E4", Length = "0xB4")]
	[Token(Token = "0x6001A27")]
	private override IVisualElementScheduledItem UnityEngine.UIElements.IVisualElementScheduler.Execute(Action updateEvent) { }

	[Address(RVA = "0x1B70630", Offset = "0x1B70630", Length = "0xB4")]
	[Token(Token = "0x6001A26")]
	private override IVisualElementScheduledItem UnityEngine.UIElements.IVisualElementScheduler.Execute(Action<TimerState> timerUpdateEvent) { }

	[Address(RVA = "0x1B6AD70", Offset = "0x1B6AD70", Length = "0x78")]
	[Token(Token = "0x60019BA")]
	internal void UnregisterAnimation(IValueAnimationUpdate anim) { }

	[Address(RVA = "0x1B6882C", Offset = "0x1B6882C", Length = "0xD0")]
	[Token(Token = "0x60019BB")]
	private void UnregisterRunningAnimations() { }

	[Address(RVA = "0x1B64B40", Offset = "0x1B64B40", Length = "0x2CC")]
	[Token(Token = "0x600194A")]
	internal void UpdateBoundingBox() { }

	[Address(RVA = "0x1B6A7C0", Offset = "0x1B6A7C0", Length = "0x448")]
	[Token(Token = "0x60019B5")]
	internal void UpdateCursorStyle(long eventType) { }

	[Address(RVA = "0x1B6E28C", Offset = "0x1B6E28C", Length = "0xA4")]
	[Token(Token = "0x60019D6")]
	private void UpdateEventInterestParentCategories() { }

	[Address(RVA = "0x1B673C4", Offset = "0x1B673C4", Length = "0x8C")]
	[Token(Token = "0x60019D5")]
	private void UpdateEventInterestSelfCategories() { }

	[Address(RVA = "0x1B66960", Offset = "0x1B66960", Length = "0x100")]
	[Token(Token = "0x600196C")]
	internal void UpdateHoverPseudoState() { }

	[Address(RVA = "0x1B66B78", Offset = "0x1B66B78", Length = "0x68")]
	[Token(Token = "0x600196E")]
	internal void UpdateHoverPseudoStateAfterCaptureChange(int pointerId) { }

	[Address(RVA = "0x1B65074", Offset = "0x1B65074", Length = "0x35C")]
	[Token(Token = "0x600194D")]
	private void UpdateLocalBoundsAndPickingBounds3D() { }

	[Address(RVA = "0x1B64E50", Offset = "0x1B64E50", Length = "0xF0")]
	[Token(Token = "0x600194B")]
	internal void UpdateWorldBoundingBox() { }

	[Address(RVA = "0x1B65CDC", Offset = "0x1B65CDC", Length = "0x2F8")]
	[Token(Token = "0x6001960")]
	private void UpdateWorldClip() { }

	[Address(RVA = "0x1B65558", Offset = "0x1B65558", Length = "0x2F4")]
	[Token(Token = "0x6001958")]
	internal void UpdateWorldTransform() { }

	[Address(RVA = "0x1B65874", Offset = "0x1B65874", Length = "0x58")]
	[Token(Token = "0x6001959")]
	internal void UpdateWorldTransformInverse() { }

	[Address(RVA = "0x1B682E8", Offset = "0x1B682E8", Length = "0x1EC")]
	[Token(Token = "0x6001982")]
	private void WillChangePanel(BaseVisualElementPanel destinationPanel) { }

}

