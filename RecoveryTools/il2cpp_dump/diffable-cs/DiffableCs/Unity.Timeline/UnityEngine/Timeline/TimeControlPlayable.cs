namespace UnityEngine.Timeline;

[Token(Token = "0x200005D")]
public class TimeControlPlayable : PlayableBehaviour
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000156")]
	private ITimeControl m_timeControl; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000157")]
	private bool m_started; //Field offset: 0x18

	[Address(RVA = "0x19C2694", Offset = "0x19C2694", Length = "0x8")]
	[Token(Token = "0x600030E")]
	public TimeControlPlayable() { }

	[Address(RVA = "0x19C2340", Offset = "0x19C2340", Length = "0xFC")]
	[Token(Token = "0x6000309")]
	public static ScriptPlayable<TimeControlPlayable> Create(PlayableGraph graph, ITimeControl timeControl) { }

	[Address(RVA = "0x19C243C", Offset = "0x19C243C", Length = "0x8")]
	[Token(Token = "0x600030A")]
	public void Initialize(ITimeControl timeControl) { }

	[Address(RVA = "0x19C25E4", Offset = "0x19C25E4", Length = "0xB0")]
	[Token(Token = "0x600030D")]
	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C2530", Offset = "0x19C2530", Length = "0xB4")]
	[Token(Token = "0x600030C")]
	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C2444", Offset = "0x19C2444", Length = "0xEC")]
	[Token(Token = "0x600030B")]
	public virtual void PrepareFrame(Playable playable, FrameData info) { }

}

