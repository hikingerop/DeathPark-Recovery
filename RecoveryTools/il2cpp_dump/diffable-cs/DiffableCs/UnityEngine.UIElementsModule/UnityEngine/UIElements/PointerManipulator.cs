namespace UnityEngine.UIElements;

[Token(Token = "0x200029C")]
public abstract class PointerManipulator : MouseManipulator
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A7A")]
	private int m_CurrentPointerId; //Field offset: 0x20

	[Address(RVA = "0x1CC0810", Offset = "0x1CC0810", Length = "0x8")]
	[Token(Token = "0x600123C")]
	protected PointerManipulator() { }

	[Address(RVA = "0x1CC04EC", Offset = "0x1CC04EC", Length = "0x270")]
	[Token(Token = "0x600123A")]
	protected bool CanStartManipulation(IPointerEvent e) { }

	[Address(RVA = "0x1CC075C", Offset = "0x1CC075C", Length = "0xB4")]
	[Token(Token = "0x600123B")]
	protected bool CanStopManipulation(IPointerEvent e) { }

}

