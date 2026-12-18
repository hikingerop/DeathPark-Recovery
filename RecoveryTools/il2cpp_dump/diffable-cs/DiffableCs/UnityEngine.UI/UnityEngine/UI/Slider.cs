namespace UnityEngine.UI;

[AddComponentMenu("UI/Slider", 34)]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x200006D")]
public class Slider : Selectable, IDragHandler, IEventSystemHandler, IInitializePotentialDragHandler, ICanvasElement
{
	[Token(Token = "0x2000070")]
	private enum Axis
	{
		Horizontal = 0,
		Vertical = 1,
	}

	[Token(Token = "0x200006E")]
	internal enum Direction
	{
		LeftToRight = 0,
		RightToLeft = 1,
		BottomToTop = 2,
		TopToBottom = 3,
	}

	[Token(Token = "0x200006F")]
	internal class SliderEvent : UnityEvent<Single>
	{

		[Address(RVA = "0x1CF7B98", Offset = "0x1CF7B98", Length = "0x48")]
		[Token(Token = "0x6000495")]
		public SliderEvent() { }

	}

	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	[Token(Token = "0x4000221")]
	private RectTransform m_FillRect; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	[Token(Token = "0x4000222")]
	private RectTransform m_HandleRect; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	[Space]
	[Token(Token = "0x4000223")]
	private Direction m_Direction; //Field offset: 0x110
	[FieldOffset(Offset = "0x114")]
	[SerializeField]
	[Token(Token = "0x4000224")]
	private float m_MinValue; //Field offset: 0x114
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	[Token(Token = "0x4000225")]
	private float m_MaxValue; //Field offset: 0x118
	[FieldOffset(Offset = "0x11C")]
	[SerializeField]
	[Token(Token = "0x4000226")]
	private bool m_WholeNumbers; //Field offset: 0x11C
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	[Token(Token = "0x4000227")]
	protected float m_Value; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	[Space]
	[Token(Token = "0x4000228")]
	private SliderEvent m_OnValueChanged; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4000229")]
	private Image m_FillImage; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x400022A")]
	private Transform m_FillTransform; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x400022B")]
	private RectTransform m_FillContainerRect; //Field offset: 0x140
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x400022C")]
	private Transform m_HandleTransform; //Field offset: 0x148
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x400022D")]
	private RectTransform m_HandleContainerRect; //Field offset: 0x150
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x400022E")]
	private Vector2 m_Offset; //Field offset: 0x158
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x400022F")]
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x160
	[FieldOffset(Offset = "0x161")]
	[Token(Token = "0x4000230")]
	private bool m_DelayedUpdateVisuals; //Field offset: 0x161

