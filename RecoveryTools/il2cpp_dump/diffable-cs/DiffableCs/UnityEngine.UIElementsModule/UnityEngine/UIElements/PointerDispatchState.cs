namespace UnityEngine.UIElements;

[Token(Token = "0x200029B")]
internal class PointerDispatchState
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A77")]
	private IEventHandler[] m_PendingPointerCapture; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A78")]
	private IEventHandler[] m_PointerCapture; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A79")]
	private Boolean[] m_ShouldSendCompatibilityMouseEvents; //Field offset: 0x20

	[Address(RVA = "0x1CC037C", Offset = "0x1CC037C", Length = "0xE0")]
	[Token(Token = "0x600122F")]
	public PointerDispatchState() { }

	[Address(RVA = "0x1CBF6C0", Offset = "0x1CBF6C0", Length = "0x34")]
	[Token(Token = "0x6001237")]
	public void ActivateCompatibilityMouseEvents(int pointerId) { }

	[Address(RVA = "0x1CBF270", Offset = "0x1CBF270", Length = "0x12C")]
	[Token(Token = "0x6001233")]
	public void CapturePointer(IEventHandler handler, int pointerId) { }

	[Address(RVA = "0x1CBF4D8", Offset = "0x1CBF4D8", Length = "0x30")]
	[Token(Token = "0x6001231")]
	public IEventHandler GetCapturingElement(int pointerId) { }

	[Address(RVA = "0x1CBF200", Offset = "0x1CBF200", Length = "0x38")]
	[Token(Token = "0x6001232")]
	public bool HasPointerCapture(IEventHandler handler, int pointerId) { }

	[Address(RVA = "0x1CBF7B8", Offset = "0x1CBF7B8", Length = "0x30")]
	[Token(Token = "0x6001238")]
	public void PreventCompatibilityMouseEvents(int pointerId) { }

	[Address(RVA = "0x1CBFBCC", Offset = "0x1CBFBCC", Length = "0x7B0")]
	[Token(Token = "0x6001236")]
	public void ProcessPointerCapture(int pointerId) { }

	[Address(RVA = "0x1CBF5CC", Offset = "0x1CBF5CC", Length = "0x30")]
	[Token(Token = "0x6001234")]
	public void ReleasePointer(int pointerId) { }

	[Address(RVA = "0x1CBF3D4", Offset = "0x1CBF3D4", Length = "0x3C")]
	[Token(Token = "0x6001235")]
	public void ReleasePointer(IEventHandler handler, int pointerId) { }

	[Address(RVA = "0x1CC045C", Offset = "0x1CC045C", Length = "0x90")]
	[Token(Token = "0x6001230")]
	internal void Reset() { }

	[Address(RVA = "0x1CBF9D4", Offset = "0x1CBF9D4", Length = "0x134")]
	[Token(Token = "0x6001239")]
	public bool ShouldSendCompatibilityMouseEvents(IPointerEvent evt) { }

}

