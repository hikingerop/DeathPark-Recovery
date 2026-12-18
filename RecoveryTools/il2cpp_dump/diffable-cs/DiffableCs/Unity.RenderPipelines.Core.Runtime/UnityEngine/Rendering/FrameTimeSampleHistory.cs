namespace UnityEngine.Rendering;

[Token(Token = "0x20000C9")]
internal class FrameTimeSampleHistory
{
	[CompilerGenerated]
	[Token(Token = "0x20000CA")]
	private sealed class <>c
	{
		[Token(Token = "0x400028B")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x18F8FA4", Offset = "0x18F8FA4", Length = "0x5C")]
		[Token(Token = "0x60006CF")]
		private static <>c() { }

		[Address(RVA = "0x18F9000", Offset = "0x18F9000", Length = "0x8")]
		[Token(Token = "0x60006D0")]
		public <>c() { }

		[Address(RVA = "0x18F9008", Offset = "0x18F9008", Length = "0x8")]
		[Token(Token = "0x60006D1")]
		internal float <.cctor>b__15_0(float value, float other) { }

		[Address(RVA = "0x18F9010", Offset = "0x18F9010", Length = "0x14")]
		[Token(Token = "0x60006D2")]
		internal float <.cctor>b__15_1(float value, float other) { }

		[Address(RVA = "0x18F9024", Offset = "0x18F9024", Length = "0xC")]
		[Token(Token = "0x60006D3")]
		internal float <.cctor>b__15_2(float value, float other) { }

		[Address(RVA = "0x18F9030", Offset = "0x18F9030", Length = "0x14")]
		[Token(Token = "0x60006D4")]
		internal float <.cctor>b__15_3(float value, float other) { }

		[Address(RVA = "0x18F9044", Offset = "0x18F9044", Length = "0x10")]
		[Token(Token = "0x60006D5")]
		internal float <.cctor>b__15_4(float value, float other) { }

		[Address(RVA = "0x18F9054", Offset = "0x18F9054", Length = "0x14")]
		[Token(Token = "0x60006D6")]
		internal float <.cctor>b__15_5(float value, float other) { }

	}

	[Token(Token = "0x4000285")]
	private static Func<Single, Single, Single> s_SampleValueAdd; //Field offset: 0x0
	[Token(Token = "0x4000286")]
	private static Func<Single, Single, Single> s_SampleValueMin; //Field offset: 0x8
	[Token(Token = "0x4000287")]
	private static Func<Single, Single, Single> s_SampleValueMax; //Field offset: 0x10
	[Token(Token = "0x4000288")]
	private static Func<Single, Single, Single> s_SampleValueCountValid; //Field offset: 0x18
	[Token(Token = "0x4000289")]
	private static Func<Single, Single, Single> s_SampleValueEnsureValid; //Field offset: 0x20
	[Token(Token = "0x400028A")]
	private static Func<Single, Single, Single> s_SampleValueDivide; //Field offset: 0x28
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000281")]
	private List<FrameTimeSample> m_Samples; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000282")]
	internal FrameTimeSample SampleAverage; //Field offset: 0x18
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000283")]
	internal FrameTimeSample SampleMin; //Field offset: 0x30
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000284")]
	internal FrameTimeSample SampleMax; //Field offset: 0x48

	[Address(RVA = "0x18F8D60", Offset = "0x18F8D60", Length = "0x244")]
	[Token(Token = "0x60006CD")]
	private static FrameTimeSampleHistory() { }

	[Address(RVA = "0x18EC73C", Offset = "0x18EC73C", Length = "0xAC")]
	[Token(Token = "0x60006C8")]
	public FrameTimeSampleHistory(int initialCapacity) { }

	[Address(RVA = "0x18F8C10", Offset = "0x18F8C10", Length = "0x150")]
	[CompilerGenerated]
	[Token(Token = "0x60006CE")]
	internal static void <ComputeAggregateValues>g__ForEachSampleMember|12_0(ref FrameTimeSample aggregate, FrameTimeSample sample, Func<Single, Single, Single> func) { }

	[Address(RVA = "0x18ECAFC", Offset = "0x18ECAFC", Length = "0x74")]
	[Token(Token = "0x60006C9")]
	internal void Add(FrameTimeSample sample) { }

	[Address(RVA = "0x18EE20C", Offset = "0x18EE20C", Length = "0x9C")]
	[Token(Token = "0x60006CC")]
	internal void Clear() { }

	[Address(RVA = "0x18ECB70", Offset = "0x18ECB70", Length = "0x278")]
	[Token(Token = "0x60006CA")]
	internal void ComputeAggregateValues() { }

	[Address(RVA = "0x18ECA5C", Offset = "0x18ECA5C", Length = "0xA0")]
	[Token(Token = "0x60006CB")]
	internal void DiscardOldSamples(int sampleHistorySize) { }

}

