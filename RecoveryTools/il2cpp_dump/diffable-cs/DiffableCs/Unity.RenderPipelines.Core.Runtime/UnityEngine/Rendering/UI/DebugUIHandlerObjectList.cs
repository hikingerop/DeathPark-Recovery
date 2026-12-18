namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002B4")]
public class DebugUIHandlerObjectList : DebugUIHandlerField<ObjectListField>
{
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C5E")]
	private int m_Index; //Field offset: 0x88

	[Address(RVA = "0x19932AC", Offset = "0x19932AC", Length = "0x48")]
	[Token(Token = "0x60012A6")]
	public DebugUIHandlerObjectList() { }

	[Address(RVA = "0x1993108", Offset = "0x1993108", Length = "0x1C")]
	[Token(Token = "0x60012A4")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x19930EC", Offset = "0x19930EC", Length = "0x1C")]
	[Token(Token = "0x60012A3")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x199308C", Offset = "0x199308C", Length = "0x60")]
	[Token(Token = "0x60012A2")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x1993124", Offset = "0x1993124", Length = "0x188")]
	[Token(Token = "0x60012A5")]
	public virtual void UpdateValueLabel() { }

}

