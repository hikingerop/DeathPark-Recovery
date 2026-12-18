namespace System.Globalization;

[Token(Token = "0x200050F")]
public static class CharUnicodeInfo
{

	[Token(Token = "0x1700052F")]
	private static ReadOnlySpan<Byte> CategoriesValue
	{
		[Address(RVA = "0x11F89B4", Offset = "0x11F89B4", Length = "0xD0")]
		[Token(Token = "0x600251F")]
		private get { } //Length: 208
	}

	[Token(Token = "0x1700052C")]
	private static ReadOnlySpan<Byte> CategoryLevel1Index
	{
		[Address(RVA = "0x11F8744", Offset = "0x11F8744", Length = "0xD0")]
		[Token(Token = "0x600251C")]
		private get { } //Length: 208
	}

	[Token(Token = "0x1700052D")]
	private static ReadOnlySpan<Byte> CategoryLevel2Index
	{
		[Address(RVA = "0x11F8814", Offset = "0x11F8814", Length = "0xD0")]
		[Token(Token = "0x600251D")]
		private get { } //Length: 208
	}

	[Token(Token = "0x1700052E")]
	private static ReadOnlySpan<Byte> CategoryLevel3Index
	{
		[Address(RVA = "0x11F88E4", Offset = "0x11F88E4", Length = "0xD0")]
		[Token(Token = "0x600251E")]
		private get { } //Length: 208
	}

	[Address(RVA = "0x11F89B4", Offset = "0x11F89B4", Length = "0xD0")]
	[Token(Token = "0x600251F")]
	private static ReadOnlySpan<Byte> get_CategoriesValue() { }

	[Address(RVA = "0x11F8744", Offset = "0x11F8744", Length = "0xD0")]
	[Token(Token = "0x600251C")]
	private static ReadOnlySpan<Byte> get_CategoryLevel1Index() { }

	[Address(RVA = "0x11F8814", Offset = "0x11F8814", Length = "0xD0")]
	[Token(Token = "0x600251D")]
	private static ReadOnlySpan<Byte> get_CategoryLevel2Index() { }

	[Address(RVA = "0x11F88E4", Offset = "0x11F88E4", Length = "0xD0")]
	[Token(Token = "0x600251E")]
	private static ReadOnlySpan<Byte> get_CategoryLevel3Index() { }

	[Address(RVA = "0x11F859C", Offset = "0x11F859C", Length = "0x1C")]
	[Token(Token = "0x6002513")]
	public static UnicodeCategory GetUnicodeCategory(char ch) { }

	[Address(RVA = "0x11F85D0", Offset = "0x11F85D0", Length = "0xA8")]
	[Token(Token = "0x6002514")]
	public static UnicodeCategory GetUnicodeCategory(string s, int index) { }

	[Address(RVA = "0x11F85B8", Offset = "0x11F85B8", Length = "0x18")]
	[Token(Token = "0x6002515")]
	public static UnicodeCategory GetUnicodeCategory(int codePoint) { }

	[Address(RVA = "0x11F844C", Offset = "0x11F844C", Length = "0x98")]
	[Token(Token = "0x6002511")]
	internal static int InternalConvertToUtf32(string s, int index) { }

	[Address(RVA = "0x11F84E4", Offset = "0x11F84E4", Length = "0xB8")]
	[Token(Token = "0x6002512")]
	internal static int InternalConvertToUtf32(string s, int index, out int charLength) { }

	[Address(RVA = "0x11F8694", Offset = "0x11F8694", Length = "0xB0")]
	[Token(Token = "0x6002516")]
	internal static byte InternalGetCategoryValue(int ch, int offset) { }

	[Address(RVA = "0x11F8678", Offset = "0x11F8678", Length = "0x1C")]
	[Token(Token = "0x6002517")]
	internal static UnicodeCategory InternalGetUnicodeCategory(string value, int index) { }

	[Address(RVA = "0x11F8A84", Offset = "0x11F8A84", Length = "0x1C")]
	[Token(Token = "0x6002518")]
	internal static UnicodeCategory InternalGetUnicodeCategory(string str, int index, out int charLength) { }

	[Address(RVA = "0x11F8AA0", Offset = "0x11F8AA0", Length = "0x10")]
	[Token(Token = "0x6002519")]
	internal static bool IsCombiningCategory(UnicodeCategory uc) { }

	[Address(RVA = "0x11F8AB0", Offset = "0x11F8AB0", Length = "0x1C")]
	[Token(Token = "0x600251A")]
	internal static bool IsWhiteSpace(string s, int index) { }

	[Address(RVA = "0x11F8ACC", Offset = "0x11F8ACC", Length = "0x28")]
	[Token(Token = "0x600251B")]
	internal static bool IsWhiteSpace(char c) { }

}

