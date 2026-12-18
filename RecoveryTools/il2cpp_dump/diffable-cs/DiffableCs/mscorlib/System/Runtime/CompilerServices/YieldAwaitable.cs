namespace System.Runtime.CompilerServices;

[IsReadOnly]
[Token(Token = "0x2000477")]
public struct YieldAwaitable
{
	[IsReadOnly]
	[Token(Token = "0x2000478")]
	internal struct YieldAwaiter : ICriticalNotifyCompletion
	{
		[Token(Token = "0x40011DD")]
		private static readonly WaitCallback s_waitCallbackRunAction; //Field offset: 0x0
		[Token(Token = "0x40011DE")]
		private static readonly SendOrPostCallback s_sendOrPostCallbackRunAction; //Field offset: 0x8

		[Token(Token = "0x1700040A")]
		public bool IsCompleted
		{
			[Address(RVA = "0x11DCB10", Offset = "0x11DCB10", Length = "0x8")]
			[Token(Token = "0x6002085")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x11DCE80", Offset = "0x11DCE80", Length = "0xD0")]
		[Token(Token = "0x600208A")]
		private static YieldAwaiter() { }

		[Address(RVA = "0x11DCB10", Offset = "0x11DCB10", Length = "0x8")]
		[Token(Token = "0x6002085")]
		public bool get_IsCompleted() { }

		[Address(RVA = "0x11DCE7C", Offset = "0x11DCE7C", Length = "0x4")]
		[Token(Token = "0x6002089")]
		public void GetResult() { }

		[Address(RVA = "0x11DCB70", Offset = "0x11DCB70", Length = "0x2A0")]
		[Token(Token = "0x6002087")]
		private static void QueueContinuation(Action continuation, bool flowContext) { }

		[Address(RVA = "0x11DCE10", Offset = "0x11DCE10", Length = "0x6C")]
		[Token(Token = "0x6002088")]
		private static void RunAction(object state) { }

		[Address(RVA = "0x11DCB18", Offset = "0x11DCB18", Length = "0x58")]
		[Token(Token = "0x6002086")]
		public override void UnsafeOnCompleted(Action continuation) { }

	}


	[Address(RVA = "0x11DCB08", Offset = "0x11DCB08", Length = "0x8")]
	[Token(Token = "0x6002084")]
	public YieldAwaiter GetAwaiter() { }

}

