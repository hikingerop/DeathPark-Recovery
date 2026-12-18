namespace UnityEngine.Timeline;

[Token(Token = "0x200005B")]
public class ParticleControlPlayable : PlayableBehaviour
{
	[Token(Token = "0x4000150")]
	private const float kUnsetTime = 3.4028235E+38; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000151")]
	private float m_LastPlayableTime; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000152")]
	private float m_LastParticleTime; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000153")]
	private uint m_RandomSeed; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000154")]
	private ParticleSystem <particleSystem>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x170000CA")]
	public private ParticleSystem particleSystem
	{
		[Address(RVA = "0x19C1620", Offset = "0x19C1620", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002F8")]
		 get { } //Length: 8
		[Address(RVA = "0x19C1628", Offset = "0x19C1628", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002F9")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x19C1A04", Offset = "0x19C1A04", Length = "0x1C")]
	[Token(Token = "0x6000300")]
	public ParticleControlPlayable() { }

	[Address(RVA = "0x19C145C", Offset = "0x19C145C", Length = "0x144")]
	[Token(Token = "0x60002F7")]
	public static ScriptPlayable<ParticleControlPlayable> Create(PlayableGraph graph, ParticleSystem component, uint randomSeed) { }

	[Address(RVA = "0x19C1620", Offset = "0x19C1620", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002F8")]
	public ParticleSystem get_particleSystem() { }

	[Address(RVA = "0x19C15A0", Offset = "0x19C15A0", Length = "0x80")]
	[Token(Token = "0x60002FA")]
	public void Initialize(ParticleSystem ps, uint randomSeed) { }

	[Address(RVA = "0x19C19F8", Offset = "0x19C19F8", Length = "0xC")]
	[Token(Token = "0x60002FE")]
	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C19EC", Offset = "0x19C19EC", Length = "0xC")]
	[Token(Token = "0x60002FD")]
	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C176C", Offset = "0x19C176C", Length = "0x1BC")]
	[Token(Token = "0x60002FC")]
	public virtual void PrepareFrame(Playable playable, FrameData data) { }

	[Address(RVA = "0x19C1628", Offset = "0x19C1628", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002F9")]
	private void set_particleSystem(ParticleSystem value) { }

	[Address(RVA = "0x19C1630", Offset = "0x19C1630", Length = "0x13C")]
	[Token(Token = "0x60002FB")]
	private static void SetRandomSeed(ParticleSystem particleSystem, uint randomSeed) { }

	[Address(RVA = "0x19C1928", Offset = "0x19C1928", Length = "0xC4")]
	[Token(Token = "0x60002FF")]
	private void Simulate(float time, bool restart) { }

}

