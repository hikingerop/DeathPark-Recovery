namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002AC")]
public class DebugUIHandlerFoldout : DebugUIHandlerWidget
{
	[Token(Token = "0x4000C3F")]
	private const float k_FoldoutXOffset = 215; //Field offset: 0x0
	[Token(Token = "0x4000C40")]
	private const float k_XOffset = 230; //Field offset: 0x0
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C3B")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C3C")]
	public UIFoldout valueToggle; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C3D")]
	private Foldout m_Field; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C3E")]
	private DebugUIHandlerContainer m_Container; //Field offset: 0x78

	[Address(RVA = "0x19920CC", Offset = "0x19920CC", Length = "0x1C")]
	[Token(Token = "0x6001279")]
	public DebugUIHandlerFoldout() { }

	[Address(RVA = "0x1992004", Offset = "0x1992004", Length = "0xC8")]
	[Token(Token = "0x6001278")]
	public virtual DebugUIHandlerWidget Next() { }

	[Address(RVA = "0x1991FE4", Offset = "0x1991FE4", Length = "0x20")]
	[Token(Token = "0x6001276")]
	public virtual void OnAction() { }

	[Address(RVA = "0x1991FCC", Offset = "0x1991FCC", Length = "0x18")]
	[Token(Token = "0x6001275")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x1991F84", Offset = "0x1991F84", Length = "0x2C")]
	[Token(Token = "0x6001273")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1991FB0", Offset = "0x1991FB0", Length = "0x1C")]
	[Token(Token = "0x6001274")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x1991EA0", Offset = "0x1991EA0", Length = "0xE4")]
	[Token(Token = "0x6001272")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x1991B1C", Offset = "0x1991B1C", Length = "0x35C")]
	[Token(Token = "0x6001271")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x1991E78", Offset = "0x1991E78", Length = "0x28")]
	[Token(Token = "0x6001277")]
	private void UpdateValue() { }

}

