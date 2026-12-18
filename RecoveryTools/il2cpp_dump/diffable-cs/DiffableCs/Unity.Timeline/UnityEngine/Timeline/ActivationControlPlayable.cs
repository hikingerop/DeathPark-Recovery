namespace UnityEngine.Timeline;

[Token(Token = "0x2000053")]
public class ActivationControlPlayable : PlayableBehaviour
{
	[Token(Token = "0x2000055")]
	private enum InitialState
	{
		Unset = 0,
		Active = 1,
		Inactive = 2,
	}

	[Token(Token = "0x2000054")]
	internal enum PostPlaybackState
	{
		Active = 0,
		Inactive = 1,
		Revert = 2,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400013A")]
	public GameObject gameObject; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400013B")]
	public PostPlaybackState postPlayback; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400013C")]
	private InitialState m_InitialState; //Field offset: 0x1C

	[Address(RVA = "0x19C0598", Offset = "0x19C0598", Length = "0x10")]
	[Token(Token = "0x60002DA")]
	public ActivationControlPlayable() { }

	[Address(RVA = "0x19BAAB8", Offset = "0x19BAAB8", Length = "0x144")]
	[Token(Token = "0x60002D4")]
	public static ScriptPlayable<ActivationControlPlayable> Create(PlayableGraph graph, GameObject gameObject, PostPlaybackState postPlaybackState) { }

	[Address(RVA = "0x19C0308", Offset = "0x19C0308", Length = "0xA8")]
	[Token(Token = "0x60002D6")]
	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C0280", Offset = "0x19C0280", Length = "0x88")]
	[Token(Token = "0x60002D5")]
	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C0438", Offset = "0x19C0438", Length = "0x94")]
	[Token(Token = "0x60002D8")]
	public virtual void OnGraphStart(Playable playable) { }

	[Address(RVA = "0x19C04CC", Offset = "0x19C04CC", Length = "0xCC")]
	[Token(Token = "0x60002D9")]
	public virtual void OnPlayableDestroy(Playable playable) { }

	[Address(RVA = "0x19C03B0", Offset = "0x19C03B0", Length = "0x88")]
	[Token(Token = "0x60002D7")]
	public virtual void ProcessFrame(Playable playable, FrameData info, object userData) { }

}

