namespace System.Runtime.CompilerServices;

[IsReadOnly]
[Token(Token = "0x2000469")]
public struct ConfiguredTaskAwaitable
{
	[IsReadOnly]
	[Token(Token = "0x200046A")]
	internal struct ConfiguredTaskAwaiter : ICriticalNotifyCompletion
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011C0")]
		internal readonly Task m_task; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40011C1")]
		internal readonly bool m_continueOnCapturedContext; //Field offset: 0x8

		[Token(Token = "0x17000405")]
		public bool IsCompleted
		{
			[Address(RVA = "0x11DB608", Offset = "0x11DB608", Length = "0x18")]
			[Token(Token = "0x600204A")]
			 get { } //Length: 24
		}

		[Address(RVA = "0x11DB5F0", Offset = "0x11DB5F0", Length = "0xC")]
		[Token(Token = "0x6002049")]
		internal ConfiguredTaskAwaiter(Task task, bool continueOnCapturedContext) { }

		[Address(RVA = "0x11DB608", Offset = "0x11DB608", Length = "0x18")]
		[Token(Token = "0x600204A")]
		public bool get_IsCompleted() { }

		[Address(RVA = "0x11DB648", Offset = "0x11DB648", Length = "0x8")]
		[StackTraceHidden]
		[Token(Token = "0x600204D")]
		public void GetResult() { }

		[Address(RVA = "0x11DB620", Offset = "0x11DB620", Length = "0x14")]
		[Token(Token = "0x600204B")]
		public override void OnCompleted(Action continuation) { }

		[Address(RVA = "0x11DB634", Offset = "0x11DB634", Length = "0x14")]
		[Token(Token = "0x600204C")]
		public override void UnsafeOnCompleted(Action continuation) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011BF")]
	private readonly ConfiguredTaskAwaiter m_configuredTaskAwaiter; //Field offset: 0x0

	[Address(RVA = "0x11DB5DC", Offset = "0x11DB5DC", Length = "0x14")]
	[Token(Token = "0x6002047")]
	internal ConfiguredTaskAwaitable(Task task, bool continueOnCapturedContext) { }

	[Address(RVA = "0x11DB5FC", Offset = "0x11DB5FC", Length = "0xC")]
	[Token(Token = "0x6002048")]
	public ConfiguredTaskAwaiter GetAwaiter() { }

}

