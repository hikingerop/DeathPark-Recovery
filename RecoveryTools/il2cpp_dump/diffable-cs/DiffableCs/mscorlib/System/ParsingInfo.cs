namespace System;

[Token(Token = "0x20000C1")]
internal struct ParsingInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002EF")]
	internal Calendar calendar; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40002F0")]
	internal int dayOfWeek; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002F1")]
	internal TM timeMark; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002F2")]
	internal bool fUseHour12; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x40002F3")]
	internal bool fUseTwoDigitYear; //Field offset: 0x11
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x40002F4")]
	internal bool fAllowInnerWhite; //Field offset: 0x12
	[FieldOffset(Offset = "0x13")]
	[Token(Token = "0x40002F5")]
	internal bool fAllowTrailingWhite; //Field offset: 0x13
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002F6")]
	internal bool fCustomNumberParser; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002F7")]
	internal MatchNumberDelegate parseNumberDelegate; //Field offset: 0x18

	[Address(RVA = "0x128F588", Offset = "0x128F588", Length = "0xC")]
	[Token(Token = "0x6000704")]
	internal void Init() { }

}

