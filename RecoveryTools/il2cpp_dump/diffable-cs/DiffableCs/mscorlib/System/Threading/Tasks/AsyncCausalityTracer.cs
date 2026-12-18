namespace System.Threading.Tasks;

[FriendAccessAllowed]
[Token(Token = "0x2000266")]
internal static class AsyncCausalityTracer
{

	[FriendAccessAllowed]
	[Token(Token = "0x170001FD")]
	internal static bool LoggingOn
	{
		[Address(RVA = "0x1310E7C", Offset = "0x1310E7C", Length = "0x8")]
		[FriendAccessAllowed]
		[Token(Token = "0x6001480")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1310E7C", Offset = "0x1310E7C", Length = "0x8")]
	[FriendAccessAllowed]
	[Token(Token = "0x6001480")]
	internal static bool get_LoggingOn() { }

	[Address(RVA = "0x13146A0", Offset = "0x13146A0", Length = "0x4")]
	[FriendAccessAllowed]
	[Token(Token = "0x6001482")]
	internal static void TraceOperationCompletion(CausalityTraceLevel traceLevel, int taskId, AsyncCausalityStatus status) { }

	[Address(RVA = "0x131469C", Offset = "0x131469C", Length = "0x4")]
	[FriendAccessAllowed]
	[Token(Token = "0x6001481")]
	internal static void TraceOperationCreation(CausalityTraceLevel traceLevel, int taskId, string operationName, ulong relatedContext) { }

	[Address(RVA = "0x1310E84", Offset = "0x1310E84", Length = "0x4")]
	[Token(Token = "0x6001484")]
	internal static void TraceSynchronousWorkCompletion(CausalityTraceLevel traceLevel, CausalitySynchronousWork work) { }

	[Address(RVA = "0x13146A4", Offset = "0x13146A4", Length = "0x4")]
	[Token(Token = "0x6001483")]
	internal static void TraceSynchronousWorkStart(CausalityTraceLevel traceLevel, int taskId, CausalitySynchronousWork work) { }

}

