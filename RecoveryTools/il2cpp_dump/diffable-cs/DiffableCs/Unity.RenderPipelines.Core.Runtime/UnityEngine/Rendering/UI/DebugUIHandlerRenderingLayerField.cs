namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002BB")]
public class DebugUIHandlerRenderingLayerField : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C74")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C75")]
	public UIFoldout valueToggle; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C76")]
	public List<DebugUIHandlerIndirectToggle> toggles; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C77")]
	private RenderingLayerField m_Field; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C78")]
	private DebugUIHandlerContainer m_Container; //Field offset: 0x80

	[Address(RVA = "0x1994B94", Offset = "0x1994B94", Length = "0x1C")]
	[Token(Token = "0x60012D2")]
	public DebugUIHandlerRenderingLayerField() { }

	[Address(RVA = "0x19947C8", Offset = "0x19947C8", Length = "0xA0")]
	[Token(Token = "0x60012CA")]
	private bool GetValue(int index) { }

	[Address(RVA = "0x1994ACC", Offset = "0x1994ACC", Length = "0xC8")]
	[Token(Token = "0x60012D1")]
	public virtual DebugUIHandlerWidget Next() { }

	[Address(RVA = "0x1994AA8", Offset = "0x1994AA8", Length = "0x24")]
	[Token(Token = "0x60012D0")]
	public virtual void OnAction() { }

	[Address(RVA = "0x1994A8C", Offset = "0x1994A8C", Length = "0x1C")]
	[Token(Token = "0x60012CF")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x1994A44", Offset = "0x1994A44", Length = "0x2C")]
	[Token(Token = "0x60012CD")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1994A70", Offset = "0x1994A70", Length = "0x1C")]
	[Token(Token = "0x60012CE")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x1994960", Offset = "0x1994960", Length = "0xE4")]
	[Token(Token = "0x60012CC")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x1994868", Offset = "0x1994868", Length = "0xF8")]
	[Token(Token = "0x60012CB")]
	private void SetValue(int index, bool value) { }

	[Address(RVA = "0x1994474", Offset = "0x1994474", Length = "0x354")]
	[Token(Token = "0x60012C9")]
	internal virtual void SetWidget(Widget widget) { }

}

