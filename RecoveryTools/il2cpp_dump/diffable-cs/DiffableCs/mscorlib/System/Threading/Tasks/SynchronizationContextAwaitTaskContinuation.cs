namespace System.Threading.Tasks;

[Token(Token = "0x2000253")]
internal sealed class SynchronizationContextAwaitTaskContinuation : AwaitTaskContinuation
{
	[CompilerGenerated]
	[Token(Token = "0x2000254")]
	private sealed class <>c
	{
		[Token(Token = "0x4000A86")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x131224C", Offset = "0x131224C", Length = "0x5C")]
		[Token(Token = "0x600142D")]
		private static <>c() { }

		[Address(RVA = "0x13122A8", Offset = "0x13122A8", Length = "0x8")]
		[Token(Token = "0x600142E")]
		public <>c() { }

		[Address(RVA = "0x13122B0", Offset = "0x13122B0", Length = "0x6C")]
		[Token(Token = "0x600142F")]
		internal void <.cctor>b__7_0(object state) { }

	}

	[Token(Token = "0x4000A83")]
	private static readonly SendOrPostCallback s_postCallback; //Field offset: 0x0
	[Token(Token = "0x4000A84")]
	private static ContextCallback s_postActionCallback; //Field offset: 0x8
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A85")]
	private readonly SynchronizationContext m_syncContext; //Field offset: 0x20

	[Address(RVA = "0x1312188", Offset = "0x1312188", Length = "0xC4")]
	[Token(Token = "0x600142C")]
	private static SynchronizationContextAwaitTaskContinuation() { }

	[Address(RVA = "0x130D794", Offset = "0x130D794", Length = "0x2C")]
	[Token(Token = "0x6001428")]
	internal SynchronizationContextAwaitTaskContinuation(SynchronizationContext context, Action action, bool flowExecutionContext) { }

	[Address(RVA = "0x13120C8", Offset = "0x13120C8", Length = "0xC0")]
	[Token(Token = "0x600142B")]
	private static ContextCallback GetPostActionCallback() { }

	[Address(RVA = "0x1312034", Offset = "0x1312034", Length = "0x94")]
	[Token(Token = "0x600142A")]
	private static void PostAction(object state) { }

	[Address(RVA = "0x1311D40", Offset = "0x1311D40", Length = "0x164")]
	[Token(Token = "0x6001429")]
	internal virtual void Run(Task ignored, bool canInlineContinuationTask) { }

}

