namespace UnityEngine.Timeline;

[IgnoreOnPlayableTrack]
[Token(Token = "0x2000024")]
public abstract class TrackAsset : PlayableAsset, ISerializationCallbackReceiver, IPropertyPreview, ICurvesOwner
{
	[CompilerGenerated]
	[Token(Token = "0x2000028")]
	private sealed class <>c
	{
		[Token(Token = "0x40000CE")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40000CF")]
		public static Comparison<TimelineClip> <>9__125_0; //Field offset: 0x8

		[Address(RVA = "0x19B7050", Offset = "0x19B7050", Length = "0x5C")]
		[Token(Token = "0x60001B5")]
		private static <>c() { }

		[Address(RVA = "0x19B70AC", Offset = "0x19B70AC", Length = "0x8")]
		[Token(Token = "0x60001B6")]
		public <>c() { }

		[Address(RVA = "0x19B70B4", Offset = "0x19B70B4", Length = "0x30")]
		[Token(Token = "0x60001B7")]
		internal int <SortClips>b__125_0(TimelineClip clip1, TimelineClip clip2) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000029")]
	private sealed class <get_outputs>d__69 : IEnumerable<PlayableBinding>, IEnumerable, IEnumerator<PlayableBinding>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000D0")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000D1")]
		private PlayableBinding <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000D2")]
		private int <>l__initialThreadId; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000D3")]
		public TrackAsset <>4__this; //Field offset: 0x40

		[Token(Token = "0x17000088")]
		private override PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current
		{
			[Address(RVA = "0x19B731C", Offset = "0x19B731C", Length = "0x10")]
			[DebuggerHidden]
			[Token(Token = "0x60001BB")]
			private get { } //Length: 16
		}

		[Token(Token = "0x17000089")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x19B7364", Offset = "0x19B7364", Length = "0x60")]
			[DebuggerHidden]
			[Token(Token = "0x60001BD")]
			private get { } //Length: 96
		}

