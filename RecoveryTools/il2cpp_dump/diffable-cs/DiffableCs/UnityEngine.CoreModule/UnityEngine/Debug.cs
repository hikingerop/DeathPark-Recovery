namespace UnityEngine;

[NativeHeader("Runtime/Diagnostics/Validation.h")]
[NativeHeader("Runtime/Diagnostics/IntegrityCheck.h")]
[NativeHeader("Runtime/Export/Debug/Debug.bindings.h")]
[Token(Token = "0x20000A0")]
public class Debug
{
	[Token(Token = "0x40001E2")]
	internal static readonly ILogger s_DefaultLogger; //Field offset: 0x0
	[Token(Token = "0x40001E3")]
	internal static ILogger s_Logger; //Field offset: 0x8

	[Token(Token = "0x1700007B")]
	public static bool isDebugBuild
	{
		[Address(RVA = "0x19FAF28", Offset = "0x19FAF28", Length = "0x28")]
		[Token(Token = "0x6000291")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700007A")]
	public static ILogger unityLogger
	{
		[Address(RVA = "0x19F97FC", Offset = "0x19F97FC", Length = "0x58")]
		[Token(Token = "0x6000279")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x19FB4A4", Offset = "0x19FB4A4", Length = "0xDC")]
	[Token(Token = "0x6000294")]
	private static Debug() { }

	[Address(RVA = "0x19FABEC", Offset = "0x19FABEC", Length = "0x11C")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x600028E")]
	public static void Assert(bool condition, string message) { }

	[Address(RVA = "0x19FAABC", Offset = "0x19FAABC", Length = "0x130")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x600028D")]
	public static void Assert(bool condition) { }

	[Address(RVA = "0x19F9CD4", Offset = "0x19F9CD4", Length = "0x28")]
	[FreeFunction("PauseEditor")]
	[Token(Token = "0x600027F")]
	public static void Break() { }

	[Address(RVA = "0x19FAF50", Offset = "0x19FAF50", Length = "0x330")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000292")]
	internal static bool CallOverridenDebugHandler(Exception exception, object obj) { }

	[Address(RVA = "0x19F9854", Offset = "0x19F9854", Length = "0xE0")]
	[ExcludeFromDocs]
	[Token(Token = "0x600027A")]
	public static void DrawLine(Vector3 start, Vector3 end, Color color) { }

	[Address(RVA = "0x19F9934", Offset = "0x19F9934", Length = "0xB4")]
	[FreeFunction("DebugDrawLine", IsThreadSafe = True)]
	[Token(Token = "0x600027B")]
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration, bool depthTest) { }

	[Address(RVA = "0x19F99E8", Offset = "0x19F99E8", Length = "0x6C")]
	[Token(Token = "0x6000295")]
	private static void DrawLine_Injected(in Vector3 start, in Vector3 end, in Color color, float duration, bool depthTest) { }

	[Address(RVA = "0x19F9A54", Offset = "0x19F9A54", Length = "0xE0")]
	[ExcludeFromDocs]
	[Token(Token = "0x600027C")]
	public static void DrawRay(Vector3 start, Vector3 dir, Color color) { }

	[Address(RVA = "0x19F9C24", Offset = "0x19F9C24", Length = "0xB0")]
	[ExcludeFromDocs]
	[Token(Token = "0x600027D")]
	public static void DrawRay(Vector3 start, Vector3 dir) { }

	[Address(RVA = "0x19F9B34", Offset = "0x19F9B34", Length = "0xF0")]
	[Token(Token = "0x600027E")]
	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration, bool depthTest) { }

	[Address(RVA = "0x19F9CFC", Offset = "0x19F9CFC", Length = "0x1B0")]
	[ThreadSafe]
	[Token(Token = "0x6000280")]
	public static int ExtractStackTraceNoAlloc(Byte* buffer, int bufferMax, string projectFolder) { }

	[Address(RVA = "0x19F9EAC", Offset = "0x19F9EAC", Length = "0x54")]
	[Token(Token = "0x6000296")]
	private static int ExtractStackTraceNoAlloc_Injected(Byte* buffer, int bufferMax, ref ManagedSpanWrapper projectFolder) { }

	[Address(RVA = "0x19FAF28", Offset = "0x19FAF28", Length = "0x28")]
	[Token(Token = "0x6000291")]
	public static bool get_isDebugBuild() { }

	[Address(RVA = "0x19F97FC", Offset = "0x19F97FC", Length = "0x58")]
	[Token(Token = "0x6000279")]
	public static ILogger get_unityLogger() { }

	[Address(RVA = "0x19FB280", Offset = "0x19FB280", Length = "0x224")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000293")]
	internal static bool IsLoggingEnabled() { }

	[Address(RVA = "0x19F9F00", Offset = "0x19F9F00", Length = "0x108")]
	[Token(Token = "0x6000281")]
	public static void Log(object message) { }

	[Address(RVA = "0x19FAD08", Offset = "0x19FAD08", Length = "0x108")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x600028F")]
	public static void LogAssertion(object message) { }

	[Address(RVA = "0x19FAE10", Offset = "0x19FAE10", Length = "0x118")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000290")]
	public static void LogAssertionFormat(string format, Object[] args) { }

	[Address(RVA = "0x19FA424", Offset = "0x19FA424", Length = "0x118")]
	[Token(Token = "0x6000284")]
	public static void LogError(object message, object context) { }

	[Address(RVA = "0x19FA31C", Offset = "0x19FA31C", Length = "0x108")]
	[Token(Token = "0x6000283")]
	public static void LogError(object message) { }

	[Address(RVA = "0x19FA53C", Offset = "0x19FA53C", Length = "0x118")]
	[Token(Token = "0x6000285")]
	public static void LogErrorFormat(string format, Object[] args) { }

	[Address(RVA = "0x19FA654", Offset = "0x19FA654", Length = "0x11C")]
	[Token(Token = "0x6000286")]
	public static void LogErrorFormat(object context, string format, Object[] args) { }

	[Address(RVA = "0x19F0FD4", Offset = "0x19F0FD4", Length = "0x114")]
	[Token(Token = "0x6000288")]
	public static void LogException(Exception exception, object context) { }

	[Address(RVA = "0x19F4CCC", Offset = "0x19F4CCC", Length = "0x108")]
	[Token(Token = "0x6000287")]
	public static void LogException(Exception exception) { }

	[Address(RVA = "0x19FA008", Offset = "0x19FA008", Length = "0x314")]
	[Token(Token = "0x6000282")]
	public static void LogFormat(LogType logType, LogOption logOptions, object context, string format, Object[] args) { }

	[Address(RVA = "0x19F8A24", Offset = "0x19F8A24", Length = "0x108")]
	[Token(Token = "0x6000289")]
	public static void LogWarning(object message) { }

	[Address(RVA = "0x19FA770", Offset = "0x19FA770", Length = "0x118")]
	[Token(Token = "0x600028A")]
	public static void LogWarning(object message, object context) { }

	[Address(RVA = "0x19FA888", Offset = "0x19FA888", Length = "0x118")]
	[Token(Token = "0x600028B")]
	public static void LogWarningFormat(string format, Object[] args) { }

	[Address(RVA = "0x19FA9A0", Offset = "0x19FA9A0", Length = "0x11C")]
	[Token(Token = "0x600028C")]
	public static void LogWarningFormat(object context, string format, Object[] args) { }

}

