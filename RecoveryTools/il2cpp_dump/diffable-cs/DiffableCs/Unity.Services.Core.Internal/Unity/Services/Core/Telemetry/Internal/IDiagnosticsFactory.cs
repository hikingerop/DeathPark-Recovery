namespace Unity.Services.Core.Telemetry.Internal;

[Token(Token = "0x2000007")]
public interface IDiagnosticsFactory : IServiceComponent
{

	[Token(Token = "0x6000002")]
	public IDiagnostics Create(string packageName) { }

}

