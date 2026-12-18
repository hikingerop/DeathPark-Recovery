namespace System.Threading.Tasks;

[Token(Token = "0x2000259")]
public class TaskFactory
{
	[Token(Token = "0x200025A")]
	public sealed class CompleteOnInvokePromise : Task<Task>, ITaskCompletionAction
	{
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000A96")]
		private IList<Task> _tasks; //Field offset: 0x58

		[Token(Token = "0x170001F6")]
		public override bool InvokeMayRunArbitraryCode
		{
			[Address(RVA = "0x1313CC0", Offset = "0x1313CC0", Length = "0x8")]
			[Token(Token = "0x600145E")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1313980", Offset = "0x1313980", Length = "0x114")]
		[Token(Token = "0x600145C")]
		public CompleteOnInvokePromise(IList<Task> tasks) { }

		[Address(RVA = "0x1313CC0", Offset = "0x1313CC0", Length = "0x8")]
		[Token(Token = "0x600145E")]
		public override bool get_InvokeMayRunArbitraryCode() { }

		[Address(RVA = "0x1313A94", Offset = "0x1313A94", Length = "0x22C")]
		[Token(Token = "0x600145D")]
		public override void Invoke(Task completingTask) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A92")]
	private readonly CancellationToken m_defaultCancellationToken; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A93")]
	private readonly TaskScheduler m_defaultScheduler; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A94")]
	private readonly TaskCreationOptions m_defaultCreationOptions; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000A95")]
	private readonly TaskContinuationOptions m_defaultContinuationOptions; //Field offset: 0x24

	[Address(RVA = "0x1311174", Offset = "0x1311174", Length = "0x14")]
	[Token(Token = "0x600144E")]
	public TaskFactory() { }

	[Address(RVA = "0x13135D4", Offset = "0x13135D4", Length = "0x50")]
	[Token(Token = "0x600144F")]
	public TaskFactory(CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskContinuationOptions continuationOptions, TaskScheduler scheduler) { }

	[Address(RVA = "0x1313720", Offset = "0x1313720", Length = "0x5C")]
	[Token(Token = "0x6001450")]
	internal static void CheckCreationOptions(TaskCreationOptions creationOptions) { }

	[Address(RVA = "0x1313898", Offset = "0x1313898", Length = "0xE8")]
	[Token(Token = "0x6001459")]
	internal static void CheckFromAsyncOptions(TaskCreationOptions creationOptions, bool hasBeginMethod) { }

	[Address(RVA = "0x1313624", Offset = "0x1313624", Length = "0xFC")]
	[Token(Token = "0x600145B")]
	internal static void CheckMultiTaskContinuationOptions(TaskContinuationOptions continuationOptions) { }

	[Address(RVA = "0x131055C", Offset = "0x131055C", Length = "0x238")]
	[Token(Token = "0x600145A")]
	internal static Task<Task> CommonCWAnyLogic(IList<Task> tasks) { }

	[Address(RVA = "0xF56058", Offset = "0xF56058", Length = "0x114")]
	[Token(Token = "0x6001455")]
	public Task FromAsync(Func<TArg1, AsyncCallback, Object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TArg1 arg1, object state) { }

	[Address(RVA = "0xF5616C", Offset = "0xF5616C", Length = "0x114")]
	[Token(Token = "0x6001456")]
	public Task FromAsync(Func<TArg1, AsyncCallback, Object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TArg1 arg1, object state, TaskCreationOptions creationOptions) { }

	[Address(RVA = "0xF56280", Offset = "0xF56280", Length = "0x188")]
	[Token(Token = "0x6001457")]
	public Task FromAsync(Func<TArg1, TArg2, AsyncCallback, Object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TArg1 arg1, TArg2 arg2, object state) { }

	[Address(RVA = "0xF56408", Offset = "0xF56408", Length = "0x188")]
	[Token(Token = "0x6001458")]
	public Task FromAsync(Func<TArg1, TArg2, AsyncCallback, Object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TArg1 arg1, TArg2 arg2, object state, TaskCreationOptions creationOptions) { }

	[Address(RVA = "0x131377C", Offset = "0x131377C", Length = "0x8C")]
	[Token(Token = "0x6001451")]
	public Task StartNew(Action action, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }

	[Address(RVA = "0x1313808", Offset = "0x1313808", Length = "0x90")]
	[Token(Token = "0x6001452")]
	public Task StartNew(Action<Object> action, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }

	[Address(RVA = "0xF56590", Offset = "0xF56590", Length = "0x94")]
	[Token(Token = "0x6001453")]
	public Task<TResult> StartNew(Func<TResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }

	[Address(RVA = "0xF56624", Offset = "0xF56624", Length = "0xA4")]
	[Token(Token = "0x6001454")]
	public Task<TResult> StartNew(Func<Object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }

}

