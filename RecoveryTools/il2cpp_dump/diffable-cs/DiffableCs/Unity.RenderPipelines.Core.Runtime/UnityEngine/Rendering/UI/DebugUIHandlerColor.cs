namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002A4")]
public class DebugUIHandlerColor : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C23")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C24")]
	public UIFoldout valueToggle; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C25")]
	public Image colorImage; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C26")]
	public DebugUIHandlerIndirectFloatField fieldR; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C27")]
	public DebugUIHandlerIndirectFloatField fieldG; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C28")]
	public DebugUIHandlerIndirectFloatField fieldB; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000C29")]
	public DebugUIHandlerIndirectFloatField fieldA; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000C2A")]
	private ColorField m_Field; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000C2B")]
	private DebugUIHandlerContainer m_Container; //Field offset: 0xA0

	[Address(RVA = "0x1990788", Offset = "0x1990788", Length = "0x1C")]
	[Token(Token = "0x6001241")]
	public DebugUIHandlerColor() { }

	[Address(RVA = "0x1990984", Offset = "0x1990984", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x600124A")]
	private float <SetupSettings>b__11_0() { }

	[Address(RVA = "0x199099C", Offset = "0x199099C", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x600124B")]
	private float <SetupSettings>b__11_1() { }

	[Address(RVA = "0x19909B4", Offset = "0x19909B4", Length = "0x1C")]
	[CompilerGenerated]
	[Token(Token = "0x600124C")]
	private float <SetupSettings>b__11_2() { }

	[Address(RVA = "0x19907A4", Offset = "0x19907A4", Length = "0x64")]
	[CompilerGenerated]
	[Token(Token = "0x6001242")]
	private float <SetWidget>b__9_0() { }

	[Address(RVA = "0x1990808", Offset = "0x1990808", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6001243")]
	private void <SetWidget>b__9_1(float x) { }

	[Address(RVA = "0x199081C", Offset = "0x199081C", Length = "0x64")]
	[CompilerGenerated]
	[Token(Token = "0x6001244")]
	private float <SetWidget>b__9_2() { }

	[Address(RVA = "0x1990880", Offset = "0x1990880", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6001245")]
	private void <SetWidget>b__9_3(float x) { }

	[Address(RVA = "0x1990894", Offset = "0x1990894", Length = "0x64")]
	[CompilerGenerated]
	[Token(Token = "0x6001246")]
	private float <SetWidget>b__9_4() { }

	[Address(RVA = "0x19908F8", Offset = "0x19908F8", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6001247")]
	private void <SetWidget>b__9_5(float x) { }

	[Address(RVA = "0x199090C", Offset = "0x199090C", Length = "0x64")]
	[CompilerGenerated]
	[Token(Token = "0x6001248")]
	private float <SetWidget>b__9_6() { }

	[Address(RVA = "0x1990970", Offset = "0x1990970", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6001249")]
	private void <SetWidget>b__9_7(float x) { }

	[Address(RVA = "0x19906C0", Offset = "0x19906C0", Length = "0xC8")]
	[Token(Token = "0x6001240")]
	public virtual DebugUIHandlerWidget Next() { }

	[Address(RVA = "0x199069C", Offset = "0x199069C", Length = "0x24")]
	[Token(Token = "0x600123E")]
	public virtual void OnAction() { }

	[Address(RVA = "0x1990680", Offset = "0x1990680", Length = "0x1C")]
	[Token(Token = "0x600123D")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x1990638", Offset = "0x1990638", Length = "0x2C")]
	[Token(Token = "0x600123B")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1990664", Offset = "0x1990664", Length = "0x1C")]
	[Token(Token = "0x600123C")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x1990554", Offset = "0x1990554", Length = "0xE4")]
	[Token(Token = "0x600123A")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x19902BC", Offset = "0x19902BC", Length = "0x100")]
	[Token(Token = "0x6001239")]
	private void SetupSettings(DebugUIHandlerIndirectFloatField field) { }

	[Address(RVA = "0x199047C", Offset = "0x199047C", Length = "0xD4")]
	[Token(Token = "0x6001238")]
	private void SetValue(float x, bool r = false, bool g = false, bool b = false, bool a = false) { }

	[Address(RVA = "0x198FF3C", Offset = "0x198FF3C", Length = "0x380")]
	[Token(Token = "0x6001237")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x19903BC", Offset = "0x19903BC", Length = "0xC0")]
	[Token(Token = "0x600123F")]
	internal void UpdateColor() { }

}

