namespace System;

[Token(Token = "0x2000118")]
public static class Tuple
{

	[Address(RVA = "0x12AF6A8", Offset = "0x12AF6A8", Length = "0xC")]
	[Token(Token = "0x6000A0A")]
	internal static int CombineHashCodes(int h1, int h2) { }

	[Address(RVA = "0x12AF6B4", Offset = "0x12AF6B4", Length = "0x14")]
	[Token(Token = "0x6000A0B")]
	internal static int CombineHashCodes(int h1, int h2, int h3) { }

	[Address(RVA = "0x12AF6C8", Offset = "0x12AF6C8", Length = "0x1C")]
	[Token(Token = "0x6000A0C")]
	internal static int CombineHashCodes(int h1, int h2, int h3, int h4) { }

	[Address(RVA = "0xF5786C", Offset = "0xF5786C", Length = "0x198")]
	[Token(Token = "0x6000A08")]
	public static Tuple<T1, T2> Create(T1 item1, T2 item2) { }

	[Address(RVA = "0xF57A04", Offset = "0xF57A04", Length = "0x224")]
	[Token(Token = "0x6000A09")]
	public static Tuple<T1, T2, T3> Create(T1 item1, T2 item2, T3 item3) { }

}

