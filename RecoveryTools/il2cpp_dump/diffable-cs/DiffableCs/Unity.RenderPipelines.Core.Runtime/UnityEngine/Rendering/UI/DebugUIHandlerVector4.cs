namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002C6")]
public class DebugUIHandlerVector4 : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000CA0")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000CA1")]
	public UIFoldout valueToggle; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000CA2")]
	public DebugUIHandlerIndirectFloatField fieldX; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000CA3")]
	public DebugUIHandlerIndirectFloatField fieldY; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000CA4")]
	public DebugUIHandlerIndirectFloatField fieldZ; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000CA5")]
	public DebugUIHandlerIndirectFloatField fieldW; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000CA6")]
	private Vector4Field m_Field; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000CA7")]
	private DebugUIHandlerContainer m_Container; //Field offset: 0x98

	[Address(RVA = "0x1998224", Offset = "0x1998224", Length = "0x1C")]
	[Token(Token = "0x6001332")]
	public DebugUIHandlerVector4() { }

	[Address(RVA = "0x1998420", Offset = "0x1998420", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x600133B")]
	private float <SetupSettings>b__10_0() { }

	[Address(RVA = "0x1998438", Offset = "0x1998438", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x600133C")]
	private float <SetupSettings>b__10_1() { }

	[Address(RVA = "0x1998450", Offset = "0x1998450", Length = "0x1C")]
	[CompilerGenerated]
	[Token(Token = "0x600133D")]
	private float <SetupSettings>b__10_2() { }

	[Address(RVA = "0x1998240", Offset = "0x1998240", Length = "0x64")]
	[CompilerGenerated]
	[Token(Token = "0x6001333")]
	private float <SetWidget>b__8_0() { }

	[Address(RVA = "0x19982A4", Offset = "0x19982A4", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6001334")]
	private void <SetWidget>b__8_1(float x) { }

	[Address(RVA = "0x19982B8", Offset = "0x19982B8", Length = "0x64")]
	[CompilerGenerated]
	[Token(Token = "0x6001335")]
	private float <SetWidget>b__8_2() { }

	[Address(RVA = "0x199831C", Offset = "0x199831C", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6001336")]
	private void <SetWidget>b__8_3(float x) { }

	[Address(RVA = "0x1998330", Offset = "0x1998330", Length = "0x64")]
	[CompilerGenerated]
	[Token(Token = "0x6001337")]
	private float <SetWidget>b__8_4() { }

	[Address(RVA = "0x1998394", Offset = "0x1998394", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6001338")]
	private void <SetWidget>b__8_5(float x) { }

	[Address(RVA = "0x19983A8", Offset = "0x19983A8", Length = "0x64")]
	[CompilerGenerated]
	[Token(Token = "0x6001339")]
	private float <SetWidget>b__8_6() { }

	[Address(RVA = "0x199840C", Offset = "0x199840C", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x600133A")]
	private void <SetWidget>b__8_7(float x) { }

	[Address(RVA = "0x199815C", Offset = "0x199815C", Length = "0xC8")]
	[Token(Token = "0x6001331")]
	public virtual DebugUIHandlerWidget Next() { }

	[Address(RVA = "0x1998138", Offset = "0x1998138", Length = "0x24")]
	[Token(Token = "0x6001330")]
	public virtual void OnAction() { }

	[Address(RVA = "0x199811C", Offset = "0x199811C", Length = "0x1C")]
	[Token(Token = "0x600132F")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x19980D4", Offset = "0x19980D4", Length = "0x2C")]
	[Token(Token = "0x600132D")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1998100", Offset = "0x1998100", Length = "0x1C")]
	[Token(Token = "0x600132E")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x1997FF0", Offset = "0x1997FF0", Length = "0xE4")]
	[Token(Token = "0x600132C")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x1997E24", Offset = "0x1997E24", Length = "0x100")]
	[Token(Token = "0x600132B")]
	private void SetupSettings(DebugUIHandlerIndirectFloatField field) { }

	[Address(RVA = "0x1997F24", Offset = "0x1997F24", Length = "0xCC")]
	[Token(Token = "0x600132A")]
	private void SetValue(float v, bool x = false, bool y = false, bool z = false, bool w = false) { }

	[Address(RVA = "0x1997AF0", Offset = "0x1997AF0", Length = "0x334")]
	[Token(Token = "0x6001329")]
	internal virtual void SetWidget(Widget widget) { }

}

