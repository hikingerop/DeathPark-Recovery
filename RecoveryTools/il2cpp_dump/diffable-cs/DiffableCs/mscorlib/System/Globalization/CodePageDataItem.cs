namespace System.Globalization;

[Token(Token = "0x2000548")]
internal class CodePageDataItem
{
	[Token(Token = "0x4001651")]
	private static readonly Char[] sep; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400164D")]
	internal int m_dataIndex; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400164E")]
	internal int m_uiFamilyCodePage; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400164F")]
	internal string m_webName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001650")]
	internal uint m_flags; //Field offset: 0x20

	[Token(Token = "0x170005D4")]
	public string WebName
	{
		[Address(RVA = "0x1235508", Offset = "0x1235508", Length = "0xBC")]
		[Token(Token = "0x600278F")]
		 get { } //Length: 188
	}

	[Address(RVA = "0x12355C4", Offset = "0x12355C4", Length = "0x84")]
	[Token(Token = "0x6002790")]
	private static CodePageDataItem() { }

	[Address(RVA = "0x12353B0", Offset = "0x12353B0", Length = "0xA4")]
	[Token(Token = "0x600278D")]
	internal CodePageDataItem(int dataIndex) { }

	[Address(RVA = "0x1235454", Offset = "0x1235454", Length = "0xB4")]
	[Token(Token = "0x600278E")]
	internal static string CreateString(string pStrings, uint index) { }

	[Address(RVA = "0x1235508", Offset = "0x1235508", Length = "0xBC")]
	[Token(Token = "0x600278F")]
	public string get_WebName() { }

}

