namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002C4")]
public class DebugUIHandlerVector2 : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C93")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C94")]
	public UIFoldout valueToggle; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C95")]
	public DebugUIHandlerIndirectFloatField fieldX; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C96")]
	public DebugUIHandlerIndirectFloatField fieldY; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C97")]
	private Vector2Field m_Field; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C98")]
	private DebugUIHandlerContainer m_Container; //Field offset: 0x88

	[Address(RVA = "0x1997168", Offset = "0x1997168", Length = "0x1C")]
	[Token(Token = "0x600130E")]
	public DebugUIHandlerVector2() { }

	[Address(RVA = "0x1997254", Offset = "0x1997254", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6001313")]
	private float <SetupSettings>b__8_0() { }

	[Address(RVA = "0x199726C", Offset = "0x199726C", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6001314")]
	private float <SetupSettings>b__8_1() { }

	[Address(RVA = "0x1997284", Offset = "0x1997284", Length = "0x1C")]
	[CompilerGenerated]
	[Token(Token = "0x6001315")]
	private float <SetupSettings>b__8_2() { }

	[Address(RVA = "0x1997184", Offset = "0x1997184", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x600130F")]
	private float <SetWidget>b__6_0() { }

	[Address(RVA = "0x19971E0", Offset = "0x19971E0", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6001310")]
	private void <SetWidget>b__6_1(float x) { }

	[Address(RVA = "0x19971EC", Offset = "0x19971EC", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x6001311")]
	private float <SetWidget>b__6_2() { }

	[Address(RVA = "0x1997248", Offset = "0x1997248", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6001312")]
	private void <SetWidget>b__6_3(float x) { }

	[Address(RVA = "0x19970A0", Offset = "0x19970A0", Length = "0xC8")]
	[Token(Token = "0x600130D")]
	public virtual DebugUIHandlerWidget Next() { }

	[Address(RVA = "0x199707C", Offset = "0x199707C", Length = "0x24")]
	[Token(Token = "0x600130C")]
	public virtual void OnAction() { }

	[Address(RVA = "0x1997060", Offset = "0x1997060", Length = "0x1C")]
	[Token(Token = "0x600130B")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x1997018", Offset = "0x1997018", Length = "0x2C")]
	[Token(Token = "0x6001309")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1997044", Offset = "0x1997044", Length = "0x1C")]
	[Token(Token = "0x600130A")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x1996F34", Offset = "0x1996F34", Length = "0xE4")]
	[Token(Token = "0x6001308")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x1996D8C", Offset = "0x1996D8C", Length = "0x100")]
	[Token(Token = "0x6001307")]
	private void SetupSettings(DebugUIHandlerIndirectFloatField field) { }

	[Address(RVA = "0x1996E8C", Offset = "0x1996E8C", Length = "0xA8")]
	[Token(Token = "0x6001306")]
	private void SetValue(float v, bool x = false, bool y = false) { }

	[Address(RVA = "0x1996B80", Offset = "0x1996B80", Length = "0x20C")]
	[Token(Token = "0x6001305")]
	internal virtual void SetWidget(Widget widget) { }

}

