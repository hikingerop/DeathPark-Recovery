namespace UnityEngine.UIElements;

[Token(Token = "0x2000457")]
internal class TextEditingManipulator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E57")]
	private readonly TextElement m_TextElement; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E58")]
	private TextEditorEventHandler m_EditingEventHandler; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E59")]
	internal TextEditingUtilities editingUtilities; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E5A")]
	private bool m_TouchScreenTextFieldInitialized; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E5B")]
	private IVisualElementScheduledItem m_HardwareKeyboardPoller; //Field offset: 0x30

	[Token(Token = "0x1700089F")]
	internal TextEditorEventHandler editingEventHandler
	{
		[Address(RVA = "0x1B94A84", Offset = "0x1B94A84", Length = "0x8")]
		[Token(Token = "0x6002036")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B94A8C", Offset = "0x1B94A8C", Length = "0x60")]
		[Token(Token = "0x6002037")]
		internal set { } //Length: 96
	}

	[Token(Token = "0x170008A0")]
	private bool touchScreenTextFieldChanged
	{
		[Address(RVA = "0x1B94AEC", Offset = "0x1B94AEC", Length = "0x178")]
		[Token(Token = "0x6002038")]
		private get { } //Length: 376
	}

	[Address(RVA = "0x1B94C64", Offset = "0x1B94C64", Length = "0xC4")]
	[Token(Token = "0x6002039")]
	public TextEditingManipulator(TextElement textElement) { }

	[Address(RVA = "0x1B953F8", Offset = "0x1B953F8", Length = "0x40")]
	[CompilerGenerated]
	[Token(Token = "0x600203F")]
	private void <OnFocusInEvent>b__14_0() { }

	[Address(RVA = "0x1B94A84", Offset = "0x1B94A84", Length = "0x8")]
	[Token(Token = "0x6002036")]
	internal TextEditorEventHandler get_editingEventHandler() { }

	[Address(RVA = "0x1B94AEC", Offset = "0x1B94AEC", Length = "0x178")]
	[Token(Token = "0x6002038")]
	private bool get_touchScreenTextFieldChanged() { }

	[Address(RVA = "0x1B94E24", Offset = "0x1B94E24", Length = "0x260")]
	[Token(Token = "0x600203C")]
	internal void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x1B94D28", Offset = "0x1B94D28", Length = "0xD0")]
	[Token(Token = "0x600203B")]
	private void InitTextEditorEventHandler() { }

	[Address(RVA = "0x1B95084", Offset = "0x1B95084", Length = "0x2C0")]
	[Token(Token = "0x600203D")]
	private void OnFocusInEvent() { }

	[Address(RVA = "0x1B95344", Offset = "0x1B95344", Length = "0xB4")]
	[Token(Token = "0x600203E")]
	private void OnFocusOutEvent() { }

	[Address(RVA = "0x1B94DF8", Offset = "0x1B94DF8", Length = "0x2C")]
	[Token(Token = "0x600203A")]
	public void Reset() { }

	[Address(RVA = "0x1B94A8C", Offset = "0x1B94A8C", Length = "0x60")]
	[Token(Token = "0x6002037")]
	internal void set_editingEventHandler(TextEditorEventHandler value) { }

}

