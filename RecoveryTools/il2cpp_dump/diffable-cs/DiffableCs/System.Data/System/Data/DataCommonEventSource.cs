namespace System.Data;

[EventSource(Name = "System.Data.DataCommonEventSource")]
[Token(Token = "0x2000027")]
internal class DataCommonEventSource : EventSource
{
	[Token(Token = "0x40000EB")]
	internal static readonly DataCommonEventSource Log; //Field offset: 0x0
	[Token(Token = "0x40000EC")]
	private static long s_nextScopeId; //Field offset: 0x8

	[Address(RVA = "0x146EF8C", Offset = "0x146EF8C", Length = "0x68")]
	[Token(Token = "0x600032F")]
	private static DataCommonEventSource() { }

	[Address(RVA = "0x146EF84", Offset = "0x146EF84", Length = "0x8")]
	[Token(Token = "0x600032E")]
	public DataCommonEventSource() { }

	[Address(RVA = "0x146EEB0", Offset = "0x146EEB0", Length = "0xC4")]
	[Event(2, Level = EventLevel::Verbose (5))]
	[Token(Token = "0x6000328")]
	internal long EnterScope(string message) { }

	[Address(RVA = "0xF0E2F4", Offset = "0xF0E2F4", Length = "0x150")]
	[NonEvent]
	[Token(Token = "0x6000329")]
	internal long EnterScope(string format, T1 arg1) { }

	[Address(RVA = "0xF0E444", Offset = "0xF0E444", Length = "0x1AC")]
	[NonEvent]
	[Token(Token = "0x600032A")]
	internal long EnterScope(string format, T1 arg1, T2 arg2) { }

	[Address(RVA = "0xF0E5F0", Offset = "0xF0E5F0", Length = "0x214")]
	[NonEvent]
	[Token(Token = "0x600032B")]
	internal long EnterScope(string format, T1 arg1, T2 arg2, T3 arg3) { }

	[Address(RVA = "0xF0E804", Offset = "0xF0E804", Length = "0x368")]
	[NonEvent]
	[Token(Token = "0x600032C")]
	internal long EnterScope(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }

	[Address(RVA = "0x146EF74", Offset = "0x146EF74", Length = "0x10")]
	[Event(3, Level = EventLevel::Verbose (5))]
	[Token(Token = "0x600032D")]
	internal void ExitScope(long scopeId) { }

	[Address(RVA = "0x146EEA0", Offset = "0x146EEA0", Length = "0x10")]
	[Event(1, Level = EventLevel::Informational (4))]
	[Token(Token = "0x6000321")]
	internal void Trace(string message) { }

	[Address(RVA = "0xF0EB6C", Offset = "0xF0EB6C", Length = "0x148")]
	[NonEvent]
	[Token(Token = "0x6000322")]
	internal void Trace(string format, T0 arg0) { }

	[Address(RVA = "0xF0ECB4", Offset = "0xF0ECB4", Length = "0x1A4")]
	[NonEvent]
	[Token(Token = "0x6000323")]
	internal void Trace(string format, T0 arg0, T1 arg1) { }

	[Address(RVA = "0xF0EE58", Offset = "0xF0EE58", Length = "0x20C")]
	[NonEvent]
	[Token(Token = "0x6000324")]
	internal void Trace(string format, T0 arg0, T1 arg1, T2 arg2) { }

	[Address(RVA = "0xF0F064", Offset = "0xF0F064", Length = "0x360")]
	[NonEvent]
	[Token(Token = "0x6000325")]
	internal void Trace(string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3) { }

	[Address(RVA = "0xF0F3C4", Offset = "0xF0F3C4", Length = "0x3E8")]
	[NonEvent]
	[Token(Token = "0x6000326")]
	internal void Trace(string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }

	[Address(RVA = "0xF0F7AC", Offset = "0xF0F7AC", Length = "0x500")]
	[NonEvent]
	[Token(Token = "0x6000327")]
	internal void Trace(string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) { }

}

