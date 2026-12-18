//Type is in global namespace

[Token(Token = "0x2000212")]
public class MultiImageButton : Button
{
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x40008A4")]
	private Graphic[] m_graphics; //Field offset: 0x108

	[Token(Token = "0x170001C0")]
	protected Graphic[] Graphics
	{
		[Address(RVA = "0xE80DDC", Offset = "0xE80DDC", Length = "0x78")]
		[Token(Token = "0x6000B38")]
		 get { } //Length: 120
	}

	[Address(RVA = "0xE8111C", Offset = "0xE8111C", Length = "0x8")]
	[Token(Token = "0x6000B3B")]
	public MultiImageButton() { }

	[Address(RVA = "0xE80FCC", Offset = "0xE80FCC", Length = "0x150")]
	[Token(Token = "0x6000B3A")]
	private void ColorTween(Color targetColor, bool instant) { }

	[Address(RVA = "0xE80E54", Offset = "0xE80E54", Length = "0x178")]
	[Token(Token = "0x6000B39")]
	protected virtual void DoStateTransition(SelectionState state, bool instant) { }

	[Address(RVA = "0xE80DDC", Offset = "0xE80DDC", Length = "0x78")]
	[Token(Token = "0x6000B38")]
	protected Graphic[] get_Graphics() { }

}

