namespace UnityEngine;

[Token(Token = "0x200002C")]
internal struct SliderHandler
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400010D")]
	private readonly Rect position; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400010E")]
	private readonly float currentValue; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400010F")]
	private readonly float size; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000110")]
	private readonly float start; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000111")]
	private readonly float end; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000112")]
	private readonly GUIStyle slider; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000113")]
	private readonly GUIStyle thumb; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000114")]
	private readonly GUIStyle thumbExtent; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000115")]
	private readonly bool horiz; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000116")]
	private readonly int id; //Field offset: 0x3C

	[Address(RVA = "0x1A91B8C", Offset = "0x1A91B8C", Length = "0x24")]
	[Token(Token = "0x600021F")]
	public SliderHandler(Rect position, float currentValue, float size, float start, float end, GUIStyle slider, GUIStyle thumb, bool horiz, int id, GUIStyle thumbExtent = null) { }

	[Address(RVA = "0x1A92B24", Offset = "0x1A92B24", Length = "0x2C")]
	[Token(Token = "0x600022D")]
	private float Clamp(float value) { }

	[Address(RVA = "0x1A927B4", Offset = "0x1A927B4", Length = "0x2C")]
	[Token(Token = "0x6000235")]
	private float ClampedCurrentValue() { }

	[Address(RVA = "0x1A9279C", Offset = "0x1A9279C", Length = "0x8")]
	[Token(Token = "0x600022B")]
	private Event CurrentEvent() { }

	[Address(RVA = "0x1A91C30", Offset = "0x1A91C30", Length = "0x28")]
	[Token(Token = "0x6000225")]
	private EventType CurrentEventType() { }

	[Address(RVA = "0x1A92988", Offset = "0x1A92988", Length = "0x78")]
	[Token(Token = "0x6000226")]
	private int CurrentScrollTroughSide() { }

	[Address(RVA = "0x1A91BB0", Offset = "0x1A91BB0", Length = "0x80")]
	[Token(Token = "0x6000220")]
	public float Handle() { }

	[Address(RVA = "0x1A92E60", Offset = "0x1A92E60", Length = "0x128")]
	[Token(Token = "0x6000234")]
	private Rect HorizontalThumbRect() { }

	[Address(RVA = "0x1A927A4", Offset = "0x1A927A4", Length = "0x10")]
	[Token(Token = "0x6000227")]
	private bool IsEmptySlider() { }

	[Address(RVA = "0x1A92D20", Offset = "0x1A92D20", Length = "0x18")]
	[Token(Token = "0x6000239")]
	private float MaxValue() { }

	[Address(RVA = "0x1A92D10", Offset = "0x1A92D10", Length = "0x10")]
	[Token(Token = "0x600023A")]
	private float MinValue() { }

	[Address(RVA = "0x1A92B50", Offset = "0x1A92B50", Length = "0x58")]
	[Token(Token = "0x6000236")]
	private float MousePosition() { }

	[Address(RVA = "0x1A91C58", Offset = "0x1A91C58", Length = "0x41C")]
	[Token(Token = "0x6000221")]
	private float OnMouseDown() { }

	[Address(RVA = "0x1A92074", Offset = "0x1A92074", Length = "0x11C")]
	[Token(Token = "0x6000222")]
	private float OnMouseDrag() { }

	[Address(RVA = "0x1A92190", Offset = "0x1A92190", Length = "0x9C")]
	[Token(Token = "0x6000223")]
	private float OnMouseUp() { }

	[Address(RVA = "0x1A9222C", Offset = "0x1A9222C", Length = "0x56C")]
	[Token(Token = "0x6000224")]
	private float OnRepaint() { }

	[Address(RVA = "0x1A92A00", Offset = "0x1A92A00", Length = "0xB0")]
	[Token(Token = "0x6000229")]
	private float PageMovementValue() { }

	[Address(RVA = "0x1A92CD4", Offset = "0x1A92CD4", Length = "0x3C")]
	[Token(Token = "0x600022A")]
	private float PageUpMovementBound() { }

	[Address(RVA = "0x1A92898", Offset = "0x1A92898", Length = "0xF0")]
	[Token(Token = "0x6000230")]
	private SliderState SliderState() { }

	[Address(RVA = "0x1A927E0", Offset = "0x1A927E0", Length = "0x48")]
	[Token(Token = "0x600022F")]
	private void StartDraggingWithValue(float dragStartValue) { }

	[Address(RVA = "0x1A92828", Offset = "0x1A92828", Length = "0x70")]
	[Token(Token = "0x6000228")]
	private bool SupportsPageMovements() { }

	[Address(RVA = "0x1A92C4C", Offset = "0x1A92C4C", Length = "0x78")]
	[Token(Token = "0x6000231")]
	private Rect ThumbExtRect() { }

	[Address(RVA = "0x1A92CC4", Offset = "0x1A92CC4", Length = "0x10")]
	[Token(Token = "0x6000232")]
	private Rect ThumbRect() { }

	[Address(RVA = "0x1A92798", Offset = "0x1A92798", Length = "0x4")]
	[Token(Token = "0x600022E")]
	private Rect ThumbSelectionRect() { }

	[Address(RVA = "0x1A92F88", Offset = "0x1A92F88", Length = "0xA8")]
	[Token(Token = "0x6000238")]
	private float ThumbSize() { }

	[Address(RVA = "0x1A92AB0", Offset = "0x1A92AB0", Length = "0x74")]
	[Token(Token = "0x600022C")]
	private float ValueForCurrentMousePosition() { }

	[Address(RVA = "0x1A92BA8", Offset = "0x1A92BA8", Length = "0xA4")]
	[Token(Token = "0x6000237")]
	private float ValuesPerPixel() { }

	[Address(RVA = "0x1A92D38", Offset = "0x1A92D38", Length = "0x128")]
	[Token(Token = "0x6000233")]
	private Rect VerticalThumbRect() { }

}

