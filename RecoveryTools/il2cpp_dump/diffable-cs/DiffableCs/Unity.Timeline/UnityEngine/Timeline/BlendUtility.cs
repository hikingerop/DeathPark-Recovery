namespace UnityEngine.Timeline;

[Token(Token = "0x2000073")]
internal static class BlendUtility
{
	[CompilerGenerated]
	[Token(Token = "0x2000074")]
	private sealed class <>c
	{
		[Token(Token = "0x4000184")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000185")]
		public static Comparison<TimelineClip> <>9__1_0; //Field offset: 0x8

		[Address(RVA = "0x19C6C88", Offset = "0x19C6C88", Length = "0x5C")]
		[Token(Token = "0x600034A")]
		private static <>c() { }

		[Address(RVA = "0x19C6CE4", Offset = "0x19C6CE4", Length = "0x8")]
		[Token(Token = "0x600034B")]
		public <>c() { }

		[Address(RVA = "0x19C6CEC", Offset = "0x19C6CEC", Length = "0xE0")]
		[Token(Token = "0x600034C")]
		internal int <ComputeBlendsFromOverlaps>b__1_0(TimelineClip c1, TimelineClip c2) { }

	}


	[Address(RVA = "0x19C6934", Offset = "0x19C6934", Length = "0x208")]
	[Token(Token = "0x6000348")]
	public static void ComputeBlendsFromOverlaps(TimelineClip[] clips) { }

	[Address(RVA = "0x19C6840", Offset = "0x19C6840", Length = "0xF4")]
	[Token(Token = "0x6000347")]
	private static bool Overlaps(TimelineClip blendOut, TimelineClip blendIn) { }

	[Address(RVA = "0x19C6B3C", Offset = "0x19C6B3C", Length = "0x14C")]
	[Token(Token = "0x6000349")]
	private static void UpdateClipIntersection(TimelineClip blendOutClip, TimelineClip blendInClip) { }

}

