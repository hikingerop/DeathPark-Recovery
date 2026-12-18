namespace Settings;

[Token(Token = "0x20002BF")]
public static class FirebaseHelper
{
	[CompilerGenerated]
	[Token(Token = "0x20002C0")]
	private struct <Initialize>d__1 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B72")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B73")]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B74")]
		private TaskAwaiter<DependencyStatus> <>u__1; //Field offset: 0x20

		[Address(RVA = "0xEA1E24", Offset = "0xEA1E24", Length = "0x440")]
		[Token(Token = "0x6000F2D")]
		private override void MoveNext() { }

		[Address(RVA = "0xEA2264", Offset = "0xEA2264", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000F2E")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x4000B71")]
	private static Task<DependencyStatus> _dependencyTask; //Field offset: 0x0

	[Address(RVA = "0xEA1D44", Offset = "0xEA1D44", Length = "0xE0")]
	[AsyncStateMachine(typeof(<Initialize>d__1))]
	[Token(Token = "0x6000F2C")]
	public static Task<Boolean> Initialize() { }

}

