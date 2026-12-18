namespace System.Net;

[Token(Token = "0x2000214")]
internal static class TimerThread
{
	[Token(Token = "0x2000217")]
	public sealed class Callback : MulticastDelegate
	{

		[Address(RVA = "0x1768CE8", Offset = "0x1768CE8", Length = "0x104")]
		[Token(Token = "0x6000DCB")]
		public Callback(object object, IntPtr method) { }

		[Address(RVA = "0x1768DEC", Offset = "0x1768DEC", Length = "0x14")]
		[Token(Token = "0x6000DCC")]
		public override void Invoke(Timer timer, int timeNoticed, object context) { }

	}

	[Token(Token = "0x200021C")]
	private class InfiniteTimer : Timer
	{
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400085F")]
		private int cancelled; //Field offset: 0x18

		[Token(Token = "0x170002EF")]
		internal virtual bool HasExpired
		{
			[Address(RVA = "0x17694D8", Offset = "0x17694D8", Length = "0x8")]
			[Token(Token = "0x6000DDC")]
			internal get { } //Length: 8
		}

		[Address(RVA = "0x1769354", Offset = "0x1769354", Length = "0x2C")]
		[Token(Token = "0x6000DDB")]
		internal InfiniteTimer() { }

		[Address(RVA = "0x17694E0", Offset = "0x17694E0", Length = "0x24")]
		[Token(Token = "0x6000DDD")]
		internal virtual bool Cancel() { }

		[Address(RVA = "0x17694D8", Offset = "0x17694D8", Length = "0x8")]
		[Token(Token = "0x6000DDC")]
		internal virtual bool get_HasExpired() { }

	}

	[Token(Token = "0x2000219")]
	private class InfiniteTimerQueue : Queue
	{

		[Address(RVA = "0x17676C8", Offset = "0x17676C8", Length = "0x20")]
		[Token(Token = "0x6000DD0")]
		internal InfiniteTimerQueue() { }

		[Address(RVA = "0x17692E8", Offset = "0x17692E8", Length = "0x6C")]
		[Token(Token = "0x6000DD1")]
		internal virtual Timer CreateTimer(Callback callback, object context) { }

	}

	[Token(Token = "0x2000215")]
	public abstract class Queue
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400084F")]
		private readonly int m_DurationMilliseconds; //Field offset: 0x10

		[Token(Token = "0x170002E8")]
		internal int Duration
		{
			[Address(RVA = "0x1768C8C", Offset = "0x1768C8C", Length = "0x8")]
			[Token(Token = "0x6000DC3")]
			internal get { } //Length: 8
		}

		[Address(RVA = "0x1768C64", Offset = "0x1768C64", Length = "0x28")]
		[Token(Token = "0x6000DC2")]
		internal Queue(int durationMilliseconds) { }

		[Token(Token = "0x6000DC4")]
		internal abstract Timer CreateTimer(Callback callback, object context) { }

