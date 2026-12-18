namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002B3")]
public class DebugUIHandlerObject : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C5C")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C5D")]
	public Text valueLabel; //Field offset: 0x68

	[Address(RVA = "0x1993070", Offset = "0x1993070", Length = "0x1C")]
	[Token(Token = "0x60012A1")]
	public DebugUIHandlerObject() { }

	[Address(RVA = "0x1993020", Offset = "0x1993020", Length = "0x50")]
	[Token(Token = "0x60012A0")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1992FC8", Offset = "0x1992FC8", Length = "0x58")]
	[Token(Token = "0x600129F")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x1992EF0", Offset = "0x1992EF0", Length = "0xD8")]
	[Token(Token = "0x600129E")]
	internal virtual void SetWidget(Widget widget) { }

}

