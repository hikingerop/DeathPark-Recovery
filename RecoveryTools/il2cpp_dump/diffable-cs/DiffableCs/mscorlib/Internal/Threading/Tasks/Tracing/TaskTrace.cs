namespace Internal.Threading.Tasks.Tracing;

[Token(Token = "0x200005E")]
internal static class TaskTrace
{
	[Token(Token = "0x400018F")]
	private static TaskTraceCallbacks s_callbacks; //Field offset: 0x0

	[Token(Token = "0x17000032")]
	public static bool Enabled
	{
		[Address(RVA = "0x114115C", Offset = "0x114115C", Length = "0x60")]
		[Token(Token = "0x60001EF")]
		 get { } //Length: 96
	}

	[Address(RVA = "0x114115C", Offset = "0x114115C", Length = "0x60")]
	[Token(Token = "0x60001EF")]
	public static bool get_Enabled() { }

	[Address(RVA = "0x1141348", Offset = "0x1141348", Length = "0xA0")]
	[Token(Token = "0x60001F3")]
	public static void TaskScheduled(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID, int CreatingTaskID, int TaskCreationOptions) { }

	[Address(RVA = "0x11411BC", Offset = "0x11411BC", Length = "0x84")]
	[Token(Token = "0x60001F0")]
	public static void TaskWaitBegin_Asynchronous(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID) { }

	[Address(RVA = "0x1141240", Offset = "0x1141240", Length = "0x84")]
	[Token(Token = "0x60001F1")]
	public static void TaskWaitBegin_Synchronous(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID) { }

	[Address(RVA = "0x11412C4", Offset = "0x11412C4", Length = "0x84")]
	[Token(Token = "0x60001F2")]
	public static void TaskWaitEnd(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID) { }

}

