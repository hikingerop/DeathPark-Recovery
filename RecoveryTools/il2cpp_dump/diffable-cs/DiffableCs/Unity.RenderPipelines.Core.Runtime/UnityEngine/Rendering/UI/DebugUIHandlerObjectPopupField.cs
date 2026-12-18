namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002B5")]
public class DebugUIHandlerObjectPopupField : DebugUIHandlerField<ObjectPopupField>
{
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C5F")]
	private int m_Index; //Field offset: 0x88

	[Address(RVA = "0x1993558", Offset = "0x1993558", Length = "0x48")]
	[Token(Token = "0x60012AC")]
	public DebugUIHandlerObjectPopupField() { }

	[Address(RVA = "0x1993354", Offset = "0x1993354", Length = "0x100")]
	[Token(Token = "0x60012A8")]
	private void ChangeSelectedObject() { }

	[Address(RVA = "0x1993464", Offset = "0x1993464", Length = "0x10")]
	[Token(Token = "0x60012AA")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x1993454", Offset = "0x1993454", Length = "0x10")]
	[Token(Token = "0x60012A9")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x19932F4", Offset = "0x19932F4", Length = "0x60")]
	[Token(Token = "0x60012A7")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x1993474", Offset = "0x1993474", Length = "0xE4")]
	[Token(Token = "0x60012AB")]
	public virtual void UpdateValueLabel() { }

}

