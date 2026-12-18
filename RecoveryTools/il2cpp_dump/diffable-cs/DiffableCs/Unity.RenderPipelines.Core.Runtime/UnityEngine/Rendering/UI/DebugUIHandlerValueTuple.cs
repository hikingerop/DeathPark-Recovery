namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002C2")]
public class DebugUIHandlerValueTuple : DebugUIHandlerWidget
{
	[Token(Token = "0x4000C8F")]
	private const float k_XOffset = 230; //Field offset: 0x0
	[Token(Token = "0x4000C91")]
	private static readonly Color k_ZeroColor; //Field offset: 0x0
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C8B")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C8C")]
	public Text valueLabel; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C8D")]
	protected private ValueTuple m_Field; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C8E")]
	protected private Text[] valueElements; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C90")]
	private float m_Timer; //Field offset: 0x80

	[Address(RVA = "0x199693C", Offset = "0x199693C", Length = "0x50")]
	[Token(Token = "0x6001300")]
	private static DebugUIHandlerValueTuple() { }

	[Address(RVA = "0x1996920", Offset = "0x1996920", Length = "0x1C")]
	[Token(Token = "0x60012FF")]
	public DebugUIHandlerValueTuple() { }

	[Address(RVA = "0x19962E0", Offset = "0x19962E0", Length = "0x2C")]
	[Token(Token = "0x60012FB")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x19962A0", Offset = "0x19962A0", Length = "0x8")]
	[Token(Token = "0x60012F9")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x19962A8", Offset = "0x19962A8", Length = "0x38")]
	[Token(Token = "0x60012FA")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x199630C", Offset = "0x199630C", Length = "0x354")]
	[Token(Token = "0x60012FC")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x19968A4", Offset = "0x19968A4", Length = "0x7C")]
	[Token(Token = "0x60012FE")]
	private void Update() { }

	[Address(RVA = "0x1996660", Offset = "0x1996660", Length = "0x244")]
	[Token(Token = "0x60012FD")]
	internal override void UpdateValueLabels() { }

}