	[Token(Token = "0x17000130")]
	private Axis axis
	{
		[Address(RVA = "0x1CF7F2C", Offset = "0x1CF7F2C", Length = "0x10")]
		[Token(Token = "0x6000486")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000128")]
	public Direction direction
	{
		[Address(RVA = "0x1CF7680", Offset = "0x1CF7680", Length = "0x8")]
		[Token(Token = "0x600046A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF7688", Offset = "0x1CF7688", Length = "0x6C")]
		[Token(Token = "0x600046B")]
		 set { } //Length: 108
	}

	[Token(Token = "0x17000126")]
	public RectTransform fillRect
	{
		[Address(RVA = "0x1CF6FD8", Offset = "0x1CF6FD8", Length = "0x8")]
		[Token(Token = "0x6000466")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF6FE0", Offset = "0x1CF6FE0", Length = "0x7C")]
		[Token(Token = "0x6000467")]
		 set { } //Length: 124
	}

	[Token(Token = "0x17000127")]
	public RectTransform handleRect
	{
		[Address(RVA = "0x1CF75FC", Offset = "0x1CF75FC", Length = "0x8")]
		[Token(Token = "0x6000468")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF7604", Offset = "0x1CF7604", Length = "0x7C")]
		[Token(Token = "0x6000469")]
		 set { } //Length: 124
	}

	[Token(Token = "0x1700012A")]
	public float maxValue
	{
		[Address(RVA = "0x1CF7784", Offset = "0x1CF7784", Length = "0x8")]
		[Token(Token = "0x600046E")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF778C", Offset = "0x1CF778C", Length = "0x88")]
		[Token(Token = "0x600046F")]
		 set { } //Length: 136
	}

	[Token(Token = "0x17000129")]
	public float minValue
	{
		[Address(RVA = "0x1CF76F4", Offset = "0x1CF76F4", Length = "0x8")]
		[Token(Token = "0x600046C")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF76FC", Offset = "0x1CF76FC", Length = "0x88")]
		[Token(Token = "0x600046D")]
		 set { } //Length: 136
	}

	[Token(Token = "0x1700012D")]
	public float normalizedValue
	{
		[Address(RVA = "0x1CF7970", Offset = "0x1CF7970", Length = "0xEC")]
		[Token(Token = "0x6000475")]
		 get { } //Length: 236
		[Address(RVA = "0x1CF7A5C", Offset = "0x1CF7A5C", Length = "0x3C")]
		[Token(Token = "0x6000476")]
		 set { } //Length: 60
	}

	[Token(Token = "0x1700012E")]
	public SliderEvent onValueChanged
	{
		[Address(RVA = "0x1CF7A98", Offset = "0x1CF7A98", Length = "0x8")]
		[Token(Token = "0x6000477")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF7AA0", Offset = "0x1CF7AA0", Length = "0x8")]
		[Token(Token = "0x6000478")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000131")]
	private bool reverseValue
	{
		[Address(RVA = "0x1CF7F18", Offset = "0x1CF7F18", Length = "0x14")]
		[Token(Token = "0x6000487")]
		private get { } //Length: 20
	}

	[Token(Token = "0x1700012F")]
	private float stepSize
	{
		[Address(RVA = "0x1CF7AA8", Offset = "0x1CF7AA8", Length = "0x2C")]
		[Token(Token = "0x6000479")]
		private get { } //Length: 44
	}

	[Token(Token = "0x1700012C")]
	public override float value
	{
		[Address(RVA = "0x1CF78A8", Offset = "0x1CF78A8", Length = "0xA0")]
		[Token(Token = "0x6000472")]
		 get { } //Length: 160
		[Address(RVA = "0x1CF7948", Offset = "0x1CF7948", Length = "0x14")]
		[Token(Token = "0x6000473")]
		 set { } //Length: 20
	}

	[Token(Token = "0x1700012B")]
	public bool wholeNumbers
	{
		[Address(RVA = "0x1CF7814", Offset = "0x1CF7814", Length = "0x8")]
		[Token(Token = "0x6000470")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF781C", Offset = "0x1CF781C", Length = "0x8C")]
		[Token(Token = "0x6000471")]
		 set { } //Length: 140
	}

	[Address(RVA = "0x1CF7AD4", Offset = "0x1CF7AD4", Length = "0xC4")]
	[Token(Token = "0x600047A")]
	protected Slider() { }

	[Address(RVA = "0x1CF7E64", Offset = "0x1CF7E64", Length = "0xB4")]
	[Token(Token = "0x6000483")]
	private float ClampValue(float input) { }

	[Address(RVA = "0x1CF8760", Offset = "0x1CF8760", Length = "0x24")]
	[Token(Token = "0x6000491")]
	public virtual Selectable FindSelectableOnDown() { }

	[Address(RVA = "0x1CF86F4", Offset = "0x1CF86F4", Length = "0x24")]
	[Token(Token = "0x600048E")]
	public virtual Selectable FindSelectableOnLeft() { }

	[Address(RVA = "0x1CF8718", Offset = "0x1CF8718", Length = "0x24")]
	[Token(Token = "0x600048F")]
	public virtual Selectable FindSelectableOnRight() { }

	[Address(RVA = "0x1CF873C", Offset = "0x1CF873C", Length = "0x24")]
	[Token(Token = "0x6000490")]
	public virtual Selectable FindSelectableOnUp() { }

	[Address(RVA = "0x1CF7F2C", Offset = "0x1CF7F2C", Length = "0x10")]
	[Token(Token = "0x6000486")]
	private Axis get_axis() { }

	[Address(RVA = "0x1CF7680", Offset = "0x1CF7680", Length = "0x8")]
	[Token(Token = "0x600046A")]
	public Direction get_direction() { }

	[Address(RVA = "0x1CF6FD8", Offset = "0x1CF6FD8", Length = "0x8")]
	[Token(Token = "0x6000466")]
	public RectTransform get_fillRect() { }

	[Address(RVA = "0x1CF75FC", Offset = "0x1CF75FC", Length = "0x8")]
	[Token(Token = "0x6000468")]
	public RectTransform get_handleRect() { }

	[Address(RVA = "0x1CF7784", Offset = "0x1CF7784", Length = "0x8")]
	[Token(Token = "0x600046E")]
	public float get_maxValue() { }

	[Address(RVA = "0x1CF76F4", Offset = "0x1CF76F4", Length = "0x8")]
	[Token(Token = "0x600046C")]
	public float get_minValue() { }

	[Address(RVA = "0x1CF7970", Offset = "0x1CF7970", Length = "0xEC")]
	[Token(Token = "0x6000475")]
	public float get_normalizedValue() { }

	[Address(RVA = "0x1CF7A98", Offset = "0x1CF7A98", Length = "0x8")]
	[Token(Token = "0x6000477")]
	public SliderEvent get_onValueChanged() { }

	[Address(RVA = "0x1CF7F18", Offset = "0x1CF7F18", Length = "0x14")]
	[Token(Token = "0x6000487")]
	private bool get_reverseValue() { }

	[Address(RVA = "0x1CF7AA8", Offset = "0x1CF7AA8", Length = "0x2C")]
	[Token(Token = "0x6000479")]
	private float get_stepSize() { }

	[Address(RVA = "0x1CF78A8", Offset = "0x1CF78A8", Length = "0xA0")]
	[Token(Token = "0x6000472")]
	public override float get_value() { }

	[Address(RVA = "0x1CF7814", Offset = "0x1CF7814", Length = "0x8")]
	[Token(Token = "0x6000470")]
	public bool get_wholeNumbers() { }

	[Address(RVA = "0x1CF7BE8", Offset = "0x1CF7BE8", Length = "0x4")]
	[Token(Token = "0x600047D")]
	public override void GraphicUpdateComplete() { }

	[Address(RVA = "0x1CF7BE4", Offset = "0x1CF7BE4", Length = "0x4")]
	[Token(Token = "0x600047C")]
	public override void LayoutComplete() { }

	[Address(RVA = "0x1CF8230", Offset = "0x1CF8230", Length = "0x64")]
	[Token(Token = "0x600048A")]
	private bool MayDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CF7C84", Offset = "0x1CF7C84", Length = "0x1E0")]
	[Token(Token = "0x6000481")]
	protected virtual void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0x1CF7C28", Offset = "0x1CF7C28", Length = "0x20")]
	[Token(Token = "0x600047F")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CF845C", Offset = "0x1CF845C", Length = "0x50")]
	[Token(Token = "0x600048C")]
	public override void OnDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CF7BEC", Offset = "0x1CF7BEC", Length = "0x3C")]
	[Token(Token = "0x600047E")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CF8784", Offset = "0x1CF8784", Length = "0x14")]
	[Token(Token = "0x6000492")]
	public override void OnInitializePotentialDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CF84AC", Offset = "0x1CF84AC", Length = "0x248")]
	[Token(Token = "0x600048D")]
	public virtual void OnMove(AxisEventData eventData) { }

	[Address(RVA = "0x1CF8294", Offset = "0x1CF8294", Length = "0x1C8")]
	[Token(Token = "0x600048B")]
	public virtual void OnPointerDown(PointerEventData eventData) { }

	[Address(RVA = "0x1CF7FF8", Offset = "0x1CF7FF8", Length = "0x38")]
	[Token(Token = "0x6000485")]
	protected virtual void OnRectTransformDimensionsChange() { }

	[Address(RVA = "0x1CF7BE0", Offset = "0x1CF7BE0", Length = "0x4")]
	[Token(Token = "0x600047B")]
	public override void Rebuild(CanvasUpdate executing) { }

	[Address(RVA = "0x1CF7F3C", Offset = "0x1CF7F3C", Length = "0xBC")]
	[Token(Token = "0x6000484")]
	protected override void Set(float input, bool sendCallback = true) { }

	[Address(RVA = "0x1CF7688", Offset = "0x1CF7688", Length = "0x6C")]
	[Token(Token = "0x600046B")]
	public void set_direction(Direction value) { }

	[Address(RVA = "0x1CF6FE0", Offset = "0x1CF6FE0", Length = "0x7C")]
	[Token(Token = "0x6000467")]
	public void set_fillRect(RectTransform value) { }

	[Address(RVA = "0x1CF7604", Offset = "0x1CF7604", Length = "0x7C")]
	[Token(Token = "0x6000469")]
	public void set_handleRect(RectTransform value) { }

	[Address(RVA = "0x1CF778C", Offset = "0x1CF778C", Length = "0x88")]
	[Token(Token = "0x600046F")]
	public void set_maxValue(float value) { }

	[Address(RVA = "0x1CF76FC", Offset = "0x1CF76FC", Length = "0x88")]
	[Token(Token = "0x600046D")]
	public void set_minValue(float value) { }

	[Address(RVA = "0x1CF7A5C", Offset = "0x1CF7A5C", Length = "0x3C")]
	[Token(Token = "0x6000476")]
	public void set_normalizedValue(float value) { }

	[Address(RVA = "0x1CF7AA0", Offset = "0x1CF7AA0", Length = "0x8")]
	[Token(Token = "0x6000478")]
	public void set_onValueChanged(SliderEvent value) { }

	[Address(RVA = "0x1CF7948", Offset = "0x1CF7948", Length = "0x14")]
	[Token(Token = "0x6000473")]
	public override void set_value(float value) { }

	[Address(RVA = "0x1CF781C", Offset = "0x1CF781C", Length = "0x8C")]
	[Token(Token = "0x6000471")]
	public void set_wholeNumbers(bool value) { }

	[Address(RVA = "0x1CF8798", Offset = "0x1CF8798", Length = "0x188")]
	[Token(Token = "0x6000493")]
	public void SetDirection(Direction direction, bool includeRectLayouts) { }

	[Address(RVA = "0x1CF795C", Offset = "0x1CF795C", Length = "0x14")]
	[Token(Token = "0x6000474")]
	public override void SetValueWithoutNotify(float input) { }

	[Address(RVA = "0x1CF8920", Offset = "0x1CF8920", Length = "0x8")]
	[Token(Token = "0x6000494")]
	private override Transform UnityEngine.UI.ICanvasElement.get_transform() { }

	[Address(RVA = "0x1CF7C48", Offset = "0x1CF7C48", Length = "0x3C")]
	[Token(Token = "0x6000480")]
	protected override void Update() { }

	[Address(RVA = "0x1CF705C", Offset = "0x1CF705C", Length = "0x2C0")]
	[Token(Token = "0x6000482")]
	private void UpdateCachedReferences() { }

	[Address(RVA = "0x1CF8030", Offset = "0x1CF8030", Length = "0x200")]
	[Token(Token = "0x6000489")]
	private void UpdateDrag(PointerEventData eventData, Camera cam) { }

	[Address(RVA = "0x1CF731C", Offset = "0x1CF731C", Length = "0x2E0")]
	[Token(Token = "0x6000488")]
	private void UpdateVisuals() { }

}

