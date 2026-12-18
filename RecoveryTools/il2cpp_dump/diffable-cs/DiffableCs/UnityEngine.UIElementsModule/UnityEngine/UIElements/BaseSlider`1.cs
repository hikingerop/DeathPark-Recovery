namespace UnityEngine.UIElements;

[Token(Token = "0x200007D")]
public abstract class BaseSlider : BaseField<TValueType>, IValueField<TValueType>
{
	[Token(Token = "0x200007F")]
	public enum SliderKey
	{
		None = 0,
		Lowest = 1,
		LowerPage = 2,
		Lower = 3,
		Higher = 4,
		HigherPage = 5,
		Highest = 6,
	}

	[Obsolete("UxmlTraits<TValueUxmlAttributeType> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200007E")]
	internal class UxmlTraits : BaseFieldTraits<TValueType, TValueUxmlAttributeType>
	{

		[Address(RVA = "0x10853AC", Offset = "0x10853AC", Length = "0x80")]
		[Token(Token = "0x60004C9")]
		public UxmlTraits`1() { }

	}

	[Token(Token = "0x4000298")]
	internal static readonly BindingId lowValueProperty; //Field offset: 0x0
	[Token(Token = "0x40002BC")]
	public static readonly string textFieldClassName; //Field offset: 0x0
	[Token(Token = "0x40002BB")]
	public static readonly string draggerBorderUssClassName; //Field offset: 0x0
	[Token(Token = "0x40002BA")]
	public static readonly string draggerUssClassName; //Field offset: 0x0
	[Token(Token = "0x40002B9")]
	public static readonly string trackerUssClassName; //Field offset: 0x0
	[Token(Token = "0x40002B8")]
	public static readonly string dragContainerUssClassName; //Field offset: 0x0
	[Token(Token = "0x40002B7")]
	public static readonly string verticalVariantUssClassName; //Field offset: 0x0
	[Token(Token = "0x40002B6")]
	public static readonly string horizontalVariantUssClassName; //Field offset: 0x0
	[Token(Token = "0x40002B5")]
	public static readonly string inputUssClassName; //Field offset: 0x0
	[Token(Token = "0x40002B4")]
	public static readonly string labelUssClassName; //Field offset: 0x0
	[Token(Token = "0x40002B3")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40002BD")]
	public static readonly string fillUssClassName; //Field offset: 0x0
	[Token(Token = "0x40002BE")]
	public static readonly string movableUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000299")]
	internal static readonly BindingId highValueProperty; //Field offset: 0x0
	[Token(Token = "0x400029A")]
	internal static readonly BindingId rangeProperty; //Field offset: 0x0
	[Token(Token = "0x400029B")]
	internal static readonly BindingId pageSizeProperty; //Field offset: 0x0
	[Token(Token = "0x400029C")]
	internal static readonly BindingId showInputFieldProperty; //Field offset: 0x0
	[Token(Token = "0x400029D")]
	internal static readonly BindingId directionProperty; //Field offset: 0x0
	[Token(Token = "0x400029E")]
	internal static readonly BindingId invertedProperty; //Field offset: 0x0
	[Token(Token = "0x400029F")]
	internal static readonly BindingId fillProperty; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002A5")]
	private VisualElement <fillElement>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002A0")]
	private VisualElement <dragContainer>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002A1")]
	private VisualElement <dragElement>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002A2")]
	private VisualElement <trackElement>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002B2")]
	private bool m_Inverted; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002B1")]
	private SliderDirection m_Direction; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002B0")]
	private Action<TValueType> onSetValueWithoutNotify; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002AF")]
	private Rect m_DragElementStartPos; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002AE")]
	private ClampedDragger<TValueType> <clampedDragger>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002AD")]
	private bool <clamped>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002AC")]
	private bool m_ShowInputField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002A3")]
	private VisualElement <dragBorderElement>k__BackingField; //Field offset: 0x0
	[DontCreateProperty]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x40002AA")]
	private TValueType m_HighValue; //Field offset: 0x0
	[DontCreateProperty]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x40002A9")]
	private TValueType m_LowValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002A8")]
	private bool m_Fill; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002A7")]
	private bool m_IsEditingTextField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002A6")]
	private float m_AdjustedPageSizeFromClick; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002A4")]
	private TextField <inputTextField>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002AB")]
	private float m_PageSize; //Field offset: 0x0

	[Token(Token = "0x14000011")]
	internal event Action<TValueType> onSetValueWithoutNotify
	{
		[Address(RVA = "0xF9768C", Offset = "0xF9768C", Length = "0xE4")]
		[CompilerGenerated]
		[Token(Token = "0x600049E")]
		internal add { } //Length: 228
		[Address(RVA = "0xF97770", Offset = "0xF97770", Length = "0xE4")]
		[CompilerGenerated]
		[Token(Token = "0x600049F")]
		internal remove { } //Length: 228
	}

	[Token(Token = "0x170000AC")]
	virtual bool canSwitchToMixedValue
	{
		[Address(RVA = "0xF95F6C", Offset = "0xF95F6C", Length = "0xF8")]
		[Token(Token = "0x6000486")]
		 get { } //Length: 248
	}

	[Token(Token = "0x170000B3")]
	internal bool clamped
	{
		[Address(RVA = "0xF96C24", Offset = "0xF96C24", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6000493")]
		internal get { } //Length: 40
		[Address(RVA = "0xF96C4C", Offset = "0xF96C4C", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000494")]
		internal set { } //Length: 72
	}

	[Token(Token = "0x170000B4")]
	internal ClampedDragger<TValueType> clampedDragger
	{
		[Address(RVA = "0xF96C94", Offset = "0xF96C94", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6000495")]
		internal get { } //Length: 40
		[Address(RVA = "0xF96CBC", Offset = "0xF96CBC", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000496")]
		private set { } //Length: 72
	}

	[CreateProperty]
	[Token(Token = "0x170000B6")]
	public SliderDirection direction
	{
		[Address(RVA = "0xF97ADC", Offset = "0xF97ADC", Length = "0x28")]
		[Token(Token = "0x60004A1")]
		 get { } //Length: 40
		[Address(RVA = "0xF97B04", Offset = "0xF97B04", Length = "0x224")]
		[Token(Token = "0x60004A2")]
		 set { } //Length: 548
	}

	[Token(Token = "0x170000A9")]
	internal VisualElement dragBorderElement
	{
		[Address(RVA = "0xF95E1C", Offset = "0xF95E1C", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6000480")]
		internal get { } //Length: 40
		[Address(RVA = "0xF95E44", Offset = "0xF95E44", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000481")]
		private set { } //Length: 72
	}

	[Token(Token = "0x170000A6")]
	internal VisualElement dragContainer
	{
		[Address(RVA = "0xF95CCC", Offset = "0xF95CCC", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x600047A")]
		internal get { } //Length: 40
		[Address(RVA = "0xF95CF4", Offset = "0xF95CF4", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600047B")]
		private set { } //Length: 72
	}

	[Token(Token = "0x170000A7")]
	internal VisualElement dragElement
	{
		[Address(RVA = "0xF95D3C", Offset = "0xF95D3C", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x600047C")]
		internal get { } //Length: 40
		[Address(RVA = "0xF95D64", Offset = "0xF95D64", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600047D")]
		private set { } //Length: 72
	}

	[CreateProperty]
	[Token(Token = "0x170000B2")]
	public bool fill
	{
		[Address(RVA = "0xF96A60", Offset = "0xF96A60", Length = "0x28")]
		[Token(Token = "0x6000491")]
		 get { } //Length: 40
		[Address(RVA = "0xF96A88", Offset = "0xF96A88", Length = "0x19C")]
		[Token(Token = "0x6000492")]
		 set { } //Length: 412
	}

	[Token(Token = "0x170000AB")]
	internal VisualElement fillElement
	{
		[Address(RVA = "0xF95EFC", Offset = "0xF95EFC", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6000484")]
		internal get { } //Length: 40
		[Address(RVA = "0xF95F24", Offset = "0xF95F24", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000485")]
		private set { } //Length: 72
	}

	[CreateProperty]
	[Token(Token = "0x170000AE")]
	public TValueType highValue
	{
		[Address(RVA = "0xF962CC", Offset = "0xF962CC", Length = "0x44")]
		[Token(Token = "0x6000489")]
		 get { } //Length: 68
		[Address(RVA = "0xF96310", Offset = "0xF96310", Length = "0x228")]
		[Token(Token = "0x600048A")]
		 set { } //Length: 552
	}

	[Token(Token = "0x170000AA")]
	internal TextField inputTextField
	{
		[Address(RVA = "0xF95E8C", Offset = "0xF95E8C", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6000482")]
		internal get { } //Length: 40
		[Address(RVA = "0xF95EB4", Offset = "0xF95EB4", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000483")]
		private set { } //Length: 72
	}

	[CreateProperty]
	[Token(Token = "0x170000B7")]
	public bool inverted
	{
		[Address(RVA = "0xF97D28", Offset = "0xF97D28", Length = "0x28")]
		[Token(Token = "0x60004A3")]
		 get { } //Length: 40
		[Address(RVA = "0xF97D50", Offset = "0xF97D50", Length = "0xFC")]
		[Token(Token = "0x60004A4")]
		 set { } //Length: 252
	}

	[CreateProperty]
	[Token(Token = "0x170000AD")]
	public TValueType lowValue
	{
		[Address(RVA = "0xF96064", Offset = "0xF96064", Length = "0x44")]
		[Token(Token = "0x6000487")]
		 get { } //Length: 68
		[Address(RVA = "0xF960A8", Offset = "0xF960A8", Length = "0x224")]
		[Token(Token = "0x6000488")]
		 set { } //Length: 548
	}

	[CreateProperty]
	[Token(Token = "0x170000B0")]
	public override float pageSize
	{
		[Address(RVA = "0xF96830", Offset = "0xF96830", Length = "0x28")]
		[Token(Token = "0x600048D")]
		 get { } //Length: 40
		[Address(RVA = "0xF96858", Offset = "0xF96858", Length = "0xE4")]
		[Token(Token = "0x600048E")]
		 set { } //Length: 228
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170000AF")]
	public TValueType range
	{
		[Address(RVA = "0xF96790", Offset = "0xF96790", Length = "0xA0")]
		[Token(Token = "0x600048C")]
		 get { } //Length: 160
	}

	[CreateProperty]
	[Token(Token = "0x170000B1")]
	public override bool showInputField
	{
		[Address(RVA = "0xF9693C", Offset = "0xF9693C", Length = "0x28")]
		[Token(Token = "0x600048F")]
		 get { } //Length: 40
		[Address(RVA = "0xF96964", Offset = "0xF96964", Length = "0xFC")]
		[Token(Token = "0x6000490")]
		 set { } //Length: 252
	}

	[Token(Token = "0x170000A8")]
	internal VisualElement trackElement
	{
		[Address(RVA = "0xF95DAC", Offset = "0xF95DAC", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x600047E")]
		internal get { } //Length: 40
		[Address(RVA = "0xF95DD4", Offset = "0xF95DD4", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600047F")]
		private set { } //Length: 72
	}

	[Token(Token = "0x170000B5")]
	public virtual TValueType value
	{
		[Address(RVA = "0xF973E0", Offset = "0xF973E0", Length = "0xA4")]
		[Token(Token = "0x6000499")]
		 get { } //Length: 164
		[Address(RVA = "0xF97484", Offset = "0xF97484", Length = "0x1FC")]
		[Token(Token = "0x600049A")]
		 set { } //Length: 508
	}

	[Address(RVA = "0xF9E388", Offset = "0xF9E388", Length = "0xD94")]
	[Token(Token = "0x60004C8")]
	private static BaseSlider`1() { }

	[Address(RVA = "0xF97E4C", Offset = "0xF97E4C", Length = "0xE88")]
	[Token(Token = "0x60004A5")]
	internal BaseSlider`1(string label, TValueType start, TValueType end, SliderDirection direction = 0, float pageSize = 0) { }

	[Address(RVA = "0xF9768C", Offset = "0xF9768C", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x600049E")]
	internal void add_onSetValueWithoutNotify(Action<TValueType> value) { }

	[Address(RVA = "0xF9B448", Offset = "0xF9B448", Length = "0x780")]
	[Token(Token = "0x60004B6")]
	public void AdjustDragElement(float factor) { }

	[Address(RVA = "0xF97680", Offset = "0xF97680", Length = "0x4")]
	[Token(Token = "0x600049B")]
	public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, TValueType startValue) { }

	[Address(RVA = "0xF96D04", Offset = "0xF96D04", Length = "0x31C")]
	[Token(Token = "0x6000497")]
	private TValueType Clamp(TValueType value, TValueType lowBound, TValueType highBound) { }

	[Address(RVA = "0xF98E6C", Offset = "0xF98E6C", Length = "0xD0")]
	[Token(Token = "0x60004A8")]
	private void ClampValue() { }

	[Address(RVA = "0xF9AF0C", Offset = "0xF9AF0C", Length = "0x53C")]
	[Token(Token = "0x60004B5")]
	internal override void ComputeValueAndDirectionFromClick(float sliderLength, float dragElementLength, float dragElementPos, float dragElementLastPos) { }

	[Address(RVA = "0xF99568", Offset = "0xF99568", Length = "0x398")]
	[Token(Token = "0x60004B0")]
	private void ComputeValueAndDirectionFromDrag(float sliderLength, float dragElementLength, float dragElementPos) { }

	[Token(Token = "0x60004AD")]
	internal abstract void ComputeValueFromKey(SliderKey<TValueType> sliderKey, bool isShift) { }

	[Address(RVA = "0xF9D114", Offset = "0xF9D114", Length = "0x4")]
	[EventInterest(EventInterestOptions::Inherit (0))]
	[Obsolete("ExecuteDefaultAction override has been removed because default event handling was migrated to HandleEventBubbleUp. Please use HandleEventBubbleUp.", False)]
	[Token(Token = "0x60004BD")]
	protected virtual void ExecuteDefaultAction(EventBase evt) { }

	[Address(RVA = "0xF95F6C", Offset = "0xF95F6C", Length = "0xF8")]
	[Token(Token = "0x6000486")]
	virtual bool get_canSwitchToMixedValue() { }

	[Address(RVA = "0xF96C24", Offset = "0xF96C24", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6000493")]
	internal bool get_clamped() { }

	[Address(RVA = "0xF96C94", Offset = "0xF96C94", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6000495")]
	internal ClampedDragger<TValueType> get_clampedDragger() { }

	[Address(RVA = "0xF97ADC", Offset = "0xF97ADC", Length = "0x28")]
	[Token(Token = "0x60004A1")]
	public SliderDirection get_direction() { }

	[Address(RVA = "0xF95E1C", Offset = "0xF95E1C", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6000480")]
	internal VisualElement get_dragBorderElement() { }

	[Address(RVA = "0xF95CCC", Offset = "0xF95CCC", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x600047A")]
	internal VisualElement get_dragContainer() { }

	[Address(RVA = "0xF95D3C", Offset = "0xF95D3C", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x600047C")]
	internal VisualElement get_dragElement() { }

	[Address(RVA = "0xF96A60", Offset = "0xF96A60", Length = "0x28")]
	[Token(Token = "0x6000491")]
	public bool get_fill() { }

	[Address(RVA = "0xF95EFC", Offset = "0xF95EFC", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6000484")]
	internal VisualElement get_fillElement() { }

	[Address(RVA = "0xF962CC", Offset = "0xF962CC", Length = "0x44")]
	[Token(Token = "0x6000489")]
	public TValueType get_highValue() { }

	[Address(RVA = "0xF95E8C", Offset = "0xF95E8C", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6000482")]
	internal TextField get_inputTextField() { }

	[Address(RVA = "0xF97D28", Offset = "0xF97D28", Length = "0x28")]
	[Token(Token = "0x60004A3")]
	public bool get_inverted() { }

	[Address(RVA = "0xF96064", Offset = "0xF96064", Length = "0x44")]
	[Token(Token = "0x6000487")]
	public TValueType get_lowValue() { }

	[Address(RVA = "0xF96830", Offset = "0xF96830", Length = "0x28")]
	[Token(Token = "0x600048D")]
	public override float get_pageSize() { }

	[Address(RVA = "0xF96790", Offset = "0xF96790", Length = "0xA0")]
	[Token(Token = "0x600048C")]
	public TValueType get_range() { }

	[Address(RVA = "0xF9693C", Offset = "0xF9693C", Length = "0x28")]
	[Token(Token = "0x600048F")]
	public override bool get_showInputField() { }

	[Address(RVA = "0xF95DAC", Offset = "0xF95DAC", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x600047E")]
	internal VisualElement get_trackElement() { }

	[Address(RVA = "0xF973E0", Offset = "0xF973E0", Length = "0xA4")]
	[Token(Token = "0x6000499")]
	public virtual TValueType get_value() { }

	[Address(RVA = "0xF97020", Offset = "0xF97020", Length = "0x3C0")]
	[Token(Token = "0x6000498")]
	private TValueType GetClampedValue(TValueType newValue) { }

	[Address(RVA = "0xF98CD4", Offset = "0xF98CD4", Length = "0xF8")]
	[Token(Token = "0x60004A6")]
	protected private static float GetClosestPowerOfTen(float positiveNumber) { }

	[Address(RVA = "0xF9CFE8", Offset = "0xF9CFE8", Length = "0x12C")]
	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(GeometryChangedEvent)})]
	[Token(Token = "0x60004BC")]
	protected virtual void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0xF9D908", Offset = "0xF9D908", Length = "0xA0")]
	[Token(Token = "0x60004C0")]
	private void OnFocusIn(FocusInEvent evt) { }

	[Address(RVA = "0xF9D9A8", Offset = "0xF9D9A8", Length = "0xA0")]
	[Token(Token = "0x60004C1")]
	private void OnFocusOut(FocusOutEvent evt) { }

	[Address(RVA = "0xF9A97C", Offset = "0xF9A97C", Length = "0x228")]
	[Token(Token = "0x60004B2")]
	private void OnKeyDown(KeyDownEvent evt) { }

	[Address(RVA = "0xF9ABA4", Offset = "0xF9ABA4", Length = "0x218")]
	[Token(Token = "0x60004B3")]
	private void OnNavigationMove(NavigationMoveEvent evt) { }

	[Address(RVA = "0xF9ADBC", Offset = "0xF9ADBC", Length = "0x150")]
	[Token(Token = "0x60004B4")]
	private void OnNavigationSubmit(NavigationSubmitEvent evt) { }

	[Address(RVA = "0xF9DA48", Offset = "0xF9DA48", Length = "0x48")]
	[Token(Token = "0x60004C2")]
	private void OnTextFieldFocusIn(FocusInEvent evt) { }

	[Address(RVA = "0xF9DA90", Offset = "0xF9DA90", Length = "0x58")]
	[Token(Token = "0x60004C3")]
	private void OnTextFieldFocusOut(FocusOutEvent evt) { }

	[Address(RVA = "0xF9DAE8", Offset = "0xF9DAE8", Length = "0x2FC")]
	[Token(Token = "0x60004C4")]
	private void OnTextFieldValueChange(ChangeEvent<String> evt) { }

	[Address(RVA = "0xF9BC0C", Offset = "0xF9BC0C", Length = "0x64")]
	[Token(Token = "0x60004B8")]
	internal virtual void OnViewDataReady() { }

	[Token(Token = "0x60004AC")]
	internal abstract TValueType ParseStringToValue(string previousValue, string newValue) { }

	[Address(RVA = "0xF9DFD8", Offset = "0xF9DFD8", Length = "0x1D8")]
	[Token(Token = "0x60004C6")]
	internal virtual void RegisterEditingCallbacks() { }

	[Address(RVA = "0xF97770", Offset = "0xF97770", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x600049F")]
	internal void remove_onSetValueWithoutNotify(Action<TValueType> value) { }

	[Address(RVA = "0xF98DCC", Offset = "0xF98DCC", Length = "0xA0")]
	[Token(Token = "0x60004A7")]
	protected private static float RoundToMultipleOf(float value, float roundingValue) { }

	[Address(RVA = "0xF9BC70", Offset = "0xF9BC70", Length = "0x10")]
	[Token(Token = "0x60004B9")]
	private bool SameValues(float a, float b, float epsilon) { }

	[Address(RVA = "0xF96C4C", Offset = "0xF96C4C", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000494")]
	internal void set_clamped(bool value) { }

	[Address(RVA = "0xF96CBC", Offset = "0xF96CBC", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000496")]
	private void set_clampedDragger(ClampedDragger<TValueType> value) { }

	[Address(RVA = "0xF97B04", Offset = "0xF97B04", Length = "0x224")]
	[Token(Token = "0x60004A2")]
	public void set_direction(SliderDirection value) { }

	[Address(RVA = "0xF95E44", Offset = "0xF95E44", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000481")]
	private void set_dragBorderElement(VisualElement value) { }

	[Address(RVA = "0xF95CF4", Offset = "0xF95CF4", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600047B")]
	private void set_dragContainer(VisualElement value) { }

	[Address(RVA = "0xF95D64", Offset = "0xF95D64", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600047D")]
	private void set_dragElement(VisualElement value) { }

	[Address(RVA = "0xF96A88", Offset = "0xF96A88", Length = "0x19C")]
	[Token(Token = "0x6000492")]
	public void set_fill(bool value) { }

	[Address(RVA = "0xF95F24", Offset = "0xF95F24", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000485")]
	private void set_fillElement(VisualElement value) { }

	[Address(RVA = "0xF96310", Offset = "0xF96310", Length = "0x228")]
	[Token(Token = "0x600048A")]
	public void set_highValue(TValueType value) { }

	[Address(RVA = "0xF95EB4", Offset = "0xF95EB4", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000483")]
	private void set_inputTextField(TextField value) { }

	[Address(RVA = "0xF97D50", Offset = "0xF97D50", Length = "0xFC")]
	[Token(Token = "0x60004A4")]
	public void set_inverted(bool value) { }

	[Address(RVA = "0xF960A8", Offset = "0xF960A8", Length = "0x224")]
	[Token(Token = "0x6000488")]
	public void set_lowValue(TValueType value) { }

	[Address(RVA = "0xF96858", Offset = "0xF96858", Length = "0xE4")]
	[Token(Token = "0x600048E")]
	public override void set_pageSize(float value) { }

	[Address(RVA = "0xF96964", Offset = "0xF96964", Length = "0xFC")]
	[Token(Token = "0x6000490")]
	public override void set_showInputField(bool value) { }

	[Address(RVA = "0xF95DD4", Offset = "0xF95DD4", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600047F")]
	private void set_trackElement(VisualElement value) { }

	[Address(RVA = "0xF97484", Offset = "0xF97484", Length = "0x1FC")]
	[Token(Token = "0x600049A")]
	public virtual void set_value(TValueType value) { }

	[Address(RVA = "0xF96538", Offset = "0xF96538", Length = "0x258")]
	[Token(Token = "0x600048B")]
	internal void SetHighValueWithoutNotify(TValueType newHighValue) { }

	[Address(RVA = "0xF99900", Offset = "0xF99900", Length = "0x107C")]
	[Token(Token = "0x60004B1")]
	private void SetSliderValueFromClick() { }

	[Address(RVA = "0xF99178", Offset = "0xF99178", Length = "0x3F0")]
	[Token(Token = "0x60004AF")]
	private void SetSliderValueFromDrag() { }

	[Address(RVA = "0xF97854", Offset = "0xF97854", Length = "0x288")]
	[Token(Token = "0x60004A0")]
	public virtual void SetValueWithoutNotify(TValueType newValue) { }

	[Address(RVA = "0xF98F3C", Offset = "0xF98F3C", Length = "0x23C")]
	[Token(Token = "0x60004AE")]
	private TValueType SliderLerpDirectionalUnclamped(TValueType a, TValueType b, float positionInterpolant) { }

	[Token(Token = "0x60004A9")]
	internal abstract TValueType SliderLerpUnclamped(TValueType a, TValueType b, float interpolant) { }

	[Token(Token = "0x60004AA")]
	internal abstract float SliderNormalizeValue(TValueType currentValue, TValueType lowerValue, TValueType higherValue) { }

	[Token(Token = "0x60004AB")]
	internal abstract TValueType SliderRange() { }

	[Address(RVA = "0xF97684", Offset = "0xF97684", Length = "0x4")]
	[Token(Token = "0x600049C")]
	private override void UnityEngine.UIElements.IValueField<TValueType>.StartDragging() { }

	[Address(RVA = "0xF97688", Offset = "0xF97688", Length = "0x4")]
	[Token(Token = "0x600049D")]
	private override void UnityEngine.UIElements.IValueField<TValueType>.StopDragging() { }

	[Address(RVA = "0xF9E1B0", Offset = "0xF9E1B0", Length = "0x1D8")]
	[Token(Token = "0x60004C7")]
	internal virtual void UnregisterEditingCallbacks() { }

	[Address(RVA = "0xF9BC80", Offset = "0xF9BC80", Length = "0xA38")]
	[Token(Token = "0x60004BA")]
	private void UpdateDragElementPosition() { }

	[Address(RVA = "0xF9BBC8", Offset = "0xF9BBC8", Length = "0x44")]
	[Token(Token = "0x60004B7")]
	private void UpdateDragElementPosition(GeometryChangedEvent evt) { }

	[Address(RVA = "0xF9C6B8", Offset = "0xF9C6B8", Length = "0x930")]
	[Token(Token = "0x60004BB")]
	private void UpdateFill(float normalizedValue) { }

	[Address(RVA = "0xF9DDE4", Offset = "0xF9DDE4", Length = "0x1F4")]
	[Token(Token = "0x60004C5")]
	protected virtual void UpdateMixedValueContent() { }

	[Address(RVA = "0xF9D740", Offset = "0xF9D740", Length = "0x1C8")]
	[Token(Token = "0x60004BF")]
	private void UpdateTextFieldValue() { }

	[Address(RVA = "0xF9D118", Offset = "0xF9D118", Length = "0x628")]
	[Token(Token = "0x60004BE")]
	private void UpdateTextFieldVisibility() { }

}

