namespace UnityEngine.Timeline;

[Extension]
[Token(Token = "0x2000075")]
internal static class Extrapolation
{
	[CompilerGenerated]
	[Token(Token = "0x2000076")]
	private sealed class <>c
	{
		[Token(Token = "0x4000187")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000188")]
		public static Comparison<TimelineClip> <>9__2_0; //Field offset: 0x8

		[Address(RVA = "0x19C738C", Offset = "0x19C738C", Length = "0x5C")]
		[Token(Token = "0x6000350")]
		private static <>c() { }

		[Address(RVA = "0x19C73E8", Offset = "0x19C73E8", Length = "0x8")]
		[Token(Token = "0x6000351")]
		public <>c() { }

		[Address(RVA = "0x19C73F0", Offset = "0x19C73F0", Length = "0x30")]
		[Token(Token = "0x6000352")]
		internal int <SortClipsByStartTime>b__2_0(TimelineClip clip1, TimelineClip clip2) { }

	}

	[Token(Token = "0x4000186")]
	internal static readonly double kMinExtrapolationTime; //Field offset: 0x0

	[Address(RVA = "0x19C7308", Offset = "0x19C7308", Length = "0x84")]
	[Token(Token = "0x600034F")]
	private static Extrapolation() { }

	[Address(RVA = "0x19C6DCC", Offset = "0x19C6DCC", Length = "0x404")]
	[Extension]
	[Token(Token = "0x600034D")]
	internal static void CalculateExtrapolationTimes(TrackAsset asset) { }

	[Address(RVA = "0x19C71D0", Offset = "0x19C71D0", Length = "0x138")]
	[Token(Token = "0x600034E")]
	private static TimelineClip[] SortClipsByStartTime(TimelineClip[] clips) { }

}

