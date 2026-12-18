namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x2000112")]
internal class TelemetryQueue
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000272")]
	private readonly Action<TTelemetryEventParams> m_SendTelemetryEvent; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000273")]
	private ConcurrentQueue<TTelemetryEventParams> m_Queue; //Field offset: 0x0

	[Address(RVA = "0x1062F10", Offset = "0x1062F10", Length = "0x28")]
	[Token(Token = "0x6000341")]
	public TelemetryQueue`1(Action<TTelemetryEventParams> sendTelemetryEvent) { }

	[Address(RVA = "0x1062F38", Offset = "0x1062F38", Length = "0x19C")]
	[Token(Token = "0x6000342")]
	internal void QueueEvent(TTelemetryEventParams telemetryEvent) { }

	[Address(RVA = "0x10630D4", Offset = "0x10630D4", Length = "0x128")]
	[Token(Token = "0x6000343")]
	internal void SendQueuedEvents() { }

}

