namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000011")]
internal class TaskQueue
{
	[CompilerGenerated]
	[Token(Token = "0x2000012")]
	private struct <Enqueue>d__2 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000019")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Nullable(0)]
		[Token(Token = "0x400001A")]
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Nullable(0)]
		[Token(Token = "0x400001B")]
		public TaskQueue <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		[Token(Token = "0x400001C")]
		public Func<Task`1<T>> taskGenerator; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001D")]
		private TaskAwaiter <>u__1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Nullable(0)]
		[Token(Token = "0x400001E")]
		private TaskAwaiter<T> <>u__2; //Field offset: 0x0

		[Address(RVA = "0xF743A8", Offset = "0xF743A8", Length = "0x678")]
		[Token(Token = "0x6000031")]
		private override void MoveNext() { }

		[Address(RVA = "0xF74A20", Offset = "0xF74A20", Length = "0x80")]
		[DebuggerHidden]
		[Token(Token = "0x6000032")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000018")]
	private readonly SemaphoreSlim semaphore; //Field offset: 0x10

	[Address(RVA = "0x18D2EE0", Offset = "0x18D2EE0", Length = "0x68")]
	[Token(Token = "0x600002F")]
	public TaskQueue() { }

	[Address(RVA = "0xF566C8", Offset = "0xF566C8", Length = "0xBC")]
	[AsyncStateMachine(typeof(<Enqueue>d__2`1))]
	[Token(Token = "0x6000030")]
	public Task<T> Enqueue(Func<Task`1<T>> taskGenerator) { }

}

