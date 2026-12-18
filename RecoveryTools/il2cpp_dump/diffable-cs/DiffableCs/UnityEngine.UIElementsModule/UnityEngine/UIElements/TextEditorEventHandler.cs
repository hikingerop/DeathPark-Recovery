namespace UnityEngine.UIElements;

[Token(Token = "0x20000E8")]
internal class TextEditorEventHandler
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400046C")]
	protected TextElement textElement; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400046D")]
	protected TextEditingUtilities editingUtilities; //Field offset: 0x18

	[Address(RVA = "0x1C3691C", Offset = "0x1C3691C", Length = "0x2C")]
	[Token(Token = "0x6000717")]
	protected TextEditorEventHandler(TextElement textElement, TextEditingUtilities editingUtilities) { }

	[Address(RVA = "0x1C36C40", Offset = "0x1C36C40", Length = "0x4")]
	[Token(Token = "0x600071A")]
	public override void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x1C37C78", Offset = "0x1C37C78", Length = "0x4")]
	[Token(Token = "0x6000718")]
	public override void RegisterCallbacksOnTarget(VisualElement target) { }

	[Address(RVA = "0x1C37C7C", Offset = "0x1C37C7C", Length = "0x4")]
	[Token(Token = "0x6000719")]
	public override void UnregisterCallbacksFromTarget(VisualElement target) { }

}

