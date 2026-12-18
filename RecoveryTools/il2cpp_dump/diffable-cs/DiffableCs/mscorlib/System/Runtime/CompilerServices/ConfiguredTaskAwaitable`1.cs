namespace System.Runtime.CompilerServices;

[IsReadOnly]
[Token(Token = "0x200046B")]
public struct ConfiguredTaskAwaitable
{
	[IsReadOnly]
	[Token(Token = "0x200046C")]
	internal struct ConfiguredTaskAwaiter : ICriticalNotifyCompletion
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011C3")]
		private readonly Task<TResult> m_task; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011C4")]
		private readonly bool m_continueOnCapturedContext; //Field offset: 0x0

		[Token(Token = "0x17000406")]
		public bool IsCompleted
		{
			[Address(RVA = "0xFB6190", Offset = "0xFB6190", Length = "0x18")]
			[Token(Token = "0x6002051")]
			 get { } //Length: 24
		}

		[Address(RVA = "0xFB6184", Offset = "0xFB6184", Length = "0xC")]
		[Token(Token = "0x6002050")]
		internal ConfiguredTaskAwaiter(Task<TResult> task, bool continueOnCapturedContext) { }

		[Address(RVA = "0xFB6190", Offset = "0xFB6190", Length = "0x18")]
		[Token(Token = "0x6002051")]
		public bool get_IsCompleted() { }

		[Address(RVA = "0xFB61C0", Offset = "0xFB61C0", Length = "0x118")]
		[StackTraceHidden]
		[Token(Token = "0x6002053")]
		public TResult GetResult() { }

		[Address(RVA = "0xFB61A8", Offset = "0xFB61A8", Length = "0x18")]
		[Token(Token = "0x6002052")]
		public override void UnsafeOnCompleted(Action continuation) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011C2")]
	private readonly ConfiguredTaskAwaiter<TResult> m_configuredTaskAwaiter; //Field offset: 0x0

	[Address(RVA = "0xFB612C", Offset = "0xFB612C", Length = "0x4C")]
	[Token(Token = "0x600204E")]
	internal ConfiguredTaskAwaitable`1(Task<TResult> task, bool continueOnCapturedContext) { }

	[Address(RVA = "0xFB6178", Offset = "0xFB6178", Length = "0xC")]
	[Token(Token = "0x600204F")]
	public ConfiguredTaskAwaiter<TResult> GetAwaiter() { }

}

