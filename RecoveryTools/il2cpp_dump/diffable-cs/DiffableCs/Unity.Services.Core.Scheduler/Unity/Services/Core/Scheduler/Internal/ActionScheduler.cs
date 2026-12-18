namespace Unity.Services.Core.Scheduler.Internal;

[Token(Token = "0x2000002")]
internal class ActionScheduler : IActionScheduler, IServiceComponent
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	internal readonly PlayerLoopSystem SchedulerLoopSystem; //Field offset: 0x10
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000002")]
	private readonly ITimeProvider m_TimeProvider; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000003")]
	private readonly object m_Lock; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000004")]
	private readonly MinimumBinaryHeap<ScheduledInvocation> m_ScheduledActions; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000005")]
	private readonly Dictionary<Int64, ScheduledInvocation> m_IdScheduledInvocationMap; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000006")]
	private readonly List<ScheduledInvocation> m_ExpiredActions; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000007")]
	private long m_NextId; //Field offset: 0x60

	[Address(RVA = "0x19A3928", Offset = "0x19A3928", Length = "0x5C")]
	[Token(Token = "0x6000001")]
	public ActionScheduler() { }

	[Address(RVA = "0x19A398C", Offset = "0x19A398C", Length = "0x214")]
	[Token(Token = "0x6000002")]
	public ActionScheduler(ITimeProvider timeProvider) { }

	[Address(RVA = "0x19A3BA8", Offset = "0x19A3BA8", Length = "0x6D0")]
	[Token(Token = "0x6000003")]
	internal void ExecuteExpiredActions() { }

	[Address(RVA = "0x19A42F8", Offset = "0x19A42F8", Length = "0x13C")]
	[Token(Token = "0x6000005")]
	public void JoinPlayerLoopSystem() { }

	[Address(RVA = "0x19A4278", Offset = "0x19A4278", Length = "0x80")]
	[Token(Token = "0x6000004")]
	internal static void UpdateCurrentPlayerLoopWith(List<PlayerLoopSystem> subSystemList, PlayerLoopSystem currentPlayerLoop) { }

}

