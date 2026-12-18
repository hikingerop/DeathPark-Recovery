namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000007")]
public class MMNVAHAPParameterCurveControlPoint
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400000E")]
	public double Time; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000F")]
	public double ParameterValue; //Field offset: 0x18

	[Address(RVA = "0x1123C90", Offset = "0x1123C90", Length = "0x8")]
	[Token(Token = "0x6000006")]
	public MMNVAHAPParameterCurveControlPoint() { }

}

