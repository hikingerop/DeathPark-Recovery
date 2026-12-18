namespace MoreMountains.NiceVibrations;

[CreateAssetMenu(fileName = "RumbleWaveFormAsset", menuName = "MoreMountains/NiceVibrations/RumbleWaveFormAsset")]
[Token(Token = "0x2000018")]
public class MMNVRumbleWaveFormAsset : ScriptableObject
{
	[FieldOffset(Offset = "0x18")]
	[Header("Properties")]
	[Token(Token = "0x400004D")]
	public MMNVRumbleWaveForm WaveForm; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Header("AHAP")]
	[Token(Token = "0x400004E")]
	public TextAsset AHAPFile; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400004F")]
	public float IntensityMultiplier; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000050")]
	public float SharpnessMultiplier; //Field offset: 0x2C

	[Address(RVA = "0x1125FE0", Offset = "0x1125FE0", Length = "0x10")]
	[Token(Token = "0x600005F")]
	public MMNVRumbleWaveFormAsset() { }

}

