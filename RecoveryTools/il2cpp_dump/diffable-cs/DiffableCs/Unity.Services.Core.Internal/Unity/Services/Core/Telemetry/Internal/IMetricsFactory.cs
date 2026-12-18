namespace Unity.Services.Core.Telemetry.Internal;

[Token(Token = "0x2000009")]
public interface IMetricsFactory : IServiceComponent
{

	[Token(Token = "0x6000006")]
	public IMetrics Create(string packageName) { }

}

