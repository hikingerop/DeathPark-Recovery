namespace System.Runtime.CompilerServices;

[IsReadOnly]
[Token(Token = "0x2000468")]
public struct TaskAwaiter : ICriticalNotifyCompletion
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011BE")]
	private readonly Task<TResult> m_task; //Field offset: 0x0

	[Token(Token = "0x17000404")]
	public bool IsCompleted
	{
		[Address(RVA = "0x106067C", Offset = "0x106067C", Length = "0x18")]
		[Token(Token = "0x6002044")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1060674", Offset = "0x1060674", Length = "0x8")]
	[Token(Token = "0x6002043")]
	internal TaskAwaiter`1(Task<TResult> task) { }

	[Address(RVA = "0x106067C", Offset = "0x106067C", Length = "0x18")]
	[Token(Token = "0x6002044")]
	public bool get_IsCompleted() { }

	[Address(RVA = "0x10606A8", Offset = "0x10606A8", Length = "0x118")]
	[StackTraceHidden]
	[Token(Token = "0x6002046")]
	public TResult GetResult() { }

	[Address(RVA = "0x1060694", Offset = "0x1060694", Length = "0x14")]
	[Token(Token = "0x6002045")]
	public override void UnsafeOnCompleted(Action continuation) { }

}

