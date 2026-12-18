namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x200010A")]
internal struct TelemetryMetricDefinition
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400024F")]
	private readonly TelemetryMetricTypes <MetricType>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000250")]
	private readonly string <MetricName>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x1700006D")]
	public string MetricName
	{
		[Address(RVA = "0x189B874", Offset = "0x189B874", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600032E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700006C")]
	public TelemetryMetricTypes MetricType
	{
		[Address(RVA = "0x189B86C", Offset = "0x189B86C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600032D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x189B87C", Offset = "0x189B87C", Length = "0xC")]
	[Token(Token = "0x600032F")]
	public TelemetryMetricDefinition(string metricName, TelemetryMetricTypes metricType = 2) { }

	[Address(RVA = "0x189B874", Offset = "0x189B874", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600032E")]
	public string get_MetricName() { }

	[Address(RVA = "0x189B86C", Offset = "0x189B86C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600032D")]
	public TelemetryMetricTypes get_MetricType() { }

	[Address(RVA = "0x189B888", Offset = "0x189B888", Length = "0xC")]
	[Token(Token = "0x6000330")]
	public static TelemetryMetricDefinition op_Implicit(string name) { }

}

