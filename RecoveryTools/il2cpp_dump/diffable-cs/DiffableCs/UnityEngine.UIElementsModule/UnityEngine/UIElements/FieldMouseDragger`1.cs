namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x200024E")]
public class FieldMouseDragger : BaseFieldMouseDragger
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008F8")]
	private readonly IValueField<T> m_DrivenField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008F9")]
	private VisualElement m_DragElement; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008FA")]
	private Rect m_DragHotZone; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008FB")]
	private bool <dragging>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008FC")]
	private T <startValue>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x170002E8")]
	public bool dragging
	{
		[Address(RVA = "0xFE8C04", Offset = "0xFE8C04", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6000FF3")]
		 get { } //Length: 40
		[Address(RVA = "0xFE8C2C", Offset = "0xFE8C2C", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000FF4")]
		 set { } //Length: 72
	}

	[Token(Token = "0x170002E9")]
	public T startValue
	{
		[Address(RVA = "0xFE8C74", Offset = "0xFE8C74", Length = "0x44")]
		[CompilerGenerated]
		[Token(Token = "0x6000FF5")]
		 get { } //Length: 68
		[Address(RVA = "0xFE8CB8", Offset = "0xFE8CB8", Length = "0xB4")]
		[CompilerGenerated]
		[Token(Token = "0x6000FF6")]
		 set { } //Length: 180
	}

	[Address(RVA = "0xFE8B10", Offset = "0xFE8B10", Length = "0xF4")]
	[Token(Token = "0x6000FF2")]
	public FieldMouseDragger`1(IValueField<T> drivenField) { }

	[Address(RVA = "0xFE91B0", Offset = "0xFE91B0", Length = "0x120")]
	[Token(Token = "0x6000FF8")]
	private bool CanStartDrag(int button, Vector2 localPosition) { }

	[Address(RVA = "0xFE8C04", Offset = "0xFE8C04", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6000FF3")]
	public bool get_dragging() { }

	[Address(RVA = "0xFE8C74", Offset = "0xFE8C74", Length = "0x44")]
	[CompilerGenerated]
	[Token(Token = "0x6000FF5")]
	public T get_startValue() { }

	[Address(RVA = "0xFE94B4", Offset = "0xFE94B4", Length = "0x3A0")]
	[Token(Token = "0x6000FFA")]
	private void ProcessDownEvent(EventBase evt) { }

	[Address(RVA = "0xFE9904", Offset = "0xFE9904", Length = "0x204")]
	[Token(Token = "0x6000FFC")]
	private void ProcessMoveEvent(bool shiftKey, bool altKey, Vector2 deltaPosition) { }

	[Address(RVA = "0xFE9B70", Offset = "0xFE9B70", Length = "0x330")]
	[Token(Token = "0x6000FFE")]
	private void ProcessUpEvent(EventBase evt, int pointerId) { }

	[Address(RVA = "0xFE8C2C", Offset = "0xFE8C2C", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000FF4")]
	public void set_dragging(bool value) { }

	[Address(RVA = "0xFE8CB8", Offset = "0xFE8CB8", Length = "0xB4")]
	[CompilerGenerated]
	[Token(Token = "0x6000FF6")]
	public void set_startValue(T value) { }

	[Address(RVA = "0xFE8D6C", Offset = "0xFE8D6C", Length = "0x444")]
	[Token(Token = "0x6000FF7")]
	public virtual void SetDragZone(VisualElement dragElement, Rect hotZone) { }

	[Address(RVA = "0xFE9EA0", Offset = "0xFE9EA0", Length = "0x388")]
	[Token(Token = "0x6000FFF")]
	private void UpdateValueOnKeyDown(KeyDownEvent evt) { }

	[Address(RVA = "0xFE92D0", Offset = "0xFE92D0", Length = "0x1E4")]
	[Token(Token = "0x6000FF9")]
	private void UpdateValueOnPointerDown(PointerDownEvent evt) { }

	[Address(RVA = "0xFE9854", Offset = "0xFE9854", Length = "0xB0")]
	[Token(Token = "0x6000FFB")]
	private void UpdateValueOnPointerMove(PointerMoveEvent evt) { }

	[Address(RVA = "0xFE9B08", Offset = "0xFE9B08", Length = "0x68")]
	[Token(Token = "0x6000FFD")]
	private void UpdateValueOnPointerUp(PointerUpEvent evt) { }

}

