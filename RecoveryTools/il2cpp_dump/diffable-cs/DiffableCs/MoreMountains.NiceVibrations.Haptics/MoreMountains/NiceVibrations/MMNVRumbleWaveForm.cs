namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000017")]
public class MMNVRumbleWaveForm
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400004A")]
	public Int64[] Pattern; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400004B")]
	public Int32[] LowFrequencyAmplitudes; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400004C")]
	public Int32[] HighFrequencyAmplitudes; //Field offset: 0x20

	[Address(RVA = "0x1125FD8", Offset = "0x1125FD8", Length = "0x8")]
	[Token(Token = "0x600005E")]
	public MMNVRumbleWaveForm() { }

}

