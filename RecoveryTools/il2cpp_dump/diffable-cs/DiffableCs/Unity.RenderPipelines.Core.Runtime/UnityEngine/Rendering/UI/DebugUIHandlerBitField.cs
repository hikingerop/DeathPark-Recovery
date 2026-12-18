namespace UnityEngine.Rendering.UI;

[Token(Token = "0x200029E")]
public class DebugUIHandlerBitField : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C0E")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C0F")]
	public UIFoldout valueToggle; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C10")]
	public List<DebugUIHandlerIndirectToggle> toggles; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C11")]
	private BitField m_Field; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C12")]
	private DebugUIHandlerContainer m_Container; //Field offset: 0x80

	[Address(RVA = "0x198DB38", Offset = "0x198DB38", Length = "0x1C")]
	[Token(Token = "0x6001218")]
	public DebugUIHandlerBitField() { }

	[Address(RVA = "0x198D13C", Offset = "0x198D13C", Length = "0xB0")]
	[Token(Token = "0x6001210")]
	private bool GetValue(int index) { }

	[Address(RVA = "0x198D8D8", Offset = "0x198D8D8", Length = "0xC8")]
	[Token(Token = "0x6001217")]
	public virtual DebugUIHandlerWidget Next() { }

	[Address(RVA = "0x198D8B4", Offset = "0x198D8B4", Length = "0x24")]
	[Token(Token = "0x6001216")]
	public virtual void OnAction() { }

	[Address(RVA = "0x198D898", Offset = "0x198D898", Length = "0x1C")]
	[Token(Token = "0x6001215")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x198D850", Offset = "0x198D850", Length = "0x2C")]
	[Token(Token = "0x6001213")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x198D87C", Offset = "0x198D87C", Length = "0x1C")]
	[Token(Token = "0x6001214")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x198D5D8", Offset = "0x198D5D8", Length = "0xE4")]
	[Token(Token = "0x6001212")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x198D1EC", Offset = "0x198D1EC", Length = "0x330")]
	[Token(Token = "0x6001211")]
	private void SetValue(int index, bool value) { }

	[Address(RVA = "0x198CD34", Offset = "0x198CD34", Length = "0x35C")]
	[Token(Token = "0x600120F")]
	internal virtual void SetWidget(Widget widget) { }

}

