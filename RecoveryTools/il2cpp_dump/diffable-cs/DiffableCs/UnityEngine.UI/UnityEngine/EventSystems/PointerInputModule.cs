namespace UnityEngine.EventSystems;

[Token(Token = "0x20000BB")]
public abstract class PointerInputModule : BaseInputModule
{
	[Token(Token = "0x20000BC")]
	internal class ButtonState
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000324")]
		private InputButton m_Button; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000325")]
		private MouseButtonEventData m_EventData; //Field offset: 0x18

		[Token(Token = "0x170001E3")]
		public InputButton button
		{
			[Address(RVA = "0x1D0AB5C", Offset = "0x1D0AB5C", Length = "0x8")]
			[Token(Token = "0x6000703")]
			 get { } //Length: 8
			[Address(RVA = "0x1D0AB64", Offset = "0x1D0AB64", Length = "0x8")]
			[Token(Token = "0x6000704")]
			 set { } //Length: 8
		}

		[Token(Token = "0x170001E2")]
		public MouseButtonEventData eventData
		{
			[Address(RVA = "0x1D0AB4C", Offset = "0x1D0AB4C", Length = "0x8")]
			[Token(Token = "0x6000701")]
			 get { } //Length: 8
			[Address(RVA = "0x1D0AB54", Offset = "0x1D0AB54", Length = "0x8")]
			[Token(Token = "0x6000702")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x1D0AB6C", Offset = "0x1D0AB6C", Length = "0x8")]
		[Token(Token = "0x6000705")]
		public ButtonState() { }

		[Address(RVA = "0x1D0AB5C", Offset = "0x1D0AB5C", Length = "0x8")]
		[Token(Token = "0x6000703")]
		public InputButton get_button() { }

		[Address(RVA = "0x1D0AB4C", Offset = "0x1D0AB4C", Length = "0x8")]
		[Token(Token = "0x6000701")]
		public MouseButtonEventData get_eventData() { }

		[Address(RVA = "0x1D0AB64", Offset = "0x1D0AB64", Length = "0x8")]
		[Token(Token = "0x6000704")]
		public void set_button(InputButton value) { }

		[Address(RVA = "0x1D0AB54", Offset = "0x1D0AB54", Length = "0x8")]
		[Token(Token = "0x6000702")]
		public void set_eventData(MouseButtonEventData value) { }

	}

	[Token(Token = "0x20000BE")]
	internal class MouseButtonEventData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000327")]
		public FramePressState buttonState; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000328")]
		public PointerEventData buttonData; //Field offset: 0x18

		[Address(RVA = "0x1D0AE9C", Offset = "0x1D0AE9C", Length = "0x8")]
		[Token(Token = "0x600070D")]
		public MouseButtonEventData() { }

		[Address(RVA = "0x1D0AC44", Offset = "0x1D0AC44", Length = "0x10")]
		[Token(Token = "0x600070B")]
		public bool PressedThisFrame() { }

		[Address(RVA = "0x1D0AD28", Offset = "0x1D0AD28", Length = "0x14")]
		[Token(Token = "0x600070C")]
		public bool ReleasedThisFrame() { }

	}

	[Token(Token = "0x20000BD")]
	internal class MouseState
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000326")]
		private List<ButtonState> m_TrackedButtons; //Field offset: 0x10

		[Address(RVA = "0x1D0AAD0", Offset = "0x1D0AAD0", Length = "0x7C")]
		[Token(Token = "0x600070A")]
		public MouseState() { }

		[Address(RVA = "0x1D0AB74", Offset = "0x1D0AB74", Length = "0xD0")]
		[Token(Token = "0x6000706")]
		public bool AnyPressesThisFrame() { }

		[Address(RVA = "0x1D0AC54", Offset = "0x1D0AC54", Length = "0xD4")]
		[Token(Token = "0x6000707")]
		public bool AnyReleasesThisFrame() { }

		[Address(RVA = "0x1D0AD3C", Offset = "0x1D0AD3C", Length = "0x160")]
		[Token(Token = "0x6000708")]
		public ButtonState GetButtonState(InputButton button) { }

