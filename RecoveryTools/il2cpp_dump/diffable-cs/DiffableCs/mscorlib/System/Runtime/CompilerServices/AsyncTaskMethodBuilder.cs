namespace System.Runtime.CompilerServices;

[Token(Token = "0x200046F")]
public struct AsyncTaskMethodBuilder
{
	[Token(Token = "0x40011C8")]
	private static readonly Task<VoidTaskResult> s_cachedCompleted; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011C9")]
	private AsyncTaskMethodBuilder<VoidTaskResult> m_builder; //Field offset: 0x0

	[Token(Token = "0x17000408")]
	public Task Task
	{
		[Address(RVA = "0x11DBD18", Offset = "0x11DBD18", Length = "0x6C")]
		[Token(Token = "0x6002061")]
		 get { } //Length: 108
	}

	[Address(RVA = "0x11DBEA4", Offset = "0x11DBEA4", Length = "0x78")]
	[Token(Token = "0x6002064")]
	private static AsyncTaskMethodBuilder() { }

	[Address(RVA = "0xF014AC", Offset = "0xF014AC", Length = "0x7C")]
	[Token(Token = "0x6002060")]
	public void AwaitUnsafeOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	[Address(RVA = "0x11DBC90", Offset = "0x11DBC90", Length = "0xC")]
	[Token(Token = "0x600205D")]
	public static AsyncTaskMethodBuilder Create() { }

	[Address(RVA = "0x11DBD18", Offset = "0x11DBD18", Length = "0x6C")]
	[Token(Token = "0x6002061")]
	public Task get_Task() { }

	[Address(RVA = "0x11DBE28", Offset = "0x11DBE28", Length = "0x7C")]
	[Token(Token = "0x6002063")]
	public void SetException(Exception exception) { }

	[Address(RVA = "0x11DBD84", Offset = "0x11DBD84", Length = "0xA4")]
	[Token(Token = "0x6002062")]
	public void SetResult() { }

	[Address(RVA = "0x11DBC9C", Offset = "0x11DBC9C", Length = "0x7C")]
	[Token(Token = "0x600205F")]
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	[Address(RVA = "0xF01528", Offset = "0xF01528", Length = "0x23C")]
	[DebuggerStepThrough]
	[Token(Token = "0x600205E")]
	public void Start(ref TStateMachine stateMachine) { }

}

