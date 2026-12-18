//Type is in global namespace

[Extension]
[Token(Token = "0x200013C")]
public static class EnumExtention
{

	[Address(RVA = "0xE43594", Offset = "0xE43594", Length = "0x194")]
	[Extension]
	[Token(Token = "0x6000600")]
	public static string GetName(Enum value, bool throwException = true) { }

	[Address(RVA = "0xE43728", Offset = "0xE43728", Length = "0x184")]
	[Extension]
	[Token(Token = "0x6000601")]
	public static string GetPurchaseId(Enum value) { }

	[Address(RVA = "0xE438AC", Offset = "0xE438AC", Length = "0x184")]
	[Extension]
	[Token(Token = "0x6000602")]
	public static ProductType GetPurchaseType(Enum value) { }

}

