namespace UnityEngine.Timeline;

[Token(Token = "0x2000057")]
public class DirectorControlPlayable : PlayableBehaviour
{
	[Token(Token = "0x2000058")]
	internal enum PauseAction
	{
		StopDirector = 0,
		PauseDirector = 1,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000145")]
	public PlayableDirector director; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000146")]
	public PauseAction pauseAction; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000147")]
	private bool m_SyncTime; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000148")]
	private double m_AssetDuration; //Field offset: 0x20

	[Address(RVA = "0x19C144C", Offset = "0x19C144C", Length = "0x10")]
	[Token(Token = "0x60002F3")]
	public DirectorControlPlayable() { }

	[Address(RVA = "0x19BABFC", Offset = "0x19BABFC", Length = "0x134")]
	[Token(Token = "0x60002E7")]
	public static ScriptPlayable<DirectorControlPlayable> Create(PlayableGraph graph, PlayableDirector director) { }

	[Address(RVA = "0x19C0988", Offset = "0x19C0988", Length = "0x11C")]
	[Token(Token = "0x60002F0")]
	private bool DetectDiscontinuity(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C1098", Offset = "0x19C1098", Length = "0x158")]
	[Token(Token = "0x60002F1")]
	private bool DetectOutOfSync(Playable playable) { }

	[Address(RVA = "0x19C0D6C", Offset = "0x19C0D6C", Length = "0x11C")]
	[Token(Token = "0x60002EB")]
	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C0C98", Offset = "0x19C0C98", Length = "0xD4")]
	[Token(Token = "0x60002EA")]
	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C0724", Offset = "0x19C0724", Length = "0xC0")]
	[Token(Token = "0x60002E8")]
	public virtual void OnPlayableDestroy(Playable playable) { }

	[Address(RVA = "0x19C07E4", Offset = "0x19C07E4", Length = "0x1A4")]
	[Token(Token = "0x60002E9")]
	public virtual void PrepareFrame(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C0E88", Offset = "0x19C0E88", Length = "0x210")]
	[Token(Token = "0x60002EC")]
	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	[Address(RVA = "0x19C0AA4", Offset = "0x19C0AA4", Length = "0x134")]
	[Token(Token = "0x60002ED")]
	private void SyncSpeed(double speed) { }

	[Address(RVA = "0x19C0BD8", Offset = "0x19C0BD8", Length = "0xC0")]
	[Token(Token = "0x60002EE")]
	private void SyncStart(PlayableGraph graph, double time) { }

	[Address(RVA = "0x19C1380", Offset = "0x19C1380", Length = "0xCC")]
	[Token(Token = "0x60002EF")]
	private void SyncStop(PlayableGraph graph, double time) { }

	[Address(RVA = "0x19C11F0", Offset = "0x19C11F0", Length = "0x190")]
	[Token(Token = "0x60002F2")]
	private void UpdateTime(Playable playable) { }

}

