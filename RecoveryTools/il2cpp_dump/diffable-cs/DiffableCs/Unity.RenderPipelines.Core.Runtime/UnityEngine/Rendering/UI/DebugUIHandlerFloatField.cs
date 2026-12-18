namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002AB")]
public class DebugUIHandlerFloatField : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C38")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C39")]
	public Text valueLabel; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C3A")]
	private FloatField m_Field; //Field offset: 0x70

	[Address(RVA = "0x1991B00", Offset = "0x1991B00", Length = "0x1C")]
	[Token(Token = "0x6001270")]
	public DebugUIHandlerFloatField() { }

	[Address(RVA = "0x1991A50", Offset = "0x1991A50", Length = "0xA8")]
	[Token(Token = "0x600126E")]
	private void ChangeValue(bool fast, float multiplier) { }

	[Address(RVA = "0x1991AF8", Offset = "0x1991AF8", Length = "0x8")]
	[Token(Token = "0x600126D")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x19919F8", Offset = "0x19919F8", Length = "0x50")]
	[Token(Token = "0x600126B")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1991A48", Offset = "0x1991A48", Length = "0x8")]
	[Token(Token = "0x600126C")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x19919A0", Offset = "0x19919A0", Length = "0x58")]
	[Token(Token = "0x600126A")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x199184C", Offset = "0x199184C", Length = "0x8C")]
	[Token(Token = "0x6001269")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x19918D8", Offset = "0x19918D8", Length = "0xC8")]
	[Token(Token = "0x600126F")]
	private void UpdateValueLabel() { }

}

