namespace UnityEngine;

[NativeHeader("Runtime/Misc/PlayerSettings.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Camera/LightProbeProxyVolume.h")]
[NativeHeader("Runtime/Graphics/CopyTexture.h")]
[NativeHeader("Runtime/Graphics/ColorGamut.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[Token(Token = "0x20000BE")]
public class Graphics
{
	[Token(Token = "0x400022C")]
	internal static readonly int kMaxDrawMeshInstanceCount; //Field offset: 0x0
	[Token(Token = "0x400022D")]
	internal static Dictionary<Int32, RenderInstancedDataLayout> s_RenderInstancedDataLayouts; //Field offset: 0x8

	[Address(RVA = "0x1A035A8", Offset = "0x1A035A8", Length = "0xBC")]
	[Token(Token = "0x6000393")]
	private static Graphics() { }

	[Address(RVA = "0x1A03318", Offset = "0x1A03318", Length = "0x64")]
	[Token(Token = "0x600038F")]
	public static void Blit(Texture source, RenderTexture dest) { }

	[Address(RVA = "0x1A0258C", Offset = "0x1A0258C", Length = "0xDC")]
	[FreeFunction("GraphicsScripting::Blit")]
	[Token(Token = "0x6000385")]
	private static void Blit2(Texture source, RenderTexture dest) { }

	[Address(RVA = "0x1A02668", Offset = "0x1A02668", Length = "0x44")]
	[Token(Token = "0x600039A")]
	private static void Blit2_Injected(IntPtr source, IntPtr dest) { }

	[Address(RVA = "0x1A01A94", Offset = "0x1A01A94", Length = "0x28")]
	[StaticAccessor("GetGfxDevice()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x600037E")]
	public static void ClearRandomWriteTargets() { }

	[Address(RVA = "0x1A02A80", Offset = "0x1A02A80", Length = "0x118")]
	[Token(Token = "0x600038B")]
	public static void CopyTexture(Texture src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, Texture dst, int dstElement, int dstMip, int dstX, int dstY) { }

	[Address(RVA = "0x1A029EC", Offset = "0x1A029EC", Length = "0x94")]
	[Token(Token = "0x600038A")]
	public static void CopyTexture(Texture src, int srcElement, int srcMip, Texture dst, int dstElement, int dstMip) { }

	[Address(RVA = "0x1A01C28", Offset = "0x1A01C28", Length = "0x130")]
	[FreeFunction("CopyTextureRegion")]
	[Token(Token = "0x6000380")]
	private static void CopyTexture_Region(Texture src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, Texture dst, int dstElement, int dstMip, int dstX, int dstY) { }

	[Address(RVA = "0x1A01D58", Offset = "0x1A01D58", Length = "0xC0")]
	[Token(Token = "0x6000396")]
	private static void CopyTexture_Region_Injected(IntPtr src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, IntPtr dst, int dstElement, int dstMip, int dstX, int dstY) { }

	[Address(RVA = "0x1A01ABC", Offset = "0x1A01ABC", Length = "0xF8")]
	[FreeFunction("CopyTexture")]
	[Token(Token = "0x600037F")]
	private static void CopyTexture_Slice(Texture src, int srcElement, int srcMip, Texture dst, int dstElement, int dstMip) { }

	[Address(RVA = "0x1A01BB4", Offset = "0x1A01BB4", Length = "0x74")]
	[Token(Token = "0x6000395")]
	private static void CopyTexture_Slice_Injected(IntPtr src, int srcElement, int srcMip, IntPtr dst, int dstElement, int dstMip) { }

	[Address(RVA = "0x1A0337C", Offset = "0x1A0337C", Length = "0x160")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000390")]
	public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera) { }

	[Address(RVA = "0x1A02CB0", Offset = "0x1A02CB0", Length = "0x198")]
	[Token(Token = "0x600038D")]
	public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	[Address(RVA = "0x1A02E48", Offset = "0x1A02E48", Length = "0x434")]
	[Token(Token = "0x600038E")]
	public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	[Address(RVA = "0x1A02B98", Offset = "0x1A02B98", Length = "0x118")]
	[Token(Token = "0x600038C")]
	public static void DrawMeshNow(Mesh mesh, Matrix4x4 matrix, int materialIndex) { }

	[Address(RVA = "0x1A026AC", Offset = "0x1A026AC", Length = "0xC0")]
	[NativeMethod(Name = "GraphicsScripting::ExecuteCommandBuffer", IsFreeFunction = True, ThrowsException = True)]
	[Token(Token = "0x6000386")]
	public static void ExecuteCommandBuffer(CommandBuffer buffer) { }

	[Address(RVA = "0x1A0276C", Offset = "0x1A0276C", Length = "0x3C")]
	[Token(Token = "0x600039B")]
	private static void ExecuteCommandBuffer_Injected(IntPtr buffer) { }

	[Address(RVA = "0x1A01F8C", Offset = "0x1A01F8C", Length = "0x1DC")]
	[FreeFunction("GraphicsScripting::DrawMesh")]
	[Token(Token = "0x6000383")]
	private static void Internal_DrawMesh(Mesh mesh, int submeshIndex, Matrix4x4 matrix, Material material, int layer, Camera camera, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	[Address(RVA = "0x1A02168", Offset = "0x1A02168", Length = "0xC4")]
	[Token(Token = "0x6000398")]
	private static void Internal_DrawMesh_Injected(IntPtr mesh, int submeshIndex, in Matrix4x4 matrix, IntPtr material, int layer, IntPtr camera, IntPtr properties, ShadowCastingMode castShadows, bool receiveShadows, IntPtr probeAnchor, LightProbeUsage lightProbeUsage, IntPtr lightProbeProxyVolume) { }

	[Address(RVA = "0x1A0222C", Offset = "0x1A0222C", Length = "0x29C")]
	[FreeFunction("GraphicsScripting::DrawMeshInstanced")]
	[Token(Token = "0x6000384")]
	private static void Internal_DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	[Address(RVA = "0x1A024C8", Offset = "0x1A024C8", Length = "0xC4")]
	[Token(Token = "0x6000399")]
	private static void Internal_DrawMeshInstanced_Injected(IntPtr mesh, int submeshIndex, IntPtr material, ref ManagedSpanWrapper matrices, int count, IntPtr properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, IntPtr camera, LightProbeUsage lightProbeUsage, IntPtr lightProbeProxyVolume) { }

	[Address(RVA = "0x1A01E18", Offset = "0x1A01E18", Length = "0xE4")]
	[FreeFunction("GraphicsScripting::DrawMeshNow")]
	[Token(Token = "0x6000381")]
	private static void Internal_DrawMeshNow2(Mesh mesh, int subsetIndex, Matrix4x4 matrix) { }

	[Address(RVA = "0x1A01EFC", Offset = "0x1A01EFC", Length = "0x54")]
	[Token(Token = "0x6000397")]
	private static void Internal_DrawMeshNow2_Injected(IntPtr mesh, int subsetIndex, in Matrix4x4 matrix) { }

	[Address(RVA = "0x1A01F50", Offset = "0x1A01F50", Length = "0x3C")]
	[FreeFunction("GraphicsScripting::DrawTexture")]
	[Token(Token = "0x6000382")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal static void Internal_DrawTexture(ref Internal_DrawTextureArguments args) { }

	[Address(RVA = "0x1A01930", Offset = "0x1A01930", Length = "0x28")]
	[FreeFunction("GraphicsScripting::GetMaxDrawMeshInstanceCount", IsThreadSafe = True)]
	[Token(Token = "0x600037B")]
	private static int Internal_GetMaxDrawMeshInstanceCount() { }

	[Address(RVA = "0x1A01958", Offset = "0x1A01958", Length = "0x28")]
	[FreeFunction("GraphicsScripting::SetNullRT")]
	[Token(Token = "0x600037C")]
	private static void Internal_SetNullRT() { }

	[Address(RVA = "0x1A01980", Offset = "0x1A01980", Length = "0xA8")]
	[NativeMethod(Name = "GraphicsScripting::SetRTSimple", IsFreeFunction = True, ThrowsException = True)]
	[Token(Token = "0x600037D")]
	private static void Internal_SetRTSimple(RenderBuffer color, RenderBuffer depth, int mip, CubemapFace face, int depthSlice) { }

	[Address(RVA = "0x1A01A28", Offset = "0x1A01A28", Length = "0x6C")]
	[Token(Token = "0x6000394")]
	private static void Internal_SetRTSimple_Injected(in RenderBuffer color, in RenderBuffer depth, int mip, CubemapFace face, int depthSlice) { }

	[Address(RVA = "0x1A034DC", Offset = "0x1A034DC", Length = "0x60")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000391")]
	public static void SetRenderTarget(RenderTexture rt) { }

	[Address(RVA = "0x1A0353C", Offset = "0x1A0353C", Length = "0x6C")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000392")]
	public static void SetRenderTarget(RenderTexture rt, int mipLevel) { }

	[Address(RVA = "0x1A02970", Offset = "0x1A02970", Length = "0x7C")]
	[Token(Token = "0x6000389")]
	public static void SetRenderTarget(RenderTexture rt, int mipLevel, CubemapFace face, int depthSlice) { }

	[Address(RVA = "0x1A02844", Offset = "0x1A02844", Length = "0x12C")]
	[Token(Token = "0x6000388")]
	internal static void SetRenderTargetImpl(RenderTexture rt, int mipLevel, CubemapFace face, int depthSlice) { }

	[Address(RVA = "0x1A027A8", Offset = "0x1A027A8", Length = "0x9C")]
	[Token(Token = "0x6000387")]
	internal static void SetRenderTargetImpl(RenderBuffer colorBuffer, RenderBuffer depthBuffer, int mipLevel, CubemapFace face, int depthSlice) { }

}

