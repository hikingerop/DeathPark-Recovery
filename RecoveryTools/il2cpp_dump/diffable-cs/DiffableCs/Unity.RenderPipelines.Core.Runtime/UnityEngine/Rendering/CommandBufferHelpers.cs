namespace UnityEngine.Rendering;

[Token(Token = "0x200001E")]
public struct CommandBufferHelpers
{
	[Token(Token = "0x400009C")]
	internal static RasterCommandBuffer rasterCmd; //Field offset: 0x0
	[Token(Token = "0x400009D")]
	internal static ComputeCommandBuffer computeCmd; //Field offset: 0x8
	[Token(Token = "0x400009E")]
	internal static UnsafeCommandBuffer unsafeCmd; //Field offset: 0x10

	[Address(RVA = "0x18DD394", Offset = "0x18DD394", Length = "0xEC")]
	[Token(Token = "0x60000C8")]
	private static CommandBufferHelpers() { }

	[Address(RVA = "0x18DD214", Offset = "0x18DD214", Length = "0x68")]
	[Token(Token = "0x60000C4")]
	public static ComputeCommandBuffer GetComputeCommandBuffer(CommandBuffer baseBuffer) { }

	[Address(RVA = "0x18DD2E4", Offset = "0x18DD2E4", Length = "0x14")]
	[Token(Token = "0x60000C6")]
	public static CommandBuffer GetNativeCommandBuffer(UnsafeCommandBuffer baseBuffer) { }

	[Address(RVA = "0x18DD1AC", Offset = "0x18DD1AC", Length = "0x68")]
	[Token(Token = "0x60000C3")]
	public static RasterCommandBuffer GetRasterCommandBuffer(CommandBuffer baseBuffer) { }

	[Address(RVA = "0x18DD27C", Offset = "0x18DD27C", Length = "0x68")]
	[Token(Token = "0x60000C5")]
	public static UnsafeCommandBuffer GetUnsafeCommandBuffer(CommandBuffer baseBuffer) { }

	[Address(RVA = "0x18DD2F8", Offset = "0x18DD2F8", Length = "0x9C")]
	[Token(Token = "0x60000C7")]
	public static void VFXManager_ProcessCameraCommand(Camera cam, UnsafeCommandBuffer cmd, VFXCameraXRSettings camXRSettings, CullingResults results) { }

}

