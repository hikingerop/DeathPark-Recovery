namespace System;

[Token(Token = "0x2000169")]
internal sealed class SharedStatics
{
	[Token(Token = "0x4000546")]
	private static readonly SharedStatics _sharedStatics; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000547")]
	private StringMaker _maker; //Field offset: 0x10

	[Address(RVA = "0x12D8B04", Offset = "0x12D8B04", Length = "0x50")]
	[Token(Token = "0x6000E5B")]
	private static SharedStatics() { }

	[Address(RVA = "0x12D8824", Offset = "0x12D8824", Length = "0x4")]
	[Token(Token = "0x6000E58")]
	private SharedStatics() { }

	[Address(RVA = "0x12D882C", Offset = "0x12D882C", Length = "0x1AC")]
	[Token(Token = "0x6000E59")]
	public static StringMaker GetSharedStringMaker() { }

	[Address(RVA = "0x12D89D8", Offset = "0x12D89D8", Length = "0x12C")]
	[Token(Token = "0x6000E5A")]
	public static void ReleaseSharedStringMaker(ref StringMaker maker) { }

}

