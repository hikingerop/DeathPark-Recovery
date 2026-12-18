namespace UnityEngine.Playables;

[Token(Token = "0x20002AC")]
public interface IPlayableAsset
{

	[Token(Token = "0x1700025C")]
	public double duration
	{
		[Token(Token = "0x6000DF1")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000DF0")]
	public Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	[Token(Token = "0x6000DF1")]
	public double get_duration() { }

}

