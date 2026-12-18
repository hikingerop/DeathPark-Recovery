namespace UnityEngine.Timeline;

[Token(Token = "0x200002E")]
public class AudioPlayableAsset : PlayableAsset, ITimelineClipAsset
{
	[CompilerGenerated]
	[Token(Token = "0x200002F")]
	private sealed class <get_outputs>d__16 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000DD")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000DE")]
		private PlayableBinding <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000DF")]
		private int <>l__initialThreadId; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000E0")]
		public AudioPlayableAsset <>4__this; //Field offset: 0x40

		[Token(Token = "0x17000091")]
		private override PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current
		{
			[Address(RVA = "0x19B7BA0", Offset = "0x19B7BA0", Length = "0x10")]
			[DebuggerHidden]
			[Token(Token = "0x60001D4")]
			private get { } //Length: 16
		}

		[Token(Token = "0x17000092")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x19B7BE8", Offset = "0x19B7BE8", Length = "0x60")]
			[DebuggerHidden]
			[Token(Token = "0x60001D6")]
			private get { } //Length: 96
		}

		[Address(RVA = "0x19B790C", Offset = "0x19B790C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60001D1")]
		public <get_outputs>d__16(int <>1__state) { }

		[Address(RVA = "0x19B7B1C", Offset = "0x19B7B1C", Length = "0x84")]
		[Token(Token = "0x60001D3")]
		private override bool MoveNext() { }

		[Address(RVA = "0x19B7C48", Offset = "0x19B7C48", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x60001D7")]
		private override IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

		[Address(RVA = "0x19B7BA0", Offset = "0x19B7BA0", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x60001D4")]
		private override PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

		[Address(RVA = "0x19B7CE4", Offset = "0x19B7CE4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60001D8")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x19B7BE8", Offset = "0x19B7BE8", Length = "0x60")]
		[DebuggerHidden]
		[Token(Token = "0x60001D6")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x19B7BB0", Offset = "0x19B7BB0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60001D5")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x19B7B18", Offset = "0x19B7B18", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60001D2")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x40000D9")]
	private AudioClip m_Clip; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40000DA")]
	private bool m_Loop; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40000DB")]
	private float m_bufferingTime; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000DC")]
	private AudioClipProperties m_ClipProperties; //Field offset: 0x28

	[Token(Token = "0x1700008B")]
	internal float bufferingTime
	{
		[Address(RVA = "0x19B77B4", Offset = "0x19B77B4", Length = "0x8")]
		[Token(Token = "0x60001C6")]
		internal get { } //Length: 8
		[Address(RVA = "0x19B77BC", Offset = "0x19B77BC", Length = "0x8")]
		[Token(Token = "0x60001C7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700008C")]
	public AudioClip clip
	{
		[Address(RVA = "0x19B77C4", Offset = "0x19B77C4", Length = "0x8")]
		[Token(Token = "0x60001C8")]
		 get { } //Length: 8
		[Address(RVA = "0x19B77CC", Offset = "0x19B77CC", Length = "0x8")]
		[Token(Token = "0x60001C9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000090")]
	public override ClipCaps clipCaps
	{
		[Address(RVA = "0x19B7A98", Offset = "0x19B7A98", Length = "0xC")]
		[Token(Token = "0x60001CF")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700008E")]
	public virtual double duration
	{
		[Address(RVA = "0x19B77E4", Offset = "0x19B77E4", Length = "0xB4")]
		[Token(Token = "0x60001CC")]
		 get { } //Length: 180
	}

	[Token(Token = "0x1700008D")]
	public bool loop
	{
		[Address(RVA = "0x19B77D4", Offset = "0x19B77D4", Length = "0x8")]
		[Token(Token = "0x60001CA")]
		 get { } //Length: 8
		[Address(RVA = "0x19B77DC", Offset = "0x19B77DC", Length = "0x8")]
		[Token(Token = "0x60001CB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700008F")]
	public virtual IEnumerable<PlayableBinding> outputs
	{
		[Address(RVA = "0x19B7898", Offset = "0x19B7898", Length = "0x74")]
		[IteratorStateMachine(typeof(<get_outputs>d__16))]
		[Token(Token = "0x60001CD")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x19B7AA4", Offset = "0x19B7AA4", Length = "0x74")]
	[Token(Token = "0x60001D0")]
	public AudioPlayableAsset() { }

	[Address(RVA = "0x19B7940", Offset = "0x19B7940", Length = "0x158")]
	[Token(Token = "0x60001CE")]
	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	[Address(RVA = "0x19B77B4", Offset = "0x19B77B4", Length = "0x8")]
	[Token(Token = "0x60001C6")]
	internal float get_bufferingTime() { }

	[Address(RVA = "0x19B77C4", Offset = "0x19B77C4", Length = "0x8")]
	[Token(Token = "0x60001C8")]
	public AudioClip get_clip() { }

	[Address(RVA = "0x19B7A98", Offset = "0x19B7A98", Length = "0xC")]
	[Token(Token = "0x60001CF")]
	public override ClipCaps get_clipCaps() { }

	[Address(RVA = "0x19B77E4", Offset = "0x19B77E4", Length = "0xB4")]
	[Token(Token = "0x60001CC")]
	public virtual double get_duration() { }

	[Address(RVA = "0x19B77D4", Offset = "0x19B77D4", Length = "0x8")]
	[Token(Token = "0x60001CA")]
	public bool get_loop() { }

	[Address(RVA = "0x19B7898", Offset = "0x19B7898", Length = "0x74")]
	[IteratorStateMachine(typeof(<get_outputs>d__16))]
	[Token(Token = "0x60001CD")]
	public virtual IEnumerable<PlayableBinding> get_outputs() { }

	[Address(RVA = "0x19B77BC", Offset = "0x19B77BC", Length = "0x8")]
	[Token(Token = "0x60001C7")]
	internal void set_bufferingTime(float value) { }

	[Address(RVA = "0x19B77CC", Offset = "0x19B77CC", Length = "0x8")]
	[Token(Token = "0x60001C9")]
	public void set_clip(AudioClip value) { }

	[Address(RVA = "0x19B77DC", Offset = "0x19B77DC", Length = "0x8")]
	[Token(Token = "0x60001CB")]
	public void set_loop(bool value) { }

}

