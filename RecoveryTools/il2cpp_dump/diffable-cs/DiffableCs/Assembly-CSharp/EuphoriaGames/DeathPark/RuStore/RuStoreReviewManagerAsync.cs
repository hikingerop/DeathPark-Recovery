namespace EuphoriaGames.DeathPark.RuStore;

[Token(Token = "0x200032B")]
public static class RuStoreReviewManagerAsync
{
	[CompilerGenerated]
	[Token(Token = "0x200032C")]
	private struct <TryReview>d__3 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D07")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D08")]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000D09")]
		private TaskAwaiter <>u__1; //Field offset: 0x20

		[Address(RVA = "0xEB7DA0", Offset = "0xEB7DA0", Length = "0x400")]
		[Token(Token = "0x600111E")]
		private override void MoveNext() { }

		[Address(RVA = "0xEB81A0", Offset = "0xEB81A0", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x600111F")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x4000D05")]
	private static readonly Logger Logger; //Field offset: 0x0
	[Token(Token = "0x4000D06")]
	private static bool _isInitialized; //Field offset: 0x8

	[Address(RVA = "0xEB7CE0", Offset = "0xEB7CE0", Length = "0xC0")]
	[Token(Token = "0x600111D")]
	private static RuStoreReviewManagerAsync() { }

	[Address(RVA = "0xEB78A4", Offset = "0xEB78A4", Length = "0xCC")]
	[Token(Token = "0x6001118")]
	public static void Initialize() { }

	[Address(RVA = "0xEB7970", Offset = "0xEB7970", Length = "0x8")]
	[Token(Token = "0x600111C")]
	private static bool IsPlatformSupported() { }

	[Address(RVA = "0xEB7B9C", Offset = "0xEB7B9C", Length = "0x144")]
	[Token(Token = "0x600111B")]
	private static Task LaunchReviewFlow() { }

	[Address(RVA = "0xEB7A58", Offset = "0xEB7A58", Length = "0x144")]
	[Token(Token = "0x600111A")]
	private static Task RequestReviewFlow() { }

	[Address(RVA = "0xEB7978", Offset = "0xEB7978", Length = "0xE0")]
	[AsyncStateMachine(typeof(<TryReview>d__3))]
	[Token(Token = "0x6001119")]
	public static Task<Boolean> TryReview() { }

}

