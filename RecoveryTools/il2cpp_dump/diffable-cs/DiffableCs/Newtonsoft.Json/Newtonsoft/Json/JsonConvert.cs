namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000017")]
public static class JsonConvert
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000032")]
	private static Func<JsonSerializerSettings> <DefaultSettings>k__BackingField; //Field offset: 0x0
	[Token(Token = "0x4000033")]
	public static readonly string True; //Field offset: 0x8
	[Token(Token = "0x4000034")]
	public static readonly string False; //Field offset: 0x10
	[Token(Token = "0x4000035")]
	public static readonly string Null; //Field offset: 0x18
	[Token(Token = "0x4000036")]
	public static readonly string Undefined; //Field offset: 0x20
	[Token(Token = "0x4000037")]
	public static readonly string PositiveInfinity; //Field offset: 0x28
	[Token(Token = "0x4000038")]
	public static readonly string NegativeInfinity; //Field offset: 0x30
	[Token(Token = "0x4000039")]
	public static readonly string NaN; //Field offset: 0x38

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x17000008")]
	public static Func<JsonSerializerSettings> DefaultSettings
	{
		[Address(RVA = "0x131BDCC", Offset = "0x131BDCC", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x600001B")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x131C5E4", Offset = "0x131C5E4", Length = "0x114")]
	[Token(Token = "0x6000027")]
	private static JsonConvert() { }

	[Address(RVA = "0x131C068", Offset = "0x131C068", Length = "0xC4")]
	[Token(Token = "0x6000021")]
	private static string EnsureDecimalPlace(double value, string text) { }

	[Address(RVA = "0x131C330", Offset = "0x131C330", Length = "0x74")]
	[Token(Token = "0x6000022")]
	private static string EnsureDecimalPlace(string text) { }

	[Address(RVA = "0x131C12C", Offset = "0x131C12C", Length = "0x118")]
	[Token(Token = "0x600001F")]
	private static string EnsureFloatFormat(double value, string text, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable) { }

	[Address(RVA = "0x131BDCC", Offset = "0x131BDCC", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x600001B")]
	public static Func<JsonSerializerSettings> get_DefaultSettings() { }

	[Address(RVA = "0x131BE24", Offset = "0x131BE24", Length = "0x7C")]
	[Token(Token = "0x600001C")]
	public static string ToString(bool value) { }

	[Address(RVA = "0x131BEA0", Offset = "0x131BEA0", Length = "0x80")]
	[Token(Token = "0x600001D")]
	public static string ToString(char value) { }

	[Address(RVA = "0x131BF78", Offset = "0x131BF78", Length = "0xF0")]
	[Token(Token = "0x600001E")]
	internal static string ToString(float value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable) { }

	[Address(RVA = "0x131C244", Offset = "0x131C244", Length = "0xEC")]
	[Token(Token = "0x6000020")]
	internal static string ToString(double value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable) { }

	[Address(RVA = "0x131C3A4", Offset = "0x131C3A4", Length = "0xF4")]
	[Token(Token = "0x6000023")]
	public static string ToString(decimal value) { }

	[Address(RVA = "0x131BF20", Offset = "0x131BF20", Length = "0x58")]
	[Token(Token = "0x6000024")]
	public static string ToString(string value) { }

	[Address(RVA = "0x131C498", Offset = "0x131C498", Length = "0x68")]
	[Token(Token = "0x6000025")]
	public static string ToString(string value, char delimiter) { }

	[Address(RVA = "0x131C500", Offset = "0x131C500", Length = "0xE4")]
	[Token(Token = "0x6000026")]
	public static string ToString(string value, char delimiter, StringEscapeHandling stringEscapeHandling) { }

}

