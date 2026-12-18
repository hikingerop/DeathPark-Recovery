namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x200010E")]
internal class TelemetryMetricsInstanceWrapper : ITelemetryMetricsInstanceWrapper
{
	[CompilerGenerated]
	[Token(Token = "0x200010F")]
	private sealed class <>c__DisplayClass7_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400026B")]
		public TelemetryMetricsInstanceWrapper <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400026C")]
		public TelemetryMetricParams metricParams; //Field offset: 0x18

		[Address(RVA = "0x189C0C8", Offset = "0x189C0C8", Length = "0x8")]
		[Token(Token = "0x600033C")]
		public <>c__DisplayClass7_0() { }

		[Address(RVA = "0x189C3A8", Offset = "0x189C3A8", Length = "0x3C")]
		[Token(Token = "0x600033D")]
		internal void <SendMetricOnMainThread>b__0() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000267")]
	private IMetrics m_Instance; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000268")]
	private ILogger m_Logger; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000269")]
	private IUtil m_Util; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400026A")]
	private readonly TelemetryQueue<TelemetryMetricParams> m_Queue; //Field offset: 0x28

	[Address(RVA = "0x189BD9C", Offset = "0x189BD9C", Length = "0xE4")]
	[Token(Token = "0x6000336")]
	internal TelemetryMetricsInstanceWrapper(ILogger logger, IUtil util) { }

	[Address(RVA = "0x189BEE8", Offset = "0x189BEE8", Length = "0xAC")]
	[Token(Token = "0x6000338")]
	public override void SendMetric(TelemetryMetricTypes metricType, string metricName, double metricTimeSeconds) { }

	[Address(RVA = "0x189C1FC", Offset = "0x189C1FC", Length = "0x1AC")]
	[Token(Token = "0x600033B")]
	private void SendMetricByType(TelemetryMetricParams metricParams) { }

	[Address(RVA = "0x189C0D0", Offset = "0x189C0D0", Length = "0x12C")]
	[Token(Token = "0x600033A")]
	private void SendMetricByTypeAndCatchExceptions(TelemetryMetricParams metricParams) { }

	[Address(RVA = "0x189BF94", Offset = "0x189BF94", Length = "0x134")]
	[Token(Token = "0x6000339")]
	private void SendMetricOnMainThread(TelemetryMetricParams metricParams) { }

	[Address(RVA = "0x189BE80", Offset = "0x189BE80", Length = "0x68")]
	[Token(Token = "0x6000337")]
	public override void SetMetricsInstance(IMetrics metricsInstance) { }

}

