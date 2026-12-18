namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x2000104")]
internal class TelemetryDiagnosticsInstanceWrapper : ITelemetryDiagnosticsInstanceWrapper
{
	[CompilerGenerated]
	[Token(Token = "0x2000105")]
	private sealed class <>c__DisplayClass7_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400024D")]
		public TelemetryDiagnosticsInstanceWrapper <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400024E")]
		public TelemetryDiagnosticParams diagnosticParams; //Field offset: 0x18

		[Address(RVA = "0x189B640", Offset = "0x189B640", Length = "0x8")]
		[Token(Token = "0x6000325")]
		public <>c__DisplayClass7_0() { }

		[Address(RVA = "0x189B7E8", Offset = "0x189B7E8", Length = "0x1C")]
		[Token(Token = "0x6000326")]
		internal void <SendDiagnosticOnMainThread>b__0() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000249")]
	private IDiagnostics m_Instance; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400024A")]
	private ILogger m_Logger; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400024B")]
	private IUtil m_Util; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400024C")]
	private readonly TelemetryQueue<TelemetryDiagnosticParams> m_Queue; //Field offset: 0x28

	[Address(RVA = "0x189B338", Offset = "0x189B338", Length = "0xE4")]
	[Token(Token = "0x6000320")]
	internal TelemetryDiagnosticsInstanceWrapper(ILogger logger, IUtil util) { }

	[Address(RVA = "0x189B474", Offset = "0x189B474", Length = "0x9C")]
	[Token(Token = "0x6000322")]
	public override void SendDiagnostic(string diagnosticName, string diagnosticException) { }

	[Address(RVA = "0x189B648", Offset = "0x189B648", Length = "0x1A0")]
	[Token(Token = "0x6000324")]
	private void SendDiagnosticAndCatchExceptions(TelemetryDiagnosticParams diagnosticParams) { }

	[Address(RVA = "0x189B510", Offset = "0x189B510", Length = "0x130")]
	[Token(Token = "0x6000323")]
	private void SendDiagnosticOnMainThread(TelemetryDiagnosticParams diagnosticParams) { }

	[Address(RVA = "0x189B41C", Offset = "0x189B41C", Length = "0x58")]
	[Token(Token = "0x6000321")]
	public override void SetDiagnosticsInstance(IDiagnostics diagnosticsInstance) { }

}

