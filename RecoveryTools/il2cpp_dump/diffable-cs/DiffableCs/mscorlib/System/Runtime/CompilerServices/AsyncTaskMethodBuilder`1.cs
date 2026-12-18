namespace System.Runtime.CompilerServices;

[Token(Token = "0x2000470")]
public struct AsyncTaskMethodBuilder
{
	[Token(Token = "0x40011CA")]
	internal static readonly Task<TResult> s_defaultResultTask; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011CB")]
	private AsyncMethodBuilderCore m_coreState; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011CC")]
	private Task<TResult> m_task; //Field offset: 0x0

	[Token(Token = "0x17000409")]
	public Task<TResult> Task
	{
		[Address(RVA = "0xF8C550", Offset = "0xF8C550", Length = "0x8C")]
		[Token(Token = "0x6002069")]
		 get { } //Length: 140
	}

	[Address(RVA = "0xF8DB58", Offset = "0xF8DB58", Length = "0x1A8")]
	[Token(Token = "0x600206E")]
	private static AsyncTaskMethodBuilder`1() { }

	[Address(RVA = "0xEEBEE0", Offset = "0xEEBEE0", Length = "0x310")]
	[Token(Token = "0x6002068")]
	public void AwaitUnsafeOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	[Address(RVA = "0xF8C53C", Offset = "0xF8C53C", Length = "0xC")]
	[Token(Token = "0x6002065")]
	public static AsyncTaskMethodBuilder<TResult> Create() { }

	[Address(RVA = "0xF8C550", Offset = "0xF8C550", Length = "0x8C")]
	[Token(Token = "0x6002069")]
	public Task<TResult> get_Task() { }

	[Address(RVA = "0xF8CC0C", Offset = "0xF8CC0C", Length = "0xF4C")]
	[Token(Token = "0x600206D")]
	internal static Task<TResult> GetTaskForResult(TResult result) { }

	[Address(RVA = "0xF8CA7C", Offset = "0xF8CA7C", Length = "0x190")]
	[Token(Token = "0x600206C")]
	public void SetException(Exception exception) { }

	[Address(RVA = "0xF8C5DC", Offset = "0xF8C5DC", Length = "0x338")]
	[Token(Token = "0x600206A")]
	public void SetResult(TResult result) { }

	[Address(RVA = "0xF8C914", Offset = "0xF8C914", Length = "0x168")]
	[Token(Token = "0x600206B")]
	internal void SetResult(Task<TResult> completedTask) { }

	[Address(RVA = "0xF8C548", Offset = "0xF8C548", Length = "0x8")]
	[Token(Token = "0x6002067")]
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	[Address(RVA = "0xEEC1F0", Offset = "0xEEC1F0", Length = "0x23C")]
	[DebuggerStepThrough]
	[Token(Token = "0x6002066")]
	public void Start(ref TStateMachine stateMachine) { }

}

