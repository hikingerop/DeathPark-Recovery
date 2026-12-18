namespace UnityEngine;

[Token(Token = "0x200002A")]
internal class ScrollViewState
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000100")]
	public Rect position; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000101")]
	public Rect visibleRect; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000102")]
	public Rect viewRect; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000103")]
	public Vector2 scrollPosition; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000104")]
	public bool apply; //Field offset: 0x48
	[FieldOffset(Offset = "0x49")]
	[Token(Token = "0x4000105")]
	public bool isDuringTouchScroll; //Field offset: 0x49
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000106")]
	public Vector2 touchScrollStartMousePosition; //Field offset: 0x4C
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000107")]
	public Vector2 touchScrollStartPosition; //Field offset: 0x54
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000108")]
	public Vector2 velocity; //Field offset: 0x5C
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000109")]
	public float previousTimeSinceStartup; //Field offset: 0x64

	[Address(RVA = "0x1A91B7C", Offset = "0x1A91B7C", Length = "0x8")]
	[RequiredByNativeCode]
	[Token(Token = "0x600021D")]
	public ScrollViewState() { }

}

