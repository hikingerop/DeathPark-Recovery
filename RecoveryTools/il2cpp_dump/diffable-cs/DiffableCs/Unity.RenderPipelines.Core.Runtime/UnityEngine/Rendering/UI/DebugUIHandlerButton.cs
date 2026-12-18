namespace UnityEngine.Rendering.UI;

[Token(Token = "0x200029F")]
public class DebugUIHandlerButton : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C13")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C14")]
	private Button m_Field; //Field offset: 0x68

	[Address(RVA = "0x198DC84", Offset = "0x198DC84", Length = "0x1C")]
	[Token(Token = "0x600121D")]
	public DebugUIHandlerButton() { }

	[Address(RVA = "0x198DC58", Offset = "0x198DC58", Length = "0x2C")]
	[Token(Token = "0x600121C")]
	public virtual void OnAction() { }

	[Address(RVA = "0x198DC2C", Offset = "0x198DC2C", Length = "0x2C")]
	[Token(Token = "0x600121B")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x198DBF4", Offset = "0x198DBF4", Length = "0x38")]
	[Token(Token = "0x600121A")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x198DB70", Offset = "0x198DB70", Length = "0x84")]
	[Token(Token = "0x6001219")]
	internal virtual void SetWidget(Widget widget) { }

}

