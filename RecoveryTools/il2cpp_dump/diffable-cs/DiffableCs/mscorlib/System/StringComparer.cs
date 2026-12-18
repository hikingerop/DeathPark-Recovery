namespace System;

[Token(Token = "0x2000109")]
public abstract class StringComparer : IComparer, IEqualityComparer, IComparer<String>, IEqualityComparer<String>
{
	[Token(Token = "0x400039D")]
	private static readonly CultureAwareComparer s_invariantCulture; //Field offset: 0x0
	[Token(Token = "0x400039E")]
	private static readonly CultureAwareComparer s_invariantCultureIgnoreCase; //Field offset: 0x8
	[Token(Token = "0x400039F")]
	private static readonly OrdinalCaseSensitiveComparer s_ordinal; //Field offset: 0x10
	[Token(Token = "0x40003A0")]
	private static readonly OrdinalIgnoreCaseComparer s_ordinalIgnoreCase; //Field offset: 0x18

	[Token(Token = "0x170000A1")]
	public static StringComparer InvariantCultureIgnoreCase
	{
		[Address(RVA = "0x12AD56C", Offset = "0x12AD56C", Length = "0x58")]
		[Token(Token = "0x60009A8")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170000A2")]
	public static StringComparer Ordinal
	{
		[Address(RVA = "0x12AD5C4", Offset = "0x12AD5C4", Length = "0x58")]
		[Token(Token = "0x60009A9")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170000A3")]
	public static StringComparer OrdinalIgnoreCase
	{
		[Address(RVA = "0x12AD61C", Offset = "0x12AD61C", Length = "0x58")]
		[Token(Token = "0x60009AA")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x12AD9D4", Offset = "0x12AD9D4", Length = "0x154")]
	[Token(Token = "0x60009B3")]
	private static StringComparer() { }

	[Address(RVA = "0x12AD9CC", Offset = "0x12AD9CC", Length = "0x8")]
	[Token(Token = "0x60009B2")]
	protected StringComparer() { }

	[Address(RVA = "0x12AD764", Offset = "0x12AD764", Length = "0x180")]
	[Token(Token = "0x60009AC")]
	public override int Compare(object x, object y) { }

	[Token(Token = "0x60009AF")]
	public abstract int Compare(string x, string y) { }

	[Address(RVA = "0x12AD674", Offset = "0x12AD674", Length = "0xAC")]
	[Token(Token = "0x60009AB")]
	public static StringComparer Create(CultureInfo culture, bool ignoreCase) { }

	[Address(RVA = "0x12AD8E4", Offset = "0x12AD8E4", Length = "0x64")]
	[Token(Token = "0x60009AD")]
	public override bool Equals(object x, object y) { }

	[Token(Token = "0x60009B0")]
	public abstract bool Equals(string x, string y) { }

	[Address(RVA = "0x12AD56C", Offset = "0x12AD56C", Length = "0x58")]
	[Token(Token = "0x60009A8")]
	public static StringComparer get_InvariantCultureIgnoreCase() { }

	[Address(RVA = "0x12AD5C4", Offset = "0x12AD5C4", Length = "0x58")]
	[Token(Token = "0x60009A9")]
	public static StringComparer get_Ordinal() { }

	[Address(RVA = "0x12AD61C", Offset = "0x12AD61C", Length = "0x58")]
	[Token(Token = "0x60009AA")]
	public static StringComparer get_OrdinalIgnoreCase() { }

	[Address(RVA = "0x12AD948", Offset = "0x12AD948", Length = "0x84")]
	[Token(Token = "0x60009AE")]
	public override int GetHashCode(object obj) { }

	[Token(Token = "0x60009B1")]
	public abstract int GetHashCode(string obj) { }

}

