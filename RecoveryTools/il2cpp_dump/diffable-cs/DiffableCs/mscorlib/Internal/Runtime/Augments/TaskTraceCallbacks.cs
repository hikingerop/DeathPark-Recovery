namespace Internal.Runtime.Augments;

[Token(Token = "0x2000060")]
internal abstract class TaskTraceCallbacks
{

	[Token(Token = "0x17000033")]
	public abstract bool Enabled
	{
		[Token(Token = "0x60001F4")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60001F4")]
	public abstract bool get_Enabled() { }

	[Token(Token = "0x60001F8")]
	public abstract void TaskScheduled(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID, int CreatingTaskID, int TaskCreationOptions) { }

	[Token(Token = "0x60001F5")]
	public abstract void TaskWaitBegin_Asynchronous(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID) { }

	[Token(Token = "0x60001F6")]
	public abstract void TaskWaitBegin_Synchronous(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID) { }

	[Token(Token = "0x60001F7")]
	public abstract void TaskWaitEnd(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID) { }

}

