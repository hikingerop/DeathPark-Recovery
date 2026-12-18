namespace UnityEngine.Timeline;

[Token(Token = "0x200005E")]
public class TimeNotificationBehaviour : PlayableBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000060")]
	private sealed class <>c
	{
		[Token(Token = "0x4000160")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000161")]
		public static Comparison<NotificationEntry> <>9__12_0; //Field offset: 0x8

		[Address(RVA = "0x19C34D0", Offset = "0x19C34D0", Length = "0x5C")]
		[Token(Token = "0x600031F")]
		private static <>c() { }

		[Address(RVA = "0x19C352C", Offset = "0x19C352C", Length = "0x8")]
		[Token(Token = "0x6000320")]
		public <>c() { }

		[Address(RVA = "0x19C3534", Offset = "0x19C3534", Length = "0x10")]
		[Token(Token = "0x6000321")]
		internal int <SortNotifications>b__12_0(NotificationEntry x, NotificationEntry y) { }

	}

	[Token(Token = "0x200005F")]
	private struct NotificationEntry
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400015C")]
		public double time; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400015D")]
		public INotification payload; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400015E")]
		public bool notificationFired; //Field offset: 0x10
		[FieldOffset(Offset = "0x12")]
		[Token(Token = "0x400015F")]
		public NotificationFlags flags; //Field offset: 0x12

		[Token(Token = "0x170000CE")]
		public bool prewarm
		{
			[Address(RVA = "0x19C343C", Offset = "0x19C343C", Length = "0xC")]
			[Token(Token = "0x600031D")]
			 get { } //Length: 12
		}

		[Token(Token = "0x170000CD")]
		public bool triggerInEditor
		{
			[Address(RVA = "0x19C3448", Offset = "0x19C3448", Length = "0xC")]
			[Token(Token = "0x600031C")]
			 get { } //Length: 12
		}

		[Token(Token = "0x170000CF")]
		public bool triggerOnce
		{
			[Address(RVA = "0x19C2B24", Offset = "0x19C2B24", Length = "0xC")]
			[Token(Token = "0x600031E")]
			 get { } //Length: 12
		}

		[Address(RVA = "0x19C343C", Offset = "0x19C343C", Length = "0xC")]
		[Token(Token = "0x600031D")]
		public bool get_prewarm() { }

		[Address(RVA = "0x19C3448", Offset = "0x19C3448", Length = "0xC")]
		[Token(Token = "0x600031C")]
		public bool get_triggerInEditor() { }

		[Address(RVA = "0x19C2B24", Offset = "0x19C2B24", Length = "0xC")]
		[Token(Token = "0x600031E")]
		public bool get_triggerOnce() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000158")]
	private readonly List<NotificationEntry> m_Notifications; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000159")]
	private double m_PreviousTime; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400015A")]
	private bool m_NeedSortNotifications; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400015B")]
	private Playable m_TimeSource; //Field offset: 0x28

	[Token(Token = "0x170000CC")]
	public Playable timeSource
	{
		[Address(RVA = "0x19C269C", Offset = "0x19C269C", Length = "0x8")]
		[Token(Token = "0x600030F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x19C3454", Offset = "0x19C3454", Length = "0x7C")]
	[Token(Token = "0x600031B")]
	public TimeNotificationBehaviour() { }

	[Address(RVA = "0x19C27D0", Offset = "0x19C27D0", Length = "0x98")]
	[Token(Token = "0x6000311")]
	public void AddNotification(double time, INotification payload, NotificationFlags flags = 2) { }

	[Address(RVA = "0x19C33D0", Offset = "0x19C33D0", Length = "0x64")]
	[Token(Token = "0x6000316")]
	private static bool CanRestoreNotification(NotificationEntry e, FrameData info, double currentTime, double previousTime) { }

	[Address(RVA = "0x19C26A4", Offset = "0x19C26A4", Length = "0x12C")]
	[Token(Token = "0x6000310")]
	public static ScriptPlayable<TimeNotificationBehaviour> Create(PlayableGraph graph, double duration, DirectorWrapMode loopMode) { }

	[Address(RVA = "0x19C2B30", Offset = "0x19C2B30", Length = "0x18C")]
	[Token(Token = "0x6000313")]
	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C2868", Offset = "0x19C2868", Length = "0x1B0")]
	[Token(Token = "0x6000312")]
	public virtual void OnGraphStart(Playable playable) { }

	[Address(RVA = "0x19C2D4C", Offset = "0x19C2D4C", Length = "0x364")]
	[Token(Token = "0x6000314")]
	public virtual void PrepareFrame(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C3434", Offset = "0x19C3434", Length = "0x8")]
	[Token(Token = "0x600031A")]
	private static void Restore_internal(ref NotificationEntry e) { }

	[Address(RVA = "0x19C269C", Offset = "0x19C269C", Length = "0x8")]
	[Token(Token = "0x600030F")]
	public void set_timeSource(Playable value) { }

	[Address(RVA = "0x19C2A18", Offset = "0x19C2A18", Length = "0x10C")]
	[Token(Token = "0x6000315")]
	private void SortNotifications() { }

	[Address(RVA = "0x19C30B0", Offset = "0x19C30B0", Length = "0x114")]
	[Token(Token = "0x6000318")]
	private void SyncDurationWithExternalSource(Playable playable) { }

	[Address(RVA = "0x19C2CBC", Offset = "0x19C2CBC", Length = "0x90")]
	[Token(Token = "0x6000319")]
	private static void Trigger_internal(Playable playable, PlayableOutput output, ref NotificationEntry e) { }

	[Address(RVA = "0x19C31C4", Offset = "0x19C31C4", Length = "0x20C")]
	[Token(Token = "0x6000317")]
	private void TriggerNotificationsInRange(double start, double end, FrameData info, Playable playable, bool checkState) { }

}

