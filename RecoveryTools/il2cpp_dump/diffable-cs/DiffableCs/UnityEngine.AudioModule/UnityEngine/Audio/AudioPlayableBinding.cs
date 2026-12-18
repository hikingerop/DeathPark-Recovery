namespace UnityEngine.Audio;

[Token(Token = "0x2000017")]
public static class AudioPlayableBinding
{

	[Address(RVA = "0x19EC464", Offset = "0x19EC464", Length = "0x124")]
	[Token(Token = "0x600007B")]
	public static PlayableBinding Create(string name, object key) { }

	[Address(RVA = "0x19EC588", Offset = "0x19EC588", Length = "0x40")]
	[Token(Token = "0x600007C")]
	private static PlayableOutput CreateAudioOutput(PlayableGraph graph, string name) { }

}

