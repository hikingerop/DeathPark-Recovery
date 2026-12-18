namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002B1")]
public class DebugUIHandlerIntField : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C53")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C54")]
	public Text valueLabel; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C55")]
	private IntField m_Field; //Field offset: 0x70

	[Address(RVA = "0x1992C70", Offset = "0x1992C70", Length = "0x1C")]
	[Token(Token = "0x6001298")]
	public DebugUIHandlerIntField() { }

	[Address(RVA = "0x1992BC0", Offset = "0x1992BC0", Length = "0xA8")]
	[Token(Token = "0x6001296")]
	private void ChangeValue(bool fast, int multiplier) { }

	[Address(RVA = "0x1992C68", Offset = "0x1992C68", Length = "0x8")]
	[Token(Token = "0x6001295")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x1992B68", Offset = "0x1992B68", Length = "0x50")]
	[Token(Token = "0x6001293")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1992BB8", Offset = "0x1992BB8", Length = "0x8")]
	[Token(Token = "0x6001294")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x1992B10", Offset = "0x1992B10", Length = "0x58")]
	[Token(Token = "0x6001292")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x19929A0", Offset = "0x19929A0", Length = "0x8C")]
	[Token(Token = "0x6001291")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x1992A2C", Offset = "0x1992A2C", Length = "0xE4")]
	[Token(Token = "0x6001297")]
	private void UpdateValueLabel() { }

}

