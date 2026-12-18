namespace UnityEngine.Playables;

[Token(Token = "0x20002A8")]
public interface IPlayableBehaviour
{

	[RequiredByNativeCode]
	[Token(Token = "0x6000DE4")]
	public void OnBehaviourPause(Playable playable, FrameData info) { }

	[RequiredByNativeCode]
	[Token(Token = "0x6000DE3")]
	public void OnBehaviourPlay(Playable playable, FrameData info) { }

	[RequiredByNativeCode]
	[Token(Token = "0x6000DDF")]
	public void OnGraphStart(Playable playable) { }

	[RequiredByNativeCode]
	[Token(Token = "0x6000DE0")]
	public void OnGraphStop(Playable playable) { }

	[RequiredByNativeCode]
	[Token(Token = "0x6000DE1")]
	public void OnPlayableCreate(Playable playable) { }

	[RequiredByNativeCode]
	[Token(Token = "0x6000DE2")]
	public void OnPlayableDestroy(Playable playable) { }

	[RequiredByNativeCode]
	[Token(Token = "0x6000DE5")]
	public void PrepareFrame(Playable playable, FrameData info) { }

	[RequiredByNativeCode]
	[Token(Token = "0x6000DE6")]
	public void ProcessFrame(Playable playable, FrameData info, object playerData) { }

}

