namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002BD")]
public class DebugUIHandlerToggle : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C7A")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C7B")]
	public Toggle valueToggle; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C7C")]
	public Image checkmarkImage; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C7D")]
	protected private BoolField m_Field; //Field offset: 0x78

	[Address(RVA = "0x19955A8", Offset = "0x19955A8", Length = "0x1C")]
	[Token(Token = "0x60012DF")]
	public DebugUIHandlerToggle() { }

	[Address(RVA = "0x199545C", Offset = "0x199545C", Length = "0x90")]
	[Token(Token = "0x60012DD")]
	public virtual void OnAction() { }

	[Address(RVA = "0x199540C", Offset = "0x199540C", Length = "0x50")]
	[Token(Token = "0x60012DC")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x19953B4", Offset = "0x19953B4", Length = "0x58")]
	[Token(Token = "0x60012DB")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x1995390", Offset = "0x1995390", Length = "0x24")]
	[Token(Token = "0x60012DA")]
	private void OnToggleValueChanged(bool value) { }

	[Address(RVA = "0x1995280", Offset = "0x1995280", Length = "0x110")]
	[Token(Token = "0x60012D9")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x19954EC", Offset = "0x19954EC", Length = "0xBC")]
	[Token(Token = "0x60012DE")]
	protected private override void UpdateValueLabel() { }

}

