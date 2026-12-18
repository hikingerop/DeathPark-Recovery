namespace System.Globalization;

[Token(Token = "0x2000551")]
public sealed class IdnMapping
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400169C")]
	private bool allow_unassigned; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x400169D")]
	private bool use_std3; //Field offset: 0x11
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400169E")]
	private Punycode puny; //Field offset: 0x18

	[Address(RVA = "0x1240A20", Offset = "0x1240A20", Length = "0x88")]
	[Token(Token = "0x60027DC")]
	public IdnMapping() { }

	[Address(RVA = "0x1240C9C", Offset = "0x1240C9C", Length = "0x1FC")]
	[Token(Token = "0x60027E1")]
	private string Convert(string input, int index, int count, bool toAscii) { }

	[Address(RVA = "0x1240AE8", Offset = "0x1240AE8", Length = "0x80")]
	[Token(Token = "0x60027DD")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1240B78", Offset = "0x1240B78", Length = "0x5C")]
	[Token(Token = "0x60027DF")]
	public string GetAscii(string unicode) { }

	[Address(RVA = "0x1240BD4", Offset = "0x1240BD4", Length = "0xC8")]
	[Token(Token = "0x60027E0")]
	public string GetAscii(string unicode, int index, int count) { }

	[Address(RVA = "0x1240B68", Offset = "0x1240B68", Length = "0x10")]
	[Token(Token = "0x60027DE")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1241B80", Offset = "0x1241B80", Length = "0x5C")]
	[Token(Token = "0x60027E7")]
	public string GetUnicode(string ascii) { }

	[Address(RVA = "0x1241BDC", Offset = "0x1241BDC", Length = "0xC8")]
	[Token(Token = "0x60027E8")]
	public string GetUnicode(string ascii, int index, int count) { }

	[Address(RVA = "0x124129C", Offset = "0x124129C", Length = "0x118")]
	[Token(Token = "0x60027E4")]
	private string NamePrep(string s, int offset) { }

	[Address(RVA = "0x1240E98", Offset = "0x1240E98", Length = "0x234")]
	[Token(Token = "0x60027E2")]
	private string ToAscii(string s, int offset) { }

	[Address(RVA = "0x12410CC", Offset = "0x12410CC", Length = "0x1D0")]
	[Token(Token = "0x60027E9")]
	private string ToUnicode(string s, int offset) { }

	[Address(RVA = "0x12418CC", Offset = "0x12418CC", Length = "0xC4")]
	[Token(Token = "0x60027E3")]
	private void VerifyLength(string s, int offset) { }

	[Address(RVA = "0x1241990", Offset = "0x1241990", Length = "0x1F0")]
	[Token(Token = "0x60027E5")]
	private void VerifyProhibitedCharacters(string s, int offset) { }

	[Address(RVA = "0x12413B4", Offset = "0x12413B4", Length = "0x1D0")]
	[Token(Token = "0x60027E6")]
	private void VerifyStd3AsciiRules(string s, int offset) { }

}

