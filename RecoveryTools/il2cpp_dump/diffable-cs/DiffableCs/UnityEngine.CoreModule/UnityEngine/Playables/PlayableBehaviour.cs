namespace UnityEngine.Playables;

[RequiredByNativeCode]
[Token(Token = "0x20002AE")]
public abstract class PlayableBehaviour : IPlayableBehaviour, ICloneable
{

	[Address(RVA = "0x1A49AA0", Offset = "0x1A49AA0", Length = "0x8")]
	[Token(Token = "0x6000DF8")]
	public PlayableBehaviour() { }

	[Address(RVA = "0x1A49AC8", Offset = "0x1A49AC8", Length = "0x8")]
	[Token(Token = "0x6000E01")]
	public override object Clone() { }

	[Address(RVA = "0x1A49ABC", Offset = "0x1A49ABC", Length = "0x4")]
	[Token(Token = "0x6000DFE")]
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	[Address(RVA = "0x1A49AB8", Offset = "0x1A49AB8", Length = "0x4")]
	[Token(Token = "0x6000DFD")]
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	[Address(RVA = "0x1A49AA8", Offset = "0x1A49AA8", Length = "0x4")]
	[Token(Token = "0x6000DF9")]
	public override void OnGraphStart(Playable playable) { }

	[Address(RVA = "0x1A49AAC", Offset = "0x1A49AAC", Length = "0x4")]
	[Token(Token = "0x6000DFA")]
	public override void OnGraphStop(Playable playable) { }

	[Address(RVA = "0x1A49AB0", Offset = "0x1A49AB0", Length = "0x4")]
	[Token(Token = "0x6000DFB")]
	public override void OnPlayableCreate(Playable playable) { }

	[Address(RVA = "0x1A49AB4", Offset = "0x1A49AB4", Length = "0x4")]
	[Token(Token = "0x6000DFC")]
	public override void OnPlayableDestroy(Playable playable) { }

	[Address(RVA = "0x1A49AC0", Offset = "0x1A49AC0", Length = "0x4")]
	[Token(Token = "0x6000DFF")]
	public override void PrepareFrame(Playable playable, FrameData info) { }

	[Address(RVA = "0x1A49AC4", Offset = "0x1A49AC4", Length = "0x4")]
	[Token(Token = "0x6000E00")]
	public override void ProcessFrame(Playable playable, FrameData info, object playerData) { }

}

