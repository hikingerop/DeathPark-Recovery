namespace UnityEngine.Timeline;

[ExcludeFromPreset]
[Token(Token = "0x200001D")]
public class TimelineAsset : PlayableAsset, ISerializationCallbackReceiver, ITimelineClipAsset, IPropertyPreview
{
	[CompilerGenerated]
	[Token(Token = "0x2000023")]
	private sealed class <get_outputs>d__27 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000A7")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000A8")]
		private PlayableBinding <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000A9")]
		private int <>l__initialThreadId; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000AA")]
		public TimelineAsset <>4__this; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000AB")]
		private IEnumerator<TrackAsset> <>7__wrap1; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000AC")]
		private IEnumerator<PlayableBinding> <>7__wrap2; //Field offset: 0x50

		[Token(Token = "0x1700006E")]
		private override PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current
		{
			[Address(RVA = "0x19B0D44", Offset = "0x19B0D44", Length = "0x10")]
			[DebuggerHidden]
			[Token(Token = "0x6000145")]
			private get { } //Length: 16
		}

		[Token(Token = "0x1700006F")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x19B0D8C", Offset = "0x19B0D8C", Length = "0x60")]
			[DebuggerHidden]
			[Token(Token = "0x6000147")]
			private get { } //Length: 96
		}

		[Address(RVA = "0x19AD454", Offset = "0x19AD454", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000140")]
		public <get_outputs>d__27(int <>1__state) { }

		[Address(RVA = "0x19B0C94", Offset = "0x19B0C94", Length = "0xB0")]
		[Token(Token = "0x6000143")]
		private void <>m__Finally1() { }

		[Address(RVA = "0x19B0BE4", Offset = "0x19B0BE4", Length = "0xB0")]
		[Token(Token = "0x6000144")]
		private void <>m__Finally2() { }

		[Address(RVA = "0x19B0778", Offset = "0x19B0778", Length = "0x46C")]
		[Token(Token = "0x6000142")]
		private override bool MoveNext() { }

		[Address(RVA = "0x19B0DEC", Offset = "0x19B0DEC", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x6000148")]
		private override IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

		[Address(RVA = "0x19B0D44", Offset = "0x19B0D44", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x6000145")]
		private override PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

		[Address(RVA = "0x19B0E88", Offset = "0x19B0E88", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000149")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x19B0D8C", Offset = "0x19B0D8C", Length = "0x60")]
		[DebuggerHidden]
		[Token(Token = "0x6000147")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x19B0D54", Offset = "0x19B0D54", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000146")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x19B06CC", Offset = "0x19B06CC", Length = "0xAC")]
		[DebuggerHidden]
		[Token(Token = "0x6000141")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000021")]
	internal enum DurationMode
	{
		BasedOnClips = 0,
		FixedLength = 1,
	}

	[Token(Token = "0x2000022")]
	internal class EditorSettings
	{
		[Token(Token = "0x40000A2")]
		internal static readonly double kMinFrameRate; //Field offset: 0x0
		[Token(Token = "0x40000A3")]
		internal static readonly double kMaxFrameRate; //Field offset: 0x8
		[Token(Token = "0x40000A4")]
		internal static readonly double kDefaultFrameRate; //Field offset: 0x10
		[FieldOffset(Offset = "0x10")]
		[FrameRateField]
		[HideInInspector]
		[SerializeField]
		[Token(Token = "0x40000A5")]
		private double m_Framerate; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[HideInInspector]
		[SerializeField]
		[Token(Token = "0x40000A6")]
		private bool m_ScenePreview; //Field offset: 0x18

		[Obsolete("EditorSettings.fps has been deprecated. Use editorSettings.frameRate instead.", False)]
		[Token(Token = "0x1700006B")]
		public float fps
		{
			[Address(RVA = "0x19B0450", Offset = "0x19B0450", Length = "0xC")]
			[Token(Token = "0x6000137")]
			 get { } //Length: 12
			[Address(RVA = "0x19B045C", Offset = "0x19B045C", Length = "0x88")]
			[Token(Token = "0x6000138")]
			 set { } //Length: 136
		}

		[Token(Token = "0x1700006C")]
		public double frameRate
		{
			[Address(RVA = "0x19B04E4", Offset = "0x19B04E4", Length = "0x8")]
			[Token(Token = "0x6000139")]
			 get { } //Length: 8
			[Address(RVA = "0x19ADE40", Offset = "0x19ADE40", Length = "0x18")]
			[Token(Token = "0x600013A")]
			 set { } //Length: 24
		}

		[Token(Token = "0x1700006D")]
		public bool scenePreview
		{
			[Address(RVA = "0x19B0638", Offset = "0x19B0638", Length = "0x8")]
			[Token(Token = "0x600013C")]
			 get { } //Length: 8
			[Address(RVA = "0x19B0640", Offset = "0x19B0640", Length = "0x8")]
			[Token(Token = "0x600013D")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x19B0648", Offset = "0x19B0648", Length = "0x84")]
		[Token(Token = "0x600013F")]
		private static EditorSettings() { }

		[Address(RVA = "0x19B03E0", Offset = "0x19B03E0", Length = "0x70")]
		[Token(Token = "0x600013E")]
		public EditorSettings() { }

		[Address(RVA = "0x19B0450", Offset = "0x19B0450", Length = "0xC")]
		[Token(Token = "0x6000137")]
		public float get_fps() { }

		[Address(RVA = "0x19B04E4", Offset = "0x19B04E4", Length = "0x8")]
		[Token(Token = "0x6000139")]
		public double get_frameRate() { }

		[Address(RVA = "0x19B0638", Offset = "0x19B0638", Length = "0x8")]
		[Token(Token = "0x600013C")]
		public bool get_scenePreview() { }

		[Address(RVA = "0x19B045C", Offset = "0x19B045C", Length = "0x88")]
		[Token(Token = "0x6000138")]
		public void set_fps(float value) { }

		[Address(RVA = "0x19ADE40", Offset = "0x19ADE40", Length = "0x18")]
		[Token(Token = "0x600013A")]
		public void set_frameRate(double value) { }

		[Address(RVA = "0x19B0640", Offset = "0x19B0640", Length = "0x8")]
		[Token(Token = "0x600013D")]
		public void set_scenePreview(bool value) { }

		[Address(RVA = "0x19B04EC", Offset = "0x19B04EC", Length = "0x14C")]
		[Token(Token = "0x600013B")]
		public void SetStandardFrameRate(StandardFrameRates enumValue) { }

	}

	[Obsolete("MediaType has been deprecated. It is no longer required, and will be removed in a future release.", False)]
	[Token(Token = "0x2000020")]
	internal enum MediaType
	{
		Animation = 0,
		Audio = 1,
		Texture = 2,
		Video = 2,
		Script = 3,
		Hybrid = 4,
		Group = 5,
	}

	[Token(Token = "0x200001F")]
	private static class TimelineAssetUpgrade
	{

	}

	[Token(Token = "0x200001E")]
	private enum Versions
	{
		Initial = 0,
	}

	[Token(Token = "0x400008B")]
	private const int k_LatestVersion = 0; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400008C")]
	private int m_Version; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400008D")]
	private List<ScriptableObject> m_Tracks; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400008E")]
	private double m_FixedDuration; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	[Token(Token = "0x400008F")]
	private TrackAsset[] m_CacheOutputTracks; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[HideInInspector]
	[Token(Token = "0x4000090")]
	private List<TrackAsset> m_CacheRootTracks; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[HideInInspector]
	[Token(Token = "0x4000091")]
	private TrackAsset[] m_CacheFlattenedTracks; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000092")]
	private EditorSettings m_EditorSettings; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000093")]
	private DurationMode m_DurationMode; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000094")]
	private MarkerTrack m_MarkerTrack; //Field offset: 0x58

	[Token(Token = "0x17000065")]
	public override ClipCaps clipCaps
	{
		[Address(RVA = "0x19AD488", Offset = "0x19AD488", Length = "0x328")]
		[Token(Token = "0x6000111")]
		 get { } //Length: 808
	}

	[Token(Token = "0x17000061")]
	public virtual double duration
	{
		[Address(RVA = "0x19ACFE8", Offset = "0x19ACFE8", Length = "0xB0")]
		[Token(Token = "0x600010B")]
		 get { } //Length: 176
	}

	[Token(Token = "0x17000063")]
	public DurationMode durationMode
	{
		[Address(RVA = "0x19AD3D0", Offset = "0x19AD3D0", Length = "0x8")]
		[Token(Token = "0x600010E")]
		 get { } //Length: 8
		[Address(RVA = "0x19AD3D8", Offset = "0x19AD3D8", Length = "0x8")]
		[Token(Token = "0x600010F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000060")]
	public EditorSettings editorSettings
	{
		[Address(RVA = "0x19ACFE0", Offset = "0x19ACFE0", Length = "0x8")]
		[Token(Token = "0x600010A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000062")]
	public double fixedDuration
	{
		[Address(RVA = "0x19AD294", Offset = "0x19AD294", Length = "0xB4")]
		[Token(Token = "0x600010C")]
		 get { } //Length: 180
		[Address(RVA = "0x19AD360", Offset = "0x19AD360", Length = "0x70")]
		[Token(Token = "0x600010D")]
		 set { } //Length: 112
	}

	[Token(Token = "0x17000068")]
	internal TrackAsset[] flattenedTracks
	{
		[Address(RVA = "0x19ADF28", Offset = "0x19ADF28", Length = "0x15C")]
		[Token(Token = "0x600011C")]
		internal get { } //Length: 348
	}

	[Token(Token = "0x17000069")]
	public MarkerTrack markerTrack
	{
		[Address(RVA = "0x19AE39C", Offset = "0x19AE39C", Length = "0x8")]
		[Token(Token = "0x600011D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000064")]
	public virtual IEnumerable<PlayableBinding> outputs
	{
		[Address(RVA = "0x19AD3E0", Offset = "0x19AD3E0", Length = "0x74")]
		[IteratorStateMachine(typeof(<get_outputs>d__27))]
		[Token(Token = "0x6000110")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000066")]
	public int outputTrackCount
	{
		[Address(RVA = "0x19AD7C8", Offset = "0x19AD7C8", Length = "0x24")]
		[Token(Token = "0x6000112")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000067")]
	public int rootTrackCount
	{
		[Address(RVA = "0x19AD9C4", Offset = "0x19AD9C4", Length = "0x50")]
		[Token(Token = "0x6000113")]
		 get { } //Length: 80
	}

	[Token(Token = "0x1700006A")]
	internal List<ScriptableObject> trackObjects
	{
		[Address(RVA = "0x19AE3A4", Offset = "0x19AE3A4", Length = "0x8")]
		[Token(Token = "0x600011E")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x19AE77C", Offset = "0x19AE77C", Length = "0x16C")]
	[Token(Token = "0x6000124")]
	private void __internalAwake() { }

	[Address(RVA = "0x19B0384", Offset = "0x19B0384", Length = "0x5C")]
	[Token(Token = "0x6000136")]
	public TimelineAsset() { }

	[Address(RVA = "0x19AE084", Offset = "0x19AE084", Length = "0x318")]
	[Token(Token = "0x600012B")]
	private static void AddSubTracksRecursive(TrackAsset track, ref List<TrackAsset>& allTracks) { }

	[Address(RVA = "0x19AE3AC", Offset = "0x19AE3AC", Length = "0x6C")]
	[Token(Token = "0x600011F")]
	internal void AddTrackInternal(TrackAsset track) { }

	[Address(RVA = "0x19AF4A4", Offset = "0x19AF4A4", Length = "0x264")]
	[Token(Token = "0x6000133")]
	private TrackAsset AllocateTrack(TrackAsset trackAssetParent, string trackName, Type trackType) { }

	[Address(RVA = "0x19AD098", Offset = "0x19AD098", Length = "0x168")]
	[Token(Token = "0x600012A")]
	private DiscreteTime CalculateItemsDuration() { }

	[Address(RVA = "0x19AED60", Offset = "0x19AED60", Length = "0xCC")]
	[Token(Token = "0x6000126")]
	public void CreateMarkerTrack() { }

	[Address(RVA = "0x19AE5A4", Offset = "0x19AE5A4", Length = "0x1C4")]
	[Token(Token = "0x6000121")]
	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	[Address(RVA = "0xF57680", Offset = "0xF57680", Length = "0xC8")]
	[Token(Token = "0x600012D")]
	public T CreateTrack(TrackAsset parent, string trackName) { }

	[Address(RVA = "0x19AF04C", Offset = "0x19AF04C", Length = "0x2EC")]
	[Token(Token = "0x600012C")]
	public TrackAsset CreateTrack(Type type, TrackAsset parent, string name) { }

	[Address(RVA = "0xF575BC", Offset = "0xF575BC", Length = "0xC4")]
	[Token(Token = "0x600012E")]
	public T CreateTrack(string trackName) { }

	[Address(RVA = "0xF57504", Offset = "0xF57504", Length = "0xB8")]
	[Token(Token = "0x600012F")]
	public T CreateTrack() { }

	[Address(RVA = "0x19AF708", Offset = "0x19AF708", Length = "0x1CC")]
	[Token(Token = "0x6000130")]
	public bool DeleteClip(TimelineClip clip) { }

	[Address(RVA = "0x19AFF90", Offset = "0x19AFF90", Length = "0x14C")]
	[Token(Token = "0x6000134")]
	private void DeleteRecordedAnimation(TrackAsset track) { }

	[Address(RVA = "0x19AF8D4", Offset = "0x19AF8D4", Length = "0x158")]
	[Token(Token = "0x6000135")]
	private void DeleteRecordedAnimation(TimelineClip clip) { }

	[Address(RVA = "0x19AFA2C", Offset = "0x19AFA2C", Length = "0x564")]
	[Token(Token = "0x6000131")]
	public bool DeleteTrack(TrackAsset track) { }

	[Address(RVA = "0x19AE8E8", Offset = "0x19AE8E8", Length = "0x2E4")]
	[Token(Token = "0x6000125")]
	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	[Address(RVA = "0x19AD488", Offset = "0x19AD488", Length = "0x328")]
	[Token(Token = "0x6000111")]
	public override ClipCaps get_clipCaps() { }

	[Address(RVA = "0x19ACFE8", Offset = "0x19ACFE8", Length = "0xB0")]
	[Token(Token = "0x600010B")]
	public virtual double get_duration() { }

	[Address(RVA = "0x19AD3D0", Offset = "0x19AD3D0", Length = "0x8")]
	[Token(Token = "0x600010E")]
	public DurationMode get_durationMode() { }

	[Address(RVA = "0x19ACFE0", Offset = "0x19ACFE0", Length = "0x8")]
	[Token(Token = "0x600010A")]
	public EditorSettings get_editorSettings() { }

	[Address(RVA = "0x19AD294", Offset = "0x19AD294", Length = "0xB4")]
	[Token(Token = "0x600010C")]
	public double get_fixedDuration() { }

	[Address(RVA = "0x19ADF28", Offset = "0x19ADF28", Length = "0x15C")]
	[Token(Token = "0x600011C")]
	internal TrackAsset[] get_flattenedTracks() { }

	[Address(RVA = "0x19AE39C", Offset = "0x19AE39C", Length = "0x8")]
	[Token(Token = "0x600011D")]
	public MarkerTrack get_markerTrack() { }

	[Address(RVA = "0x19AD3E0", Offset = "0x19AD3E0", Length = "0x74")]
	[IteratorStateMachine(typeof(<get_outputs>d__27))]
	[Token(Token = "0x6000110")]
	public virtual IEnumerable<PlayableBinding> get_outputs() { }

	[Address(RVA = "0x19AD7C8", Offset = "0x19AD7C8", Length = "0x24")]
	[Token(Token = "0x6000112")]
	public int get_outputTrackCount() { }

	[Address(RVA = "0x19AD9C4", Offset = "0x19AD9C4", Length = "0x50")]
	[Token(Token = "0x6000113")]
	public int get_rootTrackCount() { }

	[Address(RVA = "0x19AE3A4", Offset = "0x19AE3A4", Length = "0x8")]
	[Token(Token = "0x600011E")]
	internal List<ScriptableObject> get_trackObjects() { }

	[Address(RVA = "0x19ADECC", Offset = "0x19ADECC", Length = "0x44")]
	[Token(Token = "0x6000117")]
	public TrackAsset GetOutputTrack(int index) { }

	[Address(RVA = "0x19ADF10", Offset = "0x19ADF10", Length = "0x18")]
	[Token(Token = "0x6000118")]
	public IEnumerable<TrackAsset> GetOutputTracks() { }

	[Address(RVA = "0x19ADE58", Offset = "0x19ADE58", Length = "0x74")]
	[Token(Token = "0x6000115")]
	public TrackAsset GetRootTrack(int index) { }

	[Address(RVA = "0x19AD7B0", Offset = "0x19AD7B0", Length = "0x18")]
	[Token(Token = "0x6000116")]
	public IEnumerable<TrackAsset> GetRootTracks() { }

	[Address(RVA = "0x19ADD94", Offset = "0x19ADD94", Length = "0xAC")]
	[Token(Token = "0x6000119")]
	private static double GetValidFrameRate(double frameRate) { }

	[Address(RVA = "0x19AE418", Offset = "0x19AE418", Length = "0xC")]
	[Token(Token = "0x6000128")]
	internal void Invalidate() { }

	[Address(RVA = "0x19B00DC", Offset = "0x19B00DC", Length = "0x1F0")]
	[Token(Token = "0x6000132")]
	internal void MoveLastTrackBefore(TrackAsset asset) { }

	[Address(RVA = "0x19ADD6C", Offset = "0x19ADD6C", Length = "0x28")]
	[Token(Token = "0x6000114")]
	private void OnValidate() { }

	[Address(RVA = "0x19AEE2C", Offset = "0x19AEE2C", Length = "0x84")]
	[Token(Token = "0x6000127")]
	internal void RemoveMarkerTrack() { }

	[Address(RVA = "0x19AE424", Offset = "0x19AE424", Length = "0x108")]
	[Token(Token = "0x6000120")]
	internal void RemoveTrack(TrackAsset track) { }

	[Address(RVA = "0x19AD3D8", Offset = "0x19AD3D8", Length = "0x8")]
	[Token(Token = "0x600010F")]
	public void set_durationMode(DurationMode value) { }

	[Address(RVA = "0x19AD360", Offset = "0x19AD360", Length = "0x70")]
	[Token(Token = "0x600010D")]
	public void set_fixedDuration(double value) { }

	[Address(RVA = "0x19AE770", Offset = "0x19AE770", Length = "0xC")]
	[Token(Token = "0x6000123")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	[Address(RVA = "0x19AE768", Offset = "0x19AE768", Length = "0x8")]
	[Token(Token = "0x6000122")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	[Address(RVA = "0x19AEEB0", Offset = "0x19AEEB0", Length = "0x6C")]
	[Token(Token = "0x6000129")]
	internal void UpdateFixedDurationWithItemsDuration() { }

	[Address(RVA = "0x19AD7EC", Offset = "0x19AD7EC", Length = "0x1D8")]
	[Token(Token = "0x600011B")]
	private void UpdateOutputTrackCache() { }

	[Address(RVA = "0x19ADA14", Offset = "0x19ADA14", Length = "0x358")]
	[Token(Token = "0x600011A")]
	private void UpdateRootTrackCache() { }

	[Address(RVA = "0x19ACFDC", Offset = "0x19ACFDC", Length = "0x4")]
	[Token(Token = "0x6000109")]
	private void UpgradeToLatestVersion() { }

}

