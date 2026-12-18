namespace UnityEngine;

[Token(Token = "0x2000199")]
internal sealed class UnitySynchronizationContext : SynchronizationContext
{
	[Token(Token = "0x200019A")]
	private struct WorkRequest
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000613")]
		private readonly SendOrPostCallback m_DelagateCallback; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000614")]
		private readonly object m_DelagateState; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000615")]
		private readonly ManualResetEvent m_WaitHandle; //Field offset: 0x10

		[Address(RVA = "0x1A399F0", Offset = "0x1A399F0", Length = "0xC")]
		[Token(Token = "0x6000B40")]
		public WorkRequest(SendOrPostCallback callback, object state, ManualResetEvent waitHandle = null) { }

		[Address(RVA = "0x1A399FC", Offset = "0x1A399FC", Length = "0xCC")]
		[Token(Token = "0x6000B41")]
		public void Invoke() { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400060F")]
	private readonly List<WorkRequest> m_AsyncWorkQueue; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000610")]
	private readonly List<WorkRequest> m_CurrentFrameWork; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000611")]
	private readonly int m_MainThreadID; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000612")]
	private int m_TrackedCount; //Field offset: 0x2C

	[Token(Token = "0x170001C9")]
	internal int MainThreadId
	{
		[Address(RVA = "0x1A38A28", Offset = "0x1A38A28", Length = "0x8")]
		[Token(Token = "0x6000B33")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1A38A30", Offset = "0x1A38A30", Length = "0xAC")]
	[Token(Token = "0x6000B34")]
	private UnitySynchronizationContext(int mainThreadID) { }

	[Address(RVA = "0x1A38ADC", Offset = "0x1A38ADC", Length = "0xA0")]
	[Token(Token = "0x6000B35")]
	private UnitySynchronizationContext(List<WorkRequest> queue, int mainThreadID) { }

	[Address(RVA = "0x1A38F84", Offset = "0x1A38F84", Length = "0x64")]
	[Token(Token = "0x6000B3A")]
	public virtual SynchronizationContext CreateCopy() { }

	[Address(RVA = "0x1A38FE8", Offset = "0x1A38FE8", Length = "0x20C")]
	[Token(Token = "0x6000B3B")]
	public void Exec() { }

	[Address(RVA = "0x1A39350", Offset = "0x1A39350", Length = "0x6A0")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000B3F")]
	private static bool ExecutePendingTasks(long millisecondsTimeout) { }

	[Address(RVA = "0x1A392F8", Offset = "0x1A392F8", Length = "0x58")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000B3E")]
	private static void ExecuteTasks() { }

	[Address(RVA = "0x1A38A28", Offset = "0x1A38A28", Length = "0x8")]
	[Token(Token = "0x6000B33")]
	internal int get_MainThreadId() { }

	[Address(RVA = "0x1A391F4", Offset = "0x1A391F4", Length = "0x60")]
	[Token(Token = "0x6000B3C")]
	private bool HasPendingTasks() { }

	[Address(RVA = "0x1A39254", Offset = "0x1A39254", Length = "0xA4")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000B3D")]
	private static void InitializeSynchronizationContext() { }

	[Address(RVA = "0x1A38E38", Offset = "0x1A38E38", Length = "0xC")]
	[Token(Token = "0x6000B38")]
	public virtual void OperationCompleted() { }

	[Address(RVA = "0x1A38E2C", Offset = "0x1A38E2C", Length = "0xC")]
	[Token(Token = "0x6000B37")]
	public virtual void OperationStarted() { }

	[Address(RVA = "0x1A38E44", Offset = "0x1A38E44", Length = "0x140")]
	[Token(Token = "0x6000B39")]
	public virtual void Post(SendOrPostCallback callback, object state) { }

	[Address(RVA = "0x1A38B7C", Offset = "0x1A38B7C", Length = "0x2B0")]
	[Token(Token = "0x6000B36")]
	public virtual void Send(SendOrPostCallback callback, object state) { }

}