		[Address(RVA = "0x1D09E8C", Offset = "0x1D09E8C", Length = "0x38")]
		[Token(Token = "0x6000709")]
		public void SetButtonState(InputButton button, FramePressState stateForMouseButton, PointerEventData data) { }

	}

	[Token(Token = "0x400031E")]
	public const int kMouseLeftId = -1; //Field offset: 0x0
	[Token(Token = "0x400031F")]
	public const int kMouseRightId = -2; //Field offset: 0x0
	[Token(Token = "0x4000320")]
	public const int kMouseMiddleId = -3; //Field offset: 0x0
	[Token(Token = "0x4000321")]
	public const int kFakeTouchesId = -4; //Field offset: 0x0
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000322")]
	protected Dictionary<Int32, PointerEventData> m_PointerData; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000323")]
	private readonly MouseState m_MouseState; //Field offset: 0x60

	[Address(RVA = "0x1D0AA30", Offset = "0x1D0AA30", Length = "0xA0")]
	[Token(Token = "0x6000700")]
	protected PointerInputModule() { }

	[Address(RVA = "0x1D0A2B0", Offset = "0x1D0A2B0", Length = "0x224")]
	[Token(Token = "0x60006FD")]
	protected void ClearSelection() { }

	[Address(RVA = "0x1D09A0C", Offset = "0x1D09A0C", Length = "0xA8")]
	[Token(Token = "0x60006F4")]
	protected void CopyFromTo(PointerEventData from, PointerEventData to) { }

	[Address(RVA = "0x1D0A944", Offset = "0x1D0A944", Length = "0xEC")]
	[Token(Token = "0x60006FF")]
	protected void DeselectIfSelectionChanged(GameObject currentOverGo, BaseEventData pointerEvent) { }

	[Address(RVA = "0x1D09EC4", Offset = "0x1D09EC4", Length = "0x1C")]
	[Token(Token = "0x60006F8")]
	protected PointerEventData GetLastPointerEventData(int id) { }

	[Address(RVA = "0x1D09B30", Offset = "0x1D09B30", Length = "0x14")]
	[Token(Token = "0x60006F6")]
	protected override MouseState GetMousePointerEventData() { }

	[Address(RVA = "0x1D09B44", Offset = "0x1D09B44", Length = "0x348")]
	[Token(Token = "0x60006F7")]
	protected override MouseState GetMousePointerEventData(int id) { }

	[Address(RVA = "0x1D0951C", Offset = "0x1D0951C", Length = "0xF4")]
	[Token(Token = "0x60006F1")]
	protected bool GetPointerData(int id, out PointerEventData data, bool create) { }

	[Address(RVA = "0x1D09680", Offset = "0x1D09680", Length = "0x38C")]
	[Token(Token = "0x60006F3")]
	protected PointerEventData GetTouchPointerEventData(Touch input, out bool pressed, out bool released) { }

	[Address(RVA = "0x1D0A214", Offset = "0x1D0A214", Length = "0x9C")]
	[Token(Token = "0x60006FC")]
	public virtual bool IsPointerOverGameObject(int pointerId) { }

	[Address(RVA = "0x1D09F54", Offset = "0x1D09F54", Length = "0x2C0")]
	[Token(Token = "0x60006FB")]
	protected override void ProcessDrag(PointerEventData pointerEvent) { }

	[Address(RVA = "0x1D09F10", Offset = "0x1D09F10", Length = "0x44")]
	[Token(Token = "0x60006FA")]
	protected override void ProcessMove(PointerEventData pointerEvent) { }

	[Address(RVA = "0x1D09610", Offset = "0x1D09610", Length = "0x70")]
	[Token(Token = "0x60006F2")]
	protected void RemovePointerData(PointerEventData data) { }

	[Address(RVA = "0x1D09EE0", Offset = "0x1D09EE0", Length = "0x30")]
	[Token(Token = "0x60006F9")]
	private static bool ShouldStartDrag(Vector2 pressPos, Vector2 currentPos, float threshold, bool useDragThreshold) { }

	[Address(RVA = "0x1D09AB4", Offset = "0x1D09AB4", Length = "0x7C")]
	[Token(Token = "0x60006F5")]
	protected FramePressState StateForMouseButton(int buttonId) { }

	[Address(RVA = "0x1D0A4D4", Offset = "0x1D0A4D4", Length = "0x470")]
	[Token(Token = "0x60006FE")]
	public virtual string ToString() { }

}

