namespace MoreMountains.NiceVibrations;

[CreateAssetMenu(fileName = "AndroidWaveFormAsset", menuName = "MoreMountains/NiceVibrations/AndroidWaveFormAsset")]
[Token(Token = "0x200000F")]
public class MMNVAndroidWaveFormAsset : ScriptableObject
{
	[FieldOffset(Offset = "0x18")]
	[Header("Properties")]
	[Token(Token = "0x400002C")]
	public MMNVAndroidWaveForm WaveForm; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Header("AHAP")]
	[Token(Token = "0x400002D")]
	public TextAsset AHAPFile; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400002E")]
	public float IntensityMultiplier; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400002F")]
	public float SharpnessMultiplier; //Field offset: 0x2C

	[Address(RVA = "0x11250A8", Offset = "0x11250A8", Length = "0x10")]
	[Token(Token = "0x6000020")]
	public MMNVAndroidWaveFormAsset() { }

}

