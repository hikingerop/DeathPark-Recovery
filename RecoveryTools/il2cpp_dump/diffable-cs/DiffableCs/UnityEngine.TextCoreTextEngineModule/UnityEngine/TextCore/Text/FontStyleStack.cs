namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000064")]
internal struct FontStyleStack
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400041C")]
	public byte bold; //Field offset: 0x0
	[FieldOffset(Offset = "0x1")]
	[Token(Token = "0x400041D")]
	public byte italic; //Field offset: 0x1
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x400041E")]
	public byte underline; //Field offset: 0x2
	[FieldOffset(Offset = "0x3")]
	[Token(Token = "0x400041F")]
	public byte strikethrough; //Field offset: 0x3
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000420")]
	public byte highlight; //Field offset: 0x4
	[FieldOffset(Offset = "0x5")]
	[Token(Token = "0x4000421")]
	public byte superscript; //Field offset: 0x5
	[FieldOffset(Offset = "0x6")]
	[Token(Token = "0x4000422")]
	public byte subscript; //Field offset: 0x6
	[FieldOffset(Offset = "0x7")]
	[Token(Token = "0x4000423")]
	public byte uppercase; //Field offset: 0x7
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000424")]
	public byte lowercase; //Field offset: 0x8
	[FieldOffset(Offset = "0x9")]
	[Token(Token = "0x4000425")]
	public byte smallcaps; //Field offset: 0x9

	[Address(RVA = "0x1B06D64", Offset = "0x1B06D64", Length = "0x104")]
	[Token(Token = "0x60002D0")]
	public byte Add(FontStyles style) { }

	[Address(RVA = "0x1B06D58", Offset = "0x1B06D58", Length = "0xC")]
	[Token(Token = "0x60002CF")]
	public void Clear() { }

	[Address(RVA = "0x1B06E68", Offset = "0x1B06E68", Length = "0x128")]
	[Token(Token = "0x60002D1")]
	public byte Remove(FontStyles style) { }

}

