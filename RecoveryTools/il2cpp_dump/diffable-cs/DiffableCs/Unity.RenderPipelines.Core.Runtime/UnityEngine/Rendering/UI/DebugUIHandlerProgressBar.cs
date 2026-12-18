namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002BA")]
public class DebugUIHandlerProgressBar : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C6F")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C70")]
	public Text valueLabel; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C71")]
	public RectTransform progressBarRect; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C72")]
	private ProgressBarValue m_Value; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C73")]
	private float m_Timer; //Field offset: 0x80

	[Address(RVA = "0x1994458", Offset = "0x1994458", Length = "0x1C")]
	[Token(Token = "0x60012C8")]
	public DebugUIHandlerProgressBar() { }

	[Address(RVA = "0x19943C8", Offset = "0x19943C8", Length = "0x2C")]
	[Token(Token = "0x60012C5")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1994210", Offset = "0x1994210", Length = "0x8")]
	[Token(Token = "0x60012C2")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1994390", Offset = "0x1994390", Length = "0x38")]
	[Token(Token = "0x60012C4")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x1994218", Offset = "0x1994218", Length = "0x8C")]
	[Token(Token = "0x60012C3")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x19943F4", Offset = "0x19943F4", Length = "0x64")]
	[Token(Token = "0x60012C6")]
	private void Update() { }

	[Address(RVA = "0x19942A4", Offset = "0x19942A4", Length = "0xEC")]
	[Token(Token = "0x60012C7")]
	private void UpdateValue() { }

}

