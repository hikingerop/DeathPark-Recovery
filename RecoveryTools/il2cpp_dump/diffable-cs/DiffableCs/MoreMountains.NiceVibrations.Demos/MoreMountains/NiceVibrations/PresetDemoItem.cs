namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000004")]
public class PresetDemoItem
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000006")]
	public string Name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000007")]
	public TextAsset AHAPFile; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000008")]
	public Sprite AssociatedSprite; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000009")]
	public AudioSource AssociatedSound; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400000A")]
	public MMNVAndroidWaveFormAsset WaveFormAsset; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400000B")]
	public MMNVRumbleWaveFormAsset RumbleWaveFormAsset; //Field offset: 0x38

	[Address(RVA = "0x1116B84", Offset = "0x1116B84", Length = "0x8")]
	[Token(Token = "0x6000003")]
	public PresetDemoItem() { }

}

