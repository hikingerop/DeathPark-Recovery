namespace UnityEngine.Experimental.Rendering;

[IsReadOnly]
[Token(Token = "0x2000015")]
internal struct XRView
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400006F")]
	internal readonly Matrix4x4 projMatrix; //Field offset: 0x0
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000070")]
	internal readonly Matrix4x4 viewMatrix; //Field offset: 0x40
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000071")]
	internal readonly Matrix4x4 prevViewMatrix; //Field offset: 0x80
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000072")]
	internal readonly Rect viewport; //Field offset: 0xC0
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000073")]
	internal readonly Mesh occlusionMesh; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000074")]
	internal readonly int textureArraySlice; //Field offset: 0xD8
	[FieldOffset(Offset = "0xDC")]
	[Token(Token = "0x4000075")]
	internal readonly Vector2 eyeCenterUV; //Field offset: 0xDC
	[FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x4000076")]
	internal readonly bool isPrevViewMatrixValid; //Field offset: 0xE4

	[Address(RVA = "0x18DB848", Offset = "0x18DB848", Length = "0x78")]
	[Token(Token = "0x6000096")]
	internal XRView(Matrix4x4 projMatrix, Matrix4x4 viewMatrix, Matrix4x4 prevViewMatrix, bool isPrevViewMatrixValid, Rect viewport, Mesh occlusionMesh, int textureArraySlice) { }

	[Address(RVA = "0x18DB8C0", Offset = "0x18DB8C0", Length = "0x9C")]
	[Token(Token = "0x6000097")]
	private static Vector2 ComputeEyeCenterUV(Matrix4x4 proj) { }

}

