namespace System.Threading.Tasks;

[DebuggerDisplay("Id = {Id}, Status = {Status}, Method = {DebuggerDisplayMethodDescription}, Result = {DebuggerDisplayResultDescription}")]
[DebuggerTypeProxy(typeof(SystemThreadingTasks_FutureDebugView`1))]
[Token(Token = "0x2000234")]
public class Task : Task
{
	[Token(Token = "0x4000A13")]
	private static TaskFactory<TResult> s_defaultFactory; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A12")]
	internal TResult m_result; //Field offset: 0x0

	[Token(Token = "0x170001D0")]
	public static TaskFactory<TResult> Factory
	{
		[Address(RVA = "0x1062AF4", Offset = "0x1062AF4", Length = "0x124")]
		[Token(Token = "0x600134D")]
		 get { } //Length: 292
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x170001CE")]
	public TResult Result
	{
		[Address(RVA = "0x10628BC", Offset = "0x10628BC", Length = "0x144")]
		[Token(Token = "0x600134A")]
		 get { } //Length: 324
	}

	[Token(Token = "0x170001CF")]
	internal TResult ResultOnSuccess
	{
		[Address(RVA = "0x1062A00", Offset = "0x1062A00", Length = "0x3C")]
		[Token(Token = "0x600134B")]
		internal get { } //Length: 60
	}

	[Address(RVA = "0x1061EBC", Offset = "0x1061EBC", Length = "0x58")]
	[Token(Token = "0x600133F")]
	internal Task`1() { }

	[Address(RVA = "0x1061F14", Offset = "0x1061F14", Length = "0x74")]
	[Token(Token = "0x6001340")]
	internal Task`1(object state, TaskCreationOptions options) { }

	[Address(RVA = "0x1061F88", Offset = "0x1061F88", Length = "0x11C")]
	[Token(Token = "0x6001341")]
	internal Task`1(TResult result) { }

	[Address(RVA = "0x10620A4", Offset = "0x10620A4", Length = "0x134")]
	[Token(Token = "0x6001342")]
	internal Task`1(bool canceled, TResult result, TaskCreationOptions creationOptions, CancellationToken ct) { }

	[Address(RVA = "0x10621D8", Offset = "0x10621D8", Length = "0xA8")]
	[Token(Token = "0x6001343")]
	public Task`1(Func<Object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions) { }

	[Address(RVA = "0x1062280", Offset = "0x1062280", Length = "0xB0")]
	[Token(Token = "0x6001344")]
	internal Task`1(Func<TResult> valueSelector, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	[Address(RVA = "0x1062330", Offset = "0x1062330", Length = "0xB0")]
	[Token(Token = "0x6001345")]
	internal Task`1(Delegate valueSelector, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	[Address(RVA = "0x1062D50", Offset = "0x1062D50", Length = "0x3C")]
	[Token(Token = "0x6001350")]
	public ConfiguredTaskAwaitable<TResult> ConfigureAwait(bool continueOnCapturedContext) { }

	[Address(RVA = "0xEEF514", Offset = "0xEEF514", Length = "0x80")]
	[Token(Token = "0x6001353")]
	public Task<TNewResult> ContinueWith(Func<Task`1<TResult>, TNewResult> continuationFunction) { }

	[Address(RVA = "0x1062DA4", Offset = "0x1062DA4", Length = "0x16C")]
	[Token(Token = "0x6001352")]
	internal Task ContinueWith(Action<Task`1<TResult>> continuationAction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }

	[Address(RVA = "0x1062D8C", Offset = "0x1062D8C", Length = "0x18")]
	[Token(Token = "0x6001351")]
	public Task ContinueWith(Action<Task`1<TResult>> continuationAction, TaskScheduler scheduler) { }

	[Address(RVA = "0xEEF620", Offset = "0xEEF620", Length = "0x168")]
	[Token(Token = "0x6001355")]
	internal Task<TNewResult> ContinueWith(Func<Task`1<TResult>, TNewResult> continuationFunction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions) { }

	[Address(RVA = "0xEEF594", Offset = "0xEEF594", Length = "0x8C")]
	[Token(Token = "0x6001354")]
	public Task<TNewResult> ContinueWith(Func<Task`1<TResult>, TNewResult> continuationFunction, TaskContinuationOptions continuationOptions) { }

	[Address(RVA = "0x10627A0", Offset = "0x10627A0", Length = "0x11C")]
	[Token(Token = "0x6001349")]
	internal void DangerousSetResult(TResult result) { }

	[Address(RVA = "0x1062AF4", Offset = "0x1062AF4", Length = "0x124")]
	[Token(Token = "0x600134D")]
	public static TaskFactory<TResult> get_Factory() { }

	[Address(RVA = "0x10628BC", Offset = "0x10628BC", Length = "0x144")]
	[Token(Token = "0x600134A")]
	public TResult get_Result() { }

	[Address(RVA = "0x1062A00", Offset = "0x1062A00", Length = "0x3C")]
	[Token(Token = "0x600134B")]
	internal TResult get_ResultOnSuccess() { }

	[Address(RVA = "0x1062D4C", Offset = "0x1062D4C", Length = "0x4")]
	[Token(Token = "0x600134F")]
	public TaskAwaiter<TResult> GetAwaiter() { }

	[Address(RVA = "0x1062A3C", Offset = "0x1062A3C", Length = "0xB8")]
	[Token(Token = "0x600134C")]
	internal TResult GetResultCore(bool waitCompletionNotification) { }

	[Address(RVA = "0x1062C18", Offset = "0x1062C18", Length = "0x134")]
	[Token(Token = "0x600134E")]
	internal virtual void InnerInvoke() { }

	[Address(RVA = "0x106250C", Offset = "0x106250C", Length = "0x144")]
	[Token(Token = "0x6001347")]
	internal static Task<TResult> StartNew(Task parent, Func<Object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	[Address(RVA = "0x10623E0", Offset = "0x10623E0", Length = "0x12C")]
	[Token(Token = "0x6001346")]
	internal static Task<TResult> StartNew(Task parent, Func<TResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler) { }

	[Address(RVA = "0x1062650", Offset = "0x1062650", Length = "0x150")]
	[Token(Token = "0x6001348")]
	internal bool TrySetResult(TResult result) { }

}

