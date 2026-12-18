namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002AA")]
public abstract class DebugUIHandlerField : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C33")]
	public Text nextButtonText; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C34")]
	public Text previousButtonText; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C35")]
	public Text nameLabel; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C36")]
	public Text valueLabel; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C37")]
	protected private T m_Field; //Field offset: 0x0

	[Address(RVA = "0xFBB794", Offset = "0xFBB794", Length = "0x16C")]
	[Token(Token = "0x6001268")]
	protected DebugUIHandlerField`1() { }

	[Address(RVA = "0xFBB6E4", Offset = "0xFBB6E4", Length = "0x1C")]
	[Token(Token = "0x6001265")]
	public virtual void OnAction() { }

	[Address(RVA = "0xFBB5D4", Offset = "0xFBB5D4", Length = "0x110")]
	[Token(Token = "0x6001264")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0xFBB4BC", Offset = "0xFBB4BC", Length = "0x118")]
	[Token(Token = "0x6001263")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0xFBB700", Offset = "0xFBB700", Length = "0x94")]
	[Token(Token = "0x6001267")]
	protected void SetLabelText(string text) { }

	[Address(RVA = "0xFBB458", Offset = "0xFBB458", Length = "0x64")]
	[Token(Token = "0x6001262")]
	internal virtual void SetWidget(Widget widget) { }

	[Token(Token = "0x6001266")]
	public abstract void UpdateValueLabel() { }

}

