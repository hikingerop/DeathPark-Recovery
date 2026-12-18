namespace Lean.Localization;

[Token(Token = "0x2000290")]
public class LeanCulture
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A9B")]
	public string Language; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A9C")]
	public string Alias; //Field offset: 0x18

	[Address(RVA = "0xE9536C", Offset = "0xE9536C", Length = "0x8")]
	[Token(Token = "0x6000E11")]
	public LeanCulture() { }

}

