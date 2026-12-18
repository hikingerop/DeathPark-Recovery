namespace UnityEngine;

[Token(Token = "0x200000E")]
[UsedByNativeCode]
public struct UIVertex
{
	[Token(Token = "0x4000049")]
	private static readonly Color32 s_DefaultColor; //Field offset: 0x0
	[Token(Token = "0x400004A")]
	private static readonly Vector4 s_DefaultTangent; //Field offset: 0x4
	[Token(Token = "0x400004B")]
	public static UIVertex simpleVert; //Field offset: 0x14
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000041")]
	public Vector3 position; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000042")]
	public Vector3 normal; //Field offset: 0xC
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000043")]
	public Vector4 tangent; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000044")]
	public Color32 color; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000045")]
	public Vector4 uv0; //Field offset: 0x2C
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000046")]
	public Vector4 uv1; //Field offset: 0x3C
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000047")]
	public Vector4 uv2; //Field offset: 0x4C
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000048")]
	public Vector4 uv3; //Field offset: 0x5C

	[Address(RVA = "0x1B0A94C", Offset = "0x1B0A94C", Length = "0x170")]
	[Token(Token = "0x6000031")]
	private static UIVertex() { }

}