		[Address(RVA = "0x1768C8C", Offset = "0x1768C8C", Length = "0x8")]
		[Token(Token = "0x6000DC3")]
		internal int get_Duration() { }

	}

	[Token(Token = "0x2000216")]
	public abstract class Timer : IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000850")]
		private readonly int m_StartTimeMilliseconds; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000851")]
		private readonly int m_DurationMilliseconds; //Field offset: 0x14

		[Token(Token = "0x170002EA")]
		internal int Expiration
		{
			[Address(RVA = "0x1768CD0", Offset = "0x1768CD0", Length = "0xC")]
			[Token(Token = "0x6000DC7")]
			internal get { } //Length: 12
		}

		[Token(Token = "0x170002EB")]
		internal abstract bool HasExpired
		{
			[Token(Token = "0x6000DC9")]
			internal get { } //Length: 0
		}

		[Token(Token = "0x170002E9")]
		internal int StartTime
		{
			[Address(RVA = "0x1768CC8", Offset = "0x1768CC8", Length = "0x8")]
			[Token(Token = "0x6000DC6")]
			internal get { } //Length: 8
		}

		[Address(RVA = "0x1768C94", Offset = "0x1768C94", Length = "0x34")]
		[Token(Token = "0x6000DC5")]
		internal Timer(int durationMilliseconds) { }

		[Token(Token = "0x6000DC8")]
		internal abstract bool Cancel() { }

		[Address(RVA = "0x1768CDC", Offset = "0x1768CDC", Length = "0xC")]
		[Token(Token = "0x6000DCA")]
		public override void Dispose() { }

		[Address(RVA = "0x1768CD0", Offset = "0x1768CD0", Length = "0xC")]
		[Token(Token = "0x6000DC7")]
		internal int get_Expiration() { }

		[Token(Token = "0x6000DC9")]
		internal abstract bool get_HasExpired() { }

		[Address(RVA = "0x1768CC8", Offset = "0x1768CC8", Length = "0x8")]
		[Token(Token = "0x6000DC6")]
		internal int get_StartTime() { }

	}

	[Token(Token = "0x200021A")]
	private class TimerNode : Timer
	{
		[Token(Token = "0x200021B")]
		private enum TimerState
		{
			Ready = 0,
			Fired = 1,
			Cancelled = 2,
			Sentinel = 3,
		}

		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000854")]
		private TimerState m_TimerState; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000855")]
		private Callback m_Callback; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000856")]
		private object m_Context; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000857")]
		private object m_QueueLock; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000858")]
		private TimerNode next; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000859")]
		private TimerNode prev; //Field offset: 0x40

		[Token(Token = "0x170002EC")]
		internal virtual bool HasExpired
		{
			[Address(RVA = "0x1769380", Offset = "0x1769380", Length = "0x10")]
			[Token(Token = "0x6000DD4")]
			internal get { } //Length: 16
		}

		[Token(Token = "0x170002ED")]
		internal TimerNode Next
		{
			[Address(RVA = "0x1769390", Offset = "0x1769390", Length = "0x8")]
			[Token(Token = "0x6000DD5")]
			internal get { } //Length: 8
			[Address(RVA = "0x1769398", Offset = "0x1769398", Length = "0x8")]
			[Token(Token = "0x6000DD6")]
			internal set { } //Length: 8
		}

		[Token(Token = "0x170002EE")]
		internal TimerNode Prev
		{
			[Address(RVA = "0x17693A0", Offset = "0x17693A0", Length = "0x8")]
			[Token(Token = "0x6000DD7")]
			internal get { } //Length: 8
			[Address(RVA = "0x17693A8", Offset = "0x17693A8", Length = "0x8")]
			[Token(Token = "0x6000DD8")]
			internal set { } //Length: 8
		}

		[Address(RVA = "0x1769004", Offset = "0x1769004", Length = "0x58")]
		[Token(Token = "0x6000DD2")]
		internal TimerNode(Callback callback, object context, int durationMilliseconds, object queueLock) { }

		[Address(RVA = "0x1768E00", Offset = "0x1768E00", Length = "0x30")]
		[Token(Token = "0x6000DD3")]
		internal TimerNode() { }

		[Address(RVA = "0x17693B0", Offset = "0x17693B0", Length = "0x128")]
		[Token(Token = "0x6000DD9")]
		internal virtual bool Cancel() { }

		[Address(RVA = "0x176905C", Offset = "0x176905C", Length = "0x28C")]
		[Token(Token = "0x6000DDA")]
		internal bool Fire() { }

		[Address(RVA = "0x1769380", Offset = "0x1769380", Length = "0x10")]
		[Token(Token = "0x6000DD4")]
		internal virtual bool get_HasExpired() { }

		[Address(RVA = "0x1769390", Offset = "0x1769390", Length = "0x8")]
		[Token(Token = "0x6000DD5")]
		internal TimerNode get_Next() { }

		[Address(RVA = "0x17693A0", Offset = "0x17693A0", Length = "0x8")]
		[Token(Token = "0x6000DD7")]
		internal TimerNode get_Prev() { }

		[Address(RVA = "0x1769398", Offset = "0x1769398", Length = "0x8")]
		[Token(Token = "0x6000DD6")]
		internal void set_Next(TimerNode value) { }

		[Address(RVA = "0x17693A8", Offset = "0x17693A8", Length = "0x8")]
		[Token(Token = "0x6000DD8")]
		internal void set_Prev(TimerNode value) { }

	}

	[Token(Token = "0x2000218")]
	private class TimerQueue : Queue
	{
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000852")]
		private IntPtr m_ThisHandle; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000853")]
		private readonly TimerNode m_Timers; //Field offset: 0x20

		[Address(RVA = "0x17676E8", Offset = "0x17676E8", Length = "0x90")]
		[Token(Token = "0x6000DCD")]
		internal TimerQueue(int durationMilliseconds) { }

		[Address(RVA = "0x1768E30", Offset = "0x1768E30", Length = "0x1D4")]
		[Token(Token = "0x6000DCE")]
		internal virtual Timer CreateTimer(Callback callback, object context) { }

		[Address(RVA = "0x1768958", Offset = "0x1768958", Length = "0x1A0")]
		[Token(Token = "0x6000DCF")]
		internal bool Fire(out int nextExpiration) { }

	}

	[Token(Token = "0x4000847")]
	private static LinkedList<WeakReference> s_Queues; //Field offset: 0x0
	[Token(Token = "0x4000848")]
	private static LinkedList<WeakReference> s_NewQueues; //Field offset: 0x8
	[Token(Token = "0x4000849")]
	private static int s_ThreadState; //Field offset: 0x10
	[Token(Token = "0x400084A")]
	private static AutoResetEvent s_ThreadReadyEvent; //Field offset: 0x18
	[Token(Token = "0x400084B")]
	private static ManualResetEvent s_ThreadShutdownEvent; //Field offset: 0x20
	[Token(Token = "0x400084C")]
	private static WaitHandle[] s_ThreadEvents; //Field offset: 0x28
	[Token(Token = "0x400084D")]
	private static int s_CacheScanIteration; //Field offset: 0x30
	[Token(Token = "0x400084E")]
	private static Hashtable s_QueuesCache; //Field offset: 0x38

	[Address(RVA = "0x1767220", Offset = "0x1767220", Length = "0x274")]
	[Token(Token = "0x6000DBA")]
	private static TimerThread() { }

	[Address(RVA = "0x1767494", Offset = "0x1767494", Length = "0x234")]
	[Token(Token = "0x6000DBB")]
	internal static Queue CreateQueue(int durationMilliseconds) { }

	[Address(RVA = "0x1767778", Offset = "0x1767778", Length = "0x8AC")]
	[Token(Token = "0x6000DBC")]
	internal static Queue GetOrCreateQueue(int durationMilliseconds) { }

	[Address(RVA = "0x1768AF8", Offset = "0x1768AF8", Length = "0x24")]
	[Token(Token = "0x6000DC0")]
	private static bool IsTickBetween(int start, int end, int comparand) { }

	[Address(RVA = "0x1768BA0", Offset = "0x1768BA0", Length = "0xC4")]
	[Token(Token = "0x6000DC1")]
	private static void OnDomainUnload(object sender, EventArgs e) { }

	[Address(RVA = "0x1768024", Offset = "0x1768024", Length = "0x110")]
	[Token(Token = "0x6000DBD")]
	private static void Prod() { }

	[Address(RVA = "0x1768B24", Offset = "0x1768B24", Length = "0x7C")]
	[Token(Token = "0x6000DBF")]
	private static void StopTimerThread() { }

	[Address(RVA = "0x1768134", Offset = "0x1768134", Length = "0x824")]
	[Token(Token = "0x6000DBE")]
	private static void ThreadProc() { }

}

