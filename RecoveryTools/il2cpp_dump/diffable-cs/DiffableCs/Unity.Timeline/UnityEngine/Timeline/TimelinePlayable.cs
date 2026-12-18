namespace UnityEngine.Timeline;

[Token(Token = "0x2000071")]
public class TimelinePlayable : PlayableBehaviour
{
	[IsReadOnly]
	[Token(Token = "0x2000072")]
	private struct TrackCacheManager : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000183")]
		public readonly HashSet<AnimationTrack> trackCache; //Field offset: 0x0

		[Address(RVA = "0x19C60C0", Offset = "0x19C60C0", Length = "0x10")]
		[Token(Token = "0x6000344")]
		public TrackCacheManager(HashSet<AnimationTrack> cache, IReadOnlyList<RuntimeElement> activeRuntimeElements) { }

		[Address(RVA = "0x19C67F0", Offset = "0x19C67F0", Length = "0x50")]
		[Token(Token = "0x6000345")]
		public override void Dispose() { }

		[Address(RVA = "0x19C65F4", Offset = "0x19C65F4", Length = "0x1FC")]
		[Token(Token = "0x6000346")]
		private void GetTrackAssetsFromRuntimeElements(IReadOnlyList<RuntimeElement> activeRuntimeElements) { }

	}

	[Token(Token = "0x4000173")]
	private static readonly ProfilerMarker k_CreateTimelineGraphMarker; //Field offset: 0x0
	[Token(Token = "0x4000174")]
	private static readonly ProfilerMarker k_CreateTimelineTrackMarker; //Field offset: 0x8
	[Token(Token = "0x4000175")]
	private static readonly ProfilerMarker k_CreateTimelineTrackOutputsMarker; //Field offset: 0x10
	[Token(Token = "0x4000176")]
	private static readonly ProfilerMarker m_findActiveClipsMarker; //Field offset: 0x18
	[Token(Token = "0x4000177")]
	private static readonly ProfilerMarker m_SetClipsLocalTimeMarker; //Field offset: 0x20
	[Token(Token = "0x400017D")]
	internal static bool muteAudioScrubbing; //Field offset: 0x28
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000178")]
	private IntervalTree<RuntimeElement> m_IntervalTree; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000179")]
	private List<RuntimeElement> m_ActiveClips; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400017A")]
	private List<RuntimeElement> m_CurrentListOfActiveClips; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400017B")]
	private int m_ActiveBit; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400017C")]
	private Dictionary<TrackAsset, Playable> m_PlayableCache; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400017E")]
	private readonly Dictionary<AnimationTrack, List`1<ITimelineEvaluateCallback>> m_EvaluateCallbacks; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400017F")]
	private readonly List<ITimelineEvaluateCallback> m_AlwaysEvaluateCallbacks; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000180")]
	private readonly HashSet<ITimelineEvaluateCallback> m_ForceEvaluateNextEvaluate; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000181")]
	private readonly HashSet<ITimelineEvaluateCallback> m_InvokedThisFrame; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000182")]
	private readonly HashSet<AnimationTrack> m_ActiveTracksToEvaluateCache; //Field offset: 0x58

	[Address(RVA = "0x19C6410", Offset = "0x19C6410", Length = "0x1E4")]
	[Token(Token = "0x6000343")]
	private static TimelinePlayable() { }

	[Address(RVA = "0x19C61E4", Offset = "0x19C61E4", Length = "0x22C")]
	[Token(Token = "0x6000342")]
	public TimelinePlayable() { }

	[Address(RVA = "0x19C5F98", Offset = "0x19C5F98", Length = "0x128")]
	[Token(Token = "0x600033F")]
	private void AddEvaluateCallback(AnimationTrack track, ITimelineEvaluateCallback callback) { }

	[Address(RVA = "0x19C5EA8", Offset = "0x19C5EA8", Length = "0xF0")]
	[Token(Token = "0x600033E")]
	private void AddOutputWeightProcessor(AnimationTrack track, AnimationPlayableOutput animOutput) { }

	[Address(RVA = "0x19C4ADC", Offset = "0x19C4ADC", Length = "0x3C")]
	[Token(Token = "0x600033D")]
	private void AddPlayableOutputCallbacks(AnimationTrack track, PlayableOutput playableOutput) { }

	[Address(RVA = "0x19C4B18", Offset = "0x19C4B18", Length = "0x7C")]
	[Token(Token = "0x600033B")]
	private void CacheTrack(TrackAsset track, Playable playable) { }

	[Address(RVA = "0x19C3A20", Offset = "0x19C3A20", Length = "0x2E8")]
	[Token(Token = "0x6000335")]
	public void Compile(PlayableGraph graph, Playable timelinePlayable, IEnumerable<TrackAsset> tracks, GameObject go, bool autoRebalance, bool createOutputs) { }

	[Address(RVA = "0x19C3D08", Offset = "0x19C3D08", Length = "0x36C")]
	[Token(Token = "0x6000336")]
	private void CompileTrackList(PlayableGraph graph, Playable timelinePlayable, IEnumerable<TrackAsset> tracks, GameObject go, bool createOutputs) { }

	[Address(RVA = "0x19C3800", Offset = "0x19C3800", Length = "0x220")]
	[Token(Token = "0x6000334")]
	public static ScriptPlayable<TimelinePlayable> Create(PlayableGraph graph, IEnumerable<TrackAsset> tracks, GameObject go, bool autoRebalance, bool createOutputs) { }

	[Address(RVA = "0x19C4464", Offset = "0x19C4464", Length = "0x678")]
	[Token(Token = "0x6000337")]
	private void CreateTrackOutput(PlayableGraph graph, TrackAsset track, GameObject go, Playable playable, int port) { }

	[Address(RVA = "0x19C4074", Offset = "0x19C4074", Length = "0x3F0")]
	[Token(Token = "0x6000338")]
	private Playable CreateTrackPlayable(PlayableGraph graph, Playable timelinePlayable, TrackAsset track, GameObject go, bool createOutputs) { }

	[Address(RVA = "0x19C4BC0", Offset = "0x19C4BC0", Length = "0x5E0")]
	[Token(Token = "0x600033A")]
	private void Evaluate(Playable playable, FrameData frameData) { }

	[Address(RVA = "0x19C5E4C", Offset = "0x19C5E4C", Length = "0x5C")]
	[Token(Token = "0x600033C")]
	private static void ForAOTCompilationOnly() { }

	[Address(RVA = "0x19C51A0", Offset = "0x19C51A0", Length = "0xCAC")]
	[Token(Token = "0x6000340")]
	private void InvokeOutputCallbacks(IReadOnlyList<RuntimeElement> activeRuntimeElements) { }

	[Address(RVA = "0x19C4B94", Offset = "0x19C4B94", Length = "0x2C")]
	[Token(Token = "0x6000339")]
	public virtual void PrepareFrame(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C60D0", Offset = "0x19C60D0", Length = "0x114")]
	[Token(Token = "0x6000341")]
	private bool TryGetCallbackList(AnimationTrack track, out List<ITimelineEvaluateCallback>& list) { }

}

