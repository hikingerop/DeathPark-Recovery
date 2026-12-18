namespace System.Threading;

[Token(Token = "0x20001E3")]
internal class CancellationCallbackInfo
{
	[Token(Token = "0x20001E4")]
	public sealed class WithSyncContext : CancellationCallbackInfo
	{
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400091B")]
		internal readonly SynchronizationContext TargetSyncContext; //Field offset: 0x30

		[Address(RVA = "0x12F9F54", Offset = "0x12F9F54", Length = "0x50")]
		[Token(Token = "0x6001153")]
		internal WithSyncContext(Action<Object> callback, object stateForCallback, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource, SynchronizationContext targetSyncContext) { }

	}

	[Token(Token = "0x400091A")]
	private static ContextCallback s_executionContextCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000916")]
	internal readonly Action<Object> Callback; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000917")]
	internal readonly object StateForCallback; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000918")]
	internal readonly ExecutionContext TargetExecutionContext; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000919")]
	internal readonly CancellationTokenSource CancellationTokenSource; //Field offset: 0x28

	[Address(RVA = "0x12F9F14", Offset = "0x12F9F14", Length = "0x40")]
	[Token(Token = "0x6001150")]
	internal CancellationCallbackInfo(Action<Object> callback, object stateForCallback, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource) { }

	[Address(RVA = "0x12FA5C0", Offset = "0x12FA5C0", Length = "0xF4")]
	[Token(Token = "0x6001151")]
	internal void ExecuteCallback() { }

	[Address(RVA = "0x12FB028", Offset = "0x12FB028", Length = "0x8C")]
	[Token(Token = "0x6001152")]
	private static void ExecutionContextCallback(object obj) { }

}

