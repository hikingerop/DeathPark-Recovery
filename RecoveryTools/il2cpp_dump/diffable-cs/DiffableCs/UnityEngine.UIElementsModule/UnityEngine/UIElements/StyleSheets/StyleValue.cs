namespace UnityEngine.UIElements.StyleSheets;

[DebuggerDisplay("id = {id}, keyword = {keyword}, number = {number}, boolean = {boolean}, color = {color}, object = {resource}")]
[Token(Token = "0x20005D2")]
internal struct StyleValue
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001572")]
	public StylePropertyId id; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4001573")]
	public StyleKeyword keyword; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001574")]
	public float number; //Field offset: 0x8
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001575")]
	public Length length; //Field offset: 0x8
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001576")]
	public Color color; //Field offset: 0x8
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001577")]
	public GCHandle resource; //Field offset: 0x8
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001578")]
	public BackgroundPosition position; //Field offset: 0x8
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001579")]
	public BackgroundRepeat repeat; //Field offset: 0x8

}

