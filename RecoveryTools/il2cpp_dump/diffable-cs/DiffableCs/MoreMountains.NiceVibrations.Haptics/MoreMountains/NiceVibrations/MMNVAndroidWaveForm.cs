namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200000E")]
public class MMNVAndroidWaveForm
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002A")]
	public Int64[] Pattern; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400002B")]
	public Int32[] Amplitudes; //Field offset: 0x18

	[Address(RVA = "0x11250A0", Offset = "0x11250A0", Length = "0x8")]
	[Token(Token = "0x600001F")]
	public MMNVAndroidWaveForm() { }

}

