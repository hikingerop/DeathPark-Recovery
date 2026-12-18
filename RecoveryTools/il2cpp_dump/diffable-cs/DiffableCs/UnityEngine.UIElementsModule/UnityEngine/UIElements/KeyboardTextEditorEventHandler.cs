namespace UnityEngine.UIElements;

[Token(Token = "0x20000E7")]
internal class KeyboardTextEditorEventHandler : TextEditorEventHandler
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000469")]
	private readonly Event m_ImguiEvent; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400046A")]
	internal bool m_Changed; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x400046B")]
	internal bool m_ShouldInvokeUpdateValue; //Field offset: 0x29

	[Address(RVA = "0x1C36810", Offset = "0x1C36810", Length = "0x10C")]
	[Token(Token = "0x600070C")]
	public KeyboardTextEditorEventHandler(TextElement textElement, TextEditingUtilities editingUtilities) { }

	[Address(RVA = "0x1C37B9C", Offset = "0x1C37B9C", Length = "0xDC")]
	[Token(Token = "0x6000712")]
	private void ApplyTextIfNeeded() { }

	[Address(RVA = "0x1C36948", Offset = "0x1C36948", Length = "0x2F8")]
	[Token(Token = "0x600070D")]
	public virtual void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x1C3782C", Offset = "0x1C3782C", Length = "0x54")]
	[Token(Token = "0x600070F")]
	private void OnBlur(BlurEvent _) { }

	[Address(RVA = "0x1C374EC", Offset = "0x1C374EC", Length = "0x25C")]
	[Token(Token = "0x6000715")]
	private void OnExecuteCommandEvent(ExecuteCommandEvent evt) { }

	[Address(RVA = "0x1C37748", Offset = "0x1C37748", Length = "0xE4")]
	[Token(Token = "0x600070E")]
	private void OnFocus(FocusEvent _) { }

	[Address(RVA = "0x1C37880", Offset = "0x1C37880", Length = "0x5C")]
	[Token(Token = "0x6000710")]
	private void OnIMEInput(IMEEvent _) { }

	[Address(RVA = "0x1C36C44", Offset = "0x1C36C44", Length = "0x694")]
	[Token(Token = "0x6000711")]
	private void OnKeyDown(KeyDownEvent evt) { }

	[Address(RVA = "0xF2C6C4", Offset = "0xF2C6C4", Length = "0x7C")]
	[Token(Token = "0x6000716")]
	private void OnNavigationEvent(NavigationEventBase<TEvent> evt) { }

	[Address(RVA = "0x1C372D8", Offset = "0x1C372D8", Length = "0x214")]
	[Token(Token = "0x6000714")]
	private void OnValidateCommandEvent(ValidateCommandEvent evt) { }

	[Address(RVA = "0x1C378DC", Offset = "0x1C378DC", Length = "0x2C0")]
	[Token(Token = "0x6000713")]
	private void UpdateLabel(bool generatePreview) { }

}

