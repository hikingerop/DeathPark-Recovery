namespace System.Text.RegularExpressions;

[Token(Token = "0x20000B0")]
internal sealed class RegexFC
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000315")]
	private RegexCharClass _cc; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000316")]
	public bool _nullable; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x4000317")]
	private bool <CaseInsensitive>k__BackingField; //Field offset: 0x19

	[Token(Token = "0x170000B1")]
	public private bool CaseInsensitive
	{
		[Address(RVA = "0x16F2E40", Offset = "0x16F2E40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003B2")]
		 get { } //Length: 8
		[Address(RVA = "0x16F2E48", Offset = "0x16F2E48", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003B3")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x16F2BB4", Offset = "0x16F2BB4", Length = "0x74")]
	[Token(Token = "0x60003AE")]
	public RegexFC(bool nullable) { }

	[Address(RVA = "0x16F2CC0", Offset = "0x16F2CC0", Length = "0xEC")]
	[Token(Token = "0x60003AF")]
	public RegexFC(char ch, bool not, bool nullable, bool caseInsensitive) { }

	[Address(RVA = "0x16F2DAC", Offset = "0x16F2DAC", Length = "0x94")]
	[Token(Token = "0x60003B0")]
	public RegexFC(string charClass, bool nullable, bool caseInsensitive) { }

	[Address(RVA = "0x16F2C28", Offset = "0x16F2C28", Length = "0x98")]
	[Token(Token = "0x60003B1")]
	public bool AddFC(RegexFC fc, bool concatenate) { }

	[Address(RVA = "0x16F2E40", Offset = "0x16F2E40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003B2")]
	public bool get_CaseInsensitive() { }

	[Address(RVA = "0x16F1EFC", Offset = "0x16F1EFC", Length = "0x30")]
	[Token(Token = "0x60003B4")]
	public string GetFirstChars(CultureInfo culture) { }

	[Address(RVA = "0x16F2E48", Offset = "0x16F2E48", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003B3")]
	private void set_CaseInsensitive(bool value) { }

}

