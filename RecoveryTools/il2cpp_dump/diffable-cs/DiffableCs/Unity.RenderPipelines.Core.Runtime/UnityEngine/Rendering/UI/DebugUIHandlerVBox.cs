namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002C3")]
public class DebugUIHandlerVBox : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C92")]
	private DebugUIHandlerContainer m_Container; //Field offset: 0x60

	[Address(RVA = "0x1996B64", Offset = "0x1996B64", Length = "0x1C")]
	[Token(Token = "0x6001304")]
	public DebugUIHandlerVBox() { }

	[Address(RVA = "0x1996AAC", Offset = "0x1996AAC", Length = "0xB8")]
	[Token(Token = "0x6001303")]
	public virtual DebugUIHandlerWidget Next() { }

	[Address(RVA = "0x19969F4", Offset = "0x19969F4", Length = "0xB8")]
	[Token(Token = "0x6001302")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x199698C", Offset = "0x199698C", Length = "0x68")]
	[Token(Token = "0x6001301")]
	internal virtual void SetWidget(Widget widget) { }

}

