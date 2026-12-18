namespace System.Threading;

[ComVisible(True)]
[Token(Token = "0x200021D")]
public sealed class Timer : MarshalByRefObject, IDisposable
{
	[Token(Token = "0x200021F")]
	private sealed class Scheduler
	{
		[Token(Token = "0x40009EF")]
		private static readonly Scheduler instance; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009F0")]
		private bool needReSort; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009F1")]
		private List<Timer> list; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009F2")]
		private long current_next_run; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40009F3")]
		private ManualResetEvent changed; //Field offset: 0x28

		[Token(Token = "0x170001C1")]
		public static Scheduler Instance
		{
			[Address(RVA = "0x1307578", Offset = "0x1307578", Length = "0x58")]
			[Token(Token = "0x60012DB")]
			 get { } //Length: 88
		}

		[Address(RVA = "0x1307880", Offset = "0x1307880", Length = "0x58")]
		[Token(Token = "0x60012E4")]
		private static Scheduler() { }

		[Address(RVA = "0x13075D0", Offset = "0x13075D0", Length = "0x9C")]
		[Token(Token = "0x60012DC")]
		private Scheduler() { }

		[Address(RVA = "0x130769C", Offset = "0x130769C", Length = "0xA8")]
		[Token(Token = "0x60012DF")]
		private void Add(Timer timer) { }

		[Address(RVA = "0x1306CFC", Offset = "0x1306CFC", Length = "0x198")]
		[Token(Token = "0x60012DE")]
		public void Change(Timer timer, long new_next_run) { }

		[Address(RVA = "0x13077BC", Offset = "0x13077BC", Length = "0xC4")]
		[Token(Token = "0x60012E2")]
		private void FireTimer(Timer timer) { }

		[Address(RVA = "0x1307578", Offset = "0x1307578", Length = "0x58")]
		[Token(Token = "0x60012DB")]
		public static Scheduler get_Instance() { }

		[Address(RVA = "0x1306FA0", Offset = "0x1306FA0", Length = "0xFC")]
		[Token(Token = "0x60012D8")]
		private void InitScheduler() { }

		[Address(RVA = "0x130766C", Offset = "0x130766C", Length = "0x30")]
		[Token(Token = "0x60012E0")]
		private void InternalRemove(Timer timer) { }

		[Address(RVA = "0x1306C24", Offset = "0x1306C24", Length = "0xD4")]
		[Token(Token = "0x60012DD")]
		public void Remove(Timer timer) { }

		[Address(RVA = "0x13071E8", Offset = "0x13071E8", Length = "0x390")]
		[Token(Token = "0x60012E3")]
		private int RunSchedulerLoop() { }

		[Address(RVA = "0x13070B4", Offset = "0x13070B4", Length = "0x134")]
		[Token(Token = "0x60012DA")]
		private void SchedulerThread() { }

		[Address(RVA = "0x1307744", Offset = "0x1307744", Length = "0x78")]
		[Token(Token = "0x60012E1")]
		private static void TimerCB(object o) { }

		[Address(RVA = "0x130709C", Offset = "0x130709C", Length = "0x18")]
		[Token(Token = "0x60012D9")]
		private void WakeupScheduler() { }

	}

	[Token(Token = "0x200021E")]
	private struct TimerComparer : IComparer, IComparer<Timer>
	{

		[Address(RVA = "0x1306F30", Offset = "0x1306F30", Length = "0x70")]
		[Token(Token = "0x60012D7")]
		public override int Compare(Timer tx, Timer ty) { }

		[Address(RVA = "0x1306E98", Offset = "0x1306E98", Length = "0x98")]
		[Token(Token = "0x60012D6")]
		private override int System.Collections.IComparer.Compare(object x, object y) { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009E7")]
	private TimerCallback callback; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40009E8")]
	private object state; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40009E9")]
	private long due_time_ms; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40009EA")]
	private long period_ms; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40009EB")]
	private long next_run; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40009EC")]
	private bool disposed; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[Token(Token = "0x40009ED")]
	private bool is_dead; //Field offset: 0x41
	[FieldOffset(Offset = "0x42")]
	[Token(Token = "0x40009EE")]
	private bool is_added; //Field offset: 0x42

	[Token(Token = "0x170001C0")]
	private static Scheduler scheduler
	{
		[Address(RVA = "0x130673C", Offset = "0x130673C", Length = "0x88")]
		[Token(Token = "0x60012CC")]
		private get { } //Length: 136
	}

	[Address(RVA = "0x13067C4", Offset = "0x13067C4", Length = "0x4C")]
	[Token(Token = "0x60012CD")]
	public Timer(TimerCallback callback, object state, int dueTime, int period) { }

	[Address(RVA = "0x1306878", Offset = "0x1306878", Length = "0xD4")]
	[Token(Token = "0x60012CE")]
	public Timer(TimerCallback callback, object state, TimeSpan dueTime, TimeSpan period) { }

	[Address(RVA = "0x1306B14", Offset = "0x1306B14", Length = "0x20")]
	[Token(Token = "0x60012D0")]
	public bool Change(int dueTime, int period) { }

	[Address(RVA = "0x1306B34", Offset = "0x1306B34", Length = "0xB8")]
	[Token(Token = "0x60012D1")]
	public bool Change(TimeSpan dueTime, TimeSpan period) { }

	[Address(RVA = "0x130694C", Offset = "0x130694C", Length = "0x1C8")]
	[Token(Token = "0x60012D3")]
	private bool Change(long dueTime, long period, bool first) { }

	[Address(RVA = "0x1306BEC", Offset = "0x1306BEC", Length = "0x38")]
	[Token(Token = "0x60012D2")]
	public override void Dispose() { }

	[Address(RVA = "0x130673C", Offset = "0x130673C", Length = "0x88")]
	[Token(Token = "0x60012CC")]
	private static Scheduler get_scheduler() { }

	[Address(RVA = "0x1306CF8", Offset = "0x1306CF8", Length = "0x4")]
	[Token(Token = "0x60012D5")]
	private static long GetTimeMonotonic() { }

	[Address(RVA = "0x1306810", Offset = "0x1306810", Length = "0x68")]
	[Token(Token = "0x60012CF")]
	private void Init(TimerCallback callback, object state, long dueTime, long period) { }

	[Address(RVA = "0x1306E94", Offset = "0x1306E94", Length = "0x4")]
	[Token(Token = "0x60012D4")]
	internal void KeepRootedWhileScheduled() { }

}

