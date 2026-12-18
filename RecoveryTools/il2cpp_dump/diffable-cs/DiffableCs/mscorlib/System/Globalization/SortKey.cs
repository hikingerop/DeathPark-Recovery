namespace System.Globalization;

[ComVisible(True)]
[Token(Token = "0x2000544")]
public class SortKey
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400161D")]
	private readonly string source; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400161E")]
	private readonly Byte[] key; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400161F")]
	private readonly CompareOptions options; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4001620")]
	private readonly int lcid; //Field offset: 0x24

	[Token(Token = "0x170005C4")]
	public override Byte[] KeyData
	{
		[Address(RVA = "0x1233EDC", Offset = "0x1233EDC", Length = "0x8")]
		[Token(Token = "0x6002753")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005C3")]
	public override string OriginalString
	{
		[Address(RVA = "0x1233ED4", Offset = "0x1233ED4", Length = "0x8")]
		[Token(Token = "0x6002752")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1233D80", Offset = "0x1233D80", Length = "0xD4")]
	[Token(Token = "0x600274F")]
	internal SortKey(int lcid, string source, CompareOptions opt) { }

	[Address(RVA = "0x1233E54", Offset = "0x1233E54", Length = "0x40")]
	[Token(Token = "0x6002750")]
	internal SortKey(int lcid, string source, Byte[] buffer, CompareOptions opt, int lv1Length, int lv2Length, int lv3Length, int kanaSmallLength, int markTypeLength, int katakanaLength, int kanaWidthLength, int identLength) { }

	[Address(RVA = "0x1233E94", Offset = "0x1233E94", Length = "0x40")]
	[Token(Token = "0x6002751")]
	internal SortKey(string localeName, string str, CompareOptions options, Byte[] keyData) { }

	[Address(RVA = "0x1234134", Offset = "0x1234134", Length = "0x38")]
	[Token(Token = "0x6002757")]
	internal SortKey() { }

	[Address(RVA = "0x1233C10", Offset = "0x1233C10", Length = "0x170")]
	[Token(Token = "0x600274E")]
	public static int Compare(SortKey sortkey1, SortKey sortkey2) { }

	[Address(RVA = "0x1233EE4", Offset = "0x1233EE4", Length = "0xB0")]
	[Token(Token = "0x6002754")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x1233EDC", Offset = "0x1233EDC", Length = "0x8")]
	[Token(Token = "0x6002753")]
	public override Byte[] get_KeyData() { }

	[Address(RVA = "0x1233ED4", Offset = "0x1233ED4", Length = "0x8")]
	[Token(Token = "0x6002752")]
	public override string get_OriginalString() { }

	[Address(RVA = "0x1233F94", Offset = "0x1233F94", Length = "0x68")]
	[Token(Token = "0x6002755")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1233FFC", Offset = "0x1233FFC", Length = "0x138")]
	[Token(Token = "0x6002756")]
	public virtual string ToString() { }

}

