namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000022")]
internal struct JsonPosition
{
	[Token(Token = "0x4000047")]
	private static readonly Char[] SpecialCharacters; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000048")]
	internal JsonContainerType Type; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000049")]
	internal int Position; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Nullable(2)]
	[Token(Token = "0x400004A")]
	internal string PropertyName; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400004B")]
	internal bool HasIndex; //Field offset: 0x10

	[Address(RVA = "0x131D424", Offset = "0x131D424", Length = "0x94")]
	[Token(Token = "0x6000041")]
	private static JsonPosition() { }

	[Address(RVA = "0x131C938", Offset = "0x131C938", Length = "0x7C")]
	[Token(Token = "0x600003B")]
	public JsonPosition(JsonContainerType type) { }

	[Address(RVA = "0x131CC68", Offset = "0x131CC68", Length = "0x49C")]
	[Token(Token = "0x600003F")]
	internal static string BuildPath(List<JsonPosition> positions, Nullable<JsonPosition> currentPosition) { }

	[Address(RVA = "0x131C9C4", Offset = "0x131C9C4", Length = "0x94")]
	[Token(Token = "0x600003C")]
	internal int CalculateLength() { }

	[Address(RVA = "0x131D104", Offset = "0x131D104", Length = "0x320")]
	[Token(Token = "0x6000040")]
	internal static string FormatMessage(IJsonLineInfo lineInfo, string path, string message) { }

	[Address(RVA = "0x131C9B4", Offset = "0x131C9B4", Length = "0x10")]
	[Token(Token = "0x600003E")]
	internal static bool TypeHasIndex(JsonContainerType type) { }

	[Address(RVA = "0x131CA58", Offset = "0x131CA58", Length = "0x210")]
	[NullableContext(2)]
	[Token(Token = "0x600003D")]
	internal void WriteTo(StringBuilder sb, ref StringWriter writer, ref Char[] buffer) { }

}

