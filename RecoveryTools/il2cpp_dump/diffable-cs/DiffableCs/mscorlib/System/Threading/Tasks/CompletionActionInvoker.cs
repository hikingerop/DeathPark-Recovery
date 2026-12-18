namespace System.Threading.Tasks;

[Token(Token = "0x2000243")]
internal sealed class CompletionActionInvoker : IThreadPoolWorkItem
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A55")]
	private readonly ITaskCompletionAction m_action; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A56")]
	private readonly Task m_completingTask; //Field offset: 0x18

	[Address(RVA = "0x130E9F0", Offset = "0x130E9F0", Length = "0x2C")]
	[Token(Token = "0x6001408")]
	internal CompletionActionInvoker(ITaskCompletionAction action, Task completingTask) { }

	[Address(RVA = "0x13118B8", Offset = "0x13118B8", Length = "0x4")]
	[Token(Token = "0x600140A")]
	public override void MarkAborted(ThreadAbortException e) { }

	[Address(RVA = "0x1311810", Offset = "0x1311810", Length = "0xA8")]
	[Token(Token = "0x6001409")]
	private override void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

}

