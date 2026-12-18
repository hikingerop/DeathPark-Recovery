namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x2000100")]
internal interface ITelemetryDiagnostics
{

	[Token(Token = "0x600031A")]
	public void SendDiagnostic(string diagnosticName, Exception e) { }

}

