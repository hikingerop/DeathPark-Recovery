namespace UnityEngine.Timeline;

[Token(Token = "0x200002D")]
internal class AudioMixerProperties : PlayableBehaviour
{
	[FieldOffset(Offset = "0x10")]
	[Range(0, 1)]
	[Token(Token = "0x40000D6")]
	public float volume; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Range(-1, 1)]
	[Token(Token = "0x40000D7")]
	public float stereoPan; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Range(0, 1)]
	[Token(Token = "0x40000D8")]
	public float spatialBlend; //Field offset: 0x18

	[Address(RVA = "0x19B77A4", Offset = "0x19B77A4", Length = "0x10")]
	[Token(Token = "0x60001C5")]
	public AudioMixerProperties() { }

	[Address(RVA = "0x19B74CC", Offset = "0x19B74CC", Length = "0x2D8")]
	[Token(Token = "0x60001C4")]
	public virtual void PrepareFrame(Playable playable, FrameData info) { }

}

