namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000068")]
internal class EnumInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001FA")]
	public readonly bool IsFlags; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001FB")]
	public readonly UInt64[] Values; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001FC")]
	public readonly String[] Names; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001FD")]
	public readonly String[] ResolvedNames; //Field offset: 0x28

	[Address(RVA = "0x133ED00", Offset = "0x133ED00", Length = "0x44")]
	[Token(Token = "0x60002CE")]
	public EnumInfo(bool isFlags, UInt64[] values, String[] names, String[] resolvedNames) { }

}

