namespace System.Globalization;

[Token(Token = "0x2000538")]
internal class EraInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40015C3")]
	internal int era; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40015C4")]
	internal long ticks; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40015C5")]
	internal int yearOffset; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40015C6")]
	internal int minEraYear; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40015C7")]
	internal int maxEraYear; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[OptionalField(VersionAdded = 4)]
	[Token(Token = "0x40015C8")]
	internal string eraName; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[OptionalField(VersionAdded = 4)]
	[Token(Token = "0x40015C9")]
	internal string abbrevEraName; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[OptionalField(VersionAdded = 4)]
	[Token(Token = "0x40015CA")]
	internal string englishEraName; //Field offset: 0x40

	[Address(RVA = "0x120F79C", Offset = "0x120F79C", Length = "0xE4")]
	[Token(Token = "0x6002669")]
	internal EraInfo(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear) { }

	[Address(RVA = "0x120F880", Offset = "0x120F880", Length = "0xF4")]
	[Token(Token = "0x600266A")]
	internal EraInfo(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear, string eraName, string abbrevEraName, string englishEraName) { }

}

