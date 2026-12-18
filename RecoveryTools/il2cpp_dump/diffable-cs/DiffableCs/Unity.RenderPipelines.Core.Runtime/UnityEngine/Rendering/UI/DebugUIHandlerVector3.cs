namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002C5")]
public class DebugUIHandlerVector3 : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C99")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C9A")]
	public UIFoldout valueToggle; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C9B")]
	public DebugUIHandlerIndirectFloatField fieldX; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C9C")]
	public DebugUIHandlerIndirectFloatField fieldY; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C9D")]
	public DebugUIHandlerIndirectFloatField fieldZ; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C9E")]
	private Vector3Field m_Field; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000C9F")]
	private DebugUIHandlerContainer m_Container; //Field offset: 0x90

	[Address(RVA = "0x199792C", Offset = "0x199792C", Length = "0x1C")]
	[Token(Token = "0x600131F")]
	public DebugUIHandlerVector3() { }

	[Address(RVA = "0x1997AA4", Offset = "0x1997AA4", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6001326")]
	private float <SetupSettings>b__9_0() { }

	[Address(RVA = "0x1997ABC", Offset = "0x1997ABC", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6001327")]
	private float <SetupSettings>b__9_1() { }

	[Address(RVA = "0x1997AD4", Offset = "0x1997AD4", Length = "0x1C")]
	[CompilerGenerated]
	[Token(Token = "0x6001328")]
	private float <SetupSettings>b__9_2() { }

	[Address(RVA = "0x1997948", Offset = "0x1997948", Length = "0x64")]
	[CompilerGenerated]
	[Token(Token = "0x6001320")]
	private float <SetWidget>b__7_0() { }

	[Address(RVA = "0x19979AC", Offset = "0x19979AC", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x6001321")]
	private void <SetWidget>b__7_1(float v) { }

	[Address(RVA = "0x19979BC", Offset = "0x19979BC", Length = "0x64")]
	[CompilerGenerated]
	[Token(Token = "0x6001322")]
	private float <SetWidget>b__7_2() { }

	[Address(RVA = "0x1997A20", Offset = "0x1997A20", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x6001323")]
	private void <SetWidget>b__7_3(float v) { }

	[Address(RVA = "0x1997A30", Offset = "0x1997A30", Length = "0x64")]
	[CompilerGenerated]
	[Token(Token = "0x6001324")]
	private float <SetWidget>b__7_4() { }

	[Address(RVA = "0x1997A94", Offset = "0x1997A94", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x6001325")]
	private void <SetWidget>b__7_5(float v) { }

	[Address(RVA = "0x1997864", Offset = "0x1997864", Length = "0xC8")]
	[Token(Token = "0x600131E")]
	public virtual DebugUIHandlerWidget Next() { }

	[Address(RVA = "0x1997840", Offset = "0x1997840", Length = "0x24")]
	[Token(Token = "0x600131D")]
	public virtual void OnAction() { }

	[Address(RVA = "0x1997824", Offset = "0x1997824", Length = "0x1C")]
	[Token(Token = "0x600131C")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x19977DC", Offset = "0x19977DC", Length = "0x2C")]
	[Token(Token = "0x600131A")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1997808", Offset = "0x1997808", Length = "0x1C")]
	[Token(Token = "0x600131B")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x19976F8", Offset = "0x19976F8", Length = "0xE4")]
	[Token(Token = "0x6001319")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x1997540", Offset = "0x1997540", Length = "0x100")]
	[Token(Token = "0x6001318")]
	private void SetupSettings(DebugUIHandlerIndirectFloatField field) { }

	[Address(RVA = "0x1997640", Offset = "0x1997640", Length = "0xB8")]
	[Token(Token = "0x6001317")]
	private void SetValue(float v, bool x = false, bool y = false, bool z = false) { }

	[Address(RVA = "0x19972A0", Offset = "0x19972A0", Length = "0x2A0")]
	[Token(Token = "0x6001316")]
	internal virtual void SetWidget(Widget widget) { }

}

