namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002B6")]
public class DebugUIHandlerPanel : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C60")]
	public Text nameLabel; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C61")]
	public ScrollRect scrollRect; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C62")]
	public RectTransform viewport; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C63")]
	public DebugUIHandlerCanvas Canvas; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000C64")]
	private RectTransform m_ScrollTransform; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000C65")]
	private RectTransform m_ContentTransform; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000C66")]
	private RectTransform m_MaskTransform; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000C67")]
	private DebugUIHandlerWidget m_ScrollTarget; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C68")]
	protected private Panel m_Panel; //Field offset: 0x60

	[Address(RVA = "0x1993858", Offset = "0x1993858", Length = "0x8")]
	[Token(Token = "0x60012B8")]
	public DebugUIHandlerPanel() { }

	[Address(RVA = "0x198F77C", Offset = "0x198F77C", Length = "0x68")]
	[Token(Token = "0x60012B6")]
	internal DebugUIHandlerWidget GetFirstItem() { }

	[Address(RVA = "0x1993670", Offset = "0x1993670", Length = "0x8")]
	[Token(Token = "0x60012AF")]
	internal Panel GetPanel() { }

	[Address(RVA = "0x199370C", Offset = "0x199370C", Length = "0xEC")]
	[Token(Token = "0x60012B5")]
	private float GetYPosInScroll(RectTransform target) { }

	[Address(RVA = "0x19935A0", Offset = "0x19935A0", Length = "0xD0")]
	[Token(Token = "0x60012AD")]
	private void OnEnable() { }

	[Address(RVA = "0x19936A0", Offset = "0x19936A0", Length = "0x64")]
	[Token(Token = "0x60012B2")]
	public void OnScrollbarClicked() { }

	[Address(RVA = "0x19937F8", Offset = "0x19937F8", Length = "0x60")]
	[Token(Token = "0x60012B7")]
	public void ResetDebugManager() { }

	[Address(RVA = "0x1993678", Offset = "0x1993678", Length = "0x14")]
	[Token(Token = "0x60012B0")]
	public void SelectNextItem() { }

	[Address(RVA = "0x199368C", Offset = "0x199368C", Length = "0x14")]
	[Token(Token = "0x60012B1")]
	public void SelectPreviousItem() { }

	[Address(RVA = "0x198EFA8", Offset = "0x198EFA8", Length = "0x30")]
	[Token(Token = "0x60012AE")]
	internal void SetPanel(Panel panel) { }

	[Address(RVA = "0x1993704", Offset = "0x1993704", Length = "0x8")]
	[Token(Token = "0x60012B3")]
	internal void SetScrollTarget(DebugUIHandlerWidget target) { }

	[Address(RVA = "0x198E410", Offset = "0x198E410", Length = "0x17C")]
	[Token(Token = "0x60012B4")]
	internal void UpdateScroll() { }

}

