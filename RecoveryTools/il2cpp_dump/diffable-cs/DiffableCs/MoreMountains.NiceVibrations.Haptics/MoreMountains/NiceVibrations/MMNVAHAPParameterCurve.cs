namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000008")]
public class MMNVAHAPParameterCurve
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000010")]
	public string ParameterID; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000011")]
	public double Time; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000012")]
	public List<MMNVAHAPParameterCurveControlPoint> ParameterCurveControlPoints; //Field offset: 0x20

	[Address(RVA = "0x1123C98", Offset = "0x1123C98", Length = "0x8")]
	[Token(Token = "0x6000007")]
	public MMNVAHAPParameterCurve() { }

}

