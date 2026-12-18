namespace System.Runtime.CompilerServices;

[Token(Token = "0x2000472")]
internal struct AsyncMethodBuilderCore
{
	[CompilerGenerated]
	[Token(Token = "0x2000476")]
	private sealed class <>c
	{
		[Token(Token = "0x40011DA")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40011DB")]
		public static SendOrPostCallback <>9__7_0; //Field offset: 0x8
		[Token(Token = "0x40011DC")]
		public static WaitCallback <>9__7_1; //Field offset: 0x10

		[Address(RVA = "0x11DC9F4", Offset = "0x11DC9F4", Length = "0x5C")]
		[Token(Token = "0x6002080")]
		private static <>c() { }

		[Address(RVA = "0x11DCA50", Offset = "0x11DCA50", Length = "0x8")]
		[Token(Token = "0x6002081")]
		public <>c() { }

		[Address(RVA = "0x11DCA58", Offset = "0x11DCA58", Length = "0x58")]
		[Token(Token = "0x6002082")]
		internal void <ThrowAsync>b__7_0(object state) { }

		[Address(RVA = "0x11DCAB0", Offset = "0x11DCAB0", Length = "0x58")]
		[Token(Token = "0x6002083")]
		internal void <ThrowAsync>b__7_1(object state) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000475")]
	private sealed class <>c__DisplayClass5_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40011D8")]
		public Task innerTask; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40011D9")]
		public Action continuation; //Field offset: 0x18

		[Address(RVA = "0x11DC370", Offset = "0x11DC370", Length = "0x8")]
		[Token(Token = "0x600207E")]
		public <>c__DisplayClass5_0() { }

		[Address(RVA = "0x11DC998", Offset = "0x11DC998", Length = "0x5C")]
		[Token(Token = "0x600207F")]
		internal void <OutputAsyncCausalityEvents>b__0() { }

	}

	[Token(Token = "0x2000474")]
	private class ContinuationWrapper
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40011D5")]
		internal readonly Action m_continuation; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40011D6")]
		private readonly Action m_invokeAction; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40011D7")]
		internal readonly Task m_innerTask; //Field offset: 0x20

		[Address(RVA = "0x11DC5CC", Offset = "0x11DC5CC", Length = "0x4C")]
		[Token(Token = "0x600207C")]
		internal ContinuationWrapper(Action continuation, Action invokeAction, Task innerTask) { }

		[Address(RVA = "0x11DC978", Offset = "0x11DC978", Length = "0x20")]
		[Token(Token = "0x600207D")]
		internal void Invoke() { }

	}

	[Token(Token = "0x2000473")]
	public sealed class MoveNextRunner
	{
		[Token(Token = "0x40011D4")]
		private static ContextCallback s_invokeMoveNext; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40011D2")]
		private readonly ExecutionContext m_context; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40011D3")]
		internal IAsyncStateMachine m_stateMachine; //Field offset: 0x18

		[Address(RVA = "0x11DC288", Offset = "0x11DC288", Length = "0x2C")]
		[Token(Token = "0x6002079")]
		internal MoveNextRunner(ExecutionContext context, IAsyncStateMachine stateMachine) { }

		[Address(RVA = "0x11DC898", Offset = "0x11DC898", Length = "0xE0")]
		[Token(Token = "0x600207B")]
		private static void InvokeMoveNext(object stateMachine) { }

		[Address(RVA = "0x11DC69C", Offset = "0x11DC69C", Length = "0x1FC")]
		[Token(Token = "0x600207A")]
		internal void Run() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011D0")]
	internal IAsyncStateMachine m_stateMachine; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40011D1")]
	internal Action m_defaultContextAction; //Field offset: 0x8

	[Address(RVA = "0x11DC378", Offset = "0x11DC378", Length = "0xBC")]
	[Token(Token = "0x6002077")]
	internal static Action CreateContinuationWrapper(Action continuation, Action invokeAction, Task innerTask = null) { }

	[Address(RVA = "0x11DC0D0", Offset = "0x11DC0D0", Length = "0x1B8")]
	[Token(Token = "0x6002073")]
	internal Action GetCompletionAction(Task taskForTracing, ref MoveNextRunner runnerToInitialize) { }

	[Address(RVA = "0x11DC2B4", Offset = "0x11DC2B4", Length = "0xBC")]
	[Token(Token = "0x6002074")]
	private Action OutputAsyncCausalityEvents(Task innerTask, Action continuation) { }

	[Address(RVA = "0x11DC434", Offset = "0x11DC434", Length = "0x198")]
	[Token(Token = "0x6002075")]
	internal void PostBoxInitialization(IAsyncStateMachine stateMachine, MoveNextRunner runner, Task builtTask) { }

	[Address(RVA = "0x11DB6A0", Offset = "0x11DB6A0", Length = "0xBC")]
	[Token(Token = "0x6002072")]
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	[Address(RVA = "0x11DB9E8", Offset = "0x11DB9E8", Length = "0x2A8")]
	[Token(Token = "0x6002076")]
	internal static void ThrowAsync(Exception exception, SynchronizationContext targetContext) { }

	[Address(RVA = "0x11DC618", Offset = "0x11DC618", Length = "0x84")]
	[Token(Token = "0x6002078")]
	internal static Task TryGetContinuationTask(Action action) { }

}

