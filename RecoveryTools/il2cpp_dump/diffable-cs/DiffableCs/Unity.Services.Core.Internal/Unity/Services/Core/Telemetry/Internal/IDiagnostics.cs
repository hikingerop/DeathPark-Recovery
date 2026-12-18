namespace Unity.Services.Core.Telemetry.Internal;

[Token(Token = "0x2000005")]
public interface IDiagnostics
{

	[Token(Token = "0x6000001")]
	public void SendDiagnostic(string name, string message, IDictionary<String, String> tags = null) { }

}

