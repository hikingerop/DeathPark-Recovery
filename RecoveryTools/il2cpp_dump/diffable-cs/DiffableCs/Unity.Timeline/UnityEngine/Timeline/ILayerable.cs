namespace UnityEngine.Timeline;

[Token(Token = "0x2000050")]
public interface ILayerable
{

	[Token(Token = "0x60002BE")]
	public Playable CreateLayerMixer(PlayableGraph graph, GameObject go, int inputCount) { }

}

