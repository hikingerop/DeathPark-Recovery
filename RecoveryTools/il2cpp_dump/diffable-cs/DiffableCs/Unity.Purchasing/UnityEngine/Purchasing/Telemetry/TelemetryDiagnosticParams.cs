namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x2000102")]
internal struct TelemetryDiagnosticParams
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000246")]
	internal string name; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000247")]
	internal string exception; //Field offset: 0x8

	[Address(RVA = "0x189B144", Offset = "0x189B144", Length = "0x8")]
	[Token(Token = "0x600031D")]
	internal TelemetryDiagnosticParams(string diagnosticName, string diagnosticException) { }

}

