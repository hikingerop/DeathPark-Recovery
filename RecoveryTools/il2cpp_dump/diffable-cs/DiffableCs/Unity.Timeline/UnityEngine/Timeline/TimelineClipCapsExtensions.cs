namespace UnityEngine.Timeline;

[Extension]
[Token(Token = "0x2000033")]
internal static class TimelineClipCapsExtensions
{

	[Address(RVA = "0x19B892C", Offset = "0x19B892C", Length = "0xC")]
	[Extension]
	[Token(Token = "0x60001EB")]
	public static bool HasAll(ClipCaps caps, ClipCaps flags) { }

	[Address(RVA = "0x19AB384", Offset = "0x19AB384", Length = "0xC")]
	[Extension]
	[Token(Token = "0x60001EC")]
	public static bool HasAny(ClipCaps caps, ClipCaps flags) { }

	[Address(RVA = "0x19B3DA4", Offset = "0x19B3DA4", Length = "0x18")]
	[Extension]
	[Token(Token = "0x60001EA")]
	public static bool SupportsBlending(TimelineClip clip) { }

	[Address(RVA = "0x19B88FC", Offset = "0x19B88FC", Length = "0x18")]
	[Extension]
	[Token(Token = "0x60001E8")]
	public static bool SupportsClipIn(TimelineClip clip) { }

	[Address(RVA = "0x19B88E4", Offset = "0x19B88E4", Length = "0x18")]
	[Extension]
	[Token(Token = "0x60001E7")]
	public static bool SupportsExtrapolation(TimelineClip clip) { }

	[Address(RVA = "0x19B88CC", Offset = "0x19B88CC", Length = "0x18")]
	[Extension]
	[Token(Token = "0x60001E6")]
	public static bool SupportsLooping(TimelineClip clip) { }

	[Address(RVA = "0x19B8914", Offset = "0x19B8914", Length = "0x18")]
	[Extension]
	[Token(Token = "0x60001E9")]
	public static bool SupportsSpeedMultiplier(TimelineClip clip) { }

}

