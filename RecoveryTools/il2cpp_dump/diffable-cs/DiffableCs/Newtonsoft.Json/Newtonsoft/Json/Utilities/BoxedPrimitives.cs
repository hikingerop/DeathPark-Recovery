namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000040")]
internal static class BoxedPrimitives
{
	[Token(Token = "0x400014B")]
	internal static readonly object BooleanTrue; //Field offset: 0x0
	[Token(Token = "0x400014C")]
	internal static readonly object BooleanFalse; //Field offset: 0x8
	[Token(Token = "0x400014D")]
	internal static readonly object Int32_M1; //Field offset: 0x10
	[Token(Token = "0x400014E")]
	internal static readonly object Int32_0; //Field offset: 0x18
	[Token(Token = "0x400014F")]
	internal static readonly object Int32_1; //Field offset: 0x20
	[Token(Token = "0x4000150")]
	internal static readonly object Int32_2; //Field offset: 0x28
	[Token(Token = "0x4000151")]
	internal static readonly object Int32_3; //Field offset: 0x30
	[Token(Token = "0x4000152")]
	internal static readonly object Int32_4; //Field offset: 0x38
	[Token(Token = "0x4000153")]
	internal static readonly object Int32_5; //Field offset: 0x40
	[Token(Token = "0x4000154")]
	internal static readonly object Int32_6; //Field offset: 0x48
	[Token(Token = "0x4000155")]
	internal static readonly object Int32_7; //Field offset: 0x50
	[Token(Token = "0x4000156")]
	internal static readonly object Int32_8; //Field offset: 0x58
	[Token(Token = "0x4000157")]
	internal static readonly object Int64_M1; //Field offset: 0x60
	[Token(Token = "0x4000158")]
	internal static readonly object Int64_0; //Field offset: 0x68
	[Token(Token = "0x4000159")]
	internal static readonly object Int64_1; //Field offset: 0x70
	[Token(Token = "0x400015A")]
	internal static readonly object Int64_2; //Field offset: 0x78
	[Token(Token = "0x400015B")]
	internal static readonly object Int64_3; //Field offset: 0x80
	[Token(Token = "0x400015C")]
	internal static readonly object Int64_4; //Field offset: 0x88
	[Token(Token = "0x400015D")]
	internal static readonly object Int64_5; //Field offset: 0x90
	[Token(Token = "0x400015E")]
	internal static readonly object Int64_6; //Field offset: 0x98
	[Token(Token = "0x400015F")]
	internal static readonly object Int64_7; //Field offset: 0xA0
	[Token(Token = "0x4000160")]
	internal static readonly object Int64_8; //Field offset: 0xA8
	[Token(Token = "0x4000161")]
	private static readonly object DecimalZero; //Field offset: 0xB0
	[Token(Token = "0x4000162")]
	internal static readonly object DoubleNaN; //Field offset: 0xB8
	[Token(Token = "0x4000163")]
	internal static readonly object DoublePositiveInfinity; //Field offset: 0xC0
	[Token(Token = "0x4000164")]
	internal static readonly object DoubleNegativeInfinity; //Field offset: 0xC8
	[Token(Token = "0x4000165")]
	internal static readonly object DoubleZero; //Field offset: 0xD0

	[Address(RVA = "0x1334154", Offset = "0x1334154", Length = "0x44C")]
	[Token(Token = "0x60001E4")]
	private static BoxedPrimitives() { }

	[Address(RVA = "0x1333B04", Offset = "0x1333B04", Length = "0x78")]
	[Token(Token = "0x60001DF")]
	internal static object Get(bool value) { }

	[Address(RVA = "0x1333B7C", Offset = "0x1333B7C", Length = "0x244")]
	[Token(Token = "0x60001E0")]
	internal static object Get(int value) { }

	[Address(RVA = "0x1333DC0", Offset = "0x1333DC0", Length = "0x1A0")]
	[Token(Token = "0x60001E1")]
	internal static object Get(long value) { }

	[Address(RVA = "0x1333F60", Offset = "0x1333F60", Length = "0xE8")]
	[Token(Token = "0x60001E2")]
	internal static object Get(decimal value) { }

	[Address(RVA = "0x1334048", Offset = "0x1334048", Length = "0x10C")]
	[Token(Token = "0x60001E3")]
	internal static object Get(double value) { }

}

