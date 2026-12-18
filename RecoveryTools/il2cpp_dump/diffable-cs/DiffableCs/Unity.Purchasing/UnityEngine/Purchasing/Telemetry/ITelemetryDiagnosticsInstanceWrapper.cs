namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x2000101")]
internal interface ITelemetryDiagnosticsInstanceWrapper
{

	[Token(Token = "0x600031C")]
	public void SendDiagnostic(string diagnosticName, string diagnosticException) { }

	[Token(Token = "0x600031B")]
	public void SetDiagnosticsInstance(IDiagnostics diagnosticsInstance) { }

}

