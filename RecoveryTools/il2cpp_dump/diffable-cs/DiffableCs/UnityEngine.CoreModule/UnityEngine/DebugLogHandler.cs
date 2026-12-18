namespace UnityEngine;

[NativeHeader("Runtime/Export/Debug/Debug.bindings.h")]
[Token(Token = "0x200009F")]
internal sealed class DebugLogHandler : ILogHandler
{

	[Address(RVA = "0x19F97F4", Offset = "0x19F97F4", Length = "0x8")]
	[Token(Token = "0x6000276")]
	public DebugLogHandler() { }

	[Address(RVA = "0x19F943C", Offset = "0x19F943C", Length = "0x1B4")]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x6000271")]
	internal static void Internal_Log(LogType level, LogOption options, string msg, object obj) { }

	[Address(RVA = "0x19F95F0", Offset = "0x19F95F0", Length = "0x5C")]
	[Token(Token = "0x6000277")]
	private static void Internal_Log_Injected(LogType level, LogOption options, ref ManagedSpanWrapper msg, IntPtr obj) { }

	[Address(RVA = "0x19F964C", Offset = "0x19F964C", Length = "0x8C")]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x6000272")]
	internal static void Internal_LogException(Exception ex, object obj) { }

	[Address(RVA = "0x19F96D8", Offset = "0x19F96D8", Length = "0x44")]
	[Token(Token = "0x6000278")]
	private static void Internal_LogException_Injected(Exception ex, IntPtr obj) { }

	[Address(RVA = "0x19F9798", Offset = "0x19F9798", Length = "0x5C")]
	[Token(Token = "0x6000275")]
	public override void LogException(Exception exception, object context) { }

	[Address(RVA = "0x19F971C", Offset = "0x19F971C", Length = "0x3C")]
	[Token(Token = "0x6000273")]
	public override void LogFormat(LogType logType, object context, string format, Object[] args) { }

	[Address(RVA = "0x19F9758", Offset = "0x19F9758", Length = "0x40")]
	[Token(Token = "0x6000274")]
	public void LogFormat(LogType logType, LogOption logOptions, object context, string format, Object[] args) { }

}

