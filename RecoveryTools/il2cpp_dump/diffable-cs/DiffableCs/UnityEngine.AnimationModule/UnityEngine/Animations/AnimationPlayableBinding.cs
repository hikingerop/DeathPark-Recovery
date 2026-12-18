namespace UnityEngine.Animations;

[Token(Token = "0x200001C")]
public static class AnimationPlayableBinding
{

	[Address(RVA = "0x19E5F08", Offset = "0x19E5F08", Length = "0x124")]
	[Token(Token = "0x6000070")]
	public static PlayableBinding Create(string name, object key) { }

	[Address(RVA = "0x19E602C", Offset = "0x19E602C", Length = "0x40")]
	[Token(Token = "0x6000071")]
	private static PlayableOutput CreateAnimationOutput(PlayableGraph graph, string name) { }

}

