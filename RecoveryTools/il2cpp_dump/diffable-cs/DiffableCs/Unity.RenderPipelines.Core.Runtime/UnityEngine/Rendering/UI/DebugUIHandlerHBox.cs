namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002AE")]
public class DebugUIHandlerHBox : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C45")]
	private DebugUIHandlerContainer m_Container; //Field offset: 0x60

	[Address(RVA = "0x1992540", Offset = "0x1992540", Length = "0x1C")]
	[Token(Token = "0x6001281")]
	public DebugUIHandlerHBox() { }

	[Address(RVA = "0x1992488", Offset = "0x1992488", Length = "0xB8")]
	[Token(Token = "0x6001280")]
	public virtual DebugUIHandlerWidget Next() { }

	[Address(RVA = "0x19923D0", Offset = "0x19923D0", Length = "0xB8")]
	[Token(Token = "0x600127F")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x1992368", Offset = "0x1992368", Length = "0x68")]
	[Token(Token = "0x600127E")]
	internal virtual void SetWidget(Widget widget) { }

}

