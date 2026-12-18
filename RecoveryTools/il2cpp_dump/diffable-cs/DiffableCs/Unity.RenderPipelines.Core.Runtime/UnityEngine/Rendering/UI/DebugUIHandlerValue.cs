namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002C1")]
public class DebugUIHandlerValue : DebugUIHandlerWidget
{
	[Token(Token = "0x4000C8A")]
	private static readonly Color k_ZeroColor; //Field offset: 0x0
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C86")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C87")]
	public Text valueLabel; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C88")]
	private Value m_Field; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C89")]
	protected private float m_Timer; //Field offset: 0x78

	[Address(RVA = "0x1996250", Offset = "0x1996250", Length = "0x50")]
	[Token(Token = "0x60012F8")]
	private static DebugUIHandlerValue() { }

	[Address(RVA = "0x1996234", Offset = "0x1996234", Length = "0x1C")]
	[Token(Token = "0x60012F7")]
	public DebugUIHandlerValue() { }

	[Address(RVA = "0x1996070", Offset = "0x1996070", Length = "0x50")]
	[Token(Token = "0x60012F5")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1995F8C", Offset = "0x1995F8C", Length = "0x8")]
	[Token(Token = "0x60012F2")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1996018", Offset = "0x1996018", Length = "0x58")]
	[Token(Token = "0x60012F4")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x1995F94", Offset = "0x1995F94", Length = "0x84")]
	[Token(Token = "0x60012F3")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x19960C0", Offset = "0x19960C0", Length = "0x174")]
	[Token(Token = "0x60012F6")]
	private void Update() { }

}

