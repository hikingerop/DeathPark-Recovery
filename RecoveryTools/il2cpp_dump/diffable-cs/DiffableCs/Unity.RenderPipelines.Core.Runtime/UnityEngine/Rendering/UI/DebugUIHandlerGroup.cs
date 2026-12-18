namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002AD")]
public class DebugUIHandlerGroup : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C41")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C42")]
	public Transform header; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C43")]
	private Container m_Field; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C44")]
	private DebugUIHandlerContainer m_Container; //Field offset: 0x78

	[Address(RVA = "0x199234C", Offset = "0x199234C", Length = "0x1C")]
	[Token(Token = "0x600127D")]
	public DebugUIHandlerGroup() { }

	[Address(RVA = "0x1992294", Offset = "0x1992294", Length = "0xB8")]
	[Token(Token = "0x600127C")]
	public virtual DebugUIHandlerWidget Next() { }

	[Address(RVA = "0x19921DC", Offset = "0x19921DC", Length = "0xB8")]
	[Token(Token = "0x600127B")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x19920E8", Offset = "0x19920E8", Length = "0xF4")]
	[Token(Token = "0x600127A")]
	internal virtual void SetWidget(Widget widget) { }

}

