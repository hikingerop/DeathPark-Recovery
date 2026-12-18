namespace System;

[Token(Token = "0x20000BD")]
internal struct DateTimeRawInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002BB")]
	private Int32* num; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40002BC")]
	internal int numCount; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002BD")]
	internal int month; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002BE")]
	internal int year; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002BF")]
	internal int dayOfWeek; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002C0")]
	internal int era; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40002C1")]
	internal TM timeMark; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002C2")]
	internal double fraction; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002C3")]
	internal bool hasSameDateAndTimeSeparators; //Field offset: 0x28

	[Address(RVA = "0x128F3C4", Offset = "0x128F3C4", Length = "0x18")]
	[Token(Token = "0x60006FA")]
	internal void AddNumber(int value) { }

	[Address(RVA = "0x128F3DC", Offset = "0x128F3DC", Length = "0xC")]
	[Token(Token = "0x60006FB")]
	internal int GetNumber(int index) { }

	[Address(RVA = "0x128F3A4", Offset = "0x128F3A4", Length = "0x20")]
	[Token(Token = "0x60006F9")]
	internal void Init(Int32* numberBuffer) { }

}

