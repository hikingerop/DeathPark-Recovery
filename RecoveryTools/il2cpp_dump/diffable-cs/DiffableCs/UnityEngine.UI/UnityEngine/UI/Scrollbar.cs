namespace UnityEngine.UI;

[AddComponentMenu("UI/Scrollbar", 36)]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x2000060")]
public class Scrollbar : Selectable, IBeginDragHandler, IEventSystemHandler, IDragHandler, IInitializePotentialDragHandler, ICanvasElement
{
	[CompilerGenerated]
	[Token(Token = "0x2000064")]
	private sealed class <ClickRepeat>d__59 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001D4")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001D5")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001D6")]
		public Scrollbar <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001D7")]
		public Vector2 screenPosition; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001D8")]
		public Camera camera; //Field offset: 0x30

		[Token(Token = "0x170000F5")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x1CF1C88", Offset = "0x1CF1C88", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003C5")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170000F6")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1CF1CC8", Offset = "0x1CF1CC8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003C7")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1CF12A4", Offset = "0x1CF12A4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60003C2")]
		public <ClickRepeat>d__59(int <>1__state) { }

		[Address(RVA = "0x1CF1B78", Offset = "0x1CF1B78", Length = "0x110")]
		[Token(Token = "0x60003C4")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1CF1C88", Offset = "0x1CF1C88", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003C5")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1CF1CC8", Offset = "0x1CF1CC8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003C7")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1CF1C90", Offset = "0x1CF1C90", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60003C6")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1CF1B74", Offset = "0x1CF1B74", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60003C3")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000063")]
	private enum Axis
	{
		Horizontal = 0,
		Vertical = 1,
	}

	[Token(Token = "0x2000061")]
	internal enum Direction
	{
		LeftToRight = 0,
		RightToLeft = 1,
		BottomToTop = 2,
		TopToBottom = 3,
	}

	[Token(Token = "0x2000062")]
	internal class ScrollEvent : UnityEvent<Single>
	{

		[Address(RVA = "0x1CF01B0", Offset = "0x1CF01B0", Length = "0x48")]
		[Token(Token = "0x60003C1")]
		public ScrollEvent() { }

	}

	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	[Token(Token = "0x40001C0")]
	private RectTransform m_HandleRect; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	[Token(Token = "0x40001C1")]
	private Direction m_Direction; //Field offset: 0x108
	[FieldOffset(Offset = "0x10C")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40001C2")]
	private float m_Value; //Field offset: 0x10C
	[FieldOffset(Offset = "0x110")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40001C3")]
	private float m_Size; //Field offset: 0x110
	[FieldOffset(Offset = "0x114")]
	[Range(0, 11)]
	[SerializeField]
	[Token(Token = "0x40001C4")]
	private int m_NumberOfSteps; //Field offset: 0x114
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	[Space(6)]
	[Token(Token = "0x40001C5")]
	private ScrollEvent m_OnValueChanged; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x40001C6")]
	private RectTransform m_ContainerRect; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x40001C7")]
	private Vector2 m_Offset; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x40001C8")]
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x40001C9")]
	private Coroutine m_PointerDownRepeat; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x40001CA")]
	private bool isPointerDownAndNotDragging; //Field offset: 0x140
	[FieldOffset(Offset = "0x141")]
	[Token(Token = "0x40001CB")]
	private bool m_DelayedUpdateVisuals; //Field offset: 0x141

	[Token(Token = "0x170000F3")]
	private Axis axis
	{
		[Address(RVA = "0x1CF0A58", Offset = "0x1CF0A58", Length = "0x10")]
		[Token(Token = "0x60003AC")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170000ED")]
	public Direction direction
	{
		[Address(RVA = "0x1CF0074", Offset = "0x1CF0074", Length = "0x8")]
		[Token(Token = "0x6000396")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF007C", Offset = "0x1CF007C", Length = "0x6C")]
		[Token(Token = "0x6000397")]
		 set { } //Length: 108
	}

	[Token(Token = "0x170000EC")]
	public RectTransform handleRect
	{
		[Address(RVA = "0x1CEFD44", Offset = "0x1CEFD44", Length = "0x8")]
		[Token(Token = "0x6000394")]
		 get { } //Length: 8
		[Address(RVA = "0x1CEFD4C", Offset = "0x1CEFD4C", Length = "0x7C")]
		[Token(Token = "0x6000395")]
		 set { } //Length: 124
	}

	[Token(Token = "0x170000F0")]
	public int numberOfSteps
	{
		[Address(RVA = "0x1CF0514", Offset = "0x1CF0514", Length = "0x8")]
		[Token(Token = "0x600039E")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF051C", Offset = "0x1CF051C", Length = "0x7C")]
		[Token(Token = "0x600039F")]
		 set { } //Length: 124
	}

	[Token(Token = "0x170000F1")]
	public ScrollEvent onValueChanged
	{
		[Address(RVA = "0x1CF0598", Offset = "0x1CF0598", Length = "0x8")]
		[Token(Token = "0x60003A0")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF05A0", Offset = "0x1CF05A0", Length = "0x8")]
		[Token(Token = "0x60003A1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000F4")]
	private bool reverseValue
	{
		[Address(RVA = "0x1CF0A68", Offset = "0x1CF0A68", Length = "0x14")]
		[Token(Token = "0x60003AD")]
		private get { } //Length: 20
	}

	[Token(Token = "0x170000EF")]
	public float size
	{
		[Address(RVA = "0x1CF0488", Offset = "0x1CF0488", Length = "0x8")]
		[Token(Token = "0x600039C")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF0490", Offset = "0x1CF0490", Length = "0x84")]
		[Token(Token = "0x600039D")]
		 set { } //Length: 132
	}

	[Token(Token = "0x170000F2")]
	private float stepSize
	{
		[Address(RVA = "0x1CF05A8", Offset = "0x1CF05A8", Length = "0x2C")]
		[Token(Token = "0x60003A2")]
		private get { } //Length: 44
	}

	[Token(Token = "0x170000EE")]
	public float value
	{
		[Address(RVA = "0x1CF0308", Offset = "0x1CF0308", Length = "0xA8")]
		[Token(Token = "0x6000399")]
		 get { } //Length: 168
		[Address(RVA = "0x1CF03B0", Offset = "0x1CF03B0", Length = "0x8")]
		[Token(Token = "0x600039A")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CF00E8", Offset = "0x1CF00E8", Length = "0xC8")]
	[Token(Token = "0x6000398")]
	protected Scrollbar() { }

	[Address(RVA = "0x1CF1264", Offset = "0x1CF1264", Length = "0x40")]
	[Token(Token = "0x60003B6")]
	protected IEnumerator ClickRepeat(PointerEventData eventData) { }

	[Address(RVA = "0x1CF11E0", Offset = "0x1CF11E0", Length = "0x84")]
	[IteratorStateMachine(typeof(<ClickRepeat>d__59))]
	[Token(Token = "0x60003B7")]
	protected IEnumerator ClickRepeat(Vector2 screenPosition, Camera camera) { }

	[Address(RVA = "0x1CF0D18", Offset = "0x1CF0D18", Length = "0x70")]
	[Token(Token = "0x60003B1")]
	private void DoUpdateDrag(Vector2 handleCorner, float remainingSize) { }

	[Address(RVA = "0x1CF18D4", Offset = "0x1CF18D4", Length = "0x24")]
	[Token(Token = "0x60003BD")]
	public virtual Selectable FindSelectableOnDown() { }

	[Address(RVA = "0x1CF15E0", Offset = "0x1CF15E0", Length = "0x24")]
	[Token(Token = "0x60003BA")]
	public virtual Selectable FindSelectableOnLeft() { }

	[Address(RVA = "0x1CF16DC", Offset = "0x1CF16DC", Length = "0x24")]
	[Token(Token = "0x60003BB")]
	public virtual Selectable FindSelectableOnRight() { }

	[Address(RVA = "0x1CF17D8", Offset = "0x1CF17D8", Length = "0x24")]
	[Token(Token = "0x60003BC")]
	public virtual Selectable FindSelectableOnUp() { }

	[Address(RVA = "0x1CF0A58", Offset = "0x1CF0A58", Length = "0x10")]
	[Token(Token = "0x60003AC")]
	private Axis get_axis() { }

	[Address(RVA = "0x1CF0074", Offset = "0x1CF0074", Length = "0x8")]
	[Token(Token = "0x6000396")]
	public Direction get_direction() { }

	[Address(RVA = "0x1CEFD44", Offset = "0x1CEFD44", Length = "0x8")]
	[Token(Token = "0x6000394")]
	public RectTransform get_handleRect() { }

	[Address(RVA = "0x1CF0514", Offset = "0x1CF0514", Length = "0x8")]
	[Token(Token = "0x600039E")]
	public int get_numberOfSteps() { }

	[Address(RVA = "0x1CF0598", Offset = "0x1CF0598", Length = "0x8")]
	[Token(Token = "0x60003A0")]
	public ScrollEvent get_onValueChanged() { }

	[Address(RVA = "0x1CF0A68", Offset = "0x1CF0A68", Length = "0x14")]
	[Token(Token = "0x60003AD")]
	private bool get_reverseValue() { }

	[Address(RVA = "0x1CF0488", Offset = "0x1CF0488", Length = "0x8")]
	[Token(Token = "0x600039C")]
	public float get_size() { }

	[Address(RVA = "0x1CF05A8", Offset = "0x1CF05A8", Length = "0x2C")]
	[Token(Token = "0x60003A2")]
	private float get_stepSize() { }

	[Address(RVA = "0x1CF0308", Offset = "0x1CF0308", Length = "0xA8")]
	[Token(Token = "0x6000399")]
	public float get_value() { }

	[Address(RVA = "0x1CF05DC", Offset = "0x1CF05DC", Length = "0x4")]
	[Token(Token = "0x60003A5")]
	public override void GraphicUpdateComplete() { }

	[Address(RVA = "0x1CF05D8", Offset = "0x1CF05D8", Length = "0x4")]
	[Token(Token = "0x60003A4")]
	public override void LayoutComplete() { }

	[Address(RVA = "0x1CF0D88", Offset = "0x1CF0D88", Length = "0x64")]
	[Token(Token = "0x60003B2")]
	private bool MayDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CF0DEC", Offset = "0x1CF0DEC", Length = "0x1B4")]
	[Token(Token = "0x60003B3")]
	public override void OnBeginDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CF08C8", Offset = "0x1CF08C8", Length = "0x20")]
	[Token(Token = "0x60003A7")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CF0FA0", Offset = "0x1CF0FA0", Length = "0x90")]
	[Token(Token = "0x60003B4")]
	public override void OnDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CF05E0", Offset = "0x1CF05E0", Length = "0x30")]
	[Token(Token = "0x60003A6")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CF19D0", Offset = "0x1CF19D0", Length = "0x14")]
	[Token(Token = "0x60003BE")]
	public override void OnInitializePotentialDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CF1304", Offset = "0x1CF1304", Length = "0x244")]
	[Token(Token = "0x60003B9")]
	public virtual void OnMove(AxisEventData eventData) { }

	[Address(RVA = "0x1CF1030", Offset = "0x1CF1030", Length = "0x80")]
	[Token(Token = "0x60003B5")]
	public virtual void OnPointerDown(PointerEventData eventData) { }

	[Address(RVA = "0x1CF12CC", Offset = "0x1CF12CC", Length = "0x18")]
	[Token(Token = "0x60003B8")]
	public virtual void OnPointerUp(PointerEventData eventData) { }

	[Address(RVA = "0x1CF0A20", Offset = "0x1CF0A20", Length = "0x38")]
	[Token(Token = "0x60003AB")]
	protected virtual void OnRectTransformDimensionsChange() { }

	[Address(RVA = "0x1CF05D4", Offset = "0x1CF05D4", Length = "0x4")]
	[Token(Token = "0x60003A3")]
	public override void Rebuild(CanvasUpdate executing) { }

	[Address(RVA = "0x1CF03B8", Offset = "0x1CF03B8", Length = "0xC8")]
	[Token(Token = "0x60003AA")]
	private void Set(float input, bool sendCallback = true) { }

	[Address(RVA = "0x1CF007C", Offset = "0x1CF007C", Length = "0x6C")]
	[Token(Token = "0x6000397")]
	public void set_direction(Direction value) { }

	[Address(RVA = "0x1CEFD4C", Offset = "0x1CEFD4C", Length = "0x7C")]
	[Token(Token = "0x6000395")]
	public void set_handleRect(RectTransform value) { }

	[Address(RVA = "0x1CF051C", Offset = "0x1CF051C", Length = "0x7C")]
	[Token(Token = "0x600039F")]
	public void set_numberOfSteps(int value) { }

	[Address(RVA = "0x1CF05A0", Offset = "0x1CF05A0", Length = "0x8")]
	[Token(Token = "0x60003A1")]
	public void set_onValueChanged(ScrollEvent value) { }

	[Address(RVA = "0x1CF0490", Offset = "0x1CF0490", Length = "0x84")]
	[Token(Token = "0x600039D")]
	public void set_size(float value) { }

	[Address(RVA = "0x1CF03B0", Offset = "0x1CF03B0", Length = "0x8")]
	[Token(Token = "0x600039A")]
	public void set_value(float value) { }

	[Address(RVA = "0x1CF19E4", Offset = "0x1CF19E4", Length = "0x188")]
	[Token(Token = "0x60003BF")]
	public void SetDirection(Direction direction, bool includeRectLayouts) { }

	[Address(RVA = "0x1CF0480", Offset = "0x1CF0480", Length = "0x8")]
	[Token(Token = "0x600039B")]
	public override void SetValueWithoutNotify(float input) { }

	[Address(RVA = "0x1CF1B6C", Offset = "0x1CF1B6C", Length = "0x8")]
	[Token(Token = "0x60003C0")]
	private override Transform UnityEngine.UI.ICanvasElement.get_transform() { }

	[Address(RVA = "0x1CF0A0C", Offset = "0x1CF0A0C", Length = "0x14")]
	[Token(Token = "0x60003A8")]
	protected override void Update() { }

	[Address(RVA = "0x1CEFDC8", Offset = "0x1CEFDC8", Length = "0xF0")]
	[Token(Token = "0x60003A9")]
	private void UpdateCachedReferences() { }

	[Address(RVA = "0x1CF0A7C", Offset = "0x1CF0A7C", Length = "0x114")]
	[Token(Token = "0x60003AF")]
	private void UpdateDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CF0B90", Offset = "0x1CF0B90", Length = "0x188")]
	[Token(Token = "0x60003B0")]
	private void UpdateDrag(RectTransform containerRect, Vector2 position, Camera camera) { }

	[Address(RVA = "0x1CEFEB8", Offset = "0x1CEFEB8", Length = "0x1BC")]
	[Token(Token = "0x60003AE")]
	private void UpdateVisuals() { }

}

