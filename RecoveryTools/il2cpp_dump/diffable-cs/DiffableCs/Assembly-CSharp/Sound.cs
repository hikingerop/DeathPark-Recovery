//Type is in global namespace

[CreateAssetMenu(fileName = "Sound", menuName = "Audio/Sound")]
[Token(Token = "0x200000C")]
public class Sound : ScriptableObject
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000033")]
	public string soundName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000034")]
	public AudioClip clip; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000035")]
	public AudioMixerGroup output; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Range(0, 1)]
	[Token(Token = "0x4000036")]
	public float volume; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Range(0.1, 3)]
	[Token(Token = "0x4000037")]
	public float pitch; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000038")]
	public bool loop; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Range(0, 1)]
	[Token(Token = "0x4000039")]
	public float spatialBlend; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Range(0, 5)]
	[Token(Token = "0x400003A")]
	public float preDelayTime; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Range(0, 1)]
	[Token(Token = "0x400003B")]
	public float reverb; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Range(0, 500)]
	[Token(Token = "0x400003C")]
	public float maxDistance; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400003D")]
	public AnimationCurve VolumeRolloff; //Field offset: 0x50

	[Address(RVA = "0xE0F1F0", Offset = "0xE0F1F0", Length = "0x24")]
	[Token(Token = "0x600002F")]
	public Sound() { }

}

