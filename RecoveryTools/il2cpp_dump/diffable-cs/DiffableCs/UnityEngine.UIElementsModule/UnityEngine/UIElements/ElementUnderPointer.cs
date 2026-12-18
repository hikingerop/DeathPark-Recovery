namespace UnityEngine.UIElements;

[Token(Token = "0x20001C7")]
internal class ElementUnderPointer
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000819")]
	private VisualElement[] m_PendingTopElementUnderPointer; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400081A")]
	private VisualElement[] m_TopElementUnderPointer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400081B")]
	private IPointerOrMouseEvent[] m_TriggerEvent; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400081C")]
	private Vector2[] m_PickingPointerPositions; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400081D")]
	private Boolean[] m_IsPickingPointerTemporaries; //Field offset: 0x30

	[Address(RVA = "0x1C847C8", Offset = "0x1C847C8", Length = "0x144")]
	[Token(Token = "0x6000CEB")]
	public ElementUnderPointer() { }

	[Address(RVA = "0x1C83558", Offset = "0x1C83558", Length = "0xC78")]
	[Token(Token = "0x6000CEA")]
	internal void CommitElementUnderPointers(EventDispatcher dispatcher, ContextType contextType) { }

	[Address(RVA = "0x1C831D0", Offset = "0x1C831D0", Length = "0x1B8")]
	[Token(Token = "0x6000CE6")]
	private Vector2 GetEventPointerPosition(EventBase triggerEvent) { }

	[Address(RVA = "0x1C82FD0", Offset = "0x1C82FD0", Length = "0x74")]
	[Token(Token = "0x6000CE3")]
	internal VisualElement GetTopElementUnderPointer(int pointerId, out Vector2 pickPosition, out bool isTemporary) { }

	[Address(RVA = "0x1C83044", Offset = "0x1C83044", Length = "0x30")]
	[Token(Token = "0x6000CE4")]
	internal VisualElement GetTopElementUnderPointer(int pointerId) { }

	[Address(RVA = "0x1C83074", Offset = "0x1C83074", Length = "0x15C")]
	[Token(Token = "0x6000CE5")]
	internal void SetElementUnderPointer(VisualElement newElementUnderPointer, int pointerId, Vector2 pointerPos) { }

	[Address(RVA = "0x1C83550", Offset = "0x1C83550", Length = "0x8")]
	[Token(Token = "0x6000CE8")]
	internal void SetElementUnderPointer(VisualElement newElementUnderPointer, int pointerId, EventBase triggerEvent) { }

	[Address(RVA = "0x1C83390", Offset = "0x1C83390", Length = "0x1C0")]
	[Token(Token = "0x6000CE9")]
	private void SetElementUnderPointer(VisualElement newElementUnderPointer, int pointerId, EventBase triggerEvent, bool temporary) { }

	[Address(RVA = "0x1C83388", Offset = "0x1C83388", Length = "0x8")]
	[Token(Token = "0x6000CE7")]
	internal void SetTemporaryElementUnderPointer(VisualElement newElementUnderPointer, int pointerId, EventBase triggerEvent) { }

}

