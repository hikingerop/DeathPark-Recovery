namespace UnityEngine.UIElements;

[Token(Token = "0x20002BE")]
internal class TimerEventScheduler : IScheduler
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B0A")]
	private readonly List<ScheduledItem> m_ScheduledItems; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B0B")]
	private bool m_TransactionMode; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B0C")]
	private readonly List<ScheduledItem> m_ScheduleTransactions; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B0D")]
	private readonly HashSet<ScheduledItem> m_UnscheduleTransactions; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B0E")]
	internal bool disableThrottling; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000B0F")]
	private int m_LastUpdatedIndex; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B10")]
	private long frameCount; //Field offset: 0x38

	[Token(Token = "0x170003A5")]
	public override long FrameCount
	{
		[Address(RVA = "0x1CC8BB8", Offset = "0x1CC8BB8", Length = "0x8")]
		[Token(Token = "0x6001328")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC8BC0", Offset = "0x1CC8BC0", Length = "0x8")]
		[Token(Token = "0x6001329")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CC8EEC", Offset = "0x1CC8EEC", Length = "0xE8")]
	[Token(Token = "0x600132B")]
	public TimerEventScheduler() { }

	[Address(RVA = "0x1CC8BB8", Offset = "0x1CC8BB8", Length = "0x8")]
	[Token(Token = "0x6001328")]
	public override long get_FrameCount() { }

	[Address(RVA = "0x1CC8B18", Offset = "0x1CC8B18", Length = "0xA0")]
	[Token(Token = "0x6001327")]
	private bool PrivateUnSchedule(ScheduledItem sItem) { }

	[Address(RVA = "0x1CC890C", Offset = "0x1CC890C", Length = "0x7C")]
	[Token(Token = "0x6001325")]
	private bool RemovedScheduledItemAt(int index) { }

	[Address(RVA = "0x1CC8794", Offset = "0x1CC8794", Length = "0x178")]
	[Token(Token = "0x6001324")]
	public override void Schedule(ScheduledItem item) { }

	[Address(RVA = "0x1CC8BC0", Offset = "0x1CC8BC0", Length = "0x8")]
	[Token(Token = "0x6001329")]
	public void set_FrameCount(long value) { }

	[Address(RVA = "0x1CC8988", Offset = "0x1CC8988", Length = "0x190")]
	[Token(Token = "0x6001326")]
	public override void Unschedule(ScheduledItem item) { }

	[Address(RVA = "0x1CC8BC8", Offset = "0x1CC8BC8", Length = "0x324")]
	[Token(Token = "0x600132A")]
	public override void UpdateScheduledEvents() { }

}

