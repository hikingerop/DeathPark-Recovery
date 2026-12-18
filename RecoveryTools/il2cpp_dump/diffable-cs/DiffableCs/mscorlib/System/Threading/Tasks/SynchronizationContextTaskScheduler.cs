namespace System.Threading.Tasks;

[Token(Token = "0x200025D")]
internal sealed class SynchronizationContextTaskScheduler : TaskScheduler
{
	[CompilerGenerated]
	[Token(Token = "0x200025E")]
	private sealed class <>c
	{
		[Token(Token = "0x4000A9E")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1314140", Offset = "0x1314140", Length = "0x5C")]
		[Token(Token = "0x6001472")]
		private static <>c() { }

		[Address(RVA = "0x131419C", Offset = "0x131419C", Length = "0x8")]
		[Token(Token = "0x6001473")]
		public <>c() { }

		[Address(RVA = "0x13141A4", Offset = "0x13141A4", Length = "0x84")]
		[Token(Token = "0x6001474")]
		internal void <.cctor>b__8_0(object s) { }

	}

	[Token(Token = "0x4000A9D")]
	private static readonly SendOrPostCallback s_postCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A9C")]
	private SynchronizationContext m_synchronizationContext; //Field offset: 0x18

	[Address(RVA = "0x131407C", Offset = "0x131407C", Length = "0xC4")]
	[Token(Token = "0x6001471")]
	private static SynchronizationContextTaskScheduler() { }

	[Address(RVA = "0x1313D8C", Offset = "0x1313D8C", Length = "0xB4")]
	[Token(Token = "0x600146E")]
	internal SynchronizationContextTaskScheduler() { }

	[Address(RVA = "0x1313FB0", Offset = "0x1313FB0", Length = "0x84")]
	[Token(Token = "0x600146F")]
	protected private virtual void QueueTask(Task task) { }

	[Address(RVA = "0x1314034", Offset = "0x1314034", Length = "0x48")]
	[Token(Token = "0x6001470")]
	protected virtual bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) { }

}

