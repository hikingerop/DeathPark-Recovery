namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000086")]
public class ExponentialBackOffRetryPolicy : IRetryPolicy
{
	[CompilerGenerated]
	[Token(Token = "0x2000087")]
	private struct <ShouldRetry>d__9 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D0")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Nullable(0)]
		[Token(Token = "0x40000D1")]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x40000D2")]
		public ExponentialBackOffRetryPolicy <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x40000D3")]
		public IRetryPolicyInformation info; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000D4")]
		private TaskAwaiter <>u__1; //Field offset: 0x30

		[Address(RVA = "0x188DEF0", Offset = "0x188DEF0", Length = "0x36C")]
		[Token(Token = "0x60001A9")]
		private override void MoveNext() { }

		[Address(RVA = "0x188E25C", Offset = "0x188E25C", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60001AA")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000CB")]
	private readonly int m_BaseRetryDelay; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40000CC")]
	private readonly int m_MaxRetryDelay; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000CD")]
	private readonly float m_ExponentialFactor; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000CE")]
	private readonly int m_MaxNumberOfRetriesBeforeCeiling; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000CF")]
	private readonly IAsyncDelayer m_Delayer; //Field offset: 0x20

	[Address(RVA = "0x187FAF8", Offset = "0x187FAF8", Length = "0xB0")]
	[Token(Token = "0x60001A3")]
	public ExponentialBackOffRetryPolicy(int baseRetryDelay = 1000, int maxRetryDelay = 30000, float exponentialFactor = 2) { }

	[Address(RVA = "0x188DE68", Offset = "0x188DE68", Length = "0x60")]
	[Token(Token = "0x60001A7")]
	private int AdjustDelay(int numberOfRetries) { }

	[Address(RVA = "0x188DCD8", Offset = "0x188DCD8", Length = "0x98")]
	[Token(Token = "0x60001A5")]
	private int CalculateMaxNumberOfRetriesBeforeCeiling(int baseRetryDelay, int maxRetryDelay, float exponentialFactor) { }

	[Address(RVA = "0x188DEC8", Offset = "0x188DEC8", Length = "0x28")]
	[Token(Token = "0x60001A8")]
	private bool HasHitMaxRetryDelay(int numberOfRetries) { }

	[Address(RVA = "0x188DD70", Offset = "0x188DD70", Length = "0xF8")]
	[AsyncStateMachine(typeof(<ShouldRetry>d__9))]
	[Token(Token = "0x60001A6")]
	public override Task<Boolean> ShouldRetry(IRetryPolicyInformation info) { }

	[Address(RVA = "0x188DC2C", Offset = "0x188DC2C", Length = "0xAC")]
	[Token(Token = "0x60001A4")]
	private static void ValidateArguments(int baseRetryDelay, int maxRetryDelay, float exponentialFactor) { }

}

