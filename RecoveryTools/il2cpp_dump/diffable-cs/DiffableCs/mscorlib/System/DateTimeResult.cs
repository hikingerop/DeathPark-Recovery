namespace System;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x20000C0")]
internal struct DateTimeResult
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002DD")]
	internal int Year; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40002DE")]
	internal int Month; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40002DF")]
	internal int Day; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002E0")]
	internal int Hour; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002E1")]
	internal int Minute; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002E2")]
	internal int Second; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002E3")]
	internal double fraction; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002E4")]
	internal int era; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40002E5")]
	internal ParseFlags flags; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002E6")]
	internal TimeSpan timeZoneOffset; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002E7")]
	internal Calendar calendar; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002E8")]
	internal DateTime parsedDate; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002E9")]
	internal ParseFailureKind failure; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002EA")]
	internal string failureMessageID; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002EB")]
	internal object failureMessageFormatArgument; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002EC")]
	internal string failureArgumentName; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40002ED")]
	internal ReadOnlySpan<Char> originalDateTimeString; //Field offset: 0x60
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40002EE")]
	internal ReadOnlySpan<Char> failedFormatSpecifier; //Field offset: 0x70

	[Address(RVA = "0x128F3E8", Offset = "0x128F3E8", Length = "0x24")]
	[Token(Token = "0x60006FC")]
	internal void Init(ReadOnlySpan<Char> originalDateTimeString) { }

	[Address(RVA = "0x128F510", Offset = "0x128F510", Length = "0x50")]
	[Token(Token = "0x6000700")]
	internal void SetBadDateTimeFailure() { }

	[Address(RVA = "0x128F418", Offset = "0x128F418", Length = "0x94")]
	[Token(Token = "0x60006FE")]
	internal void SetBadFormatSpecifierFailure() { }

	[Address(RVA = "0x128F4AC", Offset = "0x128F4AC", Length = "0x64")]
	[Token(Token = "0x60006FF")]
	internal void SetBadFormatSpecifierFailure(ReadOnlySpan<Char> failedFormatSpecifier) { }

	[Address(RVA = "0x128F40C", Offset = "0x128F40C", Length = "0xC")]
	[Token(Token = "0x60006FD")]
	internal void SetDate(int year, int month, int day) { }

	[Address(RVA = "0x128F560", Offset = "0x128F560", Length = "0xC")]
	[Token(Token = "0x6000701")]
	internal void SetFailure(ParseFailureKind failure, string failureMessageID) { }

	[Address(RVA = "0x128F56C", Offset = "0x128F56C", Length = "0xC")]
	[Token(Token = "0x6000702")]
	internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument) { }

	[Address(RVA = "0x128F578", Offset = "0x128F578", Length = "0x10")]
	[Token(Token = "0x6000703")]
	internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument, string failureArgumentName) { }

}

