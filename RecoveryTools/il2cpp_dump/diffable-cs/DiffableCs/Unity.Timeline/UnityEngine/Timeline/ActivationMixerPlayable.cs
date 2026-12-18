namespace UnityEngine.Timeline;

[Token(Token = "0x2000004")]
internal class ActivationMixerPlayable : PlayableBehaviour
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000006")]
	private PostPlaybackState m_PostPlaybackState; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000007")]
	private bool m_BoundGameObjectInitialStateIsActive; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000008")]
	private GameObject m_BoundGameObject; //Field offset: 0x18

	[Token(Token = "0x17000001")]
	public PostPlaybackState postPlaybackState
	{
		[Address(RVA = "0x19A4924", Offset = "0x19A4924", Length = "0x8")]
		[Token(Token = "0x6000004")]
		 get { } //Length: 8
		[Address(RVA = "0x19A492C", Offset = "0x19A492C", Length = "0x8")]
		[Token(Token = "0x6000005")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x19A4BD4", Offset = "0x19A4BD4", Length = "0x8")]
	[Token(Token = "0x6000008")]
	public ActivationMixerPlayable() { }

	[Address(RVA = "0x19A48A0", Offset = "0x19A48A0", Length = "0x84")]
	[Token(Token = "0x6000003")]
	public static ScriptPlayable<ActivationMixerPlayable> Create(PlayableGraph graph, int inputCount) { }

	[Address(RVA = "0x19A4924", Offset = "0x19A4924", Length = "0x8")]
	[Token(Token = "0x6000004")]
	public PostPlaybackState get_postPlaybackState() { }

	[Address(RVA = "0x19A4934", Offset = "0x19A4934", Length = "0xC0")]
	[Token(Token = "0x6000006")]
	public virtual void OnPlayableDestroy(Playable playable) { }

	[Address(RVA = "0x19A49F4", Offset = "0x19A49F4", Length = "0x1E0")]
	[Token(Token = "0x6000007")]
	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	[Address(RVA = "0x19A492C", Offset = "0x19A492C", Length = "0x8")]
	[Token(Token = "0x6000005")]
	public void set_postPlaybackState(PostPlaybackState value) { }

}

