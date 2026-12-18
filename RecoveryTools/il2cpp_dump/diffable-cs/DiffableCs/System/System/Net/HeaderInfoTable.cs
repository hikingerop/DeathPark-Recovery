namespace System.Net;

[DefaultMember("Item")]
[Token(Token = "0x200020E")]
internal class HeaderInfoTable
{
	[Token(Token = "0x4000835")]
	private static Hashtable HeaderHashTable; //Field offset: 0x0
	[Token(Token = "0x4000836")]
	private static HeaderInfo UnknownHeaderInfo; //Field offset: 0x8
	[Token(Token = "0x4000837")]
	private static HeaderParser SingleParser; //Field offset: 0x10
	[Token(Token = "0x4000838")]
	private static HeaderParser MultiParser; //Field offset: 0x18

	[Token(Token = "0x170002DE")]
	internal HeaderInfo Item
	{
		[Address(RVA = "0x1766348", Offset = "0x1766348", Length = "0xDC")]
		[Token(Token = "0x6000D9F")]
		internal get { } //Length: 220
	}

	[Address(RVA = "0x1764B44", Offset = "0x1764B44", Length = "0x1804")]
	[Token(Token = "0x6000D9E")]
	private static HeaderInfoTable() { }

	[Address(RVA = "0x1766424", Offset = "0x1766424", Length = "0x8")]
	[Token(Token = "0x6000DA0")]
	public HeaderInfoTable() { }

	[Address(RVA = "0x1766348", Offset = "0x1766348", Length = "0xDC")]
	[Token(Token = "0x6000D9F")]
	internal HeaderInfo get_Item(string name) { }

	[Address(RVA = "0x1764940", Offset = "0x1764940", Length = "0x204")]
	[Token(Token = "0x6000D9D")]
	private static String[] ParseMultiValue(string value) { }

	[Address(RVA = "0x17648DC", Offset = "0x17648DC", Length = "0x64")]
	[Token(Token = "0x6000D9C")]
	private static String[] ParseSingleValue(string value) { }

}

