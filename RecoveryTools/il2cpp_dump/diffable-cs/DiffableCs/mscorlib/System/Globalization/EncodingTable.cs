namespace System.Globalization;

[Token(Token = "0x2000549")]
internal static class EncodingTable
{
	[Token(Token = "0x4001652")]
	internal static InternalEncodingDataItem[] encodingDataPtr; //Field offset: 0x0
	[Token(Token = "0x4001653")]
	internal static InternalCodePageDataItem[] codePageDataPtr; //Field offset: 0x8
	[Token(Token = "0x4001654")]
	private static int lastEncodingItem; //Field offset: 0x10
	[Token(Token = "0x4001655")]
	private static Dictionary<String, Int32> hashByName; //Field offset: 0x18
	[Token(Token = "0x4001656")]
	private static Dictionary<Int32, CodePageDataItem> hashByCodePage; //Field offset: 0x20

	[Address(RVA = "0x12356D0", Offset = "0x12356D0", Length = "0x54BC")]
	[Token(Token = "0x6002794")]
	private static EncodingTable() { }

	[Address(RVA = "0x12356AC", Offset = "0x12356AC", Length = "0x8")]
	[Token(Token = "0x6002792")]
	private static InternalEncodingDataItem ENC(string name, ushort cp) { }

	[Address(RVA = "0x123B074", Offset = "0x123B074", Length = "0x2B4")]
	[Token(Token = "0x6002797")]
	internal static CodePageDataItem GetCodePageDataItem(int codepage) { }

	[Address(RVA = "0x123ADE8", Offset = "0x123ADE8", Length = "0x28C")]
	[Token(Token = "0x6002796")]
	internal static int GetCodePageFromName(string name) { }

	[Address(RVA = "0x1235648", Offset = "0x1235648", Length = "0x64")]
	[Token(Token = "0x6002791")]
	private static int GetNumEncodingItems() { }

	[Address(RVA = "0x123AB8C", Offset = "0x123AB8C", Length = "0x23C")]
	[Token(Token = "0x6002795")]
	private static int internalGetCodePageFromName(string name) { }

	[Address(RVA = "0x12356B4", Offset = "0x12356B4", Length = "0x1C")]
	[Token(Token = "0x6002793")]
	private static InternalCodePageDataItem MapCodePageDataItem(ushort cp, ushort fcp, string names, uint flags) { }

}

