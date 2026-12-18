namespace Unity.Services.Core.Telemetry.Internal;

[Token(Token = "0x2000005")]
internal class MetricsFactory : IMetricsFactory, IServiceComponent
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000004")]
	private readonly IReadOnlyDictionary<String, String> <CommonTags>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x19A4758", Offset = "0x19A4758", Length = "0x7C")]
	[Token(Token = "0x600000A")]
	public MetricsFactory() { }

	[Address(RVA = "0x19A4708", Offset = "0x19A4708", Length = "0x50")]
	[Token(Token = "0x6000009")]
	public override IMetrics Create(string packageName) { }

}

