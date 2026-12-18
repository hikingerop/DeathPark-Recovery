namespace System.Threading.Tasks;

[Token(Token = "0x2000226")]
public class TaskCompletionSource
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009F8")]
	private readonly Task<TResult> _task; //Field offset: 0x0

	[Token(Token = "0x170001C2")]
	public Task<TResult> Task
	{
		[Address(RVA = "0x10608A4", Offset = "0x10608A4", Length = "0x8")]
		[Token(Token = "0x60012F4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10607C0", Offset = "0x10607C0", Length = "0x50")]
	[Token(Token = "0x60012F0")]
	public TaskCompletionSource`1() { }

	[Address(RVA = "0x1060810", Offset = "0x1060810", Length = "0x18")]
	[Token(Token = "0x60012F1")]
	public TaskCompletionSource`1(TaskCreationOptions creationOptions) { }

	[Address(RVA = "0x1060828", Offset = "0x1060828", Length = "0x14")]
	[Token(Token = "0x60012F2")]
	public TaskCompletionSource`1(object state) { }

	[Address(RVA = "0x106083C", Offset = "0x106083C", Length = "0x68")]
	[Token(Token = "0x60012F3")]
	public TaskCompletionSource`1(object state, TaskCreationOptions creationOptions) { }

	[Address(RVA = "0x10608A4", Offset = "0x10608A4", Length = "0x8")]
	[Token(Token = "0x60012F4")]
	public Task<TResult> get_Task() { }

	[Address(RVA = "0x1060C20", Offset = "0x1060C20", Length = "0x40")]
	[Token(Token = "0x60012FC")]
	public void SetCanceled() { }

	[Address(RVA = "0x1060994", Offset = "0x1060994", Length = "0x5C")]
	[Token(Token = "0x60012F7")]
	public void SetException(Exception exception) { }

	[Address(RVA = "0x1060ACC", Offset = "0x1060ACC", Length = "0xEC")]
	[Token(Token = "0x60012F9")]
	public void SetResult(TResult result) { }

	[Address(RVA = "0x10608AC", Offset = "0x10608AC", Length = "0x80")]
	[Token(Token = "0x60012F5")]
	private void SpinUntilCompleted() { }

	[Address(RVA = "0x1060BB8", Offset = "0x1060BB8", Length = "0x14")]
	[Token(Token = "0x60012FA")]
	public bool TrySetCanceled() { }

	[Address(RVA = "0x1060BCC", Offset = "0x1060BCC", Length = "0x54")]
	[Token(Token = "0x60012FB")]
	public bool TrySetCanceled(CancellationToken cancellationToken) { }

	[Address(RVA = "0x106092C", Offset = "0x106092C", Length = "0x68")]
	[Token(Token = "0x60012F6")]
	public bool TrySetException(Exception exception) { }

	[Address(RVA = "0x10609F0", Offset = "0x10609F0", Length = "0xDC")]
	[Token(Token = "0x60012F8")]
	public bool TrySetResult(TResult result) { }

}

