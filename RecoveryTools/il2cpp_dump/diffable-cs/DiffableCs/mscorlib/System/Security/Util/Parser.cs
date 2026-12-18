namespace System.Security.Util;

[Token(Token = "0x20002AD")]
internal sealed class Parser
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B86")]
	private SecurityDocument _doc; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B87")]
	private Tokenizer _t; //Field offset: 0x18

	[Address(RVA = "0x1168B34", Offset = "0x1168B34", Length = "0xA8")]
	[Token(Token = "0x600173D")]
	private Parser(Tokenizer t) { }

	[Address(RVA = "0x1168BDC", Offset = "0x1168BDC", Length = "0x68")]
	[Token(Token = "0x600173E")]
	internal Parser(string input) { }

	[Address(RVA = "0x1167B00", Offset = "0x1167B00", Length = "0x18C")]
	[Token(Token = "0x600173B")]
	private int DetermineFormat(TokenizerStream stream) { }

	[Address(RVA = "0x11675E0", Offset = "0x11675E0", Length = "0x428")]
	[Token(Token = "0x600173A")]
	private void GetRequiredSizes(TokenizerStream stream, ref int index) { }

	[Address(RVA = "0x11675B8", Offset = "0x11675B8", Length = "0x28")]
	[Token(Token = "0x6001739")]
	internal SecurityElement GetTopElement() { }

	[Address(RVA = "0x116870C", Offset = "0x116870C", Length = "0x2F8")]
	[Token(Token = "0x600173C")]
	private void ParseContents() { }

}

