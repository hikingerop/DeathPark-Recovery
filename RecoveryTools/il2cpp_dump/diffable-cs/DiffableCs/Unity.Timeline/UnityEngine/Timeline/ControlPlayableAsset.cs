namespace UnityEngine.Timeline;

[NotKeyable]
[Token(Token = "0x2000034")]
public class ControlPlayableAsset : PlayableAsset, IPropertyPreview, ITimelineClipAsset
{
	[CompilerGenerated]
	[Token(Token = "0x2000035")]
	private sealed class <GetControlableScripts>d__40 : IEnumerable<MonoBehaviour>, IEnumerable, IEnumerator<MonoBehaviour>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000104")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000105")]
		private MonoBehaviour <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000106")]
		private int <>l__initialThreadId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000107")]
		private GameObject root; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000108")]
		public GameObject <>3__root; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000109")]
		private MonoBehaviour[] <>7__wrap1; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400010A")]
		private int <>7__wrap2; //Field offset: 0x40

		[Token(Token = "0x1700009A")]
		private override MonoBehaviour System.Collections.Generic.IEnumerator<UnityEngine.MonoBehaviour>.Current
		{
			[Address(RVA = "0x19BC5BC", Offset = "0x19BC5BC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600020B")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700009B")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x19BC5FC", Offset = "0x19BC5FC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600020D")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x19BAD30", Offset = "0x19BAD30", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000208")]
		public <GetControlableScripts>d__40(int <>1__state) { }

		[Address(RVA = "0x19BC484", Offset = "0x19BC484", Length = "0x138")]
		[Token(Token = "0x600020A")]
		private override bool MoveNext() { }

		[Address(RVA = "0x19BC604", Offset = "0x19BC604", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x600020E")]
		private override IEnumerator<MonoBehaviour> System.Collections.Generic.IEnumerable<UnityEngine.MonoBehaviour>.GetEnumerator() { }

		[Address(RVA = "0x19BC5BC", Offset = "0x19BC5BC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600020B")]
		private override MonoBehaviour System.Collections.Generic.IEnumerator<UnityEngine.MonoBehaviour>.get_Current() { }

		[Address(RVA = "0x19BC6A0", Offset = "0x19BC6A0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600020F")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x19BC5FC", Offset = "0x19BC5FC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600020D")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x19BC5C4", Offset = "0x19BC5C4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600020C")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x19BC480", Offset = "0x19BC480", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000209")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x40000EF")]
	private const int k_MaxRandInt = 10000; //Field offset: 0x0
	[Token(Token = "0x40000F0")]
	private static readonly List<PlayableDirector> k_EmptyDirectorsList; //Field offset: 0x0
	[Token(Token = "0x40000F1")]
	private static readonly List<ParticleSystem> k_EmptyParticlesList; //Field offset: 0x8
	[Token(Token = "0x40000F2")]
	private static readonly HashSet<ParticleSystem> s_SubEmitterCollector; //Field offset: 0x10
	[Token(Token = "0x4000100")]
	private static readonly HashSet<PlayableDirector> s_ProcessedDirectors; //Field offset: 0x18
	[Token(Token = "0x4000101")]
	private static readonly HashSet<GameObject> s_CreatedPrefabs; //Field offset: 0x20
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x40000F3")]
	public ExposedReference<GameObject> sourceGameObject; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000F4")]
	public GameObject prefabGameObject; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x40000F5")]
	public bool updateParticle; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	[Token(Token = "0x40000F6")]
	public uint particleRandomSeed; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x40000F7")]
	public bool updateDirector; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[SerializeField]
	[Token(Token = "0x40000F8")]
	public bool updateITimeControl; //Field offset: 0x39
	[FieldOffset(Offset = "0x3A")]
	[SerializeField]
	[Token(Token = "0x40000F9")]
	public bool searchHierarchy; //Field offset: 0x3A
	[FieldOffset(Offset = "0x3B")]
	[SerializeField]
	[Token(Token = "0x40000FA")]
	public bool active; //Field offset: 0x3B
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x40000FB")]
	public PostPlaybackState postPlayback; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x40000FC")]
	public PauseAction directorOnClipEnd; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000FD")]
	private PlayableAsset m_ControlDirectorAsset; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000FE")]
	private double m_Duration; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000FF")]
	private bool m_SupportLoop; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x59")]
	[Token(Token = "0x4000102")]
	private bool <controllingDirectors>k__BackingField; //Field offset: 0x59
	[CompilerGenerated]
	[FieldOffset(Offset = "0x5A")]
	[Token(Token = "0x4000103")]
	private bool <controllingParticles>k__BackingField; //Field offset: 0x5A

	[Token(Token = "0x17000099")]
	public override ClipCaps clipCaps
	{
		[Address(RVA = "0x19B8990", Offset = "0x19B8990", Length = "0xC")]
		[Token(Token = "0x60001F3")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000096")]
	internal bool controllingDirectors
	{
		[Address(RVA = "0x19B8938", Offset = "0x19B8938", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001ED")]
		internal get { } //Length: 8
		[Address(RVA = "0x19B8940", Offset = "0x19B8940", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001EE")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000097")]
	internal bool controllingParticles
	{
		[Address(RVA = "0x19B8948", Offset = "0x19B8948", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001EF")]
		internal get { } //Length: 8
		[Address(RVA = "0x19B8950", Offset = "0x19B8950", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001F0")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000098")]
	public virtual double duration
	{
		[Address(RVA = "0x19B8988", Offset = "0x19B8988", Length = "0x8")]
		[Token(Token = "0x60001F2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x19BC2B4", Offset = "0x19BC2B4", Length = "0x1CC")]
	[Token(Token = "0x6000207")]
	private static ControlPlayableAsset() { }

	[Address(RVA = "0x19BC230", Offset = "0x19BC230", Length = "0x84")]
	[Token(Token = "0x6000206")]
	public ControlPlayableAsset() { }

	[Address(RVA = "0x19BAF58", Offset = "0x19BAF58", Length = "0x114")]
	[Token(Token = "0x6000200")]
	private static void CacheSubEmitters(ParticleSystem ps, HashSet<ParticleSystem> subEmitters) { }

	[Address(RVA = "0x19BA9F0", Offset = "0x19BA9F0", Length = "0xC8")]
	[Token(Token = "0x60001FA")]
	private static void ConnectMixerAndPlayable(PlayableGraph graph, Playable mixer, Playable playable, int portIndex) { }

	[Address(RVA = "0x19BA880", Offset = "0x19BA880", Length = "0x170")]
	[Token(Token = "0x60001F5")]
	private static Playable ConnectPlayablesToMixer(PlayableGraph graph, List<Playable> playables) { }

	[Address(RVA = "0x19B9B54", Offset = "0x19B9B54", Length = "0x110")]
	[Token(Token = "0x60001F6")]
	private void CreateActivationPlayable(GameObject root, PlayableGraph graph, List<Playable> outplayables) { }

	[Address(RVA = "0x19B899C", Offset = "0x19B899C", Length = "0x7D4")]
	[Token(Token = "0x60001F4")]
	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	[Address(RVA = "0x19BB06C", Offset = "0x19BB06C", Length = "0x2E8")]
	[Token(Token = "0x6000201")]
	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	[Address(RVA = "0x19B8990", Offset = "0x19B8990", Length = "0xC")]
	[Token(Token = "0x60001F3")]
	public override ClipCaps get_clipCaps() { }

	[Address(RVA = "0x19B8938", Offset = "0x19B8938", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001ED")]
	internal bool get_controllingDirectors() { }

	[Address(RVA = "0x19B8948", Offset = "0x19B8948", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001EF")]
	internal bool get_controllingParticles() { }

	[Address(RVA = "0x19B8988", Offset = "0x19B8988", Length = "0x8")]
	[Token(Token = "0x60001F2")]
	public virtual double get_duration() { }

	[Address(RVA = "0xF09F10", Offset = "0xF09F10", Length = "0xEC")]
	[Token(Token = "0x60001FB")]
	internal IList<T> GetComponent(GameObject gameObject) { }

	[Address(RVA = "0x19BA468", Offset = "0x19BA468", Length = "0x74")]
	[IteratorStateMachine(typeof(<GetControlableScripts>d__40))]
	[Token(Token = "0x60001FC")]
	internal static IEnumerable<MonoBehaviour> GetControlableScripts(GameObject root) { }

	[Address(RVA = "0x19B9170", Offset = "0x19B9170", Length = "0x174")]
	[Token(Token = "0x60001FE")]
	private IList<ParticleSystem> GetControllableParticleSystems(GameObject go) { }

	[Address(RVA = "0x19BAD70", Offset = "0x19BAD70", Length = "0x1E8")]
	[Token(Token = "0x60001FF")]
	private static void GetControllableParticleSystems(Transform t, ICollection<ParticleSystem> roots, HashSet<ParticleSystem> subEmitters) { }

	[Address(RVA = "0x19B8958", Offset = "0x19B8958", Length = "0x30")]
	[Token(Token = "0x60001F1")]
	public void OnEnable() { }

	[Address(RVA = "0x19BB774", Offset = "0x19BB774", Length = "0x344")]
	[Token(Token = "0x6000203")]
	internal static void PreviewActivation(IPropertyCollector driver, IEnumerable<GameObject> objects) { }

	[Address(RVA = "0x19BBE9C", Offset = "0x19BBE9C", Length = "0x394")]
	[Token(Token = "0x6000205")]
	internal static void PreviewDirectors(IPropertyCollector driver, IEnumerable<PlayableDirector> directors) { }

	[Address(RVA = "0x19BB354", Offset = "0x19BB354", Length = "0x420")]
	[Token(Token = "0x6000202")]
	internal static void PreviewParticles(IPropertyCollector driver, IEnumerable<ParticleSystem> particles) { }

	[Address(RVA = "0x19BBAB8", Offset = "0x19BBAB8", Length = "0x3E4")]
	[Token(Token = "0x6000204")]
	internal static void PreviewTimeControl(IPropertyCollector driver, PlayableDirector director, IEnumerable<MonoBehaviour> scripts) { }

	[Address(RVA = "0x19BA4DC", Offset = "0x19BA4DC", Length = "0x3A4")]
	[Token(Token = "0x60001F9")]
	private static void SearchHierarchyAndConnectControlableScripts(IEnumerable<MonoBehaviour> controlableScripts, PlayableGraph graph, List<Playable> outplayables) { }

	[Address(RVA = "0x19B9C64", Offset = "0x19B9C64", Length = "0x454")]
	[Token(Token = "0x60001F8")]
	private void SearchHierarchyAndConnectDirector(IEnumerable<PlayableDirector> directors, PlayableGraph graph, List<Playable> outplayables, bool disableSelfReferences) { }

	[Address(RVA = "0x19BA0B8", Offset = "0x19BA0B8", Length = "0x3B0")]
	[Token(Token = "0x60001F7")]
	private void SearchHierarchyAndConnectParticleSystem(IEnumerable<ParticleSystem> particleSystems, PlayableGraph graph, List<Playable> outplayables) { }

	[Address(RVA = "0x19B8940", Offset = "0x19B8940", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001EE")]
	private void set_controllingDirectors(bool value) { }

	[Address(RVA = "0x19B8950", Offset = "0x19B8950", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001F0")]
	private void set_controllingParticles(bool value) { }

	[Address(RVA = "0x19B92E4", Offset = "0x19B92E4", Length = "0x870")]
	[Token(Token = "0x60001FD")]
	internal void UpdateDurationAndLoopFlag(IList<PlayableDirector> directors, IList<ParticleSystem> particleSystems) { }

}

