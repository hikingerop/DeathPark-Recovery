namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
[Token(Token = "0x2000350")]
[UsedByNativeCode]
public struct CullingSplit
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AB1")]
	public Vector3 sphereCenter; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000AB2")]
	public float sphereRadius; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AB3")]
	public int cullingPlaneOffset; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000AB4")]
	public int cullingPlaneCount; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AB5")]
	public float cascadeBlendCullingFactor; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000AB6")]
	public float nearPlane; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AB7")]
	public Matrix4x4 cullingMatrix; //Field offset: 0x20

}

