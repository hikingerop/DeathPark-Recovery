namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000009")]
public class MMNVAHAPPattern
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000013")]
	public MMNVAHAPEvent Event; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000014")]
	public MMNVAHAPParameterCurve ParameterCurve; //Field offset: 0x18

	[Address(RVA = "0x1123CA0", Offset = "0x1123CA0", Length = "0x8")]
	[Token(Token = "0x6000008")]
	public MMNVAHAPPattern() { }

}

