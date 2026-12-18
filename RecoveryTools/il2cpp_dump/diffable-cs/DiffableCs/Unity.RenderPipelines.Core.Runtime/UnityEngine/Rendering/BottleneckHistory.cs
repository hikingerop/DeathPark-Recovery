namespace UnityEngine.Rendering;

[Token(Token = "0x20000C7")]
internal class BottleneckHistory
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000279")]
	private List<PerformanceBottleneck> m_Bottlenecks; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400027A")]
	internal BottleneckHistogram Histogram; //Field offset: 0x18

	[Address(RVA = "0x18EC7E8", Offset = "0x18EC7E8", Length = "0xAC")]
	[Token(Token = "0x60006C1")]
	public BottleneckHistory(int initialCapacity) { }

	[Address(RVA = "0x18ECE88", Offset = "0x18ECE88", Length = "0x84")]
	[Token(Token = "0x60006C3")]
	internal void AddBottleneckFromAveragedSample(FrameTimeSample frameHistorySampleAverage) { }

	[Address(RVA = "0x18EE170", Offset = "0x18EE170", Length = "0x9C")]
	[Token(Token = "0x60006C6")]
	internal void Clear() { }

	[Address(RVA = "0x18ECF0C", Offset = "0x18ECF0C", Length = "0x114")]
	[Token(Token = "0x60006C4")]
	internal void ComputeHistogram() { }

	[Address(RVA = "0x18F8B5C", Offset = "0x18F8B5C", Length = "0xA4")]
	[Token(Token = "0x60006C5")]
	private static PerformanceBottleneck DetermineBottleneck(FrameTimeSample s) { }

	[Address(RVA = "0x18ECDE8", Offset = "0x18ECDE8", Length = "0xA0")]
	[Token(Token = "0x60006C2")]
	internal void DiscardOldSamples(int historySize) { }

}

