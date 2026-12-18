namespace System.Threading.Tasks;

[Extension]
[Token(Token = "0x2000233")]
internal static class DebuggerSupport
{
	[Token(Token = "0x4000A10")]
	private static readonly LowLevelDictionary<Int32, Task> s_activeTasks; //Field offset: 0x0
	[Token(Token = "0x4000A11")]
	private static readonly object s_activeTasksLock; //Field offset: 0x8

	[Token(Token = "0x170001CD")]
	public static bool LoggingOn
	{
		[Address(RVA = "0x1309094", Offset = "0x1309094", Length = "0x8")]
		[Token(Token = "0x6001334")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x130952C", Offset = "0x130952C", Length = "0xC0")]
	[Token(Token = "0x600133E")]
	private static DebuggerSupport() { }

	[Address(RVA = "0x13090B0", Offset = "0x13090B0", Length = "0x94")]
	[Token(Token = "0x600133A")]
	public static void AddToActiveTasks(Task task) { }

	[Address(RVA = "0x1309144", Offset = "0x1309144", Length = "0x164")]
	[Token(Token = "0x600133B")]
	private static void AddToActiveTasksNonInlined(Task task) { }

	[Address(RVA = "0x1309094", Offset = "0x1309094", Length = "0x8")]
	[Token(Token = "0x6001334")]
	public static bool get_LoggingOn() { }

	[Address(RVA = "0x1309338", Offset = "0x1309338", Length = "0x94")]
	[Token(Token = "0x600133C")]
	public static void RemoveFromActiveTasks(Task task) { }

	[Address(RVA = "0x13093CC", Offset = "0x13093CC", Length = "0x160")]
	[Token(Token = "0x600133D")]
	private static void RemoveFromActiveTasksNonInlined(Task task) { }

	[Address(RVA = "0x13090A0", Offset = "0x13090A0", Length = "0x4")]
	[Token(Token = "0x6001336")]
	public static void TraceOperationCompletion(CausalityTraceLevel traceLevel, Task task, AsyncStatus status) { }

	[Address(RVA = "0x130909C", Offset = "0x130909C", Length = "0x4")]
	[Token(Token = "0x6001335")]
	public static void TraceOperationCreation(CausalityTraceLevel traceLevel, Task task, string operationName, ulong relatedContext) { }

	[Address(RVA = "0x13090A4", Offset = "0x13090A4", Length = "0x4")]
	[Token(Token = "0x6001337")]
	public static void TraceOperationRelation(CausalityTraceLevel traceLevel, Task task, CausalityRelation relation) { }

	[Address(RVA = "0x13090AC", Offset = "0x13090AC", Length = "0x4")]
	[Token(Token = "0x6001339")]
	public static void TraceSynchronousWorkCompletion(CausalityTraceLevel traceLevel, CausalitySynchronousWork work) { }

	[Address(RVA = "0x13090A8", Offset = "0x13090A8", Length = "0x4")]
	[Token(Token = "0x6001338")]
	public static void TraceSynchronousWorkStart(CausalityTraceLevel traceLevel, Task task, CausalitySynchronousWork work) { }

}

