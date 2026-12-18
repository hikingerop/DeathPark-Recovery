namespace System.Text;

[Token(Token = "0x200029F")]
internal static class EncodingHelper
{
	[Token(Token = "0x4000B66")]
	private static Encoding utf8EncodingWithoutMarkers; //Field offset: 0x0
	[Token(Token = "0x4000B67")]
	private static readonly object lockobj; //Field offset: 0x8
	[Token(Token = "0x4000B68")]
	private static Assembly i18nAssembly; //Field offset: 0x10
	[Token(Token = "0x4000B69")]
	private static bool i18nDisabled; //Field offset: 0x18

	[Token(Token = "0x1700024A")]
	internal static Encoding UTF8Unmarked
	{
		[Address(RVA = "0x1163248", Offset = "0x1163248", Length = "0x1E8")]
		[Token(Token = "0x60016D9")]
		internal get { } //Length: 488
	}

	[Address(RVA = "0x1163434", Offset = "0x1163434", Length = "0x70")]
	[Token(Token = "0x60016DD")]
	private static EncodingHelper() { }

	[Address(RVA = "0x1163248", Offset = "0x1163248", Length = "0x1E8")]
	[Token(Token = "0x60016D9")]
	internal static Encoding get_UTF8Unmarked() { }

	[Address(RVA = "0x116009C", Offset = "0x116009C", Length = "0x1D8")]
	[Token(Token = "0x60016DB")]
	internal static Encoding GetDefaultEncoding() { }

	[Address(RVA = "0x1163430", Offset = "0x1163430", Length = "0x4")]
	[Token(Token = "0x60016DA")]
	internal static string InternalCodePage(ref int code_page) { }

	[Address(RVA = "0x115E584", Offset = "0x115E584", Length = "0x6C0")]
	[Token(Token = "0x60016DC")]
	internal static object InvokeI18N(string name, Object[] args) { }

}

