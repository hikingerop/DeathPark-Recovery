namespace UnityEngine.Timeline;

[ExcludeFromPreset]
[Token(Token = "0x2000014")]
[TrackBindingType(typeof(Animator))]
[TrackClipType(typeof(AnimationPlayableAsset), False)]
public class AnimationTrack : TrackAsset, ILayerable
{
	[CompilerGenerated]
	[Token(Token = "0x2000016")]
	private sealed class <get_outputs>d__49 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005C")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400005D")]
		private PlayableBinding <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400005E")]
		private int <>l__initialThreadId; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400005F")]
		public AnimationTrack <>4__this; //Field offset: 0x40

		[Token(Token = "0x1700002D")]
		private override PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current
		{
			[Address(RVA = "0x19AAE9C", Offset = "0x19AAE9C", Length = "0x10")]
			[DebuggerHidden]
			[Token(Token = "0x60000A2")]
			private get { } //Length: 16
		}

		[Token(Token = "0x1700002E")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x19AAEE4", Offset = "0x19AAEE4", Length = "0x60")]
			[DebuggerHidden]
			[Token(Token = "0x60000A4")]
			private get { } //Length: 96
		}

		[Address(RVA = "0x19A6F1C", Offset = "0x19A6F1C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x600009F")]
		public <get_outputs>d__49(int <>1__state) { }

		[Address(RVA = "0x19AAE18", Offset = "0x19AAE18", Length = "0x84")]
		[Token(Token = "0x60000A1")]
		private override bool MoveNext() { }

		[Address(RVA = "0x19AAF44", Offset = "0x19AAF44", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x60000A5")]
		private override IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

		[Address(RVA = "0x19AAE9C", Offset = "0x19AAE9C", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x60000A2")]
		private override PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

		[Address(RVA = "0x19AAFE0", Offset = "0x19AAFE0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60000A6")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x19AAEE4", Offset = "0x19AAEE4", Length = "0x60")]
		[DebuggerHidden]
		[Token(Token = "0x60000A4")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x19AAEAC", Offset = "0x19AAEAC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60000A3")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x19AAE14", Offset = "0x19AAE14", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60000A0")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000015")]
	private static class AnimationTrackUpgrade
	{

		[Address(RVA = "0x19AAC38", Offset = "0x19AAC38", Length = "0x1C")]
		[Token(Token = "0x600009E")]
		public static void ConvertInfiniteTrack(AnimationTrack track) { }

		[Address(RVA = "0x19AABB4", Offset = "0x19AABB4", Length = "0x84")]
		[Token(Token = "0x600009D")]
		public static void ConvertRootMotion(AnimationTrack track) { }

		[Address(RVA = "0x19AAB20", Offset = "0x19AAB20", Length = "0x94")]
		[Token(Token = "0x600009C")]
		public static void ConvertRotationsToEuler(AnimationTrack track) { }

	}

	[Token(Token = "0x4000047")]
	private const string k_DefaultInfiniteClipName = "Recorded"; //Field offset: 0x0
	[Token(Token = "0x4000048")]
	private const string k_DefaultRecordableClipName = "Recorded"; //Field offset: 0x0
	[Token(Token = "0x4000058")]
	private static readonly Queue<Transform> s_CachedQueue; //Field offset: 0x0
	[FieldOffset(Offset = "0xA0")]
	[FormerlySerializedAs("m_OpenClipPreExtrapolation")]
	[SerializeField]
	[Token(Token = "0x4000049")]
	private ClipExtrapolation m_InfiniteClipPreExtrapolation; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[FormerlySerializedAs("m_OpenClipPostExtrapolation")]
	[SerializeField]
	[Token(Token = "0x400004A")]
	private ClipExtrapolation m_InfiniteClipPostExtrapolation; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[FormerlySerializedAs("m_OpenClipOffsetPosition")]
	[SerializeField]
	[Token(Token = "0x400004B")]
	private Vector3 m_InfiniteClipOffsetPosition; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB4")]
	[FormerlySerializedAs("m_OpenClipOffsetEulerAngles")]
	[SerializeField]
	[Token(Token = "0x400004C")]
	private Vector3 m_InfiniteClipOffsetEulerAngles; //Field offset: 0xB4
	[FieldOffset(Offset = "0xC0")]
	[FormerlySerializedAs("m_OpenClipTimeOffset")]
	[SerializeField]
	[Token(Token = "0x400004D")]
	private double m_InfiniteClipTimeOffset; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[FormerlySerializedAs("m_OpenClipRemoveOffset")]
	[SerializeField]
	[Token(Token = "0x400004E")]
	private bool m_InfiniteClipRemoveOffset; //Field offset: 0xC8
	[FieldOffset(Offset = "0xC9")]
	[SerializeField]
	[Token(Token = "0x400004F")]
	private bool m_InfiniteClipApplyFootIK; //Field offset: 0xC9
	[FieldOffset(Offset = "0xCC")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000050")]
	private LoopMode mInfiniteClipLoop; //Field offset: 0xCC
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	[Token(Token = "0x4000051")]
	private MatchTargetFields m_MatchTargetFields; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD4")]
	[SerializeField]
	[Token(Token = "0x4000052")]
	private Vector3 m_Position; //Field offset: 0xD4
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	[Token(Token = "0x4000053")]
	private Vector3 m_EulerAngles; //Field offset: 0xE0
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	[Token(Token = "0x4000054")]
	private AvatarMask m_AvatarMask; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	[Token(Token = "0x4000055")]
	private bool m_ApplyAvatarMask; //Field offset: 0xF8
	[FieldOffset(Offset = "0xFC")]
	[SerializeField]
	[Token(Token = "0x4000056")]
	private TrackOffset m_TrackOffset; //Field offset: 0xFC
	[FieldOffset(Offset = "0x100")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000057")]
	private AnimationClip m_InfiniteClip; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[HideInInspector]
	[Obsolete("Use m_InfiniteClipOffsetEulerAngles Instead", False)]
	[SerializeField]
	[Token(Token = "0x4000059")]
	private Quaternion m_OpenClipOffsetRotation; //Field offset: 0x108
	[FieldOffset(Offset = "0x118")]
	[HideInInspector]
	[Obsolete("Use m_RotationEuler Instead", False)]
	[SerializeField]
	[Token(Token = "0x400005A")]
	private Quaternion m_Rotation; //Field offset: 0x118
	[FieldOffset(Offset = "0x128")]
	[HideInInspector]
	[Obsolete("Use m_RootTransformOffsetMode", False)]
	[SerializeField]
	[Token(Token = "0x400005B")]
	private bool m_ApplyOffsets; //Field offset: 0x128

	[Token(Token = "0x1700001D")]
	public bool applyAvatarMask
	{
		[Address(RVA = "0x19A6DDC", Offset = "0x19A6DDC", Length = "0x8")]
		[Token(Token = "0x600005C")]
		 get { } //Length: 8
		[Address(RVA = "0x19A6DE4", Offset = "0x19A6DE4", Length = "0x8")]
		[Token(Token = "0x600005D")]
		 set { } //Length: 8
	}

	[Obsolete("applyOffset is deprecated. Use trackOffset instead", True)]
	[Token(Token = "0x17000017")]
	public bool applyOffsets
	{
		[Address(RVA = "0x19A6D7C", Offset = "0x19A6D7C", Length = "0x8")]
		[Token(Token = "0x6000050")]
		 get { } //Length: 8
		[Address(RVA = "0x19A6D84", Offset = "0x19A6D84", Length = "0x4")]
		[Token(Token = "0x6000051")]
		 set { } //Length: 4
	}

	[Token(Token = "0x1700001C")]
	public AvatarMask avatarMask
	{
		[Address(RVA = "0x19A6DCC", Offset = "0x19A6DCC", Length = "0x8")]
		[Token(Token = "0x600005A")]
		 get { } //Length: 8
		[Address(RVA = "0x19A6DD4", Offset = "0x19A6DD4", Length = "0x8")]
		[Token(Token = "0x600005B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	public Vector3 eulerAngles
	{
		[Address(RVA = "0x19A6D64", Offset = "0x19A6D64", Length = "0xC")]
		[Token(Token = "0x600004E")]
		 get { } //Length: 12
		[Address(RVA = "0x19A6D70", Offset = "0x19A6D70", Length = "0xC")]
		[Token(Token = "0x600004F")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700001F")]
	public bool inClipMode
	{
		[Address(RVA = "0x19A6F50", Offset = "0x19A6F50", Length = "0x34")]
		[Token(Token = "0x6000060")]
		 get { } //Length: 52
	}

	[Token(Token = "0x1700001A")]
	public internal AnimationClip infiniteClip
	{
		[Address(RVA = "0x19A6DAC", Offset = "0x19A6DAC", Length = "0x8")]
		[Token(Token = "0x6000056")]
		 get { } //Length: 8
		[Address(RVA = "0x19A6DB4", Offset = "0x19A6DB4", Length = "0x8")]
		[Token(Token = "0x6000057")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000023")]
	internal bool infiniteClipApplyFootIK
	{
		[Address(RVA = "0x19A70CC", Offset = "0x19A70CC", Length = "0x8")]
		[Token(Token = "0x6000067")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A70D4", Offset = "0x19A70D4", Length = "0x8")]
		[Token(Token = "0x6000068")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000027")]
	internal LoopMode infiniteClipLoop
	{
		[Address(RVA = "0x19A710C", Offset = "0x19A710C", Length = "0x8")]
		[Token(Token = "0x600006F")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A7114", Offset = "0x19A7114", Length = "0x8")]
		[Token(Token = "0x6000070")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000022")]
	public Vector3 infiniteClipOffsetEulerAngles
	{
		[Address(RVA = "0x19A70B4", Offset = "0x19A70B4", Length = "0xC")]
		[Token(Token = "0x6000065")]
		 get { } //Length: 12
		[Address(RVA = "0x19A70C0", Offset = "0x19A70C0", Length = "0xC")]
		[Token(Token = "0x6000066")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000020")]
	public Vector3 infiniteClipOffsetPosition
	{
		[Address(RVA = "0x19A7030", Offset = "0x19A7030", Length = "0xC")]
		[Token(Token = "0x6000061")]
		 get { } //Length: 12
		[Address(RVA = "0x19A703C", Offset = "0x19A703C", Length = "0xC")]
		[Token(Token = "0x6000062")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000021")]
	public Quaternion infiniteClipOffsetRotation
	{
		[Address(RVA = "0x19A7048", Offset = "0x19A7048", Length = "0x30")]
		[Token(Token = "0x6000063")]
		 get { } //Length: 48
		[Address(RVA = "0x19A7078", Offset = "0x19A7078", Length = "0x3C")]
		[Token(Token = "0x6000064")]
		 set { } //Length: 60
	}

	[Token(Token = "0x17000026")]
	public ClipExtrapolation infiniteClipPostExtrapolation
	{
		[Address(RVA = "0x19A70FC", Offset = "0x19A70FC", Length = "0x8")]
		[Token(Token = "0x600006D")]
		 get { } //Length: 8
		[Address(RVA = "0x19A7104", Offset = "0x19A7104", Length = "0x8")]
		[Token(Token = "0x600006E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000025")]
	public ClipExtrapolation infiniteClipPreExtrapolation
	{
		[Address(RVA = "0x19A70EC", Offset = "0x19A70EC", Length = "0x8")]
		[Token(Token = "0x600006B")]
		 get { } //Length: 8
		[Address(RVA = "0x19A70F4", Offset = "0x19A70F4", Length = "0x8")]
		[Token(Token = "0x600006C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001B")]
	internal bool infiniteClipRemoveOffset
	{
		[Address(RVA = "0x19A6DBC", Offset = "0x19A6DBC", Length = "0x8")]
		[Token(Token = "0x6000058")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A6DC4", Offset = "0x19A6DC4", Length = "0x8")]
		[Token(Token = "0x6000059")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000024")]
	internal double infiniteClipTimeOffset
	{
		[Address(RVA = "0x19A70DC", Offset = "0x19A70DC", Length = "0x8")]
		[Token(Token = "0x6000069")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A70E4", Offset = "0x19A70E4", Length = "0x8")]
		[Token(Token = "0x600006A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public MatchTargetFields matchTargetFields
	{
		[Address(RVA = "0x19A6D98", Offset = "0x19A6D98", Length = "0x8")]
		[Token(Token = "0x6000054")]
		 get { } //Length: 8
		[Address(RVA = "0x19A6DA0", Offset = "0x19A6DA0", Length = "0xC")]
		[Token(Token = "0x6000055")]
		 set { } //Length: 12
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("openClipOffsetEulerAngles has been deprecated. Use infiniteClipOffsetEulerAngles instead. (UnityUpgradable) -> infiniteClipOffsetEulerAngles", True)]
	[Token(Token = "0x1700002A")]
	public Vector3 openClipOffsetEulerAngles
	{
		[Address(RVA = "0x19AAA98", Offset = "0x19AAA98", Length = "0xC")]
		[Token(Token = "0x6000093")]
		 get { } //Length: 12
		[Address(RVA = "0x19AAAA4", Offset = "0x19AAAA4", Length = "0xC")]
		[Token(Token = "0x6000094")]
		 set { } //Length: 12
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("openClipOffsetPosition has been deprecated. Use infiniteClipOffsetPosition instead. (UnityUpgradable) -> infiniteClipOffsetPosition", True)]
	[Token(Token = "0x17000028")]
	public Vector3 openClipOffsetPosition
	{
		[Address(RVA = "0x19AAA4C", Offset = "0x19AAA4C", Length = "0xC")]
		[Token(Token = "0x600008F")]
		 get { } //Length: 12
		[Address(RVA = "0x19AAA58", Offset = "0x19AAA58", Length = "0xC")]
		[Token(Token = "0x6000090")]
		 set { } //Length: 12
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("openClipOffsetRotation has been deprecated. Use infiniteClipOffsetRotation instead. (UnityUpgradable) -> infiniteClipOffsetRotation", True)]
	[Token(Token = "0x17000029")]
	public Quaternion openClipOffsetRotation
	{
		[Address(RVA = "0x19AAA64", Offset = "0x19AAA64", Length = "0x30")]
		[Token(Token = "0x6000091")]
		 get { } //Length: 48
		[Address(RVA = "0x19AAA94", Offset = "0x19AAA94", Length = "0x4")]
		[Token(Token = "0x6000092")]
		 set { } //Length: 4
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("openClipPostExtrapolation has been deprecated. Use infiniteClipPostExtrapolation instead. (UnityUpgradable) -> infiniteClipPostExtrapolation", True)]
	[Token(Token = "0x1700002C")]
	public ClipExtrapolation openClipPostExtrapolation
	{
		[Address(RVA = "0x19AAAC0", Offset = "0x19AAAC0", Length = "0x8")]
		[Token(Token = "0x6000097")]
		 get { } //Length: 8
		[Address(RVA = "0x19AAAC8", Offset = "0x19AAAC8", Length = "0x8")]
		[Token(Token = "0x6000098")]
		 set { } //Length: 8
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("openClipPreExtrapolation has been deprecated. Use infiniteClipPreExtrapolation instead. (UnityUpgradable) -> infiniteClipPreExtrapolation", True)]
	[Token(Token = "0x1700002B")]
	public ClipExtrapolation openClipPreExtrapolation
	{
		[Address(RVA = "0x19AAAB0", Offset = "0x19AAAB0", Length = "0x8")]
		[Token(Token = "0x6000095")]
		 get { } //Length: 8
		[Address(RVA = "0x19AAAB8", Offset = "0x19AAAB8", Length = "0x8")]
		[Token(Token = "0x6000096")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public virtual IEnumerable<PlayableBinding> outputs
	{
		[Address(RVA = "0x19A6EA8", Offset = "0x19A6EA8", Length = "0x74")]
		[IteratorStateMachine(typeof(<get_outputs>d__49))]
		[Token(Token = "0x600005F")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000014")]
	public Vector3 position
	{
		[Address(RVA = "0x19A6CE0", Offset = "0x19A6CE0", Length = "0xC")]
		[Token(Token = "0x600004A")]
		 get { } //Length: 12
		[Address(RVA = "0x19A6CEC", Offset = "0x19A6CEC", Length = "0xC")]
		[Token(Token = "0x600004B")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000015")]
	public Quaternion rotation
	{
		[Address(RVA = "0x19A6CF8", Offset = "0x19A6CF8", Length = "0x30")]
		[Token(Token = "0x600004C")]
		 get { } //Length: 48
		[Address(RVA = "0x19A6D28", Offset = "0x19A6D28", Length = "0x3C")]
		[Token(Token = "0x600004D")]
		 set { } //Length: 60
	}

	[Token(Token = "0x17000018")]
	public TrackOffset trackOffset
	{
		[Address(RVA = "0x19A6D88", Offset = "0x19A6D88", Length = "0x8")]
		[Token(Token = "0x6000052")]
		 get { } //Length: 8
		[Address(RVA = "0x19A6D90", Offset = "0x19A6D90", Length = "0x8")]
		[Token(Token = "0x6000053")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x19AAD84", Offset = "0x19AAD84", Length = "0x90")]
	[Token(Token = "0x600009B")]
	private static AnimationTrack() { }

	[Address(RVA = "0x19AAC54", Offset = "0x19AAC54", Length = "0x130")]
	[Token(Token = "0x600009A")]
	public AnimationTrack() { }

	[Address(RVA = "0x19A80F4", Offset = "0x19A80F4", Length = "0x39C")]
	[Token(Token = "0x600008D")]
	internal bool AnimatesRootTransform() { }

	[Address(RVA = "0x19A8490", Offset = "0x19A8490", Length = "0x1C4")]
	[Token(Token = "0x6000084")]
	private Playable ApplyTrackOffset(PlayableGraph graph, Playable root, GameObject go, AppliedOffsetMode mode) { }

	[Address(RVA = "0x19A7234", Offset = "0x19A7234", Length = "0x218")]
	[Token(Token = "0x6000087")]
	private void AssignAnimationClip(TimelineClip clip, AnimationClip animClip) { }

	[Address(RVA = "0x19A9A14", Offset = "0x19A9A14", Length = "0x4")]
	[Token(Token = "0x600007C")]
	private void AttachDefaultBlend(PlayableGraph graph, AnimationLayerMixerPlayable mixer, bool requireOffset) { }

	[Address(RVA = "0x19A9A28", Offset = "0x19A9A28", Length = "0x160")]
	[Token(Token = "0x600007D")]
	private Playable AttachOffsetPlayable(PlayableGraph graph, Playable playable, Vector3 pos, Quaternion rot) { }

	[Address(RVA = "0x19A7AA4", Offset = "0x19A7AA4", Length = "0x74")]
	[Token(Token = "0x6000076")]
	protected private virtual int CalculateItemsHash() { }

	[Address(RVA = "0x19A6DEC", Offset = "0x19A6DEC", Length = "0xBC")]
	[Token(Token = "0x600005E")]
	internal virtual bool CanCompileClips() { }

	[Address(RVA = "0x19A7C8C", Offset = "0x19A7C8C", Length = "0x40C")]
	[Token(Token = "0x6000078")]
	private Playable CompileTrackPlayable(PlayableGraph graph, AnimationTrack track, GameObject go, IntervalTree<RuntimeElement> tree, AppliedOffsetMode mode) { }

	[Address(RVA = "0x19A718C", Offset = "0x19A718C", Length = "0xA8")]
	[Token(Token = "0x6000072")]
	public TimelineClip CreateClip(AnimationClip clip) { }

	[Address(RVA = "0x19A9510", Offset = "0x19A9510", Length = "0x74")]
	[Token(Token = "0x6000082")]
	private static AnimationLayerMixerPlayable CreateGroupMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	[Address(RVA = "0x19A744C", Offset = "0x19A744C", Length = "0x104")]
	[Token(Token = "0x6000073")]
	public void CreateInfiniteClip(string infiniteClipName) { }

	[Address(RVA = "0x19A9584", Offset = "0x19A9584", Length = "0x380")]
	[Token(Token = "0x6000083")]
	private Playable CreateInfiniteTrackPlayable(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree, AppliedOffsetMode mode) { }

	[Address(RVA = "0x19A86A4", Offset = "0x19A86A4", Length = "0x91C")]
	[Token(Token = "0x600007A")]
	internal virtual Playable CreateMixerPlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree) { }

	[Address(RVA = "0x19A7550", Offset = "0x19A7550", Length = "0x140")]
	[Token(Token = "0x6000074")]
	public TimelineClip CreateRecordableClip(string animClipName) { }

	[Address(RVA = "0x19AA864", Offset = "0x19AA864", Length = "0x1E4")]
	[Token(Token = "0x600008E")]
	private static Transform FindInHierarchyBreadthFirst(Transform t, string name) { }

	[Address(RVA = "0x19AA3BC", Offset = "0x19AA3BC", Length = "0x4")]
	[Token(Token = "0x6000088")]
	public virtual void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	[Address(RVA = "0x19A6DDC", Offset = "0x19A6DDC", Length = "0x8")]
	[Token(Token = "0x600005C")]
	public bool get_applyAvatarMask() { }

	[Address(RVA = "0x19A6D7C", Offset = "0x19A6D7C", Length = "0x8")]
	[Token(Token = "0x6000050")]
	public bool get_applyOffsets() { }

	[Address(RVA = "0x19A6DCC", Offset = "0x19A6DCC", Length = "0x8")]
	[Token(Token = "0x600005A")]
	public AvatarMask get_avatarMask() { }

	[Address(RVA = "0x19A6D64", Offset = "0x19A6D64", Length = "0xC")]
	[Token(Token = "0x600004E")]
	public Vector3 get_eulerAngles() { }

	[Address(RVA = "0x19A6F50", Offset = "0x19A6F50", Length = "0x34")]
	[Token(Token = "0x6000060")]
	public bool get_inClipMode() { }

	[Address(RVA = "0x19A6DAC", Offset = "0x19A6DAC", Length = "0x8")]
	[Token(Token = "0x6000056")]
	public AnimationClip get_infiniteClip() { }

	[Address(RVA = "0x19A70CC", Offset = "0x19A70CC", Length = "0x8")]
	[Token(Token = "0x6000067")]
	internal bool get_infiniteClipApplyFootIK() { }

	[Address(RVA = "0x19A710C", Offset = "0x19A710C", Length = "0x8")]
	[Token(Token = "0x600006F")]
	internal LoopMode get_infiniteClipLoop() { }

	[Address(RVA = "0x19A70B4", Offset = "0x19A70B4", Length = "0xC")]
	[Token(Token = "0x6000065")]
	public Vector3 get_infiniteClipOffsetEulerAngles() { }

	[Address(RVA = "0x19A7030", Offset = "0x19A7030", Length = "0xC")]
	[Token(Token = "0x6000061")]
	public Vector3 get_infiniteClipOffsetPosition() { }

	[Address(RVA = "0x19A7048", Offset = "0x19A7048", Length = "0x30")]
	[Token(Token = "0x6000063")]
	public Quaternion get_infiniteClipOffsetRotation() { }

	[Address(RVA = "0x19A70FC", Offset = "0x19A70FC", Length = "0x8")]
	[Token(Token = "0x600006D")]
	public ClipExtrapolation get_infiniteClipPostExtrapolation() { }

	[Address(RVA = "0x19A70EC", Offset = "0x19A70EC", Length = "0x8")]
	[Token(Token = "0x600006B")]
	public ClipExtrapolation get_infiniteClipPreExtrapolation() { }

	[Address(RVA = "0x19A6DBC", Offset = "0x19A6DBC", Length = "0x8")]
	[Token(Token = "0x6000058")]
	internal bool get_infiniteClipRemoveOffset() { }

	[Address(RVA = "0x19A70DC", Offset = "0x19A70DC", Length = "0x8")]
	[Token(Token = "0x6000069")]
	internal double get_infiniteClipTimeOffset() { }

	[Address(RVA = "0x19A6D98", Offset = "0x19A6D98", Length = "0x8")]
	[Token(Token = "0x6000054")]
	public MatchTargetFields get_matchTargetFields() { }

	[Address(RVA = "0x19AAA98", Offset = "0x19AAA98", Length = "0xC")]
	[Token(Token = "0x6000093")]
	public Vector3 get_openClipOffsetEulerAngles() { }

	[Address(RVA = "0x19AAA4C", Offset = "0x19AAA4C", Length = "0xC")]
	[Token(Token = "0x600008F")]
	public Vector3 get_openClipOffsetPosition() { }

	[Address(RVA = "0x19AAA64", Offset = "0x19AAA64", Length = "0x30")]
	[Token(Token = "0x6000091")]
	public Quaternion get_openClipOffsetRotation() { }

	[Address(RVA = "0x19AAAC0", Offset = "0x19AAAC0", Length = "0x8")]
	[Token(Token = "0x6000097")]
	public ClipExtrapolation get_openClipPostExtrapolation() { }

	[Address(RVA = "0x19AAAB0", Offset = "0x19AAAB0", Length = "0x8")]
	[Token(Token = "0x6000095")]
	public ClipExtrapolation get_openClipPreExtrapolation() { }

	[Address(RVA = "0x19A6EA8", Offset = "0x19A6EA8", Length = "0x74")]
	[IteratorStateMachine(typeof(<get_outputs>d__49))]
	[Token(Token = "0x600005F")]
	public virtual IEnumerable<PlayableBinding> get_outputs() { }

	[Address(RVA = "0x19A6CE0", Offset = "0x19A6CE0", Length = "0xC")]
	[Token(Token = "0x600004A")]
	public Vector3 get_position() { }

	[Address(RVA = "0x19A6CF8", Offset = "0x19A6CF8", Length = "0x30")]
	[Token(Token = "0x600004C")]
	public Quaternion get_rotation() { }

	[Address(RVA = "0x19A6D88", Offset = "0x19A6D88", Length = "0x8")]
	[Token(Token = "0x6000052")]
	public TrackOffset get_trackOffset() { }

	[Address(RVA = "0x19AA3C0", Offset = "0x19AA3C0", Length = "0x4A4")]
	[Token(Token = "0x6000089")]
	private void GetAnimationClips(List<AnimationClip> animClips) { }

	[Address(RVA = "0x19A9B88", Offset = "0x19A9B88", Length = "0x1E8")]
	[Token(Token = "0x6000081")]
	internal Animator GetBinding(PlayableDirector director) { }

	[Address(RVA = "0x19A9508", Offset = "0x19A9508", Length = "0x8")]
	[Token(Token = "0x600007B")]
	private int GetDefaultBlendCount() { }

	[Address(RVA = "0x19A9EBC", Offset = "0x19A9EBC", Length = "0x9C")]
	[Token(Token = "0x6000085")]
	internal virtual void GetEvaluationTime(out double outStart, out double outDuration) { }

	[Address(RVA = "0x19A8FC0", Offset = "0x19A8FC0", Length = "0x1EC")]
	[Token(Token = "0x600008C")]
	private Transform GetGenericRootNode(GameObject gameObject) { }

	[Address(RVA = "0x19A9424", Offset = "0x19A9424", Length = "0xE4")]
	[Token(Token = "0x600008A")]
	private AppliedOffsetMode GetOffsetMode(GameObject go, bool animatesRootTransform) { }

	[Address(RVA = "0x19AA150", Offset = "0x19AA150", Length = "0xFC")]
	[Token(Token = "0x6000086")]
	internal virtual void GetSequenceTime(out double outStart, out double outDuration) { }

	[Address(RVA = "0x19A9D70", Offset = "0x19A9D70", Length = "0x120")]
	[Token(Token = "0x6000080")]
	private bool HasController(GameObject gameObject) { }

	[Address(RVA = "0x19A91AC", Offset = "0x19A91AC", Length = "0x260")]
	[Token(Token = "0x600008B")]
	private bool IsRootTransformDisabledByMask(GameObject gameObject, Transform genericRootNode) { }

	[Address(RVA = "0x19A78E8", Offset = "0x19A78E8", Length = "0x40")]
	[Token(Token = "0x6000075")]
	protected virtual void OnCreateClip(TimelineClip clip) { }

	[Address(RVA = "0x19AAAD0", Offset = "0x19AAAD0", Length = "0x50")]
	[Token(Token = "0x6000099")]
	internal virtual void OnUpgradeFromVersion(int oldVersion) { }

	[Address(RVA = "0x19A9904", Offset = "0x19A9904", Length = "0x110")]
	[Token(Token = "0x600007E")]
	private bool RequiresMotionXPlayable(AppliedOffsetMode mode, GameObject gameObject) { }

	[Address(RVA = "0x19A711C", Offset = "0x19A711C", Length = "0x6C")]
	[ContextMenu("Reset Offsets")]
	[Token(Token = "0x6000071")]
	private void ResetOffsets() { }

	[Address(RVA = "0x19A6DE4", Offset = "0x19A6DE4", Length = "0x8")]
	[Token(Token = "0x600005D")]
	public void set_applyAvatarMask(bool value) { }

	[Address(RVA = "0x19A6D84", Offset = "0x19A6D84", Length = "0x4")]
	[Token(Token = "0x6000051")]
	public void set_applyOffsets(bool value) { }

	[Address(RVA = "0x19A6DD4", Offset = "0x19A6DD4", Length = "0x8")]
	[Token(Token = "0x600005B")]
	public void set_avatarMask(AvatarMask value) { }

	[Address(RVA = "0x19A6D70", Offset = "0x19A6D70", Length = "0xC")]
	[Token(Token = "0x600004F")]
	public void set_eulerAngles(Vector3 value) { }

	[Address(RVA = "0x19A6DB4", Offset = "0x19A6DB4", Length = "0x8")]
	[Token(Token = "0x6000057")]
	internal void set_infiniteClip(AnimationClip value) { }

	[Address(RVA = "0x19A70D4", Offset = "0x19A70D4", Length = "0x8")]
	[Token(Token = "0x6000068")]
	internal void set_infiniteClipApplyFootIK(bool value) { }

	[Address(RVA = "0x19A7114", Offset = "0x19A7114", Length = "0x8")]
	[Token(Token = "0x6000070")]
	internal void set_infiniteClipLoop(LoopMode value) { }

	[Address(RVA = "0x19A70C0", Offset = "0x19A70C0", Length = "0xC")]
	[Token(Token = "0x6000066")]
	public void set_infiniteClipOffsetEulerAngles(Vector3 value) { }

	[Address(RVA = "0x19A703C", Offset = "0x19A703C", Length = "0xC")]
	[Token(Token = "0x6000062")]
	public void set_infiniteClipOffsetPosition(Vector3 value) { }

	[Address(RVA = "0x19A7078", Offset = "0x19A7078", Length = "0x3C")]
	[Token(Token = "0x6000064")]
	public void set_infiniteClipOffsetRotation(Quaternion value) { }

	[Address(RVA = "0x19A7104", Offset = "0x19A7104", Length = "0x8")]
	[Token(Token = "0x600006E")]
	public void set_infiniteClipPostExtrapolation(ClipExtrapolation value) { }

	[Address(RVA = "0x19A70F4", Offset = "0x19A70F4", Length = "0x8")]
	[Token(Token = "0x600006C")]
	public void set_infiniteClipPreExtrapolation(ClipExtrapolation value) { }

	[Address(RVA = "0x19A6DC4", Offset = "0x19A6DC4", Length = "0x8")]
	[Token(Token = "0x6000059")]
	internal void set_infiniteClipRemoveOffset(bool value) { }

	[Address(RVA = "0x19A70E4", Offset = "0x19A70E4", Length = "0x8")]
	[Token(Token = "0x600006A")]
	internal void set_infiniteClipTimeOffset(double value) { }

	[Address(RVA = "0x19A6DA0", Offset = "0x19A6DA0", Length = "0xC")]
	[Token(Token = "0x6000055")]
	public void set_matchTargetFields(MatchTargetFields value) { }

	[Address(RVA = "0x19AAAA4", Offset = "0x19AAAA4", Length = "0xC")]
	[Token(Token = "0x6000094")]
	public void set_openClipOffsetEulerAngles(Vector3 value) { }

	[Address(RVA = "0x19AAA58", Offset = "0x19AAA58", Length = "0xC")]
	[Token(Token = "0x6000090")]
	public void set_openClipOffsetPosition(Vector3 value) { }

	[Address(RVA = "0x19AAA94", Offset = "0x19AAA94", Length = "0x4")]
	[Token(Token = "0x6000092")]
	public void set_openClipOffsetRotation(Quaternion value) { }

	[Address(RVA = "0x19AAAC8", Offset = "0x19AAAC8", Length = "0x8")]
	[Token(Token = "0x6000098")]
	public void set_openClipPostExtrapolation(ClipExtrapolation value) { }

	[Address(RVA = "0x19AAAB8", Offset = "0x19AAAB8", Length = "0x8")]
	[Token(Token = "0x6000096")]
	public void set_openClipPreExtrapolation(ClipExtrapolation value) { }

	[Address(RVA = "0x19A6CEC", Offset = "0x19A6CEC", Length = "0xC")]
	[Token(Token = "0x600004B")]
	public void set_position(Vector3 value) { }

	[Address(RVA = "0x19A6D28", Offset = "0x19A6D28", Length = "0x3C")]
	[Token(Token = "0x600004D")]
	public void set_rotation(Quaternion value) { }

	[Address(RVA = "0x19A6D90", Offset = "0x19A6D90", Length = "0x8")]
	[Token(Token = "0x6000053")]
	public void set_trackOffset(TrackOffset value) { }

	[Address(RVA = "0x19A8654", Offset = "0x19A8654", Length = "0x50")]
	[Token(Token = "0x6000079")]
	private override Playable UnityEngine.Timeline.ILayerable.CreateLayerMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	[Address(RVA = "0x19A7188", Offset = "0x19A7188", Length = "0x4")]
	[Token(Token = "0x6000077")]
	internal void UpdateClipOffsets() { }

	[Address(RVA = "0x19A9A18", Offset = "0x19A9A18", Length = "0x10")]
	[Token(Token = "0x600007F")]
	private static bool UsesAbsoluteMotion(AppliedOffsetMode mode) { }

}

