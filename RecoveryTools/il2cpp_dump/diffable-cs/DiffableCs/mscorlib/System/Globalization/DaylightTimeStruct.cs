namespace System.Globalization;

[IsReadOnly]
[Token(Token = "0x200051D")]
internal struct DaylightTimeStruct
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001501")]
	public readonly DateTime Start; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001502")]
	public readonly DateTime End; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001503")]
	public readonly TimeSpan Delta; //Field offset: 0x10

	[Address(RVA = "0x12041B8", Offset = "0x12041B8", Length = "0xC")]
	[Token(Token = "0x60025D7")]
	public DaylightTimeStruct(DateTime start, DateTime end, TimeSpan delta) { }

}

