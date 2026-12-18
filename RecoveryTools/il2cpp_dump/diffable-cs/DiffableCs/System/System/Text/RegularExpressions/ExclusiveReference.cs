namespace System.Text.RegularExpressions;

[Token(Token = "0x20000A4")]
internal sealed class ExclusiveReference
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400028D")]
	private RegexRunner _ref; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400028E")]
	private RegexRunner _obj; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400028F")]
	private int _locked; //Field offset: 0x20

	[Address(RVA = "0x16E85BC", Offset = "0x16E85BC", Length = "0x8")]
	[Token(Token = "0x600033B")]
	public ExclusiveReference() { }

	[Address(RVA = "0x16E84B8", Offset = "0x16E84B8", Length = "0x4C")]
	[Token(Token = "0x6000339")]
	public RegexRunner Get() { }

	[Address(RVA = "0x16E8504", Offset = "0x16E8504", Length = "0xB8")]
	[Token(Token = "0x600033A")]
	public void Release(RegexRunner obj) { }

}

