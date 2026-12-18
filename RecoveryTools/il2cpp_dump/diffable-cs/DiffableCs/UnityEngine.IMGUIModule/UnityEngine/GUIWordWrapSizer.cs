namespace UnityEngine;

[Token(Token = "0x2000024")]
internal sealed class GUIWordWrapSizer : GUILayoutEntry
{
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000D9")]
	private readonly GUIContent m_Content; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000DA")]
	private readonly float m_ForcedMinHeight; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40000DB")]
	private readonly float m_ForcedMaxHeight; //Field offset: 0x54

	[Address(RVA = "0x1A8E73C", Offset = "0x1A8E73C", Length = "0xDC")]
	[Token(Token = "0x60001FA")]
	public GUIWordWrapSizer(GUIStyle style, GUIContent content, GUILayoutOption[] options) { }

	[Address(RVA = "0x1A8E8A8", Offset = "0x1A8E8A8", Length = "0x64")]
	[Token(Token = "0x60001FC")]
	public virtual void CalcHeight() { }

	[Address(RVA = "0x1A8E818", Offset = "0x1A8E818", Length = "0x90")]
	[Token(Token = "0x60001FB")]
	public virtual void CalcWidth() { }

}

