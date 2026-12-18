namespace System.Runtime.CompilerServices;

[Token(Token = "0x200046E")]
public struct AsyncVoidMethodBuilder
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011C5")]
	private SynchronizationContext m_synchronizationContext; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40011C6")]
	private AsyncMethodBuilderCore m_coreState; //Field offset: 0x8
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40011C7")]
	private Task m_task; //Field offset: 0x18

	[Token(Token = "0x17000407")]
	internal Task Task
	{
		[Address(RVA = "0x11DB7B8", Offset = "0x11DB7B8", Length = "0x64")]
		[Token(Token = "0x600205C")]
		internal get { } //Length: 100
	}

	[Address(RVA = "0xF01764", Offset = "0xF01764", Length = "0x38C")]
	[Token(Token = "0x6002058")]
	public void AwaitUnsafeOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	[Address(RVA = "0x11DB658", Offset = "0x11DB658", Length = "0x40")]
	[Token(Token = "0x6002055")]
	public static AsyncVoidMethodBuilder Create() { }

	[Address(RVA = "0x11DB7B8", Offset = "0x11DB7B8", Length = "0x64")]
	[Token(Token = "0x600205C")]
	internal Task get_Task() { }

	[Address(RVA = "0x11DB81C", Offset = "0x11DB81C", Length = "0xA4")]
	[Token(Token = "0x600205B")]
	private void NotifySynchronizationContextOfCompletion() { }

	[Address(RVA = "0x11DB8C0", Offset = "0x11DB8C0", Length = "0x128")]
	[Token(Token = "0x600205A")]
	public void SetException(Exception exception) { }

	[Address(RVA = "0x11DB75C", Offset = "0x11DB75C", Length = "0x5C")]
	[Token(Token = "0x6002059")]
	public void SetResult() { }

	[Address(RVA = "0x11DB698", Offset = "0x11DB698", Length = "0x8")]
	[Token(Token = "0x6002057")]
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	[Address(RVA = "0xF01AF0", Offset = "0xF01AF0", Length = "0x23C")]
	[DebuggerStepThrough]
	[Token(Token = "0x6002056")]
	public void Start(ref TStateMachine stateMachine) { }

}

