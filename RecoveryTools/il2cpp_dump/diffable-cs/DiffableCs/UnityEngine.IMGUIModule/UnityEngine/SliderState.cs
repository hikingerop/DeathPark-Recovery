namespace UnityEngine;

[Token(Token = "0x200002B")]
internal class SliderState
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400010A")]
	public float dragStartPos; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400010B")]
	public float dragStartValue; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400010C")]
	public bool isDragging; //Field offset: 0x18

	[Address(RVA = "0x1A91B84", Offset = "0x1A91B84", Length = "0x8")]
	[RequiredByNativeCode]
	[Token(Token = "0x600021E")]
	public SliderState() { }

}