		[Address(RVA = "0x19B1BBC", Offset = "0x19B1BBC", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60001B8")]
		public <get_outputs>d__69(int <>1__state) { }

		[Address(RVA = "0x19B70E8", Offset = "0x19B70E8", Length = "0x234")]
		[Token(Token = "0x60001BA")]
		private override bool MoveNext() { }

		[Address(RVA = "0x19B73C4", Offset = "0x19B73C4", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x60001BE")]
		private override IEnumerator<PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator() { }

		[Address(RVA = "0x19B731C", Offset = "0x19B731C", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x60001BB")]
		private override PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current() { }

		[Address(RVA = "0x19B7460", Offset = "0x19B7460", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60001BF")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x19B7364", Offset = "0x19B7364", Length = "0x60")]
		[DebuggerHidden]
		[Token(Token = "0x60001BD")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x19B732C", Offset = "0x19B732C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60001BC")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x19B70E4", Offset = "0x19B70E4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60001B9")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000026")]
	private static class TrackAssetUpgrade
	{

	}

	[Token(Token = "0x2000027")]
	private struct TransientBuildData
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000CB")]
		public List<TrackAsset> trackList; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000CC")]
		public List<TimelineClip> clipList; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000CD")]
		public List<IMarker> markerList; //Field offset: 0x10

		[Address(RVA = "0x19B4A00", Offset = "0x19B4A00", Length = "0x16C")]
		[Token(Token = "0x60001B4")]
		public void Clear() { }

		[Address(RVA = "0x19B6F44", Offset = "0x19B6F44", Length = "0x10C")]
		[Token(Token = "0x60001B3")]
		public static TransientBuildData Create() { }

	}

	[Token(Token = "0x2000025")]
	public enum Versions
	{
		Initial = 0,
		RotationAsEuler = 1,
		RootMotionUpgrade = 2,
		AnimatedTrackProperties = 3,
	}

	[Token(Token = "0x40000AD")]
	private const int k_LatestVersion = 3; //Field offset: 0x0
	[Token(Token = "0x40000B0")]
	private static readonly TransientBuildData s_BuildData; //Field offset: 0x0
	[Token(Token = "0x40000B1")]
	internal const string kDefaultCurvesName = "Track Parameters"; //Field offset: 0x0
	[CompilerGenerated]
	[Token(Token = "0x40000B2")]
	private static Action<TimelineClip, GameObject, Playable> OnClipPlayableCreate; //Field offset: 0x18
	[CompilerGenerated]
	[Token(Token = "0x40000B3")]
	private static Action<TrackAsset, GameObject, Playable> OnTrackAnimationPlayableCreate; //Field offset: 0x20
	[Token(Token = "0x40000C1")]
	private static readonly TrackAsset[] s_EmptyCache; //Field offset: 0x28
	[Token(Token = "0x40000C3")]
	private static readonly Dictionary<Type, TrackBindingTypeAttribute> s_TrackBindingTypeAttributeCache; //Field offset: 0x30
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40000AE")]
	private int m_Version; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("m_animClip")]
	[HideInInspector]
	[Obsolete("Please use m_InfiniteClip (on AnimationTrack) instead.", False)]
	[SerializeField]
	[Token(Token = "0x40000AF")]
	internal AnimationClip m_AnimClip; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40000B4")]
	private bool m_Locked; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40000B5")]
	private bool m_Muted; //Field offset: 0x29
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40000B6")]
	private string m_CustomPlayableFullTypename; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40000B7")]
	private AnimationClip m_Curves; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40000B8")]
	private PlayableAsset m_Parent; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40000B9")]
	private List<ScriptableObject> m_Children; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000BA")]
	private int m_ItemsHash; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000BB")]
	private TimelineClip[] m_ClipsCache; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000BC")]
	private DiscreteTime m_Start; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000BD")]
	private DiscreteTime m_End; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000BE")]
	private bool m_CacheSorted; //Field offset: 0x70
	[FieldOffset(Offset = "0x71")]
	[Token(Token = "0x40000BF")]
	private bool m_BlendsValid; //Field offset: 0x71
	[FieldOffset(Offset = "0x72")]
	[Token(Token = "0x40000C0")]
	private Nullable<Boolean> m_SupportsNotifications; //Field offset: 0x72
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000C2")]
	private IEnumerable<TrackAsset> m_ChildTrackCache; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40000C4")]
	protected private List<TimelineClip> m_Clips; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40000C5")]
	private MarkerList m_Markers; //Field offset: 0x88

	[Token(Token = "0x14000001")]
	internal static event Action<TimelineClip, GameObject, Playable> OnClipPlayableCreate
	{
		[Address(RVA = "0x19B1474", Offset = "0x19B1474", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x6000150")]
		internal add { } //Length: 244
		[Address(RVA = "0x19B1568", Offset = "0x19B1568", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x6000151")]
		internal remove { } //Length: 244
	}

	[Token(Token = "0x14000002")]
	internal static event Action<TrackAsset, GameObject, Playable> OnTrackAnimationPlayableCreate
	{
		[Address(RVA = "0x19B165C", Offset = "0x19B165C", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x6000152")]
		internal add { } //Length: 244
		[Address(RVA = "0x19B1750", Offset = "0x19B1750", Length = "0xF4")]
		[CompilerGenerated]
		[Token(Token = "0x6000153")]
		internal remove { } //Length: 244
	}

	[Token(Token = "0x17000078")]
	internal bool blendsValid
	{
		[Address(RVA = "0x19B1A38", Offset = "0x19B1A38", Length = "0x8")]
		[Token(Token = "0x600015F")]
		internal get { } //Length: 8
		[Address(RVA = "0x19B1A40", Offset = "0x19B1A40", Length = "0x8")]
		[Token(Token = "0x6000160")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000077")]
	internal TimelineClip[] clips
	{
		[Address(RVA = "0x19A6F84", Offset = "0x19A6F84", Length = "0xAC")]
		[Token(Token = "0x600015E")]
		internal get { } //Length: 172
	}

	[Token(Token = "0x1700007F")]
	public internal override AnimationClip curves
	{
		[Address(RVA = "0x19B1DCC", Offset = "0x19B1DCC", Length = "0x8")]
		[Token(Token = "0x6000169")]
		 get { } //Length: 8
		[Address(RVA = "0x19B1DD4", Offset = "0x19B1DD4", Length = "0x8")]
		[Token(Token = "0x600016A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700007E")]
	internal string customPlayableTypename
	{
		[Address(RVA = "0x19B1DBC", Offset = "0x19B1DBC", Length = "0x8")]
		[Token(Token = "0x6000167")]
		internal get { } //Length: 8
		[Address(RVA = "0x19B1DC4", Offset = "0x19B1DC4", Length = "0x8")]
		[Token(Token = "0x6000168")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000072")]
	public virtual double duration
	{
		[Address(RVA = "0x19B19B0", Offset = "0x19B19B0", Length = "0x60")]
		[Token(Token = "0x6000156")]
		 get { } //Length: 96
	}

	[Token(Token = "0x17000071")]
	public double end
	{
		[Address(RVA = "0x19AEF84", Offset = "0x19AEF84", Length = "0x60")]
		[Token(Token = "0x6000155")]
		 get { } //Length: 96
	}

	[Token(Token = "0x1700007A")]
	public bool hasClips
	{
		[Address(RVA = "0x19A4CB4", Offset = "0x19A4CB4", Length = "0x54")]
		[Token(Token = "0x6000162")]
		 get { } //Length: 84
	}

	[Token(Token = "0x1700007B")]
	public override bool hasCurves
	{
		[Address(RVA = "0x19B1AB4", Offset = "0x19B1AB4", Length = "0x8C")]
		[Token(Token = "0x6000163")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000079")]
	public override bool isEmpty
	{
		[Address(RVA = "0x19B1A48", Offset = "0x19B1A48", Length = "0x6C")]
		[Token(Token = "0x6000161")]
		 get { } //Length: 108
	}

	[Token(Token = "0x1700007C")]
	public bool isSubTrack
	{
		[Address(RVA = "0x19A7928", Offset = "0x19A7928", Length = "0x114")]
		[Token(Token = "0x6000164")]
		 get { } //Length: 276
	}

	[Token(Token = "0x17000085")]
	public bool locked
	{
		[Address(RVA = "0x19B1E30", Offset = "0x19B1E30", Length = "0x8")]
		[Token(Token = "0x6000170")]
		 get { } //Length: 8
		[Address(RVA = "0x19B1E38", Offset = "0x19B1E38", Length = "0x8")]
		[Token(Token = "0x6000171")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000086")]
	public bool lockedInHierarchy
	{
		[Address(RVA = "0x19B1E40", Offset = "0x19B1E40", Length = "0x194")]
		[Token(Token = "0x6000172")]
		 get { } //Length: 404
	}

	[Token(Token = "0x17000073")]
	public bool muted
	{
		[Address(RVA = "0x19B1A18", Offset = "0x19B1A18", Length = "0x8")]
		[Token(Token = "0x6000157")]
		 get { } //Length: 8
		[Address(RVA = "0x19B1A20", Offset = "0x19B1A20", Length = "0x8")]
		[Token(Token = "0x6000158")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000074")]
	public bool mutedInHierarchy
	{
		[Address(RVA = "0x19AEBCC", Offset = "0x19AEBCC", Length = "0x194")]
		[Token(Token = "0x6000159")]
		 get { } //Length: 404
	}

	[Token(Token = "0x1700007D")]
	public virtual IEnumerable<PlayableBinding> outputs
	{
		[Address(RVA = "0x19B1B48", Offset = "0x19B1B48", Length = "0x74")]
		[IteratorStateMachine(typeof(<get_outputs>d__69))]
		[Token(Token = "0x6000165")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000076")]
	public internal PlayableAsset parent
	{
		[Address(RVA = "0x19B1A28", Offset = "0x19B1A28", Length = "0x8")]
		[Token(Token = "0x600015B")]
		 get { } //Length: 8
		[Address(RVA = "0x19B1A30", Offset = "0x19B1A30", Length = "0x8")]
		[Token(Token = "0x600015C")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000070")]
	public double start
	{
		[Address(RVA = "0x19B1844", Offset = "0x19B1844", Length = "0x60")]
		[Token(Token = "0x6000154")]
		 get { } //Length: 96
	}

	[Token(Token = "0x17000084")]
	internal List<ScriptableObject> subTracksObjects
	{
		[Address(RVA = "0x19B1E28", Offset = "0x19B1E28", Length = "0x8")]
		[Token(Token = "0x600016F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000087")]
	public bool supportsNotifications
	{
		[Address(RVA = "0x19B1FD4", Offset = "0x19B1FD4", Length = "0xF0")]
		[Token(Token = "0x6000173")]
		 get { } //Length: 240
	}

	[Token(Token = "0x17000075")]
	public TimelineAsset timelineAsset
	{
		[Address(RVA = "0x19AF338", Offset = "0x19AF338", Length = "0x16C")]
		[Token(Token = "0x600015A")]
		 get { } //Length: 364
	}

	[Token(Token = "0x17000081")]
	private override object UnityEngine.Timeline.ICurvesOwner.asset
	{
		[Address(RVA = "0x19B1E1C", Offset = "0x19B1E1C", Length = "0x4")]
		[Token(Token = "0x600016C")]
		private get { } //Length: 4
	}

	[Token(Token = "0x17000082")]
	private override object UnityEngine.Timeline.ICurvesOwner.assetOwner
	{
		[Address(RVA = "0x19B1E20", Offset = "0x19B1E20", Length = "0x4")]
		[Token(Token = "0x600016D")]
		private get { } //Length: 4
	}

	[Token(Token = "0x17000080")]
	private override string UnityEngine.Timeline.ICurvesOwner.defaultCurvesName
	{
		[Address(RVA = "0x19B1DDC", Offset = "0x19B1DDC", Length = "0x40")]
		[Token(Token = "0x600016B")]
		private get { } //Length: 64
	}

	[Token(Token = "0x17000083")]
	private override TrackAsset UnityEngine.Timeline.ICurvesOwner.targetTrack
	{
		[Address(RVA = "0x19B1E24", Offset = "0x19B1E24", Length = "0x4")]
		[Token(Token = "0x600016E")]
		private get { } //Length: 4
	}

	[Address(RVA = "0x19B20C4", Offset = "0x19B20C4", Length = "0xC0")]
	[Token(Token = "0x6000174")]
	private void __internalAwake() { }

	[Address(RVA = "0x19B6E60", Offset = "0x19B6E60", Length = "0xE4")]
	[Token(Token = "0x60001B2")]
	private static TrackAsset() { }

	[Address(RVA = "0x19A51C8", Offset = "0x19A51C8", Length = "0xC4")]
	[Token(Token = "0x60001B1")]
	protected TrackAsset() { }

	[Address(RVA = "0x19B1474", Offset = "0x19B1474", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x6000150")]
	internal static void add_OnClipPlayableCreate(Action<TimelineClip, GameObject, Playable> value) { }

	[Address(RVA = "0x19B165C", Offset = "0x19B165C", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x6000152")]
	internal static void add_OnTrackAnimationPlayableCreate(Action<TrackAsset, GameObject, Playable> value) { }

	[Address(RVA = "0x19B02CC", Offset = "0x19B02CC", Length = "0xB8")]
	[Token(Token = "0x6000198")]
	internal void AddChild(TrackAsset child) { }

	[Address(RVA = "0x19AB9C0", Offset = "0x19AB9C0", Length = "0xA0")]
	[Token(Token = "0x600018B")]
	internal void AddClip(TimelineClip newClip) { }

	[Address(RVA = "0x19B3984", Offset = "0x19B3984", Length = "0x8")]
	[Token(Token = "0x6000188")]
	internal void AddMarker(ScriptableObject e) { }

	[Address(RVA = "0x19A7C04", Offset = "0x19A7C04", Length = "0x88")]
	[Token(Token = "0x60001A3")]
	protected private override int CalculateItemsHash() { }

	[Address(RVA = "0x19A4D08", Offset = "0x19A4D08", Length = "0x5C")]
	[Token(Token = "0x60001A7")]
	internal override bool CanCompileClips() { }

	[Address(RVA = "0x19B5480", Offset = "0x19B5480", Length = "0x34")]
	[Token(Token = "0x60001AF")]
	private bool CanCompileNotifications() { }

	[Address(RVA = "0x19B471C", Offset = "0x19B471C", Length = "0x2E4")]
	[Token(Token = "0x60001B0")]
	private bool CanCreateMixerRecursive() { }

	[Address(RVA = "0x19B69C0", Offset = "0x19B69C0", Length = "0x10")]
	[Token(Token = "0x60001A8")]
	public override bool CanCreateTrackMixer() { }

	[Address(RVA = "0x19B5BD8", Offset = "0x19B5BD8", Length = "0x78")]
	[Token(Token = "0x6000194")]
	internal void ClearClipsInternal() { }

	[Address(RVA = "0x19B38DC", Offset = "0x19B38DC", Length = "0x8")]
	[Token(Token = "0x6000187")]
	internal void ClearMarkers() { }

	[Address(RVA = "0x19B5C50", Offset = "0x19B5C50", Length = "0x78")]
	[Token(Token = "0x6000195")]
	internal void ClearSubTracksInternal() { }

	[Address(RVA = "0x19B4B6C", Offset = "0x19B4B6C", Length = "0x42C")]
	[Token(Token = "0x600018E")]
	internal override Playable CompileClips(PlayableGraph graph, GameObject go, IList<TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree) { }

	[Address(RVA = "0x19B4F98", Offset = "0x19B4F98", Length = "0x150")]
	[Token(Token = "0x6000192")]
	internal void ConfigureTrackAnimation(IntervalTree<RuntimeElement> tree, GameObject go, Playable blend) { }

	[Address(RVA = "0x19B25B8", Offset = "0x19B25B8", Length = "0x30")]
	[Token(Token = "0x6000182")]
	internal TimelineClip CreateAndAddNewClipOfType(Type requestedType) { }

	[Address(RVA = "0xF57748", Offset = "0xF57748", Length = "0x64")]
	[Token(Token = "0x6000179")]
	public TimelineClip CreateClip() { }

	[Address(RVA = "0x19B2CBC", Offset = "0x19B2CBC", Length = "0x100")]
	[Token(Token = "0x6000181")]
	internal TimelineClip CreateClip(Type requestedType) { }

	[Address(RVA = "0x19B31F4", Offset = "0x19B31F4", Length = "0x264")]
	[Token(Token = "0x6000185")]
	private TimelineClip CreateClipFromAsset(ScriptableObject playableAsset) { }

	[Address(RVA = "0x19B3458", Offset = "0x19B3458", Length = "0x250")]
	[Token(Token = "0x6000184")]
	internal TimelineClip CreateClipFromPlayableAsset(IPlayableAsset asset) { }

	[Address(RVA = "0x19B3030", Offset = "0x19B3030", Length = "0x1C4")]
	[Token(Token = "0x6000183")]
	internal TimelineClip CreateClipOfType(Type requestedType) { }

	[Address(RVA = "0x19B2184", Offset = "0x19B2184", Length = "0xB4")]
	[Token(Token = "0x6000175")]
	public override void CreateCurves(string curvesClipName) { }

	[Address(RVA = "0x19B22F8", Offset = "0x19B22F8", Length = "0x2C0")]
	[Token(Token = "0x6000178")]
	public TimelineClip CreateDefaultClip() { }

	[Address(RVA = "0x19B26F8", Offset = "0x19B26F8", Length = "0xC")]
	[Token(Token = "0x600017B")]
	public IMarker CreateMarker(Type type, double time) { }

	[Address(RVA = "0xF577AC", Offset = "0xF577AC", Length = "0xC0")]
	[Token(Token = "0x600017C")]
	public T CreateMarker(double time) { }

	[Address(RVA = "0x19B54B4", Offset = "0x19B54B4", Length = "0x604")]
	[Token(Token = "0x6000191")]
	internal override Playable CreateMixerPlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree) { }

	[Address(RVA = "0x19B36A8", Offset = "0x19B36A8", Length = "0x22C")]
	[Token(Token = "0x6000197")]
	internal TimelineClip CreateNewClipContainerInternal() { }

	[Address(RVA = "0x19B3DBC", Offset = "0x19B3DBC", Length = "0x340")]
	[Token(Token = "0x600018C")]
	private Playable CreateNotificationsPlayable(PlayableGraph graph, Playable mixerPlayable, GameObject go, Playable timelinePlayable) { }

	[Address(RVA = "0x19B22A8", Offset = "0x19B22A8", Length = "0x50")]
	[Token(Token = "0x6000177")]
	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	[Address(RVA = "0x19B671C", Offset = "0x19B671C", Length = "0x2A4")]
	[Token(Token = "0x60001A4")]
	protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip) { }

	[Address(RVA = "0x19B4440", Offset = "0x19B4440", Length = "0x2DC")]
	[Token(Token = "0x600018D")]
	internal Playable CreatePlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree, Playable timelinePlayable) { }

	[Address(RVA = "0x19B2238", Offset = "0x19B2238", Length = "0x70")]
	[Token(Token = "0x6000176")]
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	[Address(RVA = "0x19B25E8", Offset = "0x19B25E8", Length = "0x110")]
	[Token(Token = "0x600017A")]
	public bool DeleteClip(TimelineClip clip) { }

	[Address(RVA = "0x19B29F0", Offset = "0x19B29F0", Length = "0x8")]
	[Token(Token = "0x600017D")]
	public bool DeleteMarker(IMarker marker) { }

	[Address(RVA = "0x19B3A30", Offset = "0x19B3A30", Length = "0x30")]
	[Token(Token = "0x6000189")]
	internal bool DeleteMarkerRaw(ScriptableObject marker) { }

	[Address(RVA = "0x19B50E8", Offset = "0x19B50E8", Length = "0x398")]
	[Token(Token = "0x600018F")]
	private void GatherCompilableTracks(IList<TrackAsset> tracks) { }

	[Address(RVA = "0x19B40FC", Offset = "0x19B40FC", Length = "0x344")]
	[Token(Token = "0x6000190")]
	private void GatherNotifications(List<IMarker> markers) { }

	[Address(RVA = "0x19B5ED4", Offset = "0x19B5ED4", Length = "0x684")]
	[Token(Token = "0x600019E")]
	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	[Address(RVA = "0x19B1A38", Offset = "0x19B1A38", Length = "0x8")]
	[Token(Token = "0x600015F")]
	internal bool get_blendsValid() { }

	[Address(RVA = "0x19A6F84", Offset = "0x19A6F84", Length = "0xAC")]
	[Token(Token = "0x600015E")]
	internal TimelineClip[] get_clips() { }

	[Address(RVA = "0x19B1DCC", Offset = "0x19B1DCC", Length = "0x8")]
	[Token(Token = "0x6000169")]
	public override AnimationClip get_curves() { }

	[Address(RVA = "0x19B1DBC", Offset = "0x19B1DBC", Length = "0x8")]
	[Token(Token = "0x6000167")]
	internal string get_customPlayableTypename() { }

	[Address(RVA = "0x19B19B0", Offset = "0x19B19B0", Length = "0x60")]
	[Token(Token = "0x6000156")]
	public virtual double get_duration() { }

	[Address(RVA = "0x19AEF84", Offset = "0x19AEF84", Length = "0x60")]
	[Token(Token = "0x6000155")]
	public double get_end() { }

	[Address(RVA = "0x19A4CB4", Offset = "0x19A4CB4", Length = "0x54")]
	[Token(Token = "0x6000162")]
	public bool get_hasClips() { }

	[Address(RVA = "0x19B1AB4", Offset = "0x19B1AB4", Length = "0x8C")]
	[Token(Token = "0x6000163")]
	public override bool get_hasCurves() { }

	[Address(RVA = "0x19B1A48", Offset = "0x19B1A48", Length = "0x6C")]
	[Token(Token = "0x6000161")]
	public override bool get_isEmpty() { }

	[Address(RVA = "0x19A7928", Offset = "0x19A7928", Length = "0x114")]
	[Token(Token = "0x6000164")]
	public bool get_isSubTrack() { }

	[Address(RVA = "0x19B1E30", Offset = "0x19B1E30", Length = "0x8")]
	[Token(Token = "0x6000170")]
	public bool get_locked() { }

	[Address(RVA = "0x19B1E40", Offset = "0x19B1E40", Length = "0x194")]
	[Token(Token = "0x6000172")]
	public bool get_lockedInHierarchy() { }

	[Address(RVA = "0x19B1A18", Offset = "0x19B1A18", Length = "0x8")]
	[Token(Token = "0x6000157")]
	public bool get_muted() { }

	[Address(RVA = "0x19AEBCC", Offset = "0x19AEBCC", Length = "0x194")]
	[Token(Token = "0x6000159")]
	public bool get_mutedInHierarchy() { }

	[Address(RVA = "0x19B1B48", Offset = "0x19B1B48", Length = "0x74")]
	[IteratorStateMachine(typeof(<get_outputs>d__69))]
	[Token(Token = "0x6000165")]
	public virtual IEnumerable<PlayableBinding> get_outputs() { }

	[Address(RVA = "0x19B1A28", Offset = "0x19B1A28", Length = "0x8")]
	[Token(Token = "0x600015B")]
	public PlayableAsset get_parent() { }

	[Address(RVA = "0x19B1844", Offset = "0x19B1844", Length = "0x60")]
	[Token(Token = "0x6000154")]
	public double get_start() { }

	[Address(RVA = "0x19B1E28", Offset = "0x19B1E28", Length = "0x8")]
	[Token(Token = "0x600016F")]
	internal List<ScriptableObject> get_subTracksObjects() { }

	[Address(RVA = "0x19B1FD4", Offset = "0x19B1FD4", Length = "0xF0")]
	[Token(Token = "0x6000173")]
	public bool get_supportsNotifications() { }

	[Address(RVA = "0x19AF338", Offset = "0x19AF338", Length = "0x16C")]
	[Token(Token = "0x600015A")]
	public TimelineAsset get_timelineAsset() { }

	[Address(RVA = "0x19A7B18", Offset = "0x19A7B18", Length = "0xEC")]
	[Token(Token = "0x60001AD")]
	protected static int GetAnimationClipHash(AnimationClip clip) { }

	[Address(RVA = "0x19A940C", Offset = "0x19A940C", Length = "0x18")]
	[Token(Token = "0x6000166")]
	public IEnumerable<TrackAsset> GetChildTracks() { }

	[Address(RVA = "0x19AAA48", Offset = "0x19AAA48", Length = "0x4")]
	[Token(Token = "0x600015D")]
	public IEnumerable<TimelineClip> GetClips() { }

	[Address(RVA = "0x19B6558", Offset = "0x19B6558", Length = "0x1C4")]
	[Token(Token = "0x60001AC")]
	private int GetClipsHash() { }

	[Address(RVA = "0x19A9F58", Offset = "0x19A9F58", Length = "0x1F8")]
	[Token(Token = "0x600019C")]
	internal override void GetEvaluationTime(out double outStart, out double outDuration) { }

	[Address(RVA = "0x19A4FA0", Offset = "0x19A4FA0", Length = "0x178")]
	[Token(Token = "0x600019F")]
	internal GameObject GetGameObjectBinding(PlayableDirector director) { }

	[Address(RVA = "0x19B2C40", Offset = "0x19B2C40", Length = "0x8")]
	[Token(Token = "0x6000180")]
	public IMarker GetMarker(int idx) { }

	[Address(RVA = "0x19B1B40", Offset = "0x19B1B40", Length = "0x8")]
	[Token(Token = "0x600017F")]
	public int GetMarkerCount() { }

	[Address(RVA = "0x19B1458", Offset = "0x19B1458", Length = "0x1C")]
	[Token(Token = "0x600017E")]
	public IEnumerable<IMarker> GetMarkers() { }

	[Address(RVA = "0x19B38D4", Offset = "0x19B38D4", Length = "0x8")]
	[Token(Token = "0x6000186")]
	internal IEnumerable<ScriptableObject> GetMarkersRaw() { }

	[Address(RVA = "0x19AA25C", Offset = "0x19AA25C", Length = "0x160")]
	[Token(Token = "0x60001A6")]
	internal double GetNotificationDuration() { }

	[Address(RVA = "0x19AA24C", Offset = "0x19AA24C", Length = "0x10")]
	[Token(Token = "0x600019D")]
	internal override void GetSequenceTime(out double outStart, out double outDuration) { }

	[Address(RVA = "0x19B3B1C", Offset = "0x19B3B1C", Length = "0x288")]
	[Token(Token = "0x600018A")]
	private int GetTimeRangeHash() { }

	[Address(RVA = "0x19B6D40", Offset = "0x19B6D40", Length = "0x38")]
	[Token(Token = "0x60001AB")]
	internal override int Hash() { }

	[Address(RVA = "0x19B5EB8", Offset = "0x19B5EB8", Length = "0x1C")]
	[Token(Token = "0x60001AE")]
	private bool HasNotifications() { }

	[Address(RVA = "0x19B13CC", Offset = "0x19B13CC", Length = "0x88")]
	[Token(Token = "0x60001A5")]
	internal void Invalidate() { }

	[Address(RVA = "0x19B69D0", Offset = "0x19B69D0", Length = "0x370")]
	[Token(Token = "0x60001A9")]
	internal bool IsCompilable() { }

	[Address(RVA = "0x19B5CC8", Offset = "0x19B5CC8", Length = "0x1F0")]
	[Token(Token = "0x6000199")]
	internal void MoveLastTrackBefore(TrackAsset asset) { }

	[Address(RVA = "0x19B0E90", Offset = "0x19B0E90", Length = "0x4")]
	[Token(Token = "0x600014B")]
	protected override void OnAfterTrackDeserialize() { }

	[Address(RVA = "0x19B0E8C", Offset = "0x19B0E8C", Length = "0x4")]
	[Token(Token = "0x600014A")]
	protected override void OnBeforeTrackSerialize() { }

	[Address(RVA = "0x19AB58C", Offset = "0x19AB58C", Length = "0xAC")]
	[Token(Token = "0x6000196")]
	internal void OnClipMove(ITimelineClipAsset clip) { }

	[Address(RVA = "0x19A5168", Offset = "0x19A5168", Length = "0x4")]
	[Token(Token = "0x60001A1")]
	protected override void OnCreateClip(TimelineClip clip) { }

	[Address(RVA = "0x19B0E94", Offset = "0x19B0E94", Length = "0x4")]
	[Token(Token = "0x600014C")]
	internal override void OnUpgradeFromVersion(int oldVersion) { }

	[Address(RVA = "0x19B1568", Offset = "0x19B1568", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x6000151")]
	internal static void remove_OnClipPlayableCreate(Action<TimelineClip, GameObject, Playable> value) { }

	[Address(RVA = "0x19B1750", Offset = "0x19B1750", Length = "0xF4")]
	[CompilerGenerated]
	[Token(Token = "0x6000153")]
	internal static void remove_OnTrackAnimationPlayableCreate(Action<TrackAsset, GameObject, Playable> value) { }

	[Address(RVA = "0x19AB94C", Offset = "0x19AB94C", Length = "0x74")]
	[Token(Token = "0x600019B")]
	internal void RemoveClip(TimelineClip clip) { }

	[Address(RVA = "0x19AE52C", Offset = "0x19AE52C", Length = "0x78")]
	[Token(Token = "0x600019A")]
	internal bool RemoveSubTrack(TrackAsset child) { }

	[Address(RVA = "0x19B1A40", Offset = "0x19B1A40", Length = "0x8")]
	[Token(Token = "0x6000160")]
	internal void set_blendsValid(bool value) { }

	[Address(RVA = "0x19B1DD4", Offset = "0x19B1DD4", Length = "0x8")]
	[Token(Token = "0x600016A")]
	internal void set_curves(AnimationClip value) { }

	[Address(RVA = "0x19B1DC4", Offset = "0x19B1DC4", Length = "0x8")]
	[Token(Token = "0x6000168")]
	internal void set_customPlayableTypename(string value) { }

	[Address(RVA = "0x19B1E38", Offset = "0x19B1E38", Length = "0x8")]
	[Token(Token = "0x6000171")]
	public void set_locked(bool value) { }

	[Address(RVA = "0x19B1A20", Offset = "0x19B1A20", Length = "0x8")]
	[Token(Token = "0x6000158")]
	public void set_muted(bool value) { }

	[Address(RVA = "0x19B1A30", Offset = "0x19B1A30", Length = "0x8")]
	[Token(Token = "0x600015C")]
	internal void set_parent(PlayableAsset value) { }

	[Address(RVA = "0x19B5AB8", Offset = "0x19B5AB8", Length = "0x120")]
	[Token(Token = "0x6000193")]
	internal void SortClips() { }

	[Address(RVA = "0x19B1054", Offset = "0x19B1054", Length = "0x378")]
	[Token(Token = "0x600014E")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	[Address(RVA = "0x19B0E98", Offset = "0x19B0E98", Length = "0x180")]
	[Token(Token = "0x600014D")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	[Address(RVA = "0x19B1E1C", Offset = "0x19B1E1C", Length = "0x4")]
	[Token(Token = "0x600016C")]
	private override object UnityEngine.Timeline.ICurvesOwner.get_asset() { }

	[Address(RVA = "0x19B1E20", Offset = "0x19B1E20", Length = "0x4")]
	[Token(Token = "0x600016D")]
	private override object UnityEngine.Timeline.ICurvesOwner.get_assetOwner() { }

	[Address(RVA = "0x19B1DDC", Offset = "0x19B1DDC", Length = "0x40")]
	[Token(Token = "0x600016B")]
	private override string UnityEngine.Timeline.ICurvesOwner.get_defaultCurvesName() { }

	[Address(RVA = "0x19B1E24", Offset = "0x19B1E24", Length = "0x4")]
	[Token(Token = "0x600016E")]
	private override TrackAsset UnityEngine.Timeline.ICurvesOwner.get_targetTrack() { }

	[Address(RVA = "0x19B1BF0", Offset = "0x19B1BF0", Length = "0x1CC")]
	[Token(Token = "0x60001AA")]
	private void UpdateChildTrackCache() { }

	[Address(RVA = "0x19B18A4", Offset = "0x19B18A4", Length = "0x10C")]
	[Token(Token = "0x60001A2")]
	private void UpdateDuration() { }

	[Address(RVA = "0x19B1454", Offset = "0x19B1454", Length = "0x4")]
	[Token(Token = "0x600014F")]
	private void UpgradeToLatestVersion() { }

	[Address(RVA = "0x19B2DBC", Offset = "0x19B2DBC", Length = "0x274")]
	[Token(Token = "0x60001A0")]
	internal bool ValidateClipType(Type clipType) { }

}

