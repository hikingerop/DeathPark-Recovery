namespace UnityEngine.Timeline;

[Extension]
[Token(Token = "0x2000013")]
internal static class MatchTargetFieldConstants
{
	[Token(Token = "0x4000043")]
	public const MatchTargetFields All = 63; //Field offset: 0x0
	[Token(Token = "0x4000044")]
	public const MatchTargetFields None = 0; //Field offset: 0x0
	[Token(Token = "0x4000045")]
	public const MatchTargetFields Position = 7; //Field offset: 0x0
	[Token(Token = "0x4000046")]
	public const MatchTargetFields Rotation = 56; //Field offset: 0x0

	[Address(RVA = "0x19A6CCC", Offset = "0x19A6CCC", Length = "0xC")]
	[Extension]
	[Token(Token = "0x6000048")]
	public static bool HasAny(MatchTargetFields me, MatchTargetFields fields) { }

	[Address(RVA = "0x19A6CD8", Offset = "0x19A6CD8", Length = "0x8")]
	[Extension]
	[Token(Token = "0x6000049")]
	public static MatchTargetFields Toggle(MatchTargetFields me, MatchTargetFields flag) { }

}

