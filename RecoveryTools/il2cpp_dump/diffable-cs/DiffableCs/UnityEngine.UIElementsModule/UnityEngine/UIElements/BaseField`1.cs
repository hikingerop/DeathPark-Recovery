namespace UnityEngine.UIElements;

[Token(Token = "0x20000E4")]
public abstract class BaseField : BindableElement, INotifyValueChanged<TValueType>, IEditableElement
{
	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000E5")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000467")]
		private UxmlStringAttributeDescription m_Label; //Field offset: 0x0

		[Address(RVA = "0x10843F0", Offset = "0x10843F0", Length = "0xEC")]
		[Token(Token = "0x6000708")]
		public UxmlTraits() { }

		[Address(RVA = "0x10844DC", Offset = "0x10844DC", Length = "0x15C")]
		[Token(Token = "0x6000709")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000446")]
	internal static readonly BindingId valueProperty; //Field offset: 0x0
	[Token(Token = "0x4000455")]
	private static CustomStyleProperty<Single> s_LabelBaseMinWidthProperty; //Field offset: 0x0
	[Token(Token = "0x4000454")]
	private static CustomStyleProperty<Single> s_LabelExtraPaddingProperty; //Field offset: 0x0
	[Token(Token = "0x4000453")]
	private static CustomStyleProperty<Single> s_LabelWidthRatioProperty; //Field offset: 0x0
	[Token(Token = "0x4000452")]
	protected private static readonly PropertyName serializedPropertyCopyName; //Field offset: 0x0
	[Token(Token = "0x4000450")]
	private static readonly string inspectorFieldUssClassName; //Field offset: 0x0
	[Token(Token = "0x400044F")]
	public static readonly string alignedFieldUssClassName; //Field offset: 0x0
	[Token(Token = "0x400044E")]
	public static readonly string mixedValueLabelUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000451")]
	protected private static readonly string mixedValueString; //Field offset: 0x0
	[Token(Token = "0x400044C")]
	public static readonly string noLabelVariantUssClassName; //Field offset: 0x0
	[Token(Token = "0x400044B")]
	public static readonly string inputUssClassName; //Field offset: 0x0
	[Token(Token = "0x400044A")]
	public static readonly string labelUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000449")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x4000448")]
	internal static readonly BindingId showMixedValueProperty; //Field offset: 0x0
	[Token(Token = "0x4000447")]
	internal static readonly BindingId labelProperty; //Field offset: 0x0
	[Token(Token = "0x400044D")]
	public static readonly string labelDraggerVariantUssClassName; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400045F")]
	private Label <labelElement>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000464")]
	private VisualElement m_CachedInspectorElement; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000463")]
	private VisualElement m_CachedContextWidthElement; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000462")]
	private bool m_SkipValidation; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000461")]
	private Label m_MixedValueLabel; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000460")]
	private bool m_ShowMixedValue; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400045E")]
	private DispatchMode <dispatchMode>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000456")]
	private float m_LabelWidthRatio; //Field offset: 0x0
	[DontCreateProperty]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x400045C")]
	private TValueType m_Value; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400045B")]
	private Action viewDataRestored; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400045A")]
	internal Action<Expression> expressionEvaluated; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000459")]
	private VisualElement m_VisualInput; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000458")]
	private float m_LabelBaseMinWidth; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000457")]
	private float m_LabelExtraPadding; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000465")]
	private Action <UnityEngine.UIElements.IEditableElement.editingStarted>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400045D")]
	private Func<TValueType, TValueType> onValidateValue; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000466")]
	private Action <UnityEngine.UIElements.IEditableElement.editingEnded>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x14000013")]
	internal event Func<TValueType, TValueType> onValidateValue
	{
		[Address(RVA = "0xF903D8", Offset = "0xF903D8", Length = "0xE4")]
		[CompilerGenerated]
		[Token(Token = "0x60006E4")]
		internal add { } //Length: 228
		[Address(RVA = "0xF904BC", Offset = "0xF904BC", Length = "0xE4")]
		[CompilerGenerated]
		[Token(Token = "0x60006E5")]
		internal remove { } //Length: 228
	}

	[Token(Token = "0x14000012")]
	internal event Action viewDataRestored
	{
		[Address(RVA = "0xF8FEC0", Offset = "0xF8FEC0", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x60006DE")]
		internal add { } //Length: 220
		[Address(RVA = "0xF8FF9C", Offset = "0xF8FF9C", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x60006DF")]
		internal remove { } //Length: 220
	}

	[Token(Token = "0x1700010A")]
	override bool canSwitchToMixedValue
	{
		[Address(RVA = "0xF90FFC", Offset = "0xF90FFC", Length = "0x8")]
		[Token(Token = "0x60006F0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000105")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal DispatchMode dispatchMode
	{
		[Address(RVA = "0xF905A0", Offset = "0xF905A0", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x60006E6")]
		internal get { } //Length: 40
		[Address(RVA = "0xF905C8", Offset = "0xF905C8", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x60006E7")]
		internal set { } //Length: 72
	}

	[CreateProperty]
	[Token(Token = "0x17000108")]
	public override string label
	{
		[Address(RVA = "0xF90BAC", Offset = "0xF90BAC", Length = "0x48")]
		[Token(Token = "0x60006EC")]
		 get { } //Length: 72
		[Address(RVA = "0xF90BF4", Offset = "0xF90BF4", Length = "0x2D0")]
		[Token(Token = "0x60006ED")]
		 set { } //Length: 720
	}

	[Token(Token = "0x17000107")]
	public private override Label labelElement
	{
		[Address(RVA = "0xF90B3C", Offset = "0xF90B3C", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x60006EA")]
		 get { } //Length: 40
		[Address(RVA = "0xF90B64", Offset = "0xF90B64", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x60006EB")]
		private set { } //Length: 72
	}

	[Token(Token = "0x1700010B")]
	protected Label mixedValueLabel
	{
		[Address(RVA = "0xF91004", Offset = "0xF91004", Length = "0x200")]
		[Token(Token = "0x60006F1")]
		 get { } //Length: 512
	}

	[Token(Token = "0x17000104")]
	protected TValueType rawValue
	{
		[Address(RVA = "0xF902E0", Offset = "0xF902E0", Length = "0x44")]
		[Token(Token = "0x60006E2")]
		 get { } //Length: 68
		[Address(RVA = "0xF90324", Offset = "0xF90324", Length = "0xB4")]
		[Token(Token = "0x60006E3")]
		 set { } //Length: 180
	}

	[CreateProperty]
	[Token(Token = "0x17000109")]
	public override bool showMixedValue
	{
		[Address(RVA = "0xF90EC4", Offset = "0xF90EC4", Length = "0x28")]
		[Token(Token = "0x60006EE")]
		 get { } //Length: 40
		[Address(RVA = "0xF90EEC", Offset = "0xF90EEC", Length = "0x110")]
		[Token(Token = "0x60006EF")]
		 set { } //Length: 272
	}

	[Token(Token = "0x1700010D")]
	private override Action UnityEngine.UIElements.IEditableElement.editingEnded
	{
		[Address(RVA = "0xF9122C", Offset = "0xF9122C", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x60006F3")]
		private get { } //Length: 40
	}

	[Token(Token = "0x1700010C")]
	private override Action UnityEngine.UIElements.IEditableElement.editingStarted
	{
		[Address(RVA = "0xF91204", Offset = "0xF91204", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x60006F2")]
		private get { } //Length: 40
	}

	[CreateProperty]
	[Token(Token = "0x17000106")]
	public override TValueType value
	{
		[Address(RVA = "0xF90610", Offset = "0xF90610", Length = "0x44")]
		[Token(Token = "0x60006E8")]
		 get { } //Length: 68
		[Address(RVA = "0xF90654", Offset = "0xF90654", Length = "0x4E8")]
		[Token(Token = "0x60006E9")]
		 set { } //Length: 1256
	}

	[Token(Token = "0x17000103")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal VisualElement visualInput
	{
		[Address(RVA = "0xF90078", Offset = "0xF90078", Length = "0x28")]
		[Token(Token = "0x60006E0")]
		internal get { } //Length: 40
		[Address(RVA = "0xF900A0", Offset = "0xF900A0", Length = "0x240")]
		[Token(Token = "0x60006E1")]
		internal set { } //Length: 576
	}

	[Address(RVA = "0xF93458", Offset = "0xF93458", Length = "0xF98")]
	[Token(Token = "0x6000707")]
	private static BaseField`1() { }

	[Address(RVA = "0xF915E0", Offset = "0xF915E0", Length = "0x44")]
	[Token(Token = "0x60006F5")]
	protected BaseField`1(string label, VisualElement visualInput) { }

	[Address(RVA = "0xF91254", Offset = "0xF91254", Length = "0x38C")]
	[Token(Token = "0x60006F4")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal BaseField`1(string label) { }

	[Address(RVA = "0xF903D8", Offset = "0xF903D8", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x60006E4")]
	internal void add_onValidateValue(Func<TValueType, TValueType> value) { }

	[Address(RVA = "0xF8FEC0", Offset = "0xF8FEC0", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x60006DE")]
	internal void add_viewDataRestored(Action value) { }

	[Address(RVA = "0xF92334", Offset = "0xF92334", Length = "0x664")]
	[Token(Token = "0x60006FF")]
	private void AlignLabel() { }

	[Address(RVA = "0xF92998", Offset = "0xF92998", Length = "0xB8")]
	[Token(Token = "0x6000700")]
	private Rect ComputeTooltipRect() { }

	[Address(RVA = "0xF91ED4", Offset = "0xF91ED4", Length = "0xC4")]
	[Token(Token = "0x60006FC")]
	internal void EndEditing(EventBase e) { }

	[Address(RVA = "0xF91624", Offset = "0xF91624", Length = "0x148")]
	[Token(Token = "0x60006F6")]
	internal override bool EqualsCurrentValue(TValueType value) { }

	[Address(RVA = "0xF90FFC", Offset = "0xF90FFC", Length = "0x8")]
	[Token(Token = "0x60006F0")]
	override bool get_canSwitchToMixedValue() { }

	[Address(RVA = "0xF905A0", Offset = "0xF905A0", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x60006E6")]
	internal DispatchMode get_dispatchMode() { }

	[Address(RVA = "0xF90BAC", Offset = "0xF90BAC", Length = "0x48")]
	[Token(Token = "0x60006EC")]
	public override string get_label() { }

	[Address(RVA = "0xF90B3C", Offset = "0xF90B3C", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x60006EA")]
	public override Label get_labelElement() { }

	[Address(RVA = "0xF91004", Offset = "0xF91004", Length = "0x200")]
	[Token(Token = "0x60006F1")]
	protected Label get_mixedValueLabel() { }

	[Address(RVA = "0xF902E0", Offset = "0xF902E0", Length = "0x44")]
	[Token(Token = "0x60006E2")]
	protected TValueType get_rawValue() { }

	[Address(RVA = "0xF90EC4", Offset = "0xF90EC4", Length = "0x28")]
	[Token(Token = "0x60006EE")]
	public override bool get_showMixedValue() { }

	[Address(RVA = "0xF90610", Offset = "0xF90610", Length = "0x44")]
	[Token(Token = "0x60006E8")]
	public override TValueType get_value() { }

	[Address(RVA = "0xF90078", Offset = "0xF90078", Length = "0x28")]
	[Token(Token = "0x60006E0")]
	internal VisualElement get_visualInput() { }

	[Address(RVA = "0xF92A50", Offset = "0xF92A50", Length = "0x10")]
	[Token(Token = "0x6000701")]
	internal virtual Rect GetTooltipRect() { }

	[Address(RVA = "0xF92C14", Offset = "0xF92C14", Length = "0x174")]
	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(TooltipEvent)})]
	[Token(Token = "0x6000703")]
	protected virtual void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0xF9176C", Offset = "0xF9176C", Length = "0x458")]
	[Token(Token = "0x60006F7")]
	private void OnAttachToPanel(AttachToPanelEvent e) { }

	[Address(RVA = "0xF91F98", Offset = "0xF91F98", Length = "0x38C")]
	[Token(Token = "0x60006FD")]
	private void OnCustomStyleResolved(CustomStyleResolvedEvent evt) { }

	[Address(RVA = "0xF91BC4", Offset = "0xF91BC4", Length = "0x58")]
	[Token(Token = "0x60006F8")]
	private void OnDetachFromPanel(DetachFromPanelEvent e) { }

	[Address(RVA = "0xF92324", Offset = "0xF92324", Length = "0x10")]
	[Token(Token = "0x60006FE")]
	private void OnInspectorFieldGeometryChanged(GeometryChangedEvent e) { }

	[Address(RVA = "0xF92F98", Offset = "0xF92F98", Length = "0x4C0")]
	[Token(Token = "0x6000706")]
	internal virtual void OnViewDataReady() { }

	[Address(RVA = "0xF91C1C", Offset = "0xF91C1C", Length = "0xFC")]
	[Token(Token = "0x60006F9")]
	internal override void RegisterEditingCallbacks() { }

	[Address(RVA = "0xF904BC", Offset = "0xF904BC", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x60006E5")]
	internal void remove_onValidateValue(Func<TValueType, TValueType> value) { }

	[Address(RVA = "0xF8FF9C", Offset = "0xF8FF9C", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x60006DF")]
	internal void remove_viewDataRestored(Action value) { }

	[Address(RVA = "0xF905C8", Offset = "0xF905C8", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x60006E7")]
	internal void set_dispatchMode(DispatchMode value) { }

	[Address(RVA = "0xF90BF4", Offset = "0xF90BF4", Length = "0x2D0")]
	[Token(Token = "0x60006ED")]
	public void set_label(string value) { }

	[Address(RVA = "0xF90B64", Offset = "0xF90B64", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x60006EB")]
	private void set_labelElement(Label value) { }

	[Address(RVA = "0xF90324", Offset = "0xF90324", Length = "0xB4")]
	[Token(Token = "0x60006E3")]
	protected void set_rawValue(TValueType value) { }

	[Address(RVA = "0xF90EEC", Offset = "0xF90EEC", Length = "0x110")]
	[Token(Token = "0x60006EF")]
	public override void set_showMixedValue(bool value) { }

	[Address(RVA = "0xF90654", Offset = "0xF90654", Length = "0x4E8")]
	[Token(Token = "0x60006E9")]
	public override void set_value(TValueType value) { }

	[Address(RVA = "0xF900A0", Offset = "0xF900A0", Length = "0x240")]
	[Token(Token = "0x60006E1")]
	internal void set_visualInput(VisualElement value) { }

	[Address(RVA = "0xF92DBC", Offset = "0xF92DBC", Length = "0x1DC")]
	[Token(Token = "0x6000705")]
	public override void SetValueWithoutNotify(TValueType newValue) { }

	[Address(RVA = "0xF91E14", Offset = "0xF91E14", Length = "0xC0")]
	[Token(Token = "0x60006FB")]
	internal void StartEditing(EventBase e) { }

	[Address(RVA = "0xF9122C", Offset = "0xF9122C", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x60006F3")]
	private override Action UnityEngine.UIElements.IEditableElement.get_editingEnded() { }

	[Address(RVA = "0xF91204", Offset = "0xF91204", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x60006F2")]
	private override Action UnityEngine.UIElements.IEditableElement.get_editingStarted() { }

	[Address(RVA = "0xF91D18", Offset = "0xF91D18", Length = "0xFC")]
	[Token(Token = "0x60006FA")]
	internal override void UnregisterEditingCallbacks() { }

	[Address(RVA = "0xF92D88", Offset = "0xF92D88", Length = "0x34")]
	[Token(Token = "0x6000704")]
	protected override void UpdateMixedValueContent() { }

	[Address(RVA = "0xF92A60", Offset = "0xF92A60", Length = "0x1B4")]
	[Token(Token = "0x6000702")]
	internal TValueType ValidatedValue(TValueType value) { }

}

