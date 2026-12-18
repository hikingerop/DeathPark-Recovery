namespace UnityEngine.Rendering.LookDev;

[Token(Token = "0x200029C")]
public struct Sky
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C07")]
	public Cubemap cubemap; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000C08")]
	public float longitudeOffset; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000C09")]
	public float exposure; //Field offset: 0xC

}

