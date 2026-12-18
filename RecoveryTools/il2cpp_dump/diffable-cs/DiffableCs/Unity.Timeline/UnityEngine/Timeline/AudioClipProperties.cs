namespace UnityEngine.Timeline;

[NotKeyable]
[Token(Token = "0x200002C")]
internal class AudioClipProperties : PlayableBehaviour
{
	[FieldOffset(Offset = "0x10")]
	[Range(0, 1)]
	[Token(Token = "0x40000D5")]
	public float volume; //Field offset: 0x10

	[Address(RVA = "0x19B74BC", Offset = "0x19B74BC", Length = "0x10")]
	[Token(Token = "0x60001C3")]
	public AudioClipProperties() { }

}

