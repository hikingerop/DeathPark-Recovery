namespace UnityEngine.UIElements;

[Token(Token = "0x20002BC")]
internal abstract class ScheduledItem
{
	[CompilerGenerated]
	[Token(Token = "0x20002BD")]
	private sealed class <>c
	{
		[Token(Token = "0x4000B09")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1CC8720", Offset = "0x1CC8720", Length = "0x5C")]
		[Token(Token = "0x6001320")]
		private static <>c() { }

		[Address(RVA = "0x1CC877C", Offset = "0x1CC877C", Length = "0x8")]
		[Token(Token = "0x6001321")]
		public <>c() { }

		[Address(RVA = "0x1CC8784", Offset = "0x1CC8784", Length = "0x8")]
		[Token(Token = "0x6001322")]
		internal bool <.cctor>b__25_0() { }

		[Address(RVA = "0x1CC878C", Offset = "0x1CC878C", Length = "0x8")]
		[Token(Token = "0x6001323")]
		internal bool <.cctor>b__25_1() { }

	}

	[Token(Token = "0x4000B03")]
	public static readonly Func<Boolean> OnceCondition; //Field offset: 0x0
	[Token(Token = "0x4000B04")]
	public static readonly Func<Boolean> ForeverCondition; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B02")]
	public Func<Boolean> timerUpdateStopCondition; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B05")]
	private long <startMs>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B06")]
	private long <delayMs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B07")]
	private long <intervalMs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B08")]
	private long <endTimeMs>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x170003A2")]
	public long delayMs
	{
		[Address(RVA = "0x1CC84D4", Offset = "0x1CC84D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001315")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC84DC", Offset = "0x1CC84DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001316")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003A4")]
	public long endTimeMs
	{
		[Address(RVA = "0x1CC84F4", Offset = "0x1CC84F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001319")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003A3")]
	public long intervalMs
	{
		[Address(RVA = "0x1CC84E4", Offset = "0x1CC84E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001317")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC84EC", Offset = "0x1CC84EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001318")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003A1")]
	public long startMs
	{
		[Address(RVA = "0x1CC84C4", Offset = "0x1CC84C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001313")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC84CC", Offset = "0x1CC84CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001314")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CC860C", Offset = "0x1CC860C", Length = "0x114")]
	[Token(Token = "0x600131F")]
	private static ScheduledItem() { }

	[Address(RVA = "0x1CC84FC", Offset = "0x1CC84FC", Length = "0x74")]
	[Token(Token = "0x600131A")]
	public ScheduledItem() { }

	[Address(RVA = "0x1CC84D4", Offset = "0x1CC84D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001315")]
	public long get_delayMs() { }

	[Address(RVA = "0x1CC84F4", Offset = "0x1CC84F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001319")]
	public long get_endTimeMs() { }

	[Address(RVA = "0x1CC84E4", Offset = "0x1CC84E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001317")]
	public long get_intervalMs() { }

	[Address(RVA = "0x1CC84C4", Offset = "0x1CC84C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001313")]
	public long get_startMs() { }

	[Address(RVA = "0x1CC85CC", Offset = "0x1CC85CC", Length = "0x4")]
	[Token(Token = "0x600131D")]
	internal override void OnItemUnscheduled() { }

	[Token(Token = "0x600131C")]
	public abstract void PerformTimerUpdate(TimerState state) { }

	[Address(RVA = "0x1CC8570", Offset = "0x1CC8570", Length = "0x5C")]
	[Token(Token = "0x600131B")]
	protected void ResetStartTime() { }

	[Address(RVA = "0x1CC84DC", Offset = "0x1CC84DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001316")]
	public void set_delayMs(long value) { }

	[Address(RVA = "0x1CC84EC", Offset = "0x1CC84EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001318")]
	public void set_intervalMs(long value) { }

	[Address(RVA = "0x1CC84CC", Offset = "0x1CC84CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001314")]
	public void set_startMs(long value) { }

	[Address(RVA = "0x1CC85D0", Offset = "0x1CC85D0", Length = "0x3C")]
	[Token(Token = "0x600131E")]
	public override bool ShouldUnschedule() { }

}

