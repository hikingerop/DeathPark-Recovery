namespace UnityEngine.Timeline;

[ExcludeFromPreset]
[Token(Token = "0x2000030")]
[TrackBindingType(typeof(AudioSource))]
[TrackClipType(typeof(AudioPlayableAsset), False)]
public class AudioTrack : TrackAsset
{
	[CompilerGenerated]
	[Token(Token = "0x2000031")]
	private sealed class <get_outputs>d__4 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000E2")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000E3")]
		private PlayableBinding <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000E4")]
		private int <>l__initialThreadId; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000E5")]
		public AudioTrack <>4__this; //Field offset: 0x40

		[Token(Token = "0x17000094")]
		private override PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current
		{
			[Address(RVA = "0x19B8784", Offset = "0x19B8784", Length = "0x10")]
			[DebuggerHidden]
			[Token(Token = "0x60001E1")]
			private get { } //Length: 16
		}

		[Token(Token = "0x17000095")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x19B87CC", Offset = "0x19B87CC", Length = "0x60")]
			[DebuggerHidden]
			[Token(Token = "0x60001E3")]
			private get { } //Length: 96
		}

		[Address(RVA = "0x19B85E0", Offset = "0x19B85E0", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60001DE")]
		public <get_outputs>d__4(int <>1__state) { }

		[Address(RVA = "0x19B8700", Offset = "0x19B8700", Length = "0x84")]
		[Token(Token = "0x60001E0")]
		private override bool MoveNext() { }

		[Address(RVA = "0x19B882C", Offset = "0x19B882C", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x60001E4")]
		private override IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

		[Address(RVA = "0x19B8784", Offset = "0x19B8784", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x60001E1")]
		private override PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

		[Address(RVA = "0x19B88C8", Offset = "0x19B88C8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60001E5")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x19B87CC", Offset = "0x19B87CC", Length = "0x60")]
		[DebuggerHidden]
		[Token(Token = "0x60001E3")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x19B8794", Offset = "0x19B8794", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60001E2")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x19B86FC", Offset = "0x19B86FC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60001DF")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	[Token(Token = "0x40000E1")]
	private AudioMixerProperties m_TrackProperties; //Field offset: 0xA0

	[Token(Token = "0x17000093")]
	public virtual IEnumerable<PlayableBinding> outputs
	{
		[Address(RVA = "0x19B856C", Offset = "0x19B856C", Length = "0x74")]
		[IteratorStateMachine(typeof(<get_outputs>d__4))]
		[Token(Token = "0x60001DB")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x19B866C", Offset = "0x19B866C", Length = "0x90")]
	[Token(Token = "0x60001DD")]
	public AudioTrack() { }

	[Address(RVA = "0x19B7E1C", Offset = "0x19B7E1C", Length = "0x6DC")]
	[Token(Token = "0x60001DA")]
	internal virtual Playable CompileClips(PlayableGraph graph, GameObject go, IList<TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree) { }

	[Address(RVA = "0x19B7CE8", Offset = "0x19B7CE8", Length = "0x134")]
	[Token(Token = "0x60001D9")]
	public TimelineClip CreateClip(AudioClip clip) { }

	[Address(RVA = "0x19B856C", Offset = "0x19B856C", Length = "0x74")]
	[IteratorStateMachine(typeof(<get_outputs>d__4))]
	[Token(Token = "0x60001DB")]
	public virtual IEnumerable<PlayableBinding> get_outputs() { }

	[Address(RVA = "0x19B8614", Offset = "0x19B8614", Length = "0x58")]
	[Token(Token = "0x60001DC")]
	private void OnValidate() { }

}

