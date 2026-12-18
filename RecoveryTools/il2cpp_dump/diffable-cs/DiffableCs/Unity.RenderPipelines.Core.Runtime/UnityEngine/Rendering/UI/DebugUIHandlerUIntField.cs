namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002C0")]
public class DebugUIHandlerUIntField : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C83")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C84")]
	public Text valueLabel; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C85")]
	private UIntField m_Field; //Field offset: 0x70

	[Address(RVA = "0x1995F70", Offset = "0x1995F70", Length = "0x1C")]
	[Token(Token = "0x60012F1")]
	public DebugUIHandlerUIntField() { }

	[Address(RVA = "0x1995EB8", Offset = "0x1995EB8", Length = "0xB0")]
	[Token(Token = "0x60012EF")]
	private void ChangeValue(bool fast, int multiplier) { }

	[Address(RVA = "0x1995F68", Offset = "0x1995F68", Length = "0x8")]
	[Token(Token = "0x60012EE")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x1995E60", Offset = "0x1995E60", Length = "0x50")]
	[Token(Token = "0x60012EC")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1995EB0", Offset = "0x1995EB0", Length = "0x8")]
	[Token(Token = "0x60012ED")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x1995E08", Offset = "0x1995E08", Length = "0x58")]
	[Token(Token = "0x60012EB")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x1995C98", Offset = "0x1995C98", Length = "0x8C")]
	[Token(Token = "0x60012EA")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x1995D24", Offset = "0x1995D24", Length = "0xE4")]
	[Token(Token = "0x60012F0")]
	private void UpdateValueLabel() { }

}

