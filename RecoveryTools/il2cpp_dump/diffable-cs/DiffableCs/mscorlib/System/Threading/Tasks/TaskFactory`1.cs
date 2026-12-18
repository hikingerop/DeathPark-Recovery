namespace System.Threading.Tasks;

[Token(Token = "0x2000236")]
public class TaskFactory
{
	[CompilerGenerated]
	[Token(Token = "0x2000238")]
	private sealed class <>c__DisplayClass35_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A1B")]
		public Func<IAsyncResult, TResult> endFunction; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A1C")]
		public Action<IAsyncResult> endAction; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A1D")]
		public Task<TResult> promise; //Field offset: 0x0

		[Address(RVA = "0xF6EDC8", Offset = "0xF6EDC8", Length = "0x8")]
		[Token(Token = "0x6001363")]
		public <>c__DisplayClass35_0() { }

		[Address(RVA = "0xF6EDD0", Offset = "0xF6EDD0", Length = "0xE4")]
		[Token(Token = "0x6001364")]
		internal void <FromAsyncImpl>b__0(IAsyncResult iar) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000239")]
	private sealed class <>c__DisplayClass38_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A1E")]
		public Func<IAsyncResult, TResult> endFunction; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A1F")]
		public Action<IAsyncResult> endAction; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A20")]
		public Task<TResult> promise; //Field offset: 0x0

		[Address(RVA = "0xF6EEB4", Offset = "0xF6EEB4", Length = "0x8")]
		[Token(Token = "0x6001365")]
		public <>c__DisplayClass38_0`1() { }

		[Address(RVA = "0xF6EEBC", Offset = "0xF6EEBC", Length = "0xE4")]
		[Token(Token = "0x6001366")]
		internal void <FromAsyncImpl>b__0(IAsyncResult iar) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200023A")]
	private sealed class <>c__DisplayClass41_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A21")]
		public Func<IAsyncResult, TResult> endFunction; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A22")]
		public Action<IAsyncResult> endAction; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A23")]
		public Task<TResult> promise; //Field offset: 0x0

		[Address(RVA = "0xF6F130", Offset = "0xF6F130", Length = "0x8")]
		[Token(Token = "0x6001367")]
		public <>c__DisplayClass41_0`2() { }

		[Address(RVA = "0xF6F138", Offset = "0xF6F138", Length = "0xE4")]
		[Token(Token = "0x6001368")]
		internal void <FromAsyncImpl>b__0(IAsyncResult iar) { }

	}

	[Token(Token = "0x2000237")]
	private sealed class FromAsyncTrimPromise : Task<TResult>
	{
		[Token(Token = "0x4000A18")]
		internal static readonly AsyncCallback s_completeFromAsyncResult; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A19")]
		private TInstance m_thisRef; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A1A")]
		private Func<TInstance, IAsyncResult, TResult> m_endMethod; //Field offset: 0x0

		[Address(RVA = "0xFEF850", Offset = "0xFEF850", Length = "0xE8")]
		[Token(Token = "0x6001362")]
		private static FromAsyncTrimPromise`1() { }

		[Address(RVA = "0xFEF21C", Offset = "0xFEF21C", Length = "0x94")]
		[Token(Token = "0x600135F")]
		internal FromAsyncTrimPromise`1(TInstance thisRef, Func<TInstance, IAsyncResult, TResult> endMethod) { }

		[Address(RVA = "0xFEF5AC", Offset = "0xFEF5AC", Length = "0x2A4")]
		[Token(Token = "0x6001361")]
		internal void Complete(TInstance thisRef, Func<TInstance, IAsyncResult, TResult> endMethod, IAsyncResult asyncResult, bool requiresSynchronization) { }

		[Address(RVA = "0xFEF2B0", Offset = "0xFEF2B0", Length = "0x2FC")]
		[Token(Token = "0x6001360")]
		internal static void CompleteFromAsyncResult(IAsyncResult asyncResult) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A14")]
	private CancellationToken m_defaultCancellationToken; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A15")]
	private TaskScheduler m_defaultScheduler; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A16")]
	private TaskCreationOptions m_defaultCreationOptions; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A17")]
	private TaskContinuationOptions m_defaultContinuationOptions; //Field offset: 0x0

	[Address(RVA = "0x1060C60", Offset = "0x1060C60", Length = "0x14")]
	[Token(Token = "0x6001356")]
	public TaskFactory`1() { }

	[Address(RVA = "0x1060C74", Offset = "0x1060C74", Length = "0x58")]
	[Token(Token = "0x6001357")]
	public TaskFactory`1(CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskContinuationOptions continuationOptions, TaskScheduler scheduler) { }

	[Address(RVA = "0x1060FAC", Offset = "0x1060FAC", Length = "0x20")]
	[Token(Token = "0x6001359")]
	public Task<TResult> FromAsync(Func<AsyncCallback, Object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endMethod, object state) { }

	[Address(RVA = "0xEEE490", Offset = "0xEEE490", Length = "0x118")]
	[Token(Token = "0x600135B")]
	public Task<TResult> FromAsync(Func<TArg1, AsyncCallback, Object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endMethod, TArg1 arg1, object state) { }

	[Address(RVA = "0x1060CCC", Offset = "0x1060CCC", Length = "0x2E0")]
	[Token(Token = "0x6001358")]
	private static void FromAsyncCoreLogic(IAsyncResult iar, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, Task<TResult> promise, bool requiresSynchronization) { }

	[Address(RVA = "0x1060FCC", Offset = "0x1060FCC", Length = "0x63C")]
	[Token(Token = "0x600135A")]
	internal static Task<TResult> FromAsyncImpl(Func<AsyncCallback, Object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, object state, TaskCreationOptions creationOptions) { }

	[Address(RVA = "0xEEE5A8", Offset = "0xEEE5A8", Length = "0x674")]
	[Token(Token = "0x600135C")]
	internal static Task<TResult> FromAsyncImpl(Func<TArg1, AsyncCallback, Object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, TArg1 arg1, object state, TaskCreationOptions creationOptions) { }

	[Address(RVA = "0xEEEC1C", Offset = "0xEEEC1C", Length = "0x6C4")]
	[Token(Token = "0x600135D")]
	internal static Task<TResult> FromAsyncImpl(Func<TArg1, TArg2, AsyncCallback, Object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, TArg1 arg1, TArg2 arg2, object state, TaskCreationOptions creationOptions) { }

	[Address(RVA = "0xEEF2E0", Offset = "0xEEF2E0", Length = "0x234")]
	[Token(Token = "0x600135E")]
	internal static Task<TResult> FromAsyncTrim(TInstance thisRef, TArgs args, Func<TInstance, TArgs, AsyncCallback, Object, IAsyncResult> beginMethod, Func<TInstance, IAsyncResult, TResult> endMethod) { }

}

