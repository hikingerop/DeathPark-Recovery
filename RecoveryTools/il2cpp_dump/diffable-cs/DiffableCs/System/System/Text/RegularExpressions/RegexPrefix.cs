namespace System.Text.RegularExpressions;

[IsReadOnly]
[Token(Token = "0x20000B6")]
internal struct RegexPrefix
{
	[CompilerGenerated]
	[Token(Token = "0x4000349")]
	private static readonly RegexPrefix <Empty>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000348")]
	private readonly bool <CaseInsensitive>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400034A")]
	private readonly string <Prefix>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x170000B5")]
	internal bool CaseInsensitive
	{
		[Address(RVA = "0x16FB97C", Offset = "0x16FB97C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000444")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000B6")]
	internal static RegexPrefix Empty
	{
		[Address(RVA = "0x16FB984", Offset = "0x16FB984", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000445")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x170000B7")]
	internal string Prefix
	{
		[Address(RVA = "0x16FB9DC", Offset = "0x16FB9DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000446")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x16FB9E4", Offset = "0x16FB9E4", Length = "0x5C")]
	[Token(Token = "0x6000447")]
	private static RegexPrefix() { }

	[Address(RVA = "0x16FB970", Offset = "0x16FB970", Length = "0xC")]
	[Token(Token = "0x6000443")]
	internal RegexPrefix(string prefix, bool ci) { }

	[Address(RVA = "0x16FB97C", Offset = "0x16FB97C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000444")]
	internal bool get_CaseInsensitive() { }

	[Address(RVA = "0x16FB984", Offset = "0x16FB984", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000445")]
	internal static RegexPrefix get_Empty() { }

	[Address(RVA = "0x16FB9DC", Offset = "0x16FB9DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000446")]
	internal string get_Prefix() { }

}

