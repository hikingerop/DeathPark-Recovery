namespace UnityEngine.UIElements;

[Token(Token = "0x20000FF")]
public class MinMaxSlider : BaseField<Vector2>
{
	[Token(Token = "0x2000102")]
	private enum DragState
	{
		MinThumb = 0,
		MaxThumb = 1,
		MiddleThumb = 2,
		NoThumb = 3,
	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000100")]
	internal class UxmlFactory : UxmlFactory<MinMaxSlider, UxmlTraits>
	{

		[Address(RVA = "0x1C3FF58", Offset = "0x1C3FF58", Length = "0x48")]
		[Token(Token = "0x60007FF")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000101")]
	internal class UxmlTraits : UxmlTraits<Vector2>
	{
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40004E5")]
		private UxmlFloatAttributeDescription m_MinValue; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40004E6")]
		private UxmlFloatAttributeDescription m_MaxValue; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40004E7")]
		private UxmlFloatAttributeDescription m_LowLimit; //Field offset: 0xA8
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x40004E8")]
		private UxmlFloatAttributeDescription m_HighLimit; //Field offset: 0xB0

		[Address(RVA = "0x1C3FFA0", Offset = "0x1C3FFA0", Length = "0x1EC")]
		[Token(Token = "0x6000800")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C4018C", Offset = "0x1C4018C", Length = "0x200")]
		[Token(Token = "0x6000801")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40004CF")]
	internal static readonly BindingId minValueProperty; //Field offset: 0x0
	[Token(Token = "0x40004D0")]
	internal static readonly BindingId maxValueProperty; //Field offset: 0x98
	[Token(Token = "0x40004D1")]
	internal static readonly BindingId rangeProperty; //Field offset: 0x130
	[Token(Token = "0x40004D2")]
	internal static readonly BindingId lowLimitProperty; //Field offset: 0x1C8
	[Token(Token = "0x40004D3")]
	internal static readonly BindingId highLimitProperty; //Field offset: 0x260
	[Token(Token = "0x40004DD")]
	public static readonly string ussClassName; //Field offset: 0x2F8
	[Token(Token = "0x40004DE")]
	public static readonly string labelUssClassName; //Field offset: 0x300
	[Token(Token = "0x40004DF")]
	public static readonly string inputUssClassName; //Field offset: 0x308
	[Token(Token = "0x40004E0")]
	public static readonly string trackerUssClassName; //Field offset: 0x310
	[Token(Token = "0x40004E1")]
	public static readonly string draggerUssClassName; //Field offset: 0x318
	[Token(Token = "0x40004E2")]
	public static readonly string minThumbUssClassName; //Field offset: 0x320
	[Token(Token = "0x40004E3")]
	public static readonly string maxThumbUssClassName; //Field offset: 0x328
	[Token(Token = "0x40004E4")]
	public static readonly string movableUssClassName; //Field offset: 0x330
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x538")]
	[Token(Token = "0x40004D4")]
	private VisualElement <dragElement>k__BackingField; //Field offset: 0x538
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x540")]
	[Token(Token = "0x40004D5")]
	private VisualElement <dragMinThumb>k__BackingField; //Field offset: 0x540
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x548")]
	[Token(Token = "0x40004D6")]
	private VisualElement <dragMaxThumb>k__BackingField; //Field offset: 0x548
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x550")]
	[Token(Token = "0x40004D7")]
	private ClampedDragger<Single> <clampedDragger>k__BackingField; //Field offset: 0x550
	[FieldOffset(Offset = "0x558")]
	[Token(Token = "0x40004D8")]
	private Vector2 m_DragElementStartPos; //Field offset: 0x558
	[FieldOffset(Offset = "0x560")]
	[Token(Token = "0x40004D9")]
	private Vector2 m_ValueStartPos; //Field offset: 0x560
	[FieldOffset(Offset = "0x568")]
	[Token(Token = "0x40004DA")]
	private DragState m_DragState; //Field offset: 0x568
	[FieldOffset(Offset = "0x56C")]
	[Token(Token = "0x40004DB")]
	private float m_MinLimit; //Field offset: 0x56C
	[FieldOffset(Offset = "0x570")]
	[Token(Token = "0x40004DC")]
	private float m_MaxLimit; //Field offset: 0x570

	[Token(Token = "0x17000144")]
	internal ClampedDragger<Single> clampedDragger
	{
		[Address(RVA = "0x1C3D06C", Offset = "0x1C3D06C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007DA")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C3D074", Offset = "0x1C3D074", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007DB")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000141")]
	internal VisualElement dragElement
	{
		[Address(RVA = "0x1C3D03C", Offset = "0x1C3D03C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007D4")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C3D044", Offset = "0x1C3D044", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007D5")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000143")]
	internal VisualElement dragMaxThumb
	{
		[Address(RVA = "0x1C3D05C", Offset = "0x1C3D05C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007D8")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C3D064", Offset = "0x1C3D064", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007D9")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000142")]
	internal VisualElement dragMinThumb
	{
		[Address(RVA = "0x1C3D04C", Offset = "0x1C3D04C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007D6")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C3D054", Offset = "0x1C3D054", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007D7")]
		private set { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x1700014A")]
	public float highLimit
	{
		[Address(RVA = "0x1C3DFA0", Offset = "0x1C3DFA0", Length = "0x8")]
		[Token(Token = "0x60007E6")]
		 get { } //Length: 8
		[Address(RVA = "0x1C3E14C", Offset = "0x1C3E14C", Length = "0x19C")]
		[Token(Token = "0x60007E7")]
		 set { } //Length: 412
	}

	[CreateProperty]
	[Token(Token = "0x17000149")]
	public float lowLimit
	{
		[Address(RVA = "0x1C3DFA8", Offset = "0x1C3DFA8", Length = "0x8")]
		[Token(Token = "0x60007E4")]
		 get { } //Length: 8
		[Address(RVA = "0x1C3DFB0", Offset = "0x1C3DFB0", Length = "0x19C")]
		[Token(Token = "0x60007E5")]
		 set { } //Length: 412
	}

	[CreateProperty]
	[Token(Token = "0x17000146")]
	public float maxValue
	{
		[Address(RVA = "0x1C3D25C", Offset = "0x1C3D25C", Length = "0x20")]
		[Token(Token = "0x60007DE")]
		 get { } //Length: 32
		[Address(RVA = "0x1C3D27C", Offset = "0x1C3D27C", Length = "0x19C")]
		[Token(Token = "0x60007DF")]
		 set { } //Length: 412
	}

	[CreateProperty]
	[Token(Token = "0x17000145")]
	public float minValue
	{
		[Address(RVA = "0x1C3D07C", Offset = "0x1C3D07C", Length = "0x10")]
		[Token(Token = "0x60007DC")]
		 get { } //Length: 16
		[Address(RVA = "0x1C3D08C", Offset = "0x1C3D08C", Length = "0x198")]
		[Token(Token = "0x60007DD")]
		 set { } //Length: 408
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x17000148")]
	public float range
	{
		[Address(RVA = "0x1C3DF3C", Offset = "0x1C3DF3C", Length = "0x64")]
		[Token(Token = "0x60007E3")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000147")]
	public virtual Vector2 value
	{
		[Address(RVA = "0x1C3D418", Offset = "0x1C3D418", Length = "0x5C")]
		[Token(Token = "0x60007E0")]
		 get { } //Length: 92
		[Address(RVA = "0x1C3D474", Offset = "0x1C3D474", Length = "0x98")]
		[Token(Token = "0x60007E1")]
		 set { } //Length: 152
	}

	[Address(RVA = "0x1C3FC24", Offset = "0x1C3FC24", Length = "0x334")]
	[Token(Token = "0x60007FE")]
	private static MinMaxSlider() { }

	[Address(RVA = "0x1C3E2E8", Offset = "0x1C3E2E8", Length = "0x20")]
	[Token(Token = "0x60007E8")]
	public MinMaxSlider() { }

	[Address(RVA = "0x1C3E308", Offset = "0x1C3E308", Length = "0x768")]
	[Token(Token = "0x60007E9")]
	public MinMaxSlider(string label, float minValue = 0, float maxValue = 10, float minLimit = -3.4028235E+38, float maxLimit = 3.4028235E+38) { }

	[Address(RVA = "0x1C3D224", Offset = "0x1C3D224", Length = "0x38")]
	[Token(Token = "0x60007EA")]
	private Vector2 ClampValues(Vector2 valueToClamp) { }

	[Address(RVA = "0x1C3F56C", Offset = "0x1C3F56C", Length = "0x1A0")]
	[Token(Token = "0x60007FA")]
	private void ComputeValueFromDraggingThumb(float dragElementStartPos, float dragElementEndPos) { }

	[Address(RVA = "0x1C3EF50", Offset = "0x1C3EF50", Length = "0x588")]
	[Token(Token = "0x60007F7")]
	private void ComputeValueFromKey(bool leftDirection, bool isShift, DragState moveState) { }

	[Address(RVA = "0x1C3EAC8", Offset = "0x1C3EAC8", Length = "0x80")]
	[Token(Token = "0x60007EF")]
	private float ComputeValueFromPosition(float positionToConvert) { }

	[Address(RVA = "0x1C3D06C", Offset = "0x1C3D06C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007DA")]
	internal ClampedDragger<Single> get_clampedDragger() { }

	[Address(RVA = "0x1C3D03C", Offset = "0x1C3D03C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007D4")]
	internal VisualElement get_dragElement() { }

	[Address(RVA = "0x1C3D05C", Offset = "0x1C3D05C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007D8")]
	internal VisualElement get_dragMaxThumb() { }

	[Address(RVA = "0x1C3D04C", Offset = "0x1C3D04C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007D6")]
	internal VisualElement get_dragMinThumb() { }

	[Address(RVA = "0x1C3DFA0", Offset = "0x1C3DFA0", Length = "0x8")]
	[Token(Token = "0x60007E6")]
	public float get_highLimit() { }

	[Address(RVA = "0x1C3DFA8", Offset = "0x1C3DFA8", Length = "0x8")]
	[Token(Token = "0x60007E4")]
	public float get_lowLimit() { }

	[Address(RVA = "0x1C3D25C", Offset = "0x1C3D25C", Length = "0x20")]
	[Token(Token = "0x60007DE")]
	public float get_maxValue() { }

	[Address(RVA = "0x1C3D07C", Offset = "0x1C3D07C", Length = "0x10")]
	[Token(Token = "0x60007DC")]
	public float get_minValue() { }

	[Address(RVA = "0x1C3DF3C", Offset = "0x1C3DF3C", Length = "0x64")]
	[Token(Token = "0x60007E3")]
	public float get_range() { }

	[Address(RVA = "0x1C3D418", Offset = "0x1C3D418", Length = "0x5C")]
	[Token(Token = "0x60007E0")]
	public virtual Vector2 get_value() { }

	[Address(RVA = "0x1C3EC68", Offset = "0x1C3EC68", Length = "0xB4")]
	[Token(Token = "0x60007F1")]
	private DragState GetNavigationState() { }

	[Address(RVA = "0x1C3EB48", Offset = "0x1C3EB48", Length = "0x120")]
	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(GeometryChangedEvent)})]
	[Token(Token = "0x60007F0")]
	protected virtual void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x1C3EE44", Offset = "0x1C3EE44", Length = "0x8")]
	[Token(Token = "0x60007F4")]
	private void OnBlur(BlurEvent evt) { }

	[Address(RVA = "0x1C3EE18", Offset = "0x1C3EE18", Length = "0x2C")]
	[Token(Token = "0x60007F3")]
	private void OnFocusIn(FocusInEvent evt) { }

	[Address(RVA = "0x1C3EE74", Offset = "0x1C3EE74", Length = "0xDC")]
	[Token(Token = "0x60007F6")]
	private void OnNavigationMove(NavigationMoveEvent evt) { }

	[Address(RVA = "0x1C3EE4C", Offset = "0x1C3EE4C", Length = "0x28")]
	[Token(Token = "0x60007F5")]
	private void OnNavigationSubmit(NavigationSubmitEvent evt) { }

	[Address(RVA = "0x1C3F974", Offset = "0x1C3F974", Length = "0x158")]
	[Token(Token = "0x60007FC")]
	internal virtual void RegisterEditingCallbacks() { }

	[Address(RVA = "0x1C3D074", Offset = "0x1C3D074", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007DB")]
	private void set_clampedDragger(ClampedDragger<Single> value) { }

	[Address(RVA = "0x1C3D044", Offset = "0x1C3D044", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007D5")]
	private void set_dragElement(VisualElement value) { }

	[Address(RVA = "0x1C3D064", Offset = "0x1C3D064", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007D9")]
	private void set_dragMaxThumb(VisualElement value) { }

	[Address(RVA = "0x1C3D054", Offset = "0x1C3D054", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007D7")]
	private void set_dragMinThumb(VisualElement value) { }

	[Address(RVA = "0x1C3E14C", Offset = "0x1C3E14C", Length = "0x19C")]
	[Token(Token = "0x60007E7")]
	public void set_highLimit(float value) { }

	[Address(RVA = "0x1C3DFB0", Offset = "0x1C3DFB0", Length = "0x19C")]
	[Token(Token = "0x60007E5")]
	public void set_lowLimit(float value) { }

	[Address(RVA = "0x1C3D27C", Offset = "0x1C3D27C", Length = "0x19C")]
	[Token(Token = "0x60007DF")]
	public void set_maxValue(float value) { }

	[Address(RVA = "0x1C3D08C", Offset = "0x1C3D08C", Length = "0x198")]
	[Token(Token = "0x60007DD")]
	public void set_minValue(float value) { }

	[Address(RVA = "0x1C3D474", Offset = "0x1C3D474", Length = "0x98")]
	[Token(Token = "0x60007E1")]
	public virtual void set_value(Vector2 value) { }

	[Address(RVA = "0x1C3ED1C", Offset = "0x1C3ED1C", Length = "0xFC")]
	[Token(Token = "0x60007F2")]
	private void SetNavigationState(DragState newState) { }

	[Address(RVA = "0x1C3F70C", Offset = "0x1C3F70C", Length = "0x264")]
	[Token(Token = "0x60007F9")]
	private void SetSliderValueFromClick() { }

	[Address(RVA = "0x1C3F4D8", Offset = "0x1C3F4D8", Length = "0x94")]
	[Token(Token = "0x60007F8")]
	private void SetSliderValueFromDrag() { }

	[Address(RVA = "0x1C3D50C", Offset = "0x1C3D50C", Length = "0xA0")]
	[Token(Token = "0x60007E2")]
	public virtual void SetValueWithoutNotify(Vector2 newValue) { }

	[Address(RVA = "0x1C3EAB8", Offset = "0x1C3EAB8", Length = "0x10")]
	[Token(Token = "0x60007ED")]
	internal float SliderLerpUnclamped(float a, float b, float interpolant) { }

	[Address(RVA = "0x1C3EAA8", Offset = "0x1C3EAA8", Length = "0x10")]
	[Token(Token = "0x60007EE")]
	internal float SliderNormalizeValue(float currentValue, float lowerValue, float higherValue) { }

	[Address(RVA = "0x1C3FACC", Offset = "0x1C3FACC", Length = "0x158")]
	[Token(Token = "0x60007FD")]
	internal virtual void UnregisterEditingCallbacks() { }

	[Address(RVA = "0x1C3D5AC", Offset = "0x1C3D5AC", Length = "0x990")]
	[Token(Token = "0x60007EC")]
	private void UpdateDragElementPosition() { }

	[Address(RVA = "0x1C3EA70", Offset = "0x1C3EA70", Length = "0x38")]
	[Token(Token = "0x60007EB")]
	private void UpdateDragElementPosition(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C3F970", Offset = "0x1C3F970", Length = "0x4")]
	[Token(Token = "0x60007FB")]
	protected virtual void UpdateMixedValueContent() { }

}

