namespace UnityEngine.Rendering;

[Token(Token = "0x20001AA")]
public static class BitArrayUtilities
{

	[Address(RVA = "0x1944564", Offset = "0x1944564", Length = "0x14")]
	[Token(Token = "0x6000C73")]
	public static bool Get128(uint index, ulong data1, ulong data2) { }

	[Address(RVA = "0x194270C", Offset = "0x194270C", Length = "0x10")]
	[Token(Token = "0x6000C70")]
	public static bool Get16(uint index, ushort data) { }

	[Address(RVA = "0x1943F60", Offset = "0x1943F60", Length = "0x3C")]
	[Token(Token = "0x6000C74")]
	public static bool Get256(uint index, ulong data1, ulong data2, ulong data3, ulong data4) { }

	[Address(RVA = "0x1942CA4", Offset = "0x1942CA4", Length = "0xC")]
	[Token(Token = "0x6000C71")]
	public static bool Get32(uint index, uint data) { }

	[Address(RVA = "0x19431D0", Offset = "0x19431D0", Length = "0xC")]
	[Token(Token = "0x6000C72")]
	public static bool Get64(uint index, ulong data) { }

	[Address(RVA = "0x19421D4", Offset = "0x19421D4", Length = "0x10")]
	[Token(Token = "0x6000C6F")]
	public static bool Get8(uint index, byte data) { }

	[Address(RVA = "0x1944578", Offset = "0x1944578", Length = "0x3C")]
	[Token(Token = "0x6000C79")]
	public static void Set128(uint index, ref ulong data1, ref ulong data2, bool value) { }

	[Address(RVA = "0x1942740", Offset = "0x1942740", Length = "0x24")]
	[Token(Token = "0x6000C76")]
	public static void Set16(uint index, ref ushort data, bool value) { }

	[Address(RVA = "0x1943FBC", Offset = "0x1943FBC", Length = "0xA8")]
	[Token(Token = "0x6000C7A")]
	public static void Set256(uint index, ref ulong data1, ref ulong data2, ref ulong data3, ref ulong data4, bool value) { }

	[Address(RVA = "0x1942CD4", Offset = "0x1942CD4", Length = "0x24")]
	[Token(Token = "0x6000C77")]
	public static void Set32(uint index, ref uint data, bool value) { }

	[Address(RVA = "0x1943200", Offset = "0x1943200", Length = "0x24")]
	[Token(Token = "0x6000C78")]
	public static void Set64(uint index, ref ulong data, bool value) { }

	[Address(RVA = "0x1942208", Offset = "0x1942208", Length = "0x24")]
	[Token(Token = "0x6000C75")]
	public static void Set8(uint index, ref byte data, bool value) { }

}

