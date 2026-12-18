namespace System.Text.RegularExpressions;

[Token(Token = "0x20000A1")]
internal class MatchSparse : Match
{
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000282")]
	internal readonly Hashtable _caps; //Field offset: 0x78

	[Token(Token = "0x170000A2")]
	public virtual GroupCollection Groups
	{
		[Address(RVA = "0x16E7760", Offset = "0x16E7760", Length = "0x6C")]
		[Token(Token = "0x6000312")]
		 get { } //Length: 108
	}

	[Address(RVA = "0x16E76B0", Offset = "0x16E76B0", Length = "0xB0")]
	[Token(Token = "0x6000311")]
	internal MatchSparse(Regex regex, Hashtable caps, int capcount, string text, int begpos, int len, int startpos) { }

	[Address(RVA = "0x16E7760", Offset = "0x16E7760", Length = "0x6C")]
	[Token(Token = "0x6000312")]
	public virtual GroupCollection get_Groups() { }

}

