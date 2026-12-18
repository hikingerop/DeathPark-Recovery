namespace System.Threading;

[Token(Token = "0x2000210")]
internal sealed class ThreadPoolWorkQueueThreadLocals
{
	[ThreadStatic]
	[Token(Token = "0x4000999")]
	public static ThreadPoolWorkQueueThreadLocals threadLocals; //Field offset: 0x80000000
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400099A")]
	public readonly ThreadPoolWorkQueue workQueue; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400099B")]
	public readonly WorkStealingQueue workStealingQueue; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400099C")]
	public readonly Random random; //Field offset: 0x20

	[Address(RVA = "0x130380C", Offset = "0x130380C", Length = "0x11C")]
	[Token(Token = "0x600126B")]
	public ThreadPoolWorkQueueThreadLocals(ThreadPoolWorkQueue tpq) { }

	[Address(RVA = "0x1303928", Offset = "0x1303928", Length = "0xD0")]
	[Token(Token = "0x600126C")]
	private void CleanUp() { }

	[Address(RVA = "0x13039F8", Offset = "0x13039F8", Length = "0xBC")]
	[Token(Token = "0x600126D")]
	protected virtual void Finalize() { }

}

