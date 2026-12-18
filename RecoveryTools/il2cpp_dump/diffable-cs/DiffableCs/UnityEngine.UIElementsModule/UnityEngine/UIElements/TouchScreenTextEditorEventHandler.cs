namespace UnityEngine.UIElements;

[Token(Token = "0x20000F0")]
internal class TouchScreenTextEditorEventHandler : TextEditorEventHandler
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x40004BA")]
	private static long <Frame>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x40004BB")]
	private static TouchScreenKeyboard <activeTouchScreenKeyboard>k__BackingField; //Field offset: 0x8
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004B7")]
	private IVisualElementScheduledItem m_TouchKeyboardPoller; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004B8")]
	private bool m_TouchKeyboardAllowsInPlaceEditing; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x40004B9")]
	private bool m_IsClicking; //Field offset: 0x29

	[Token(Token = "0x17000135")]
	private static TouchScreenKeyboard activeTouchScreenKeyboard
	{
		[Address(RVA = "0x1C39230", Offset = "0x1C39230", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x6000790")]
		private set { } //Length: 76
	}

	[Token(Token = "0x17000134")]
	internal static long Frame
	{
		[Address(RVA = "0x1C3919C", Offset = "0x1C3919C", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600078E")]
		internal get { } //Length: 72
		[Address(RVA = "0x1C391E4", Offset = "0x1C391E4", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x600078F")]
		private set { } //Length: 76
	}

	[Address(RVA = "0x1C3927C", Offset = "0x1C3927C", Length = "0x34")]
	[Token(Token = "0x6000791")]
	public TouchScreenTextEditorEventHandler(TextElement textElement, TextEditingUtilities editingUtilities) { }

	[Address(RVA = "0x1C39E40", Offset = "0x1C39E40", Length = "0x110")]
	[Token(Token = "0x6000795")]
	private void CloseTouchScreenKeyboard() { }

	[Address(RVA = "0x1C394F0", Offset = "0x1C394F0", Length = "0x950")]
	[Token(Token = "0x6000793")]
	private void DoPollTouchScreenKeyboard() { }

	[Address(RVA = "0x1C3919C", Offset = "0x1C3919C", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600078E")]
	internal static long get_Frame() { }

	[Address(RVA = "0x1C3A718", Offset = "0x1C3A718", Length = "0x1DC")]
	[Token(Token = "0x6000797")]
	public virtual void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x1C3AAD0", Offset = "0x1C3AAD0", Length = "0x184")]
	[Token(Token = "0x600079A")]
	private void OnFocusInEvent() { }

	[Address(RVA = "0x1C3AC54", Offset = "0x1C3AC54", Length = "0x47C")]
	[Token(Token = "0x600079B")]
	private void OnFocusOutEvent(FocusOutEvent evt) { }

	[Address(RVA = "0x1C3A8F4", Offset = "0x1C3A8F4", Length = "0x1C0")]
	[Token(Token = "0x6000798")]
	private void OnPointerDownEvent() { }

	[Address(RVA = "0x1C3AAB4", Offset = "0x1C3AAB4", Length = "0x1C")]
	[Token(Token = "0x6000799")]
	private void OnPointerUpEvent(PointerUpEvent evt) { }

	[Address(RVA = "0x1C3A1C4", Offset = "0x1C3A1C4", Length = "0x554")]
	[Token(Token = "0x6000796")]
	private void OpenTouchScreenKeyboard() { }

	[Address(RVA = "0x1C392B0", Offset = "0x1C392B0", Length = "0x240")]
	[Token(Token = "0x6000792")]
	private void PollTouchScreenKeyboard() { }

	[Address(RVA = "0x1C39230", Offset = "0x1C39230", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x6000790")]
	private static void set_activeTouchScreenKeyboard(TouchScreenKeyboard value) { }

	[Address(RVA = "0x1C391E4", Offset = "0x1C391E4", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x600078F")]
	private static void set_Frame(long value) { }

	[Address(RVA = "0x1C39F50", Offset = "0x1C39F50", Length = "0x274")]
	[Token(Token = "0x6000794")]
	private void UpdateStringPositionFromKeyboard() { }

}

