namespace Purchasing.Utilities;

[Token(Token = "0x200000B")]
public static class StoreKitSelector
{
	[Token(Token = "0x400000A")]
	public static bool forceStoreKit1; //Field offset: 0x0
	[Token(Token = "0x400000B")]
	private static bool s_StoreKitSelected; //Field offset: 0x1
	[Token(Token = "0x400000C")]
	private static bool s_UseStoreKit1; //Field offset: 0x2

	[Address(RVA = "0x18D2A6C", Offset = "0x18D2A6C", Length = "0x5C")]
	[Token(Token = "0x600001A")]
	private static StoreKitSelector() { }

	[Address(RVA = "0x18D27E8", Offset = "0x18D27E8", Length = "0x13C")]
	[Token(Token = "0x6000018")]
	private static bool ComputeUseStoreKit1() { }

	[Address(RVA = "0x18D2924", Offset = "0x18D2924", Length = "0x148")]
	[Token(Token = "0x6000019")]
	private static int ExtractFirstInteger(string s) { }

	[Address(RVA = "0x18D2614", Offset = "0x18D2614", Length = "0x1D4")]
	[Token(Token = "0x6000017")]
	public static bool UseStoreKit1() { }

}

