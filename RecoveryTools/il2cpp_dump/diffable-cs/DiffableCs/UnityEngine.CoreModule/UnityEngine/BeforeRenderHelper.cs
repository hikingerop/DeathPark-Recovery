namespace UnityEngine;

[Token(Token = "0x20000B5")]
internal static class BeforeRenderHelper
{
	[Token(Token = "0x20000B6")]
	private struct OrderBlock
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000219")]
		internal int order; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400021A")]
		internal UnityAction callback; //Field offset: 0x8

	}

	[Token(Token = "0x4000218")]
	private static List<OrderBlock> s_OrderBlocks; //Field offset: 0x0

	[Address(RVA = "0x1A00AF0", Offset = "0x1A00AF0", Length = "0x8C")]
	[Token(Token = "0x6000357")]
	private static BeforeRenderHelper() { }

	[Address(RVA = "0x19F5084", Offset = "0x19F5084", Length = "0x1B8")]
	[Token(Token = "0x6000356")]
	public static void Invoke() { }

}

