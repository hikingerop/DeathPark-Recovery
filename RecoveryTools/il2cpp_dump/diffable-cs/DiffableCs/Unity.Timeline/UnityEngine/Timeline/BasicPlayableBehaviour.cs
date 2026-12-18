namespace UnityEngine.Timeline;

[Obsolete("For best performance use PlayableAsset and PlayableBehaviour.")]
[Token(Token = "0x2000056")]
public class BasicPlayableBehaviour : ScriptableObject, IPlayableAsset, IPlayableBehaviour
{

	[Token(Token = "0x170000C8")]
	public override double duration
	{
		[Address(RVA = "0x19C05A8", Offset = "0x19C05A8", Length = "0x58")]
		[Token(Token = "0x60002DB")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170000C9")]
	public override IEnumerable<PlayableBinding> outputs
	{
		[Address(RVA = "0x19C0600", Offset = "0x19C0600", Length = "0x58")]
		[Token(Token = "0x60002DC")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x19C071C", Offset = "0x19C071C", Length = "0x8")]
	[Token(Token = "0x60002E6")]
	public BasicPlayableBehaviour() { }

	[Address(RVA = "0x19C0678", Offset = "0x19C0678", Length = "0xA4")]
	[Token(Token = "0x60002E5")]
	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	[Address(RVA = "0x19C05A8", Offset = "0x19C05A8", Length = "0x58")]
	[Token(Token = "0x60002DB")]
	public override double get_duration() { }

	[Address(RVA = "0x19C0600", Offset = "0x19C0600", Length = "0x58")]
	[Token(Token = "0x60002DC")]
	public override IEnumerable<PlayableBinding> get_outputs() { }

	[Address(RVA = "0x19C066C", Offset = "0x19C066C", Length = "0x4")]
	[Token(Token = "0x60002E2")]
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C0668", Offset = "0x19C0668", Length = "0x4")]
	[Token(Token = "0x60002E1")]
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C0658", Offset = "0x19C0658", Length = "0x4")]
	[Token(Token = "0x60002DD")]
	public override void OnGraphStart(Playable playable) { }

	[Address(RVA = "0x19C065C", Offset = "0x19C065C", Length = "0x4")]
	[Token(Token = "0x60002DE")]
	public override void OnGraphStop(Playable playable) { }

	[Address(RVA = "0x19C0660", Offset = "0x19C0660", Length = "0x4")]
	[Token(Token = "0x60002DF")]
	public override void OnPlayableCreate(Playable playable) { }

	[Address(RVA = "0x19C0664", Offset = "0x19C0664", Length = "0x4")]
	[Token(Token = "0x60002E0")]
	public override void OnPlayableDestroy(Playable playable) { }

	[Address(RVA = "0x19C0670", Offset = "0x19C0670", Length = "0x4")]
	[Token(Token = "0x60002E3")]
	public override void PrepareFrame(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C0674", Offset = "0x19C0674", Length = "0x4")]
	[Token(Token = "0x60002E4")]
	public override void ProcessFrame(Playable playable, FrameData info, object playerData) { }

}

