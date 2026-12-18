namespace UnityEngine.Rendering;

[Token(Token = "0x20001B1")]
public static class ColorSpaceUtils
{
	[Token(Token = "0x400086A")]
	public static readonly float3x3 Rec709ToRec2020Mat; //Field offset: 0x0
	[Token(Token = "0x400086B")]
	public static readonly float3x3 Rec709ToP3D65Mat; //Field offset: 0x24
	[Token(Token = "0x400086C")]
	public static readonly float3x3 Rec2020ToRec709Mat; //Field offset: 0x48
	[Token(Token = "0x400086D")]
	public static readonly float3x3 Rec2020ToP3D65Mat; //Field offset: 0x6C
	[Token(Token = "0x400086E")]
	public static readonly float3x3 P3D65ToRec2020Mat; //Field offset: 0x90

	[Address(RVA = "0x19497EC", Offset = "0x19497EC", Length = "0x104")]
	[Token(Token = "0x6000CB5")]
	private static ColorSpaceUtils() { }

}

