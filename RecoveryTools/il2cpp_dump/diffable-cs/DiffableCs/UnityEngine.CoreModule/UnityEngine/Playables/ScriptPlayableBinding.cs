namespace UnityEngine.Playables;

[Token(Token = "0x20002BA")]
public static class ScriptPlayableBinding
{

	[Address(RVA = "0x1A4BA7C", Offset = "0x1A4BA7C", Length = "0xBC")]
	[Token(Token = "0x6000E91")]
	public static PlayableBinding Create(string name, object key, Type type) { }

	[Address(RVA = "0x1A4BB38", Offset = "0x1A4BB38", Length = "0x4")]
	[Token(Token = "0x6000E92")]
	private static PlayableOutput CreateScriptOutput(PlayableGraph graph, string name) { }

}

