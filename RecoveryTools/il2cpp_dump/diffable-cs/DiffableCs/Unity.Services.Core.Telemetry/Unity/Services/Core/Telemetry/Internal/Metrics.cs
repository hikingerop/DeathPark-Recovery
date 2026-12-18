namespace Unity.Services.Core.Telemetry.Internal;

[Token(Token = "0x2000004")]
internal class Metrics : IMetrics
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000003")]
	private readonly IDictionary<String, String> <PackageTags>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x19A468C", Offset = "0x19A468C", Length = "0x7C")]
	[Token(Token = "0x6000008")]
	public Metrics() { }

	[Address(RVA = "0x19A4680", Offset = "0x19A4680", Length = "0x4")]
	[Token(Token = "0x6000005")]
	private override void Unity.Services.Core.Telemetry.Internal.IMetrics.SendGaugeMetric(string name, double value, IDictionary<String, String> tags) { }

	[Address(RVA = "0x19A4684", Offset = "0x19A4684", Length = "0x4")]
	[Token(Token = "0x6000006")]
	private override void Unity.Services.Core.Telemetry.Internal.IMetrics.SendHistogramMetric(string name, double time, IDictionary<String, String> tags) { }

	[Address(RVA = "0x19A4688", Offset = "0x19A4688", Length = "0x4")]
	[Token(Token = "0x6000007")]
	private override void Unity.Services.Core.Telemetry.Internal.IMetrics.SendSumMetric(string name, double value, IDictionary<String, String> tags) { }

}

