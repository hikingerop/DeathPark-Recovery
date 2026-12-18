namespace System;

[DefaultMember("Item")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x20000BB")]
internal struct DTSubString
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002B3")]
	internal ReadOnlySpan<Char> s; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002B4")]
	internal int index; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002B5")]
	internal int length; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002B6")]
	internal DTSubStringType type; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40002B7")]
	internal int value; //Field offset: 0x1C

	[Token(Token = "0x17000082")]
	internal char Item
	{
		[Address(RVA = "0x128F37C", Offset = "0x128F37C", Length = "0x28")]
		[Token(Token = "0x60006F8")]
		internal get { } //Length: 40
	}

	[Address(RVA = "0x128F37C", Offset = "0x128F37C", Length = "0x28")]
	[Token(Token = "0x60006F8")]
	internal char get_Item(int relativeIndex) { }

}

