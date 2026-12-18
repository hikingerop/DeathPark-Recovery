namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Shaders/RayTracing/RayTracingShader.h")]
[NativeHeader("Runtime/Export/Graphics/RenderingCommandBuffer.bindings.h")]
[NativeType("Runtime/Graphics/CommandBuffer/RenderingCommandBuffer.h")]
[Token(Token = "0x2000300")]
[UsedByNativeCode]
public class CommandBuffer : IDisposable
{
	[Token(Token = "0x2000301")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A60344", Offset = "0x1A60344", Length = "0x14")]
		[Token(Token = "0x600113A")]
		public static IntPtr ConvertToNative(CommandBuffer commandBuffer) { }

	}

	[Token(Token = "0x40008AB")]
	public static bool ThrowOnSetRenderTarget; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008AC")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Token(Token = "0x1700028C")]
	public string name
	{
		[Address(RVA = "0x1A53CF4", Offset = "0x1A53CF4", Length = "0xF8")]
		[Token(Token = "0x6000F6B")]
		 get { } //Length: 248
		[Address(RVA = "0x1A53E30", Offset = "0x1A53E30", Length = "0x164")]
		[Token(Token = "0x6000F6C")]
		 set { } //Length: 356
	}

	[Token(Token = "0x1700028D")]
	public int sizeInBytes
	{
		[Address(RVA = "0x1A53FD8", Offset = "0x1A53FD8", Length = "0x4C")]
		[NativeMethod("GetBufferSize")]
		[Token(Token = "0x6000F6D")]
		 get { } //Length: 76
	}

	[Address(RVA = "0x1A5CD3C", Offset = "0x1A5CD3C", Length = "0x44")]
	[Token(Token = "0x600100B")]
	public CommandBuffer() { }

	[Address(RVA = "0x1A5C810", Offset = "0x1A5C810", Length = "0x104")]
	[Token(Token = "0x6000FFF")]
	public void BeginRenderPass(int width, int height, int volumeDepth, int samples, NativeArray<AttachmentDescriptor> attachments, int depthAttachmentIndex, NativeArray<SubPassDescriptor> subPasses, ReadOnlySpan<Byte> debugNameUtf8) { }

	[Address(RVA = "0x1A5C5C8", Offset = "0x1A5C5C8", Length = "0x1AC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::BeginRenderPass", HasExplicitThis = True)]
	[Token(Token = "0x6000FFE")]
	private void BeginRenderPass_Internal(int width, int height, int volumeDepth, int samples, ReadOnlySpan<AttachmentDescriptor> attachments, int depthAttachmentIndex, ReadOnlySpan<SubPassDescriptor> subPasses, ReadOnlySpan<Byte> debugNameUtf8) { }

	[Address(RVA = "0x1A5C774", Offset = "0x1A5C774", Length = "0x9C")]
	[Token(Token = "0x6001135")]
	private static void BeginRenderPass_Internal_Injected(IntPtr _unity_self, int width, int height, int volumeDepth, int samples, ref ManagedSpanWrapper attachments, int depthAttachmentIndex, ref ManagedSpanWrapper subPasses, ref ManagedSpanWrapper debugNameUtf8) { }

	[Address(RVA = "0x1A58E68", Offset = "0x1A58E68", Length = "0x4")]
	[Token(Token = "0x6000FC5")]
	public void BeginSample(CustomSampler sampler) { }

	[Address(RVA = "0x1A58B18", Offset = "0x1A58B18", Length = "0x164")]
	[FreeFunction("RenderingCommandBuffer_Bindings::BeginSample", HasExplicitThis = True)]
	[Token(Token = "0x6000FC3")]
	public void BeginSample(string name) { }

	[Address(RVA = "0x1A58E6C", Offset = "0x1A58E6C", Length = "0xA8")]
	[FreeFunction("RenderingCommandBuffer_Bindings::BeginSample_CustomSampler", HasExplicitThis = True)]
	[Token(Token = "0x6000FC7")]
	private void BeginSample_CustomSampler(CustomSampler sampler) { }

	[Address(RVA = "0x1A58FC0", Offset = "0x1A58FC0", Length = "0x44")]
	[Token(Token = "0x600111C")]
	private static void BeginSample_CustomSampler_Injected(IntPtr _unity_self, IntPtr sampler) { }

	[Address(RVA = "0x1A58C7C", Offset = "0x1A58C7C", Length = "0x44")]
	[Token(Token = "0x600111A")]
	private static void BeginSample_Injected(IntPtr _unity_self, ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x1A5F914", Offset = "0x1A5F914", Length = "0x60")]
	[Token(Token = "0x600107F")]
	public void Blit(Texture source, RenderTargetIdentifier dest) { }

	[Address(RVA = "0x1A5F974", Offset = "0x1A5F974", Length = "0x60")]
	[Token(Token = "0x6001080")]
	public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest) { }

	[Address(RVA = "0x1A5F9D4", Offset = "0x1A5F9D4", Length = "0x70")]
	[Token(Token = "0x6001081")]
	public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, Material mat, int pass) { }

	[Address(RVA = "0x1A55F68", Offset = "0x1A55F68", Length = "0xF8")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Blit_Identifier", HasExplicitThis = True)]
	[Token(Token = "0x6000F86")]
	private void Blit_Identifier(ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, Material mat, int pass, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	[Address(RVA = "0x1A56060", Offset = "0x1A56060", Length = "0x9C")]
	[Token(Token = "0x60010F3")]
	private static void Blit_Identifier_Injected(IntPtr _unity_self, ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, IntPtr mat, int pass, in Vector2 scale, in Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	[Address(RVA = "0x1A55DA8", Offset = "0x1A55DA8", Length = "0x124")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Blit_Texture", HasExplicitThis = True)]
	[Token(Token = "0x6000F85")]
	private void Blit_Texture(Texture source, ref RenderTargetIdentifier dest, Material mat, int pass, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	[Address(RVA = "0x1A55ECC", Offset = "0x1A55ECC", Length = "0x9C")]
	[Token(Token = "0x60010F2")]
	private static void Blit_Texture_Injected(IntPtr _unity_self, IntPtr source, ref RenderTargetIdentifier dest, IntPtr mat, int pass, in Vector2 scale, in Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	[Address(RVA = "0x1A5D5DC", Offset = "0x1A5D5DC", Length = "0x78")]
	[Token(Token = "0x600102E")]
	public void BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure, Vector3 relativeOrigin) { }

	[Address(RVA = "0x1A5D578", Offset = "0x1A5D578", Length = "0x64")]
	[Token(Token = "0x600102D")]
	public void BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure) { }

	[Address(RVA = "0x1A59838", Offset = "0x1A59838", Length = "0x94")]
	[Token(Token = "0x6000FD3")]
	private static void CheckThrowOnSetRenderTarget() { }

	[Address(RVA = "0x1A54060", Offset = "0x1A54060", Length = "0x4C")]
	[NativeMethod("ClearCommands")]
	[Token(Token = "0x6000F6E")]
	public void Clear() { }

	[Address(RVA = "0x1A540AC", Offset = "0x1A540AC", Length = "0x3C")]
	[Token(Token = "0x60010DB")]
	private static void Clear_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A559A8", Offset = "0x1A559A8", Length = "0x4C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::ClearRandomWriteTargets", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000F80")]
	public void ClearRandomWriteTargets() { }

	[Address(RVA = "0x1A559F4", Offset = "0x1A559F4", Length = "0x3C")]
	[Token(Token = "0x60010ED")]
	private static void ClearRandomWriteTargets_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A56660", Offset = "0x1A56660", Length = "0xC")]
	[Token(Token = "0x6000F92")]
	public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor) { }

	[Address(RVA = "0x1A56704", Offset = "0x1A56704", Length = "0x8")]
	[Token(Token = "0x6000F93")]
	public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth) { }

	[Address(RVA = "0x1A5666C", Offset = "0x1A5666C", Length = "0x98")]
	[Token(Token = "0x6000F94")]
	public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth = 1, uint stencil = 0) { }

	[Address(RVA = "0x1A567FC", Offset = "0x1A567FC", Length = "0x78")]
	[Token(Token = "0x6000F95")]
	public void ClearRenderTarget(RTClearFlags clearFlags, Color backgroundColor, float depth = 1, uint stencil = 0) { }

	[Address(RVA = "0x1A56874", Offset = "0x1A56874", Length = "0x180")]
	[Token(Token = "0x6000F96")]
	public void ClearRenderTarget(RTClearFlags clearFlags, Color[] backgroundColors, float depth = 1, uint stencil = 0) { }

	[Address(RVA = "0x1A569F4", Offset = "0x1A569F4", Length = "0x108")]
	[Token(Token = "0x6000FE4")]
	private void ClearRenderTargetMulti_Internal(RTClearFlags clearFlags, Color[] colors, float depth, uint stencil) { }

	[Address(RVA = "0x1A5B3B8", Offset = "0x1A5B3B8", Length = "0x6C")]
	[Token(Token = "0x6001129")]
	private static void ClearRenderTargetMulti_Internal_Injected(IntPtr _unity_self, RTClearFlags clearFlags, ref ManagedSpanWrapper colors, float depth, uint stencil) { }

	[Address(RVA = "0x1A56770", Offset = "0x1A56770", Length = "0x8C")]
	[Token(Token = "0x6000FE3")]
	private void ClearRenderTargetSingle_Internal(RTClearFlags clearFlags, Color color, float depth, uint stencil) { }

	[Address(RVA = "0x1A5B34C", Offset = "0x1A5B34C", Length = "0x6C")]
	[Token(Token = "0x6001128")]
	private static void ClearRenderTargetSingle_Internal_Injected(IntPtr _unity_self, RTClearFlags clearFlags, in Color color, float depth, uint stencil) { }

	[Address(RVA = "0x1A597A0", Offset = "0x1A597A0", Length = "0x54")]
	[FreeFunction("RenderingCommandBuffer_Bindings::ConfigureFoveatedRendering", HasExplicitThis = True)]
	[Token(Token = "0x6000FD2")]
	public void ConfigureFoveatedRendering(IntPtr platformData) { }

	[Address(RVA = "0x1A597F4", Offset = "0x1A597F4", Length = "0x44")]
	[Token(Token = "0x6001127")]
	private static void ConfigureFoveatedRendering_Injected(IntPtr _unity_self, IntPtr platformData) { }

	[Address(RVA = "0x1A5F864", Offset = "0x1A5F864", Length = "0x4")]
	[Token(Token = "0x6001079")]
	public void CopyCounterValue(ComputeBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x1A5F870", Offset = "0x1A5F870", Length = "0x4")]
	[Token(Token = "0x600107C")]
	public void CopyCounterValue(GraphicsBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x1A5F86C", Offset = "0x1A5F86C", Length = "0x4")]
	[Token(Token = "0x600107B")]
	public void CopyCounterValue(ComputeBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x1A5F868", Offset = "0x1A5F868", Length = "0x4")]
	[Token(Token = "0x600107A")]
	public void CopyCounterValue(GraphicsBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x1A53974", Offset = "0x1A53974", Length = "0x84")]
	[NativeMethod("AddCopyCounterValue")]
	[Token(Token = "0x6000F67")]
	private void CopyCounterValueCC(ComputeBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x1A539F8", Offset = "0x1A539F8", Length = "0x5C")]
	[Token(Token = "0x60010D4")]
	private static void CopyCounterValueCC_Injected(IntPtr _unity_self, IntPtr src, IntPtr dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x1A53B34", Offset = "0x1A53B34", Length = "0x84")]
	[NativeMethod("AddCopyCounterValue")]
	[Token(Token = "0x6000F69")]
	private void CopyCounterValueCG(ComputeBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x1A53BB8", Offset = "0x1A53BB8", Length = "0x5C")]
	[Token(Token = "0x60010D6")]
	private static void CopyCounterValueCG_Injected(IntPtr _unity_self, IntPtr src, IntPtr dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x1A53A54", Offset = "0x1A53A54", Length = "0x84")]
	[NativeMethod("AddCopyCounterValue")]
	[Token(Token = "0x6000F68")]
	private void CopyCounterValueGC(GraphicsBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x1A53AD8", Offset = "0x1A53AD8", Length = "0x5C")]
	[Token(Token = "0x60010D5")]
	private static void CopyCounterValueGC_Injected(IntPtr _unity_self, IntPtr src, IntPtr dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x1A53C14", Offset = "0x1A53C14", Length = "0x84")]
	[NativeMethod("AddCopyCounterValue")]
	[Token(Token = "0x6000F6A")]
	private void CopyCounterValueGG(GraphicsBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x1A53C98", Offset = "0x1A53C98", Length = "0x5C")]
	[Token(Token = "0x60010D7")]
	private static void CopyCounterValueGG_Injected(IntPtr _unity_self, IntPtr src, IntPtr dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x1A5F8C8", Offset = "0x1A5F8C8", Length = "0x4C")]
	[Token(Token = "0x600107E")]
	public void CopyTexture(RenderTargetIdentifier src, int srcElement, int srcMip, RenderTargetIdentifier dst, int dstElement, int dstMip) { }

	[Address(RVA = "0x1A5F874", Offset = "0x1A5F874", Length = "0x54")]
	[Token(Token = "0x600107D")]
	public void CopyTexture(RenderTargetIdentifier src, RenderTargetIdentifier dst) { }

	[Address(RVA = "0x1A55C08", Offset = "0x1A55C08", Length = "0xD8")]
	[FreeFunction("RenderingCommandBuffer_Bindings::CopyTexture_Internal", HasExplicitThis = True)]
	[Token(Token = "0x6000F84")]
	private void CopyTexture_Internal(ref RenderTargetIdentifier src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, ref RenderTargetIdentifier dst, int dstElement, int dstMip, int dstX, int dstY, int mode) { }

	[Address(RVA = "0x1A55CE0", Offset = "0x1A55CE0", Length = "0xC8")]
	[Token(Token = "0x60010F1")]
	private static void CopyTexture_Internal_Injected(IntPtr _unity_self, ref RenderTargetIdentifier src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, ref RenderTargetIdentifier dst, int dstElement, int dstMip, int dstX, int dstY, int mode) { }

	[Address(RVA = "0x1A5CD84", Offset = "0x1A5CD84", Length = "0xC")]
	[Token(Token = "0x600100D")]
	public GraphicsFence CreateAsyncGraphicsFence() { }

	[Address(RVA = "0x1A5070C", Offset = "0x1A5070C", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::CreateGPUFence_Internal", HasExplicitThis = True)]
	[Token(Token = "0x6000F41")]
	private IntPtr CreateGPUFence_Internal(GraphicsFenceType fenceType, SynchronisationStageFlags stage) { }

	[Address(RVA = "0x1A50770", Offset = "0x1A50770", Length = "0x54")]
	[Token(Token = "0x60010AE")]
	private static IntPtr CreateGPUFence_Internal_Injected(IntPtr _unity_self, GraphicsFenceType fenceType, SynchronisationStageFlags stage) { }

	[Address(RVA = "0x1A5CD90", Offset = "0x1A5CD90", Length = "0x38")]
	[Token(Token = "0x600100E")]
	public GraphicsFence CreateGraphicsFence(GraphicsFenceType fenceType, SynchronisationStageFlags stage) { }

	[Address(RVA = "0x1A57758", Offset = "0x1A57758", Length = "0xAC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::DisableComputeKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000FA7")]
	private void DisableComputeKeyword(ComputeShader computeShader, LocalKeyword keyword) { }

	[Address(RVA = "0x1A57804", Offset = "0x1A57804", Length = "0x54")]
	[Token(Token = "0x6001104")]
	private static void DisableComputeKeyword_Injected(IntPtr _unity_self, IntPtr computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x1A575B4", Offset = "0x1A575B4", Length = "0x60")]
	[FreeFunction("RenderingCommandBuffer_Bindings::DisableShaderKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000FA5")]
	private void DisableGlobalKeyword(GlobalKeyword keyword) { }

	[Address(RVA = "0x1A57614", Offset = "0x1A57614", Length = "0x44")]
	[Token(Token = "0x6001102")]
	private static void DisableGlobalKeyword_Injected(IntPtr _unity_self, in GlobalKeyword keyword) { }

	[Address(RVA = "0x1A57858", Offset = "0x1A57858", Length = "0xC")]
	[Token(Token = "0x6000FA8")]
	public void DisableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x1A57864", Offset = "0x1A57864", Length = "0x2C")]
	[Token(Token = "0x6000FA9")]
	public void DisableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x1A57890", Offset = "0x1A57890", Length = "0x2C")]
	[Token(Token = "0x6000FAA")]
	public void DisableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x1A57658", Offset = "0x1A57658", Length = "0xAC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::DisableMaterialKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000FA6")]
	private void DisableMaterialKeyword(Material material, LocalKeyword keyword) { }

	[Address(RVA = "0x1A57704", Offset = "0x1A57704", Length = "0x54")]
	[Token(Token = "0x6001103")]
	private static void DisableMaterialKeyword_Injected(IntPtr _unity_self, IntPtr material, in LocalKeyword keyword) { }

	[Address(RVA = "0x1A55B80", Offset = "0x1A55B80", Length = "0x4C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::DisableScissorRect", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000F83")]
	public void DisableScissorRect() { }

	[Address(RVA = "0x1A55BCC", Offset = "0x1A55BCC", Length = "0x3C")]
	[Token(Token = "0x60010F0")]
	private static void DisableScissorRect_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A5740C", Offset = "0x1A5740C", Length = "0x164")]
	[FreeFunction("RenderingCommandBuffer_Bindings::DisableShaderKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000FA4")]
	public void DisableShaderKeyword(string keyword) { }

	[Address(RVA = "0x1A57570", Offset = "0x1A57570", Length = "0x44")]
	[Token(Token = "0x6001101")]
	private static void DisableShaderKeyword_Injected(IntPtr _unity_self, ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A5D494", Offset = "0x1A5D494", Length = "0xE4")]
	[Token(Token = "0x600102C")]
	public void DispatchCompute(ComputeShader computeShader, int kernelIndex, GraphicsBuffer indirectBuffer, uint argsOffset) { }

	[Address(RVA = "0x1A5D3AC", Offset = "0x1A5D3AC", Length = "0x4")]
	[Token(Token = "0x600102A")]
	public void DispatchCompute(ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	[Address(RVA = "0x1A5D3B0", Offset = "0x1A5D3B0", Length = "0xE4")]
	[Token(Token = "0x600102B")]
	public void DispatchCompute(ComputeShader computeShader, int kernelIndex, ComputeBuffer indirectBuffer, uint argsOffset) { }

	[Address(RVA = "0x1A5DB0C", Offset = "0x1A5DB0C", Length = "0x4")]
	[Token(Token = "0x600104F")]
	public void DispatchRays(RayTracingShader rayTracingShader, string rayGenName, uint width, uint height, uint depth, Camera camera = null) { }

	[Address(RVA = "0x1A5CCC0", Offset = "0x1A5CCC0", Length = "0x18")]
	[Token(Token = "0x600100A")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1A5CCD8", Offset = "0x1A5CCD8", Length = "0x64")]
	[Token(Token = "0x6001009")]
	public override void Dispose() { }

	[Address(RVA = "0x1A5DD70", Offset = "0x1A5DD70", Length = "0x34")]
	[ExcludeFromDocs]
	[Token(Token = "0x6001052")]
	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex) { }

	[Address(RVA = "0x1A5DD40", Offset = "0x1A5DD40", Length = "0x30")]
	[ExcludeFromDocs]
	[Token(Token = "0x6001051")]
	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass) { }

	[Address(RVA = "0x1A5DDA4", Offset = "0x1A5DDA4", Length = "0x38")]
	[ExcludeFromDocs]
	[Token(Token = "0x6001053")]
	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material) { }

	[Address(RVA = "0x1A5DB10", Offset = "0x1A5DB10", Length = "0x230")]
	[Token(Token = "0x6001050")]
	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5EC30", Offset = "0x1A5EC30", Length = "0x398")]
	[Token(Token = "0x600106B")]
	public void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5EFC8", Offset = "0x1A5EFC8", Length = "0x1C")]
	[Token(Token = "0x600106C")]
	public void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices, int count) { }

	[Address(RVA = "0x1A5EFE4", Offset = "0x1A5EFE4", Length = "0x28")]
	[Token(Token = "0x600106D")]
	public void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices) { }

	[Address(RVA = "0x1A5F4FC", Offset = "0x1A5F4FC", Length = "0x26C")]
	[Token(Token = "0x6001072")]
	public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5F4DC", Offset = "0x1A5F4DC", Length = "0x20")]
	[Token(Token = "0x6001071")]
	public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs) { }

	[Address(RVA = "0x1A5F768", Offset = "0x1A5F768", Length = "0x1C")]
	[Token(Token = "0x6001073")]
	public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x1A5F4C0", Offset = "0x1A5F4C0", Length = "0x1C")]
	[Token(Token = "0x6001070")]
	public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x1A5F784", Offset = "0x1A5F784", Length = "0x20")]
	[Token(Token = "0x6001074")]
	public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs) { }

	[Address(RVA = "0x1A5F254", Offset = "0x1A5F254", Length = "0x26C")]
	[Token(Token = "0x600106F")]
	public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5F00C", Offset = "0x1A5F00C", Length = "0x248")]
	[Token(Token = "0x600106E")]
	public void DrawMeshInstancedProcedural(Mesh mesh, int submeshIndex, Material material, int shaderPass, int count, MaterialPropertyBlock properties = null) { }

	[Address(RVA = "0x1A5DDDC", Offset = "0x1A5DDDC", Length = "0xA8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6001054")]
	public void DrawMultipleMeshes(Matrix4x4[] matrices, Mesh[] meshes, Int32[] subsetIndices, int count, Material material, int shaderPass, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5F7A4", Offset = "0x1A5F7A4", Length = "0x4")]
	[Token(Token = "0x6001075")]
	public void DrawOcclusionMesh(RectInt normalizedCamViewport) { }

	[Address(RVA = "0x1A5E1B8", Offset = "0x1A5E1B8", Length = "0x30")]
	[ExcludeFromDocs]
	[Token(Token = "0x600105A")]
	public void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount) { }

	[Address(RVA = "0x1A5E1E8", Offset = "0x1A5E1E8", Length = "0x34")]
	[ExcludeFromDocs]
	[Token(Token = "0x600105B")]
	public void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount) { }

	[Address(RVA = "0x1A5E21C", Offset = "0x1A5E21C", Length = "0x148")]
	[Token(Token = "0x600105C")]
	public void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5E364", Offset = "0x1A5E364", Length = "0x30")]
	[Token(Token = "0x600105D")]
	public void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount) { }

	[Address(RVA = "0x1A5E084", Offset = "0x1A5E084", Length = "0x134")]
	[Token(Token = "0x6001059")]
	public void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5E394", Offset = "0x1A5E394", Length = "0x34")]
	[Token(Token = "0x600105E")]
	public void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount) { }

	[Address(RVA = "0x1A5EA08", Offset = "0x1A5EA08", Length = "0x1C4")]
	[Token(Token = "0x6001068")]
	public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5EBCC", Offset = "0x1A5EBCC", Length = "0x30")]
	[Token(Token = "0x6001069")]
	public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x1A5E5D4", Offset = "0x1A5E5D4", Length = "0x1C4")]
	[Token(Token = "0x6001062")]
	public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5EBFC", Offset = "0x1A5EBFC", Length = "0x34")]
	[Token(Token = "0x600106A")]
	public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs) { }

	[Address(RVA = "0x1A5E5A0", Offset = "0x1A5E5A0", Length = "0x34")]
	[Token(Token = "0x6001061")]
	public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs) { }

	[Address(RVA = "0x1A5E9D4", Offset = "0x1A5E9D4", Length = "0x34")]
	[Token(Token = "0x6001067")]
	public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs) { }

	[Address(RVA = "0x1A5E3C8", Offset = "0x1A5E3C8", Length = "0x1A8")]
	[Token(Token = "0x600105F")]
	public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5E570", Offset = "0x1A5E570", Length = "0x30")]
	[Token(Token = "0x6001060")]
	public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x1A5E798", Offset = "0x1A5E798", Length = "0x30")]
	[Token(Token = "0x6001063")]
	public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x1A5E7C8", Offset = "0x1A5E7C8", Length = "0x34")]
	[Token(Token = "0x6001064")]
	public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs) { }

	[Address(RVA = "0x1A5E7FC", Offset = "0x1A5E7FC", Length = "0x1A8")]
	[Token(Token = "0x6001065")]
	public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5E9A4", Offset = "0x1A5E9A4", Length = "0x30")]
	[Token(Token = "0x6001066")]
	public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x1A5DE84", Offset = "0x1A5DE84", Length = "0x1C0")]
	[Token(Token = "0x6001055")]
	public void DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass) { }

	[Address(RVA = "0x1A5E04C", Offset = "0x1A5E04C", Length = "0xC")]
	[ExcludeFromDocs]
	[Token(Token = "0x6001057")]
	public void DrawRenderer(Renderer renderer, Material material) { }

	[Address(RVA = "0x1A5E044", Offset = "0x1A5E044", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6001056")]
	public void DrawRenderer(Renderer renderer, Material material, int submeshIndex) { }

	[Address(RVA = "0x1A5E058", Offset = "0x1A5E058", Length = "0x2C")]
	[Token(Token = "0x6001058")]
	public void DrawRendererList(RendererList rendererList) { }

	[Address(RVA = "0x1A572A8", Offset = "0x1A572A8", Length = "0xAC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::EnableComputeKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000FA0")]
	private void EnableComputeKeyword(ComputeShader computeShader, LocalKeyword keyword) { }

	[Address(RVA = "0x1A57354", Offset = "0x1A57354", Length = "0x54")]
	[Token(Token = "0x6001100")]
	private static void EnableComputeKeyword_Injected(IntPtr _unity_self, IntPtr computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x1A57104", Offset = "0x1A57104", Length = "0x60")]
	[FreeFunction("RenderingCommandBuffer_Bindings::EnableShaderKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000F9E")]
	private void EnableGlobalKeyword(GlobalKeyword keyword) { }

	[Address(RVA = "0x1A57164", Offset = "0x1A57164", Length = "0x44")]
	[Token(Token = "0x60010FE")]
	private static void EnableGlobalKeyword_Injected(IntPtr _unity_self, in GlobalKeyword keyword) { }

	[Address(RVA = "0x1A573E0", Offset = "0x1A573E0", Length = "0x2C")]
	[Token(Token = "0x6000FA3")]
	public void EnableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x1A573B4", Offset = "0x1A573B4", Length = "0x2C")]
	[Token(Token = "0x6000FA2")]
	public void EnableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x1A573A8", Offset = "0x1A573A8", Length = "0xC")]
	[Token(Token = "0x6000FA1")]
	public void EnableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x1A571A8", Offset = "0x1A571A8", Length = "0xAC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::EnableMaterialKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000F9F")]
	private void EnableMaterialKeyword(Material material, LocalKeyword keyword) { }

	[Address(RVA = "0x1A57254", Offset = "0x1A57254", Length = "0x54")]
	[Token(Token = "0x60010FF")]
	private static void EnableMaterialKeyword_Injected(IntPtr _unity_self, IntPtr material, in LocalKeyword keyword) { }

	[Address(RVA = "0x1A55AD8", Offset = "0x1A55AD8", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::EnableScissorRect", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000F82")]
	public void EnableScissorRect(Rect scissor) { }

	[Address(RVA = "0x1A55B3C", Offset = "0x1A55B3C", Length = "0x44")]
	[Token(Token = "0x60010EF")]
	private static void EnableScissorRect_Injected(IntPtr _unity_self, in Rect scissor) { }

	[Address(RVA = "0x1A56F5C", Offset = "0x1A56F5C", Length = "0x164")]
	[FreeFunction("RenderingCommandBuffer_Bindings::EnableShaderKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000F9D")]
	public void EnableShaderKeyword(string keyword) { }

	[Address(RVA = "0x1A570C0", Offset = "0x1A570C0", Length = "0x44")]
	[Token(Token = "0x60010FD")]
	private static void EnableShaderKeyword_Injected(IntPtr _unity_self, ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A5CA44", Offset = "0x1A5CA44", Length = "0x20")]
	[Token(Token = "0x6001003")]
	public void EndRenderPass() { }

	[Address(RVA = "0x1A5C9BC", Offset = "0x1A5C9BC", Length = "0x4C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::EndRenderPass", HasExplicitThis = True)]
	[Token(Token = "0x6001002")]
	private void EndRenderPass_Internal() { }

	[Address(RVA = "0x1A5CA08", Offset = "0x1A5CA08", Length = "0x3C")]
	[Token(Token = "0x6001137")]
	private static void EndRenderPass_Internal_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A58F14", Offset = "0x1A58F14", Length = "0x4")]
	[Token(Token = "0x6000FC6")]
	public void EndSample(CustomSampler sampler) { }

	[Address(RVA = "0x1A58CC0", Offset = "0x1A58CC0", Length = "0x164")]
	[FreeFunction("RenderingCommandBuffer_Bindings::EndSample", HasExplicitThis = True)]
	[Token(Token = "0x6000FC4")]
	public void EndSample(string name) { }

	[Address(RVA = "0x1A58F18", Offset = "0x1A58F18", Length = "0xA8")]
	[FreeFunction("RenderingCommandBuffer_Bindings::EndSample_CustomSampler", HasExplicitThis = True)]
	[Token(Token = "0x6000FC8")]
	private void EndSample_CustomSampler(CustomSampler sampler) { }

	[Address(RVA = "0x1A59004", Offset = "0x1A59004", Length = "0x44")]
	[Token(Token = "0x600111D")]
	private static void EndSample_CustomSampler_Injected(IntPtr _unity_self, IntPtr sampler) { }

	[Address(RVA = "0x1A58E24", Offset = "0x1A58E24", Length = "0x44")]
	[Token(Token = "0x600111B")]
	private static void EndSample_Injected(IntPtr _unity_self, ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x1A5CC34", Offset = "0x1A5CC34", Length = "0x8C")]
	[Token(Token = "0x6001008")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A53CF4", Offset = "0x1A53CF4", Length = "0xF8")]
	[Token(Token = "0x6000F6B")]
	public string get_name() { }

	[Address(RVA = "0x1A53DEC", Offset = "0x1A53DEC", Length = "0x44")]
	[Token(Token = "0x60010D8")]
	private static void get_name_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A53FD8", Offset = "0x1A53FD8", Length = "0x4C")]
	[NativeMethod("GetBufferSize")]
	[Token(Token = "0x6000F6D")]
	public int get_sizeInBytes() { }

	[Address(RVA = "0x1A54024", Offset = "0x1A54024", Length = "0x3C")]
	[Token(Token = "0x60010DA")]
	private static int get_sizeInBytes_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A5629C", Offset = "0x1A5629C", Length = "0x110")]
	[Token(Token = "0x6000F88")]
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode, bool useDynamicScale) { }

	[Address(RVA = "0x1A563AC", Offset = "0x1A563AC", Length = "0x34")]
	[Token(Token = "0x6000F89")]
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode) { }

	[Address(RVA = "0x1A560FC", Offset = "0x1A560FC", Length = "0xD8")]
	[FreeFunction("RenderingCommandBuffer_Bindings::GetTemporaryRT", HasExplicitThis = True)]
	[Token(Token = "0x6000F87")]
	private void GetTemporaryRT(int nameID, int width, int height, FilterMode filter, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode, bool useDynamicScale, ShadowSamplingMode shadowSamplingMode) { }

	[Address(RVA = "0x1A56468", Offset = "0x1A56468", Length = "0x30")]
	[Token(Token = "0x6000F8D")]
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format) { }

	[Address(RVA = "0x1A5643C", Offset = "0x1A5643C", Length = "0x2C")]
	[Token(Token = "0x6000F8C")]
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite) { }

	[Address(RVA = "0x1A56498", Offset = "0x1A56498", Length = "0x34")]
	[Token(Token = "0x6000F8E")]
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter) { }

	[Address(RVA = "0x1A56594", Offset = "0x1A56594", Length = "0x34")]
	[Token(Token = "0x6000F90")]
	public void GetTemporaryRT(int nameID, RenderTextureDescriptor desc, FilterMode filter) { }

	[Address(RVA = "0x1A563E0", Offset = "0x1A563E0", Length = "0x30")]
	[Token(Token = "0x6000F8A")]
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, bool enableRandomWrite) { }

	[Address(RVA = "0x1A56410", Offset = "0x1A56410", Length = "0x2C")]
	[Token(Token = "0x6000F8B")]
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing) { }

	[Address(RVA = "0x1A561D4", Offset = "0x1A561D4", Length = "0xC8")]
	[Token(Token = "0x60010F4")]
	private static void GetTemporaryRT_Injected(IntPtr _unity_self, int nameID, int width, int height, FilterMode filter, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode, bool useDynamicScale, ShadowSamplingMode shadowSamplingMode) { }

	[Address(RVA = "0x1A564CC", Offset = "0x1A564CC", Length = "0x6C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::GetTemporaryRTWithDescriptor", HasExplicitThis = True)]
	[Token(Token = "0x6000F8F")]
	private void GetTemporaryRTWithDescriptor(int nameID, RenderTextureDescriptor desc, FilterMode filter) { }

	[Address(RVA = "0x1A56538", Offset = "0x1A56538", Length = "0x5C")]
	[Token(Token = "0x60010F5")]
	private static void GetTemporaryRTWithDescriptor_Injected(IntPtr _unity_self, int nameID, in RenderTextureDescriptor desc, FilterMode filter) { }

	[Address(RVA = "0x1A59540", Offset = "0x1A59540", Length = "0x54")]
	[FreeFunction("RenderingCommandBuffer_Bindings::IncrementUpdateCount", HasExplicitThis = True)]
	[Token(Token = "0x6000FCE")]
	public void IncrementUpdateCount(RenderTargetIdentifier dest) { }

	[Address(RVA = "0x1A59594", Offset = "0x1A59594", Length = "0x44")]
	[Token(Token = "0x6001123")]
	private static void IncrementUpdateCount_Injected(IntPtr _unity_self, in RenderTargetIdentifier dest) { }

	[Address(RVA = "0x1A506E4", Offset = "0x1A506E4", Length = "0x28")]
	[FreeFunction("RenderingCommandBuffer_Bindings::InitBuffer")]
	[Token(Token = "0x6000F40")]
	private static IntPtr InitBuffer() { }

	[Address(RVA = "0x1A532D4", Offset = "0x1A532D4", Length = "0xBC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_BuildRayTracingAccelerationStructure", HasExplicitThis = True)]
	[Token(Token = "0x6000F63")]
	private void Internal_BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure, BuildSettings buildSettings) { }

	[Address(RVA = "0x1A53390", Offset = "0x1A53390", Length = "0x54")]
	[Token(Token = "0x60010D0")]
	private static void Internal_BuildRayTracingAccelerationStructure_Injected(IntPtr _unity_self, IntPtr accelerationStructure, in BuildSettings buildSettings) { }

	[Address(RVA = "0x1A51C48", Offset = "0x1A51C48", Length = "0xE4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DispatchCompute", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000F52")]
	private void Internal_DispatchCompute(ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	[Address(RVA = "0x1A51D2C", Offset = "0x1A51D2C", Length = "0x74")]
	[Token(Token = "0x60010BF")]
	private static void Internal_DispatchCompute_Injected(IntPtr _unity_self, IntPtr computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	[Address(RVA = "0x1A51DA0", Offset = "0x1A51DA0", Length = "0xE4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DispatchComputeIndirect", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000F53")]
	private void Internal_DispatchComputeIndirect(ComputeShader computeShader, int kernelIndex, ComputeBuffer indirectBuffer, uint argsOffset) { }

	[Address(RVA = "0x1A51E84", Offset = "0x1A51E84", Length = "0x6C")]
	[Token(Token = "0x60010C0")]
	private static void Internal_DispatchComputeIndirect_Injected(IntPtr _unity_self, IntPtr computeShader, int kernelIndex, IntPtr indirectBuffer, uint argsOffset) { }

	[Address(RVA = "0x1A51EF0", Offset = "0x1A51EF0", Length = "0xE4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DispatchComputeIndirect", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000F54")]
	private void Internal_DispatchComputeIndirectGraphicsBuffer(ComputeShader computeShader, int kernelIndex, GraphicsBuffer indirectBuffer, uint argsOffset) { }

	[Address(RVA = "0x1A51FD4", Offset = "0x1A51FD4", Length = "0x6C")]
	[Token(Token = "0x60010C1")]
	private static void Internal_DispatchComputeIndirectGraphicsBuffer_Injected(IntPtr _unity_self, IntPtr computeShader, int kernelIndex, IntPtr indirectBuffer, uint argsOffset) { }

	[Address(RVA = "0x1A536CC", Offset = "0x1A536CC", Length = "0x224")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DispatchRays", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000F66")]
	private void Internal_DispatchRays(RayTracingShader rayTracingShader, string rayGenShaderName, uint width, uint height, uint depth, Camera camera = null) { }

	[Address(RVA = "0x1A538F0", Offset = "0x1A538F0", Length = "0x84")]
	[Token(Token = "0x60010D3")]
	private static void Internal_DispatchRays_Injected(IntPtr _unity_self, IntPtr rayTracingShader, ref ManagedSpanWrapper rayGenShaderName, uint width, uint height, uint depth, IntPtr camera) { }

	[Address(RVA = "0x1A540E8", Offset = "0x1A540E8", Length = "0x128")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DrawMesh", HasExplicitThis = True)]
	[Token(Token = "0x6000F6F")]
	private void Internal_DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A54210", Offset = "0x1A54210", Length = "0x84")]
	[Token(Token = "0x60010DC")]
	private static void Internal_DrawMesh_Injected(IntPtr _unity_self, IntPtr mesh, in Matrix4x4 matrix, IntPtr material, int submeshIndex, int shaderPass, IntPtr properties) { }

	[Address(RVA = "0x1A55078", Offset = "0x1A55078", Length = "0x188")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DrawMeshInstanced", HasExplicitThis = True)]
	[Token(Token = "0x6000F79")]
	private void Internal_DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A55200", Offset = "0x1A55200", Length = "0x8C")]
	[Token(Token = "0x60010E6")]
	private static void Internal_DrawMeshInstanced_Injected(IntPtr _unity_self, IntPtr mesh, int submeshIndex, IntPtr material, int shaderPass, ref ManagedSpanWrapper matrices, int count, IntPtr properties) { }

	[Address(RVA = "0x1A55420", Offset = "0x1A55420", Length = "0x120")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DrawMeshInstancedIndirect", HasExplicitThis = True)]
	[Token(Token = "0x6000F7B")]
	private void Internal_DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A55540", Offset = "0x1A55540", Length = "0x8C")]
	[Token(Token = "0x60010E8")]
	private static void Internal_DrawMeshInstancedIndirect_Injected(IntPtr _unity_self, IntPtr mesh, int submeshIndex, IntPtr material, int shaderPass, IntPtr bufferWithArgs, int argsOffset, IntPtr properties) { }

	[Address(RVA = "0x1A555CC", Offset = "0x1A555CC", Length = "0x120")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DrawMeshInstancedIndirect", HasExplicitThis = True)]
	[Token(Token = "0x6000F7C")]
	private void Internal_DrawMeshInstancedIndirectGraphicsBuffer(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A556EC", Offset = "0x1A556EC", Length = "0x8C")]
	[Token(Token = "0x60010E9")]
	private static void Internal_DrawMeshInstancedIndirectGraphicsBuffer_Injected(IntPtr _unity_self, IntPtr mesh, int submeshIndex, IntPtr material, int shaderPass, IntPtr bufferWithArgs, int argsOffset, IntPtr properties) { }

	[Address(RVA = "0x1A5528C", Offset = "0x1A5528C", Length = "0x110")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DrawMeshInstancedProcedural", HasExplicitThis = True)]
	[Token(Token = "0x6000F7A")]
	private void Internal_DrawMeshInstancedProcedural(Mesh mesh, int submeshIndex, Material material, int shaderPass, int count, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5539C", Offset = "0x1A5539C", Length = "0x84")]
	[Token(Token = "0x60010E7")]
	private static void Internal_DrawMeshInstancedProcedural_Injected(IntPtr _unity_self, IntPtr mesh, int submeshIndex, IntPtr material, int shaderPass, int count, IntPtr properties) { }

	[Address(RVA = "0x1A54294", Offset = "0x1A54294", Length = "0x1CC")]
	[NativeMethod("AddDrawMultipleMeshes")]
	[Token(Token = "0x6000F70")]
	private void Internal_DrawMultipleMeshes(Matrix4x4[] matrices, Mesh[] meshes, Int32[] subsetIndices, int count, Material material, int shaderPass, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A54460", Offset = "0x1A54460", Length = "0x8C")]
	[Token(Token = "0x60010DD")]
	private static void Internal_DrawMultipleMeshes_Injected(IntPtr _unity_self, ref ManagedSpanWrapper matrices, Mesh[] meshes, ref ManagedSpanWrapper subsetIndices, int count, IntPtr material, int shaderPass, IntPtr properties) { }

	[Address(RVA = "0x1A55778", Offset = "0x1A55778", Length = "0x60")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DrawOcclusionMesh", HasExplicitThis = True)]
	[Token(Token = "0x6000F7D")]
	private void Internal_DrawOcclusionMesh(RectInt normalizedCamViewport) { }

	[Address(RVA = "0x1A557D8", Offset = "0x1A557D8", Length = "0x44")]
	[Token(Token = "0x60010EA")]
	private static void Internal_DrawOcclusionMesh_Injected(IntPtr _unity_self, in RectInt normalizedCamViewport) { }

	[Address(RVA = "0x1A546F8", Offset = "0x1A546F8", Length = "0xEC")]
	[NativeMethod("AddDrawProcedural")]
	[Token(Token = "0x6000F73")]
	private void Internal_DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A547E4", Offset = "0x1A547E4", Length = "0x8C")]
	[Token(Token = "0x60010E0")]
	private static void Internal_DrawProcedural_Injected(IntPtr _unity_self, in Matrix4x4 matrix, IntPtr material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, IntPtr properties) { }

	[Address(RVA = "0x1A54870", Offset = "0x1A54870", Length = "0x10C")]
	[NativeMethod("AddDrawProceduralIndexed")]
	[Token(Token = "0x6000F74")]
	private void Internal_DrawProceduralIndexed(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A5497C", Offset = "0x1A5497C", Length = "0x9C")]
	[Token(Token = "0x60010E1")]
	private static void Internal_DrawProceduralIndexed_Injected(IntPtr _unity_self, IntPtr indexBuffer, in Matrix4x4 matrix, IntPtr material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount, IntPtr properties) { }

	[Address(RVA = "0x1A54B98", Offset = "0x1A54B98", Length = "0x114")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DrawProceduralIndexedIndirect", HasExplicitThis = True)]
	[Token(Token = "0x6000F76")]
	private void Internal_DrawProceduralIndexedIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A54CAC", Offset = "0x1A54CAC", Length = "0x9C")]
	[Token(Token = "0x60010E3")]
	private static void Internal_DrawProceduralIndexedIndirect_Injected(IntPtr _unity_self, IntPtr indexBuffer, in Matrix4x4 matrix, IntPtr material, int shaderPass, MeshTopology topology, IntPtr bufferWithArgs, int argsOffset, IntPtr properties) { }

	[Address(RVA = "0x1A54EC8", Offset = "0x1A54EC8", Length = "0x114")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DrawProceduralIndexedIndirect", HasExplicitThis = True)]
	[Token(Token = "0x6000F78")]
	private void Internal_DrawProceduralIndexedIndirectGraphicsBuffer(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A54FDC", Offset = "0x1A54FDC", Length = "0x9C")]
	[Token(Token = "0x60010E5")]
	private static void Internal_DrawProceduralIndexedIndirectGraphicsBuffer_Injected(IntPtr _unity_self, IntPtr indexBuffer, in Matrix4x4 matrix, IntPtr material, int shaderPass, MeshTopology topology, IntPtr bufferWithArgs, int argsOffset, IntPtr properties) { }

	[Address(RVA = "0x1A54A18", Offset = "0x1A54A18", Length = "0xF4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DrawProceduralIndirect", HasExplicitThis = True)]
	[Token(Token = "0x6000F75")]
	private void Internal_DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A54B0C", Offset = "0x1A54B0C", Length = "0x8C")]
	[Token(Token = "0x60010E2")]
	private static void Internal_DrawProceduralIndirect_Injected(IntPtr _unity_self, in Matrix4x4 matrix, IntPtr material, int shaderPass, MeshTopology topology, IntPtr bufferWithArgs, int argsOffset, IntPtr properties) { }

	[Address(RVA = "0x1A54D48", Offset = "0x1A54D48", Length = "0xF4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DrawProceduralIndirect", HasExplicitThis = True)]
	[Token(Token = "0x6000F77")]
	private void Internal_DrawProceduralIndirectGraphicsBuffer(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x1A54E3C", Offset = "0x1A54E3C", Length = "0x8C")]
	[Token(Token = "0x60010E4")]
	private static void Internal_DrawProceduralIndirectGraphicsBuffer_Injected(IntPtr _unity_self, in Matrix4x4 matrix, IntPtr material, int shaderPass, MeshTopology topology, IntPtr bufferWithArgs, int argsOffset, IntPtr properties) { }

	[Address(RVA = "0x1A544EC", Offset = "0x1A544EC", Length = "0x108")]
	[NativeMethod("AddDrawRenderer")]
	[Token(Token = "0x6000F71")]
	private void Internal_DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass) { }

	[Address(RVA = "0x1A545F4", Offset = "0x1A545F4", Length = "0x6C")]
	[Token(Token = "0x60010DE")]
	private static void Internal_DrawRenderer_Injected(IntPtr _unity_self, IntPtr renderer, IntPtr material, int submeshIndex, int shaderPass) { }

	[Address(RVA = "0x1A54660", Offset = "0x1A54660", Length = "0x54")]
	[NativeMethod("AddDrawRendererList")]
	[Token(Token = "0x6000F72")]
	private void Internal_DrawRendererList(RendererList rendererList) { }

	[Address(RVA = "0x1A546B4", Offset = "0x1A546B4", Length = "0x44")]
	[Token(Token = "0x60010DF")]
	private static void Internal_DrawRendererList_Injected(IntPtr _unity_self, in RendererList rendererList) { }

	[Address(RVA = "0x1A4F7B0", Offset = "0x1A4F7B0", Length = "0xE4")]
	[NativeMethod("AddRequestAsyncReadback")]
	[Token(Token = "0x6000F35")]
	private void Internal_RequestAsyncReadback_1(ComputeBuffer src, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	[Address(RVA = "0x1A4F894", Offset = "0x1A4F894", Length = "0x5C")]
	[Token(Token = "0x60010A3")]
	private static void Internal_RequestAsyncReadback_1_Injected(IntPtr _unity_self, IntPtr src, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	[Address(RVA = "0x1A4F8F0", Offset = "0x1A4F8F0", Length = "0xFC")]
	[NativeMethod("AddRequestAsyncReadback")]
	[Token(Token = "0x6000F36")]
	private void Internal_RequestAsyncReadback_2(ComputeBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	[Address(RVA = "0x1A4F9EC", Offset = "0x1A4F9EC", Length = "0x74")]
	[Token(Token = "0x60010A4")]
	private static void Internal_RequestAsyncReadback_2_Injected(IntPtr _unity_self, IntPtr src, int size, int offset, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	[Address(RVA = "0x1A4FA60", Offset = "0x1A4FA60", Length = "0xF0")]
	[NativeMethod("AddRequestAsyncReadback")]
	[Token(Token = "0x6000F37")]
	private void Internal_RequestAsyncReadback_3(Texture src, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	[Address(RVA = "0x1A4FB50", Offset = "0x1A4FB50", Length = "0x5C")]
	[Token(Token = "0x60010A5")]
	private static void Internal_RequestAsyncReadback_3_Injected(IntPtr _unity_self, IntPtr src, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	[Address(RVA = "0x1A4FBAC", Offset = "0x1A4FBAC", Length = "0x100")]
	[NativeMethod("AddRequestAsyncReadback")]
	[Token(Token = "0x6000F38")]
	private void Internal_RequestAsyncReadback_4(Texture src, int mipIndex, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	[Address(RVA = "0x1A4FCAC", Offset = "0x1A4FCAC", Length = "0x6C")]
	[Token(Token = "0x60010A6")]
	private static void Internal_RequestAsyncReadback_4_Injected(IntPtr _unity_self, IntPtr src, int mipIndex, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	[Address(RVA = "0x1A4FD18", Offset = "0x1A4FD18", Length = "0x108")]
	[NativeMethod("AddRequestAsyncReadback")]
	[Token(Token = "0x6000F39")]
	private void Internal_RequestAsyncReadback_5(Texture src, int mipIndex, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	[Address(RVA = "0x1A4FE20", Offset = "0x1A4FE20", Length = "0x74")]
	[Token(Token = "0x60010A7")]
	private static void Internal_RequestAsyncReadback_5_Injected(IntPtr _unity_self, IntPtr src, int mipIndex, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	[Address(RVA = "0x1A4FE94", Offset = "0x1A4FE94", Length = "0x184")]
	[NativeMethod("AddRequestAsyncReadback")]
	[Token(Token = "0x6000F3A")]
	private void Internal_RequestAsyncReadback_6(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	[Address(RVA = "0x1A50018", Offset = "0x1A50018", Length = "0xA8")]
	[Token(Token = "0x60010A8")]
	private static void Internal_RequestAsyncReadback_6_Injected(IntPtr _unity_self, IntPtr src, int mipIndex, int x, int width, int y, int height, int z, int depth, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	[Address(RVA = "0x1A500C0", Offset = "0x1A500C0", Length = "0x18C")]
	[NativeMethod("AddRequestAsyncReadback")]
	[Token(Token = "0x6000F3B")]
	private void Internal_RequestAsyncReadback_7(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	[Address(RVA = "0x1A5024C", Offset = "0x1A5024C", Length = "0xB8")]
	[Token(Token = "0x60010A9")]
	private static void Internal_RequestAsyncReadback_7_Injected(IntPtr _unity_self, IntPtr src, int mipIndex, int x, int width, int y, int height, int z, int depth, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	[Address(RVA = "0x1A50304", Offset = "0x1A50304", Length = "0xE4")]
	[NativeMethod("AddRequestAsyncReadback")]
	[Token(Token = "0x6000F3C")]
	private void Internal_RequestAsyncReadback_8(GraphicsBuffer src, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	[Address(RVA = "0x1A503E8", Offset = "0x1A503E8", Length = "0x5C")]
	[Token(Token = "0x60010AA")]
	private static void Internal_RequestAsyncReadback_8_Injected(IntPtr _unity_self, IntPtr src, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	[Address(RVA = "0x1A50444", Offset = "0x1A50444", Length = "0xFC")]
	[NativeMethod("AddRequestAsyncReadback")]
	[Token(Token = "0x6000F3D")]
	private void Internal_RequestAsyncReadback_9(GraphicsBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData = null) { }

	[Address(RVA = "0x1A50540", Offset = "0x1A50540", Length = "0x74")]
	[Token(Token = "0x60010AB")]
	private static void Internal_RequestAsyncReadback_9_Injected(IntPtr _unity_self, IntPtr src, int size, int offset, Action<AsyncGPUReadbackRequest> callback, AsyncRequestNativeArrayData* nativeArrayData) { }

	[Address(RVA = "0x1A5159C", Offset = "0x1A5159C", Length = "0xE4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetComputeBufferParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F4D")]
	private void Internal_SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, ComputeBuffer buffer) { }

	[Address(RVA = "0x1A51680", Offset = "0x1A51680", Length = "0x6C")]
	[Token(Token = "0x60010BA")]
	private static void Internal_SetComputeBufferParam_Injected(IntPtr _unity_self, IntPtr computeShader, int kernelIndex, int nameID, IntPtr buffer) { }

	[Address(RVA = "0x1A51988", Offset = "0x1A51988", Length = "0xEC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetComputeConstantBufferParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F50")]
	private void Internal_SetComputeConstantComputeBufferParam(ComputeShader computeShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A51A74", Offset = "0x1A51A74", Length = "0x74")]
	[Token(Token = "0x60010BD")]
	private static void Internal_SetComputeConstantComputeBufferParam_Injected(IntPtr _unity_self, IntPtr computeShader, int nameID, IntPtr buffer, int offset, int size) { }

	[Address(RVA = "0x1A51AE8", Offset = "0x1A51AE8", Length = "0xEC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetComputeConstantBufferParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F51")]
	private void Internal_SetComputeConstantGraphicsBufferParam(ComputeShader computeShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A51BD4", Offset = "0x1A51BD4", Length = "0x74")]
	[Token(Token = "0x60010BE")]
	private static void Internal_SetComputeConstantGraphicsBufferParam_Injected(IntPtr _unity_self, IntPtr computeShader, int nameID, IntPtr buffer, int offset, int size) { }

	[Address(RVA = "0x1A510F4", Offset = "0x1A510F4", Length = "0x13C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetComputeFloats", HasExplicitThis = True)]
	[Token(Token = "0x6000F4A")]
	private void Internal_SetComputeFloats(ComputeShader computeShader, int nameID, Single[] values) { }

	[Address(RVA = "0x1A51230", Offset = "0x1A51230", Length = "0x5C")]
	[Token(Token = "0x60010B7")]
	private static void Internal_SetComputeFloats_Injected(IntPtr _unity_self, IntPtr computeShader, int nameID, ref ManagedSpanWrapper values) { }

	[Address(RVA = "0x1A516EC", Offset = "0x1A516EC", Length = "0xE0")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetComputeBufferParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F4E")]
	private void Internal_SetComputeGraphicsBufferHandleParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x1A517CC", Offset = "0x1A517CC", Length = "0x6C")]
	[Token(Token = "0x60010BB")]
	private static void Internal_SetComputeGraphicsBufferHandleParam_Injected(IntPtr _unity_self, IntPtr computeShader, int kernelIndex, int nameID, in GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x1A51838", Offset = "0x1A51838", Length = "0xE4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetComputeBufferParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F4F")]
	private void Internal_SetComputeGraphicsBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	[Address(RVA = "0x1A5191C", Offset = "0x1A5191C", Length = "0x6C")]
	[Token(Token = "0x60010BC")]
	private static void Internal_SetComputeGraphicsBufferParam_Injected(IntPtr _unity_self, IntPtr computeShader, int kernelIndex, int nameID, IntPtr buffer) { }

	[Address(RVA = "0x1A5128C", Offset = "0x1A5128C", Length = "0x13C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetComputeInts", HasExplicitThis = True)]
	[Token(Token = "0x6000F4B")]
	private void Internal_SetComputeInts(ComputeShader computeShader, int nameID, Int32[] values) { }

	[Address(RVA = "0x1A513C8", Offset = "0x1A513C8", Length = "0x5C")]
	[Token(Token = "0x60010B8")]
	private static void Internal_SetComputeInts_Injected(IntPtr _unity_self, IntPtr computeShader, int nameID, ref ManagedSpanWrapper values) { }

	[Address(RVA = "0x1A53548", Offset = "0x1A53548", Length = "0x118")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetComputeRayTracingAccelerationStructure", HasExplicitThis = True)]
	[Token(Token = "0x6000F65")]
	private void Internal_SetComputeRayTracingAccelerationStructure(ComputeShader computeShader, int kernelIndex, int nameID, RayTracingAccelerationStructure accelerationStructure) { }

	[Address(RVA = "0x1A53660", Offset = "0x1A53660", Length = "0x6C")]
	[Token(Token = "0x60010D2")]
	private static void Internal_SetComputeRayTracingAccelerationStructure_Injected(IntPtr _unity_self, IntPtr computeShader, int kernelIndex, int nameID, IntPtr accelerationStructure) { }

	[Address(RVA = "0x1A51424", Offset = "0x1A51424", Length = "0xF4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetComputeTextureParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F4C")]
	private void Internal_SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, ref RenderTargetIdentifier rt, int mipLevel, RenderTextureSubElement element) { }

	[Address(RVA = "0x1A51518", Offset = "0x1A51518", Length = "0x84")]
	[Token(Token = "0x60010B9")]
	private static void Internal_SetComputeTextureParam_Injected(IntPtr _unity_self, IntPtr computeShader, int kernelIndex, int nameID, ref RenderTargetIdentifier rt, int mipLevel, RenderTextureSubElement element) { }

	[Address(RVA = "0x1A533E4", Offset = "0x1A533E4", Length = "0x108")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingAccelerationStructure", HasExplicitThis = True)]
	[Token(Token = "0x6000F64")]
	private void Internal_SetRayTracingAccelerationStructure(RayTracingShader rayTracingShader, int nameID, RayTracingAccelerationStructure accelerationStructure) { }

	[Address(RVA = "0x1A534EC", Offset = "0x1A534EC", Length = "0x5C")]
	[Token(Token = "0x60010D1")]
	private static void Internal_SetRayTracingAccelerationStructure_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, IntPtr accelerationStructure) { }

	[Address(RVA = "0x1A52040", Offset = "0x1A52040", Length = "0xD4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingBufferParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F55")]
	private void Internal_SetRayTracingComputeBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer) { }

	[Address(RVA = "0x1A52114", Offset = "0x1A52114", Length = "0x5C")]
	[Token(Token = "0x60010C2")]
	private static void Internal_SetRayTracingComputeBufferParam_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, IntPtr buffer) { }

	[Address(RVA = "0x1A523CC", Offset = "0x1A523CC", Length = "0xEC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingConstantBufferParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F58")]
	private void Internal_SetRayTracingConstantComputeBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A524B8", Offset = "0x1A524B8", Length = "0x74")]
	[Token(Token = "0x60010C5")]
	private static void Internal_SetRayTracingConstantComputeBufferParam_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, IntPtr buffer, int offset, int size) { }

	[Address(RVA = "0x1A5252C", Offset = "0x1A5252C", Length = "0xEC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingConstantBufferParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F59")]
	private void Internal_SetRayTracingConstantGraphicsBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A52618", Offset = "0x1A52618", Length = "0x74")]
	[Token(Token = "0x60010C6")]
	private static void Internal_SetRayTracingConstantGraphicsBufferParam_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, IntPtr buffer, int offset, int size) { }

	[Address(RVA = "0x1A527B4", Offset = "0x1A527B4", Length = "0xD4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingFloatParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F5B")]
	private void Internal_SetRayTracingFloatParam(RayTracingShader rayTracingShader, int nameID, float val) { }

	[Address(RVA = "0x1A52888", Offset = "0x1A52888", Length = "0x64")]
	[Token(Token = "0x60010C8")]
	private static void Internal_SetRayTracingFloatParam_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, float val) { }

	[Address(RVA = "0x1A52FA4", Offset = "0x1A52FA4", Length = "0x13C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingFloats", HasExplicitThis = True)]
	[Token(Token = "0x6000F61")]
	private void Internal_SetRayTracingFloats(RayTracingShader rayTracingShader, int nameID, Single[] values) { }

	[Address(RVA = "0x1A530E0", Offset = "0x1A530E0", Length = "0x5C")]
	[Token(Token = "0x60010CE")]
	private static void Internal_SetRayTracingFloats_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, ref ManagedSpanWrapper values) { }

	[Address(RVA = "0x1A522A0", Offset = "0x1A522A0", Length = "0xD0")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingBufferParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F57")]
	private void Internal_SetRayTracingGraphicsBufferHandleParam(RayTracingShader rayTracingShader, int nameID, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x1A52370", Offset = "0x1A52370", Length = "0x5C")]
	[Token(Token = "0x60010C4")]
	private static void Internal_SetRayTracingGraphicsBufferHandleParam_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, in GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x1A52170", Offset = "0x1A52170", Length = "0xD4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingBufferParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F56")]
	private void Internal_SetRayTracingGraphicsBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer) { }

	[Address(RVA = "0x1A52244", Offset = "0x1A52244", Length = "0x5C")]
	[Token(Token = "0x60010C3")]
	private static void Internal_SetRayTracingGraphicsBufferParam_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, IntPtr buffer) { }

	[Address(RVA = "0x1A528EC", Offset = "0x1A528EC", Length = "0xCC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingIntParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F5C")]
	private void Internal_SetRayTracingIntParam(RayTracingShader rayTracingShader, int nameID, int val) { }

	[Address(RVA = "0x1A529B8", Offset = "0x1A529B8", Length = "0x5C")]
	[Token(Token = "0x60010C9")]
	private static void Internal_SetRayTracingIntParam_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, int val) { }

	[Address(RVA = "0x1A5313C", Offset = "0x1A5313C", Length = "0x13C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingInts", HasExplicitThis = True)]
	[Token(Token = "0x6000F62")]
	private void Internal_SetRayTracingInts(RayTracingShader rayTracingShader, int nameID, Int32[] values) { }

	[Address(RVA = "0x1A53278", Offset = "0x1A53278", Length = "0x5C")]
	[Token(Token = "0x60010CF")]
	private static void Internal_SetRayTracingInts_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, ref ManagedSpanWrapper values) { }

	[Address(RVA = "0x1A52E0C", Offset = "0x1A52E0C", Length = "0x13C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingMatrixArrayParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F60")]
	private void Internal_SetRayTracingMatrixArrayParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4[] values) { }

	[Address(RVA = "0x1A52F48", Offset = "0x1A52F48", Length = "0x5C")]
	[Token(Token = "0x60010CD")]
	private static void Internal_SetRayTracingMatrixArrayParam_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, ref ManagedSpanWrapper values) { }

	[Address(RVA = "0x1A52CE4", Offset = "0x1A52CE4", Length = "0xCC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingMatrixParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F5F")]
	private void Internal_SetRayTracingMatrixParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4 val) { }

	[Address(RVA = "0x1A52DB0", Offset = "0x1A52DB0", Length = "0x5C")]
	[Token(Token = "0x60010CC")]
	private static void Internal_SetRayTracingMatrixParam_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, in Matrix4x4 val) { }

	[Address(RVA = "0x1A5268C", Offset = "0x1A5268C", Length = "0xCC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingTextureParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F5A")]
	private void Internal_SetRayTracingTextureParam(RayTracingShader rayTracingShader, int nameID, ref RenderTargetIdentifier rt) { }

	[Address(RVA = "0x1A52758", Offset = "0x1A52758", Length = "0x5C")]
	[Token(Token = "0x60010C7")]
	private static void Internal_SetRayTracingTextureParam_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, ref RenderTargetIdentifier rt) { }

	[Address(RVA = "0x1A52B4C", Offset = "0x1A52B4C", Length = "0x13C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingVectorArrayParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F5E")]
	private void Internal_SetRayTracingVectorArrayParam(RayTracingShader rayTracingShader, int nameID, Vector4[] values) { }

	[Address(RVA = "0x1A52C88", Offset = "0x1A52C88", Length = "0x5C")]
	[Token(Token = "0x60010CB")]
	private static void Internal_SetRayTracingVectorArrayParam_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, ref ManagedSpanWrapper values) { }

	[Address(RVA = "0x1A52A14", Offset = "0x1A52A14", Length = "0xDC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetRayTracingVectorParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F5D")]
	private void Internal_SetRayTracingVectorParam(RayTracingShader rayTracingShader, int nameID, Vector4 val) { }

	[Address(RVA = "0x1A52AF0", Offset = "0x1A52AF0", Length = "0x5C")]
	[Token(Token = "0x60010CA")]
	private static void Internal_SetRayTracingVectorParam_Injected(IntPtr _unity_self, IntPtr rayTracingShader, int nameID, in Vector4 val) { }

	[Address(RVA = "0x1A5064C", Offset = "0x1A5064C", Length = "0x54")]
	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_SetSinglePassStereo", HasExplicitThis = True)]
	[Token(Token = "0x6000F3F")]
	private void Internal_SetSinglePassStereo(SinglePassStereoMode mode) { }

	[Address(RVA = "0x1A506A0", Offset = "0x1A506A0", Length = "0x44")]
	[Token(Token = "0x60010AD")]
	private static void Internal_SetSinglePassStereo_Injected(IntPtr _unity_self, SinglePassStereoMode mode) { }

	[Address(RVA = "0x1A5BB64", Offset = "0x1A5BB64", Length = "0xB8")]
	[FreeFunction(Name = "RenderingCommandBuffer_Bindings::InternalSetGraphicsBufferCounterValue", HasExplicitThis = True)]
	[Token(Token = "0x6000FF3")]
	private void InternalSetComputeBufferCounterValue(ComputeBuffer buffer, uint counterValue) { }

	[Address(RVA = "0x1A5BE0C", Offset = "0x1A5BE0C", Length = "0x54")]
	[Token(Token = "0x6001131")]
	private static void InternalSetComputeBufferCounterValue_Injected(IntPtr _unity_self, IntPtr buffer, uint counterValue) { }

	[Address(RVA = "0x1A5B838", Offset = "0x1A5B838", Length = "0xE8")]
	[FreeFunction(Name = "RenderingCommandBuffer_Bindings::InternalSetGraphicsBufferData", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000FF2")]
	private void InternalSetComputeBufferData(ComputeBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A5BD88", Offset = "0x1A5BD88", Length = "0x84")]
	[Token(Token = "0x6001130")]
	private static void InternalSetComputeBufferData_Injected(IntPtr _unity_self, IntPtr buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A5BC1C", Offset = "0x1A5BC1C", Length = "0xE8")]
	[FreeFunction(Name = "RenderingCommandBuffer_Bindings::InternalSetGraphicsBufferNativeData", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000FF1")]
	private void InternalSetComputeBufferNativeData(ComputeBuffer buffer, IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A5BD04", Offset = "0x1A5BD04", Length = "0x84")]
	[Token(Token = "0x600112F")]
	private static void InternalSetComputeBufferNativeData_Injected(IntPtr _unity_self, IntPtr buffer, IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A5C2CC", Offset = "0x1A5C2CC", Length = "0xB8")]
	[FreeFunction(Name = "RenderingCommandBuffer_Bindings::InternalSetGraphicsBufferCounterValue", HasExplicitThis = True)]
	[Token(Token = "0x6000FFD")]
	private void InternalSetGraphicsBufferCounterValue(GraphicsBuffer buffer, uint counterValue) { }

	[Address(RVA = "0x1A5C574", Offset = "0x1A5C574", Length = "0x54")]
	[Token(Token = "0x6001134")]
	private static void InternalSetGraphicsBufferCounterValue_Injected(IntPtr _unity_self, IntPtr buffer, uint counterValue) { }

	[Address(RVA = "0x1A5BFA0", Offset = "0x1A5BFA0", Length = "0xE8")]
	[FreeFunction(Name = "RenderingCommandBuffer_Bindings::InternalSetGraphicsBufferData", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000FFC")]
	private void InternalSetGraphicsBufferData(GraphicsBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A5C4F0", Offset = "0x1A5C4F0", Length = "0x84")]
	[Token(Token = "0x6001133")]
	private static void InternalSetGraphicsBufferData_Injected(IntPtr _unity_self, IntPtr buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A5C384", Offset = "0x1A5C384", Length = "0xE8")]
	[FreeFunction(Name = "RenderingCommandBuffer_Bindings::InternalSetGraphicsBufferNativeData", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000FFB")]
	private void InternalSetGraphicsBufferNativeData(GraphicsBuffer buffer, IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A5C46C", Offset = "0x1A5C46C", Length = "0x84")]
	[Token(Token = "0x6001132")]
	private static void InternalSetGraphicsBufferNativeData_Injected(IntPtr _unity_self, IntPtr buffer, IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A5CC14", Offset = "0x1A5CC14", Length = "0x20")]
	[Token(Token = "0x6001007")]
	public void InvokeOnRenderObjectCallbacks() { }

	[Address(RVA = "0x1A5CB8C", Offset = "0x1A5CB8C", Length = "0x4C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::InvokeOnRenderObjectCallbacks", HasExplicitThis = True)]
	[Token(Token = "0x6001006")]
	private void InvokeOnRenderObjectCallbacks_Internal() { }

	[Address(RVA = "0x1A5CBD8", Offset = "0x1A5CBD8", Length = "0x3C")]
	[Token(Token = "0x6001139")]
	private static void InvokeOnRenderObjectCallbacks_Internal_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A60290", Offset = "0x1A60290", Length = "0x68")]
	[Token(Token = "0x60010A1")]
	public void IssuePluginCustomBlit(IntPtr callback, uint command, RenderTargetIdentifier source, RenderTargetIdentifier dest, uint commandParam, uint commandFlags) { }

	[Address(RVA = "0x1A59110", Offset = "0x1A59110", Length = "0x94")]
	[FreeFunction("RenderingCommandBuffer_Bindings::IssuePluginCustomBlitInternal", HasExplicitThis = True)]
	[Token(Token = "0x6000FCA")]
	private void IssuePluginCustomBlitInternal(IntPtr callback, uint command, ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, uint commandParam, uint commandFlags) { }

	[Address(RVA = "0x1A591A4", Offset = "0x1A591A4", Length = "0x84")]
	[Token(Token = "0x600111F")]
	private static void IssuePluginCustomBlitInternal_Injected(IntPtr _unity_self, IntPtr callback, uint command, ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, uint commandParam, uint commandFlags) { }

	[Address(RVA = "0x1A59228", Offset = "0x1A59228", Length = "0xC4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::IssuePluginCustomTextureUpdateInternal", HasExplicitThis = True)]
	[Token(Token = "0x6000FCB")]
	private void IssuePluginCustomTextureUpdateInternal(IntPtr callback, Texture targetTexture, uint userData, bool useNewUnityRenderingExtTextureUpdateParamsV2) { }

	[Address(RVA = "0x1A592EC", Offset = "0x1A592EC", Length = "0x6C")]
	[Token(Token = "0x6001120")]
	private static void IssuePluginCustomTextureUpdateInternal_Injected(IntPtr _unity_self, IntPtr callback, IntPtr targetTexture, uint userData, bool useNewUnityRenderingExtTextureUpdateParamsV2) { }

	[Address(RVA = "0x1A602F8", Offset = "0x1A602F8", Length = "0x4C")]
	[Token(Token = "0x60010A2")]
	public void IssuePluginCustomTextureUpdateV2(IntPtr callback, Texture targetTexture, uint userData) { }

	[Address(RVA = "0x1A601A8", Offset = "0x1A601A8", Length = "0x54")]
	[Token(Token = "0x600109F")]
	public void IssuePluginEvent(IntPtr callback, int eventID) { }

	[Address(RVA = "0x1A601FC", Offset = "0x1A601FC", Length = "0x94")]
	[Token(Token = "0x60010A0")]
	public void IssuePluginEventAndData(IntPtr callback, int eventID, IntPtr data) { }

	[Address(RVA = "0x1A59048", Offset = "0x1A59048", Length = "0x6C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::IssuePluginEventAndDataInternal", HasExplicitThis = True)]
	[Token(Token = "0x6000FC9")]
	private void IssuePluginEventAndDataInternal(IntPtr callback, int eventID, IntPtr data) { }

	[Address(RVA = "0x1A590B4", Offset = "0x1A590B4", Length = "0x5C")]
	[Token(Token = "0x600111E")]
	private static void IssuePluginEventAndDataInternal_Injected(IntPtr _unity_self, IntPtr callback, int eventID, IntPtr data) { }

	[Address(RVA = "0x1A58A60", Offset = "0x1A58A60", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::IssuePluginEventInternal", HasExplicitThis = True)]
	[Token(Token = "0x6000FC2")]
	private void IssuePluginEventInternal(IntPtr callback, int eventID) { }

	[Address(RVA = "0x1A58AC4", Offset = "0x1A58AC4", Length = "0x54")]
	[Token(Token = "0x6001119")]
	private static void IssuePluginEventInternal_Injected(IntPtr _unity_self, IntPtr callback, int eventID) { }

	[Address(RVA = "0x1A58608", Offset = "0x1A58608", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::MarkLateLatchMatrixShaderPropertyID", HasExplicitThis = True)]
	[Token(Token = "0x6000FBC")]
	public void MarkLateLatchMatrixShaderPropertyID(CameraLateLatchMatrixType matrixPropertyType, int shaderPropertyID) { }

	[Address(RVA = "0x1A5866C", Offset = "0x1A5866C", Length = "0x54")]
	[Token(Token = "0x6001113")]
	private static void MarkLateLatchMatrixShaderPropertyID_Injected(IntPtr _unity_self, CameraLateLatchMatrixType matrixPropertyType, int shaderPropertyID) { }

	[Address(RVA = "0x1A5C99C", Offset = "0x1A5C99C", Length = "0x20")]
	[Token(Token = "0x6001001")]
	public void NextSubPass() { }

	[Address(RVA = "0x1A5C914", Offset = "0x1A5C914", Length = "0x4C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::NextSubPass", HasExplicitThis = True)]
	[Token(Token = "0x6001000")]
	private void NextSubPass_Internal() { }

	[Address(RVA = "0x1A5C960", Offset = "0x1A5C960", Length = "0x3C")]
	[Token(Token = "0x6001136")]
	private static void NextSubPass_Internal_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A5CD80", Offset = "0x1A5CD80", Length = "0x4")]
	[Token(Token = "0x600100C")]
	public void Release() { }

	[Address(RVA = "0x1A5087C", Offset = "0x1A5087C", Length = "0x4C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::ReleaseBuffer", HasExplicitThis = True, IsThreadSafe = True)]
	[Token(Token = "0x6000F43")]
	private void ReleaseBuffer() { }

	[Address(RVA = "0x1A508C8", Offset = "0x1A508C8", Length = "0x3C")]
	[Token(Token = "0x60010B0")]
	private static void ReleaseBuffer_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A565C8", Offset = "0x1A565C8", Length = "0x54")]
	[FreeFunction("RenderingCommandBuffer_Bindings::ReleaseTemporaryRT", HasExplicitThis = True)]
	[Token(Token = "0x6000F91")]
	public void ReleaseTemporaryRT(int nameID) { }

	[Address(RVA = "0x1A5661C", Offset = "0x1A5661C", Length = "0x44")]
	[Token(Token = "0x60010F6")]
	private static void ReleaseTemporaryRT_Injected(IntPtr _unity_self, int nameID) { }

	[Address(RVA = "0xF0631C", Offset = "0xF0631C", Length = "0x8C")]
	[Token(Token = "0x6000F2A")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, ComputeBuffer src, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF06914", Offset = "0xF06914", Length = "0xD8")]
	[Token(Token = "0x6000F34")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF0655C", Offset = "0xF0655C", Length = "0xA4")]
	[Token(Token = "0x6000F2B")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, ComputeBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF063A8", Offset = "0xF063A8", Length = "0x8C")]
	[Token(Token = "0x6000F2C")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, GraphicsBuffer src, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF06600", Offset = "0xF06600", Length = "0xA4")]
	[Token(Token = "0x6000F2D")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, GraphicsBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF06434", Offset = "0xF06434", Length = "0x8C")]
	[Token(Token = "0x6000F2E")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF064C0", Offset = "0xF064C0", Length = "0x9C")]
	[Token(Token = "0x6000F2F")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, int mipIndex, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF06748", Offset = "0xF06748", Length = "0xF4")]
	[Token(Token = "0x6000F30")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, int mipIndex, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF0683C", Offset = "0xF0683C", Length = "0xD8")]
	[Token(Token = "0x6000F32")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF066A4", Offset = "0xF066A4", Length = "0xA4")]
	[Token(Token = "0x6000F31")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, int mipIndex, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF069EC", Offset = "0xF069EC", Length = "0x12C")]
	[Token(Token = "0x6000F33")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0x1A53E30", Offset = "0x1A53E30", Length = "0x164")]
	[Token(Token = "0x6000F6C")]
	public void set_name(string value) { }

	[Address(RVA = "0x1A53F94", Offset = "0x1A53F94", Length = "0x44")]
	[Token(Token = "0x60010D9")]
	private static void set_name_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	[Address(RVA = "0x1A5C2C8", Offset = "0x1A5C2C8", Length = "0x4")]
	[Token(Token = "0x6000FFA")]
	public void SetBufferCounterValue(GraphicsBuffer buffer, uint counterValue) { }

	[Address(RVA = "0x1A5BB60", Offset = "0x1A5BB60", Length = "0x4")]
	[Token(Token = "0x6000FF0")]
	public void SetBufferCounterValue(ComputeBuffer buffer, uint counterValue) { }

	[Address(RVA = "0x1A5B6F8", Offset = "0x1A5B6F8", Length = "0x140")]
	[Token(Token = "0x6000FEA")]
	public void SetBufferData(ComputeBuffer buffer, Array data) { }

	[Address(RVA = "0xF06B18", Offset = "0xF06B18", Length = "0x1E4")]
	[Token(Token = "0x6000FEB")]
	public void SetBufferData(ComputeBuffer buffer, List<T> data) { }

	[Address(RVA = "0xF06CFC", Offset = "0xF06CFC", Length = "0xA0")]
	[Token(Token = "0x6000FEC")]
	public void SetBufferData(ComputeBuffer buffer, NativeArray<T> data) { }

	[Address(RVA = "0xF07430", Offset = "0xF07430", Length = "0x2A0")]
	[Token(Token = "0x6000FF8")]
	public void SetBufferData(GraphicsBuffer buffer, List<T> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0x1A5B920", Offset = "0x1A5B920", Length = "0x240")]
	[Token(Token = "0x6000FED")]
	public void SetBufferData(ComputeBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0xF07020", Offset = "0xF07020", Length = "0x2A0")]
	[Token(Token = "0x6000FEE")]
	public void SetBufferData(ComputeBuffer buffer, List<T> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0xF072C0", Offset = "0xF072C0", Length = "0x170")]
	[Token(Token = "0x6000FEF")]
	public void SetBufferData(ComputeBuffer buffer, NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0x1A5C088", Offset = "0x1A5C088", Length = "0x240")]
	[Token(Token = "0x6000FF7")]
	public void SetBufferData(GraphicsBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0x1A5BE60", Offset = "0x1A5BE60", Length = "0x140")]
	[Token(Token = "0x6000FF4")]
	public void SetBufferData(GraphicsBuffer buffer, Array data) { }

	[Address(RVA = "0xF06D9C", Offset = "0xF06D9C", Length = "0x1E4")]
	[Token(Token = "0x6000FF5")]
	public void SetBufferData(GraphicsBuffer buffer, List<T> data) { }

	[Address(RVA = "0xF06F80", Offset = "0xF06F80", Length = "0xA0")]
	[Token(Token = "0x6000FF6")]
	public void SetBufferData(GraphicsBuffer buffer, NativeArray<T> data) { }

	[Address(RVA = "0xF076D0", Offset = "0xF076D0", Length = "0x170")]
	[Token(Token = "0x6000FF9")]
	public void SetBufferData(GraphicsBuffer buffer, NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0x1A5D258", Offset = "0x1A5D258", Length = "0x8")]
	[Token(Token = "0x6001022")]
	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x1A5D2AC", Offset = "0x1A5D2AC", Length = "0x4")]
	[Token(Token = "0x6001024")]
	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	[Address(RVA = "0x1A5D2B0", Offset = "0x1A5D2B0", Length = "0x4C")]
	[Token(Token = "0x6001025")]
	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, GraphicsBuffer buffer) { }

	[Address(RVA = "0x1A5D20C", Offset = "0x1A5D20C", Length = "0x4C")]
	[Token(Token = "0x6001021")]
	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, ComputeBuffer buffer) { }

	[Address(RVA = "0x1A5D208", Offset = "0x1A5D208", Length = "0x4")]
	[Token(Token = "0x6001020")]
	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, ComputeBuffer buffer) { }

	[Address(RVA = "0x1A5D260", Offset = "0x1A5D260", Length = "0x4C")]
	[Token(Token = "0x6001023")]
	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x1A5D2FC", Offset = "0x1A5D2FC", Length = "0x4")]
	[Token(Token = "0x6001026")]
	public void SetComputeConstantBufferParam(ComputeShader computeShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A5D358", Offset = "0x1A5D358", Length = "0x54")]
	[Token(Token = "0x6001029")]
	public void SetComputeConstantBufferParam(ComputeShader computeShader, string name, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A5D354", Offset = "0x1A5D354", Length = "0x4")]
	[Token(Token = "0x6001028")]
	public void SetComputeConstantBufferParam(ComputeShader computeShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A5D300", Offset = "0x1A5D300", Length = "0x54")]
	[Token(Token = "0x6001027")]
	public void SetComputeConstantBufferParam(ComputeShader computeShader, string name, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A50904", Offset = "0x1A50904", Length = "0xD4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetComputeFloatParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F44")]
	public void SetComputeFloatParam(ComputeShader computeShader, int nameID, float val) { }

	[Address(RVA = "0x1A5CEAC", Offset = "0x1A5CEAC", Length = "0x44")]
	[Token(Token = "0x6001010")]
	public void SetComputeFloatParam(ComputeShader computeShader, string name, float val) { }

	[Address(RVA = "0x1A509D8", Offset = "0x1A509D8", Length = "0x64")]
	[Token(Token = "0x60010B1")]
	private static void SetComputeFloatParam_Injected(IntPtr _unity_self, IntPtr computeShader, int nameID, float val) { }

	[Address(RVA = "0x1A5D060", Offset = "0x1A5D060", Length = "0x3C")]
	[Token(Token = "0x6001016")]
	public void SetComputeFloatParams(ComputeShader computeShader, string name, Single[] values) { }

	[Address(RVA = "0x1A5D09C", Offset = "0x1A5D09C", Length = "0x4")]
	[Token(Token = "0x6001017")]
	public void SetComputeFloatParams(ComputeShader computeShader, int nameID, Single[] values) { }

	[Address(RVA = "0x1A50A3C", Offset = "0x1A50A3C", Length = "0xCC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetComputeIntParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F45")]
	public void SetComputeIntParam(ComputeShader computeShader, int nameID, int val) { }

	[Address(RVA = "0x1A5CEF0", Offset = "0x1A5CEF0", Length = "0x3C")]
	[Token(Token = "0x6001011")]
	public void SetComputeIntParam(ComputeShader computeShader, string name, int val) { }

	[Address(RVA = "0x1A50B08", Offset = "0x1A50B08", Length = "0x5C")]
	[Token(Token = "0x60010B2")]
	private static void SetComputeIntParam_Injected(IntPtr _unity_self, IntPtr computeShader, int nameID, int val) { }

	[Address(RVA = "0x1A5D0DC", Offset = "0x1A5D0DC", Length = "0x4")]
	[Token(Token = "0x6001019")]
	public void SetComputeIntParams(ComputeShader computeShader, int nameID, Int32[] values) { }

	[Address(RVA = "0x1A5D0A0", Offset = "0x1A5D0A0", Length = "0x3C")]
	[Token(Token = "0x6001018")]
	public void SetComputeIntParams(ComputeShader computeShader, string name, Int32[] values) { }

	[Address(RVA = "0x1A57A88", Offset = "0x1A57A88", Length = "0xB4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetComputeKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000FAD")]
	private void SetComputeKeyword(ComputeShader computeShader, LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x1A57B3C", Offset = "0x1A57B3C", Length = "0x5C")]
	[Token(Token = "0x6001107")]
	private static void SetComputeKeyword_Injected(IntPtr _unity_self, IntPtr computeShader, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x1A50F5C", Offset = "0x1A50F5C", Length = "0x13C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetComputeMatrixArrayParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F49")]
	public void SetComputeMatrixArrayParam(ComputeShader computeShader, int nameID, Matrix4x4[] values) { }

	[Address(RVA = "0x1A5D024", Offset = "0x1A5D024", Length = "0x3C")]
	[Token(Token = "0x6001015")]
	public void SetComputeMatrixArrayParam(ComputeShader computeShader, string name, Matrix4x4[] values) { }

	[Address(RVA = "0x1A51098", Offset = "0x1A51098", Length = "0x5C")]
	[Token(Token = "0x60010B6")]
	private static void SetComputeMatrixArrayParam_Injected(IntPtr _unity_self, IntPtr computeShader, int nameID, ref ManagedSpanWrapper values) { }

	[Address(RVA = "0x1A50E34", Offset = "0x1A50E34", Length = "0xCC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetComputeMatrixParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F48")]
	public void SetComputeMatrixParam(ComputeShader computeShader, int nameID, Matrix4x4 val) { }

	[Address(RVA = "0x1A5CFCC", Offset = "0x1A5CFCC", Length = "0x58")]
	[Token(Token = "0x6001014")]
	public void SetComputeMatrixParam(ComputeShader computeShader, string name, Matrix4x4 val) { }

	[Address(RVA = "0x1A50F00", Offset = "0x1A50F00", Length = "0x5C")]
	[Token(Token = "0x60010B5")]
	private static void SetComputeMatrixParam_Injected(IntPtr _unity_self, IntPtr computeShader, int nameID, in Matrix4x4 val) { }

	[Address(RVA = "0x1A5D134", Offset = "0x1A5D134", Length = "0xC")]
	[Token(Token = "0x600101B")]
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, RenderTargetIdentifier rt) { }

	[Address(RVA = "0x1A5D0E0", Offset = "0x1A5D0E0", Length = "0x54")]
	[Token(Token = "0x600101A")]
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, RenderTargetIdentifier rt) { }

	[Address(RVA = "0x1A5D140", Offset = "0x1A5D140", Length = "0x58")]
	[Token(Token = "0x600101C")]
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, RenderTargetIdentifier rt, int mipLevel) { }

	[Address(RVA = "0x1A5D198", Offset = "0x1A5D198", Length = "0x8")]
	[Token(Token = "0x600101D")]
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, RenderTargetIdentifier rt, int mipLevel) { }

	[Address(RVA = "0x1A5D1A0", Offset = "0x1A5D1A0", Length = "0x64")]
	[Token(Token = "0x600101E")]
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, RenderTargetIdentifier rt, int mipLevel, RenderTextureSubElement element) { }

	[Address(RVA = "0x1A5D204", Offset = "0x1A5D204", Length = "0x4")]
	[Token(Token = "0x600101F")]
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, RenderTargetIdentifier rt, int mipLevel, RenderTextureSubElement element) { }

	[Address(RVA = "0x1A5CF90", Offset = "0x1A5CF90", Length = "0x3C")]
	[Token(Token = "0x6001013")]
	public void SetComputeVectorArrayParam(ComputeShader computeShader, string name, Vector4[] values) { }

	[Address(RVA = "0x1A50C9C", Offset = "0x1A50C9C", Length = "0x13C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetComputeVectorArrayParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F47")]
	public void SetComputeVectorArrayParam(ComputeShader computeShader, int nameID, Vector4[] values) { }

	[Address(RVA = "0x1A50DD8", Offset = "0x1A50DD8", Length = "0x5C")]
	[Token(Token = "0x60010B4")]
	private static void SetComputeVectorArrayParam_Injected(IntPtr _unity_self, IntPtr computeShader, int nameID, ref ManagedSpanWrapper values) { }

	[Address(RVA = "0x1A50B64", Offset = "0x1A50B64", Length = "0xDC")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetComputeVectorParam", HasExplicitThis = True)]
	[Token(Token = "0x6000F46")]
	public void SetComputeVectorParam(ComputeShader computeShader, int nameID, Vector4 val) { }

	[Address(RVA = "0x1A5CF2C", Offset = "0x1A5CF2C", Length = "0x64")]
	[Token(Token = "0x6001012")]
	public void SetComputeVectorParam(ComputeShader computeShader, string name, Vector4 val) { }

	[Address(RVA = "0x1A50C40", Offset = "0x1A50C40", Length = "0x5C")]
	[Token(Token = "0x60010B3")]
	private static void SetComputeVectorParam_Injected(IntPtr _unity_self, IntPtr computeShader, int nameID, in Vector4 val) { }

	[Address(RVA = "0x1A57D74", Offset = "0x1A57D74", Length = "0x54")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetExecutionFlags", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000FB3")]
	public void SetExecutionFlags(CommandBufferExecutionFlags flags) { }

	[Address(RVA = "0x1A57DC8", Offset = "0x1A57DC8", Length = "0x44")]
	[Token(Token = "0x600110A")]
	private static void SetExecutionFlags_Injected(IntPtr _unity_self, CommandBufferExecutionFlags flags) { }

	[Address(RVA = "0x1A59670", Offset = "0x1A59670", Length = "0x54")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetFoveatedRenderingMode", HasExplicitThis = True)]
	[Token(Token = "0x6000FD0")]
	public void SetFoveatedRenderingMode(FoveatedRenderingMode foveatedRenderingMode) { }

	[Address(RVA = "0x1A596C4", Offset = "0x1A596C4", Length = "0x44")]
	[Token(Token = "0x6001125")]
	private static void SetFoveatedRenderingMode_Injected(IntPtr _unity_self, FoveatedRenderingMode foveatedRenderingMode) { }

	[Address(RVA = "0x1A6005C", Offset = "0x1A6005C", Length = "0x34")]
	[Token(Token = "0x6001095")]
	public void SetGlobalBuffer(string name, ComputeBuffer value) { }

	[Address(RVA = "0x1A60090", Offset = "0x1A60090", Length = "0x4")]
	[Token(Token = "0x6001096")]
	public void SetGlobalBuffer(int nameID, ComputeBuffer value) { }

	[Address(RVA = "0x1A60094", Offset = "0x1A60094", Length = "0x34")]
	[Token(Token = "0x6001097")]
	public void SetGlobalBuffer(string name, GraphicsBuffer value) { }

	[Address(RVA = "0x1A600C8", Offset = "0x1A600C8", Length = "0x4")]
	[Token(Token = "0x6001098")]
	public void SetGlobalBuffer(int nameID, GraphicsBuffer value) { }

	[Address(RVA = "0x1A58820", Offset = "0x1A58820", Length = "0x70")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalBuffer", HasExplicitThis = True)]
	[Token(Token = "0x6000FBF")]
	private void SetGlobalBufferInternal(int nameID, ComputeBuffer value) { }

	[Address(RVA = "0x1A58890", Offset = "0x1A58890", Length = "0x54")]
	[Token(Token = "0x6001116")]
	private static void SetGlobalBufferInternal_Injected(IntPtr _unity_self, int nameID, IntPtr value) { }

	[Address(RVA = "0x1A5FB34", Offset = "0x1A5FB34", Length = "0x54")]
	[Token(Token = "0x6001086")]
	public void SetGlobalColor(string name, Color value) { }

	[Address(RVA = "0x1A56DE4", Offset = "0x1A56DE4", Length = "0x6C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalColor", HasExplicitThis = True)]
	[Token(Token = "0x6000F9B")]
	public void SetGlobalColor(int nameID, Color value) { }

	[Address(RVA = "0x1A56E50", Offset = "0x1A56E50", Length = "0x54")]
	[Token(Token = "0x60010FB")]
	private static void SetGlobalColor_Injected(IntPtr _unity_self, int nameID, in Color value) { }

	[Address(RVA = "0x1A60120", Offset = "0x1A60120", Length = "0x4C")]
	[Token(Token = "0x600109C")]
	public void SetGlobalConstantBuffer(GraphicsBuffer buffer, string name, int offset, int size) { }

	[Address(RVA = "0x1A6011C", Offset = "0x1A6011C", Length = "0x4")]
	[Token(Token = "0x600109B")]
	public void SetGlobalConstantBuffer(GraphicsBuffer buffer, int nameID, int offset, int size) { }

	[Address(RVA = "0x1A600D0", Offset = "0x1A600D0", Length = "0x4C")]
	[Token(Token = "0x600109A")]
	public void SetGlobalConstantBuffer(ComputeBuffer buffer, string name, int offset, int size) { }

	[Address(RVA = "0x1A600CC", Offset = "0x1A600CC", Length = "0x4")]
	[Token(Token = "0x6001099")]
	public void SetGlobalConstantBuffer(ComputeBuffer buffer, int nameID, int offset, int size) { }

	[Address(RVA = "0x1A59358", Offset = "0x1A59358", Length = "0x88")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalConstantBuffer", HasExplicitThis = True)]
	[Token(Token = "0x6000FCC")]
	private void SetGlobalConstantBufferInternal(ComputeBuffer buffer, int nameID, int offset, int size) { }

	[Address(RVA = "0x1A593E0", Offset = "0x1A593E0", Length = "0x6C")]
	[Token(Token = "0x6001121")]
	private static void SetGlobalConstantBufferInternal_Injected(IntPtr _unity_self, IntPtr buffer, int nameID, int offset, int size) { }

	[Address(RVA = "0x1A5944C", Offset = "0x1A5944C", Length = "0x88")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalConstantBuffer", HasExplicitThis = True)]
	[Token(Token = "0x6000FCD")]
	private void SetGlobalConstantGraphicsBufferInternal(GraphicsBuffer buffer, int nameID, int offset, int size) { }

	[Address(RVA = "0x1A594D4", Offset = "0x1A594D4", Length = "0x6C")]
	[Token(Token = "0x6001122")]
	private static void SetGlobalConstantGraphicsBufferInternal_Injected(IntPtr _unity_self, IntPtr buffer, int nameID, int offset, int size) { }

	[Address(RVA = "0x1A57CBC", Offset = "0x1A57CBC", Length = "0x64")]
	[NativeMethod("AddSetGlobalDepthBias")]
	[Token(Token = "0x6000FB2")]
	public void SetGlobalDepthBias(float bias, float slopeBias) { }

	[Address(RVA = "0x1A57D20", Offset = "0x1A57D20", Length = "0x54")]
	[Token(Token = "0x6001109")]
	private static void SetGlobalDepthBias_Injected(IntPtr _unity_self, float bias, float slopeBias) { }

	[Address(RVA = "0x1A5FA44", Offset = "0x1A5FA44", Length = "0x34")]
	[Token(Token = "0x6001082")]
	public void SetGlobalFloat(string name, float value) { }

	[Address(RVA = "0x1A56AFC", Offset = "0x1A56AFC", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalFloat", HasExplicitThis = True)]
	[Token(Token = "0x6000F97")]
	public void SetGlobalFloat(int nameID, float value) { }

	[Address(RVA = "0x1A56B60", Offset = "0x1A56B60", Length = "0x54")]
	[Token(Token = "0x60010F7")]
	private static void SetGlobalFloat_Injected(IntPtr _unity_self, int nameID, float value) { }

	[Address(RVA = "0x1A58088", Offset = "0x1A58088", Length = "0x114")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalFloatArray", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000FB8")]
	public void SetGlobalFloatArray(int nameID, Single[] values) { }

	[Address(RVA = "0x1A5FC0C", Offset = "0x1A5FC0C", Length = "0xDC")]
	[Token(Token = "0x6001089")]
	public void SetGlobalFloatArray(int nameID, List<Single> values) { }

	[Address(RVA = "0x1A5FBD8", Offset = "0x1A5FBD8", Length = "0x34")]
	[Token(Token = "0x6001088")]
	public void SetGlobalFloatArray(string propertyName, List<Single> values) { }

	[Address(RVA = "0x1A5FCE8", Offset = "0x1A5FCE8", Length = "0x34")]
	[Token(Token = "0x600108A")]
	public void SetGlobalFloatArray(string propertyName, Single[] values) { }

	[Address(RVA = "0x1A5819C", Offset = "0x1A5819C", Length = "0x54")]
	[Token(Token = "0x600110F")]
	private static void SetGlobalFloatArray_Injected(IntPtr _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	[Address(RVA = "0x1A57E60", Offset = "0x1A57E60", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalFloatArrayListImpl", HasExplicitThis = True)]
	[Token(Token = "0x6000FB5")]
	private void SetGlobalFloatArrayListImpl(int nameID, object values) { }

	[Address(RVA = "0x1A57EC4", Offset = "0x1A57EC4", Length = "0x54")]
	[Token(Token = "0x600110C")]
	private static void SetGlobalFloatArrayListImpl_Injected(IntPtr _unity_self, int nameID, object values) { }

	[Address(RVA = "0x1A588E4", Offset = "0x1A588E4", Length = "0x70")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalBuffer", HasExplicitThis = True)]
	[Token(Token = "0x6000FC0")]
	private void SetGlobalGraphicsBufferInternal(int nameID, GraphicsBuffer value) { }

	[Address(RVA = "0x1A58954", Offset = "0x1A58954", Length = "0x54")]
	[Token(Token = "0x6001117")]
	private static void SetGlobalGraphicsBufferInternal_Injected(IntPtr _unity_self, int nameID, IntPtr value) { }

	[Address(RVA = "0x1A5FA78", Offset = "0x1A5FA78", Length = "0x34")]
	[Token(Token = "0x6001083")]
	public void SetGlobalInt(string name, int value) { }

	[Address(RVA = "0x1A56BB4", Offset = "0x1A56BB4", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalInt", HasExplicitThis = True)]
	[Token(Token = "0x6000F98")]
	public void SetGlobalInt(int nameID, int value) { }

	[Address(RVA = "0x1A56C18", Offset = "0x1A56C18", Length = "0x54")]
	[Token(Token = "0x60010F8")]
	private static void SetGlobalInt_Injected(IntPtr _unity_self, int nameID, int value) { }

	[Address(RVA = "0x1A56C6C", Offset = "0x1A56C6C", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalInteger", HasExplicitThis = True)]
	[Token(Token = "0x6000F99")]
	public void SetGlobalInteger(int nameID, int value) { }

	[Address(RVA = "0x1A5FAAC", Offset = "0x1A5FAAC", Length = "0x34")]
	[Token(Token = "0x6001084")]
	public void SetGlobalInteger(string name, int value) { }

	[Address(RVA = "0x1A56CD0", Offset = "0x1A56CD0", Length = "0x54")]
	[Token(Token = "0x60010F9")]
	private static void SetGlobalInteger_Injected(IntPtr _unity_self, int nameID, int value) { }

	[Address(RVA = "0x1A578BC", Offset = "0x1A578BC", Length = "0x68")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetShaderKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000FAB")]
	private void SetGlobalKeyword(GlobalKeyword keyword, bool value) { }

	[Address(RVA = "0x1A57924", Offset = "0x1A57924", Length = "0x54")]
	[Token(Token = "0x6001105")]
	private static void SetGlobalKeyword_Injected(IntPtr _unity_self, in GlobalKeyword keyword, bool value) { }

	[Address(RVA = "0x1A5FB88", Offset = "0x1A5FB88", Length = "0x50")]
	[Token(Token = "0x6001087")]
	public void SetGlobalMatrix(string name, Matrix4x4 value) { }

	[Address(RVA = "0x1A56EA4", Offset = "0x1A56EA4", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalMatrix", HasExplicitThis = True)]
	[Token(Token = "0x6000F9C")]
	public void SetGlobalMatrix(int nameID, Matrix4x4 value) { }

	[Address(RVA = "0x1A56F08", Offset = "0x1A56F08", Length = "0x54")]
	[Token(Token = "0x60010FC")]
	private static void SetGlobalMatrix_Injected(IntPtr _unity_self, int nameID, in Matrix4x4 value) { }

	[Address(RVA = "0x1A5FF70", Offset = "0x1A5FF70", Length = "0x34")]
	[Token(Token = "0x6001090")]
	public void SetGlobalMatrixArray(string propertyName, Matrix4x4[] values) { }

	[Address(RVA = "0x1A5FE94", Offset = "0x1A5FE94", Length = "0xDC")]
	[Token(Token = "0x600108F")]
	public void SetGlobalMatrixArray(int nameID, List<Matrix4x4> values) { }

	[Address(RVA = "0x1A5FE60", Offset = "0x1A5FE60", Length = "0x34")]
	[Token(Token = "0x600108E")]
	public void SetGlobalMatrixArray(string propertyName, List<Matrix4x4> values) { }

	[Address(RVA = "0x1A58358", Offset = "0x1A58358", Length = "0x114")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalMatrixArray", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000FBA")]
	public void SetGlobalMatrixArray(int nameID, Matrix4x4[] values) { }

	[Address(RVA = "0x1A5846C", Offset = "0x1A5846C", Length = "0x54")]
	[Token(Token = "0x6001111")]
	private static void SetGlobalMatrixArray_Injected(IntPtr _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	[Address(RVA = "0x1A57FD0", Offset = "0x1A57FD0", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalMatrixArrayListImpl", HasExplicitThis = True)]
	[Token(Token = "0x6000FB7")]
	private void SetGlobalMatrixArrayListImpl(int nameID, object values) { }

	[Address(RVA = "0x1A58034", Offset = "0x1A58034", Length = "0x54")]
	[Token(Token = "0x600110E")]
	private static void SetGlobalMatrixArrayListImpl_Injected(IntPtr _unity_self, int nameID, object values) { }

	[Address(RVA = "0x1A5FFA4", Offset = "0x1A5FFA4", Length = "0x54")]
	[Token(Token = "0x6001091")]
	public void SetGlobalTexture(string name, RenderTargetIdentifier value) { }

	[Address(RVA = "0x1A60004", Offset = "0x1A60004", Length = "0x58")]
	[Token(Token = "0x6001093")]
	public void SetGlobalTexture(string name, RenderTargetIdentifier value, RenderTextureSubElement element) { }

	[Address(RVA = "0x1A5FFF8", Offset = "0x1A5FFF8", Length = "0x4")]
	[Token(Token = "0x6001094")]
	public void SetGlobalTexture(int nameID, RenderTargetIdentifier value, RenderTextureSubElement element) { }

	[Address(RVA = "0x1A5FFFC", Offset = "0x1A5FFFC", Length = "0x8")]
	[Token(Token = "0x6001092")]
	public void SetGlobalTexture(int nameID, RenderTargetIdentifier value) { }

	[Address(RVA = "0x1A58758", Offset = "0x1A58758", Length = "0x6C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalTexture_Impl", HasExplicitThis = True)]
	[Token(Token = "0x6000FBE")]
	private void SetGlobalTexture_Impl(int nameID, ref RenderTargetIdentifier rt, RenderTextureSubElement element) { }

	[Address(RVA = "0x1A587C4", Offset = "0x1A587C4", Length = "0x5C")]
	[Token(Token = "0x6001115")]
	private static void SetGlobalTexture_Impl_Injected(IntPtr _unity_self, int nameID, ref RenderTargetIdentifier rt, RenderTextureSubElement element) { }

	[Address(RVA = "0x1A56D24", Offset = "0x1A56D24", Length = "0x6C")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalVector", HasExplicitThis = True)]
	[Token(Token = "0x6000F9A")]
	public void SetGlobalVector(int nameID, Vector4 value) { }

	[Address(RVA = "0x1A5FAE0", Offset = "0x1A5FAE0", Length = "0x54")]
	[Token(Token = "0x6001085")]
	public void SetGlobalVector(string name, Vector4 value) { }

	[Address(RVA = "0x1A56D90", Offset = "0x1A56D90", Length = "0x54")]
	[Token(Token = "0x60010FA")]
	private static void SetGlobalVector_Injected(IntPtr _unity_self, int nameID, in Vector4 value) { }

	[Address(RVA = "0x1A5FD1C", Offset = "0x1A5FD1C", Length = "0x34")]
	[Token(Token = "0x600108B")]
	public void SetGlobalVectorArray(string propertyName, List<Vector4> values) { }

	[Address(RVA = "0x1A5FD50", Offset = "0x1A5FD50", Length = "0xDC")]
	[Token(Token = "0x600108C")]
	public void SetGlobalVectorArray(int nameID, List<Vector4> values) { }

	[Address(RVA = "0x1A5FE2C", Offset = "0x1A5FE2C", Length = "0x34")]
	[Token(Token = "0x600108D")]
	public void SetGlobalVectorArray(string propertyName, Vector4[] values) { }

	[Address(RVA = "0x1A581F0", Offset = "0x1A581F0", Length = "0x114")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalVectorArray", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000FB9")]
	public void SetGlobalVectorArray(int nameID, Vector4[] values) { }

	[Address(RVA = "0x1A58304", Offset = "0x1A58304", Length = "0x54")]
	[Token(Token = "0x6001110")]
	private static void SetGlobalVectorArray_Injected(IntPtr _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	[Address(RVA = "0x1A57F18", Offset = "0x1A57F18", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalVectorArrayListImpl", HasExplicitThis = True)]
	[Token(Token = "0x6000FB6")]
	private void SetGlobalVectorArrayListImpl(int nameID, object values) { }

	[Address(RVA = "0x1A57F7C", Offset = "0x1A57F7C", Length = "0x54")]
	[Token(Token = "0x600110D")]
	private static void SetGlobalVectorArrayListImpl_Injected(IntPtr _unity_self, int nameID, object values) { }

	[Address(RVA = "0x1A595D8", Offset = "0x1A595D8", Length = "0x54")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetInstanceMultiplier", HasExplicitThis = True)]
	[Token(Token = "0x6000FCF")]
	public void SetInstanceMultiplier(uint multiplier) { }

	[Address(RVA = "0x1A5962C", Offset = "0x1A5962C", Length = "0x44")]
	[Token(Token = "0x6001124")]
	private static void SetInstanceMultiplier_Injected(IntPtr _unity_self, uint multiplier) { }

	[Address(RVA = "0x1A505B4", Offset = "0x1A505B4", Length = "0x54")]
	[NativeMethod("AddSetInvertCulling")]
	[Token(Token = "0x6000F3E")]
	public void SetInvertCulling(bool invertCulling) { }

	[Address(RVA = "0x1A50608", Offset = "0x1A50608", Length = "0x44")]
	[Token(Token = "0x60010AC")]
	private static void SetInvertCulling_Injected(IntPtr _unity_self, bool invertCulling) { }

	[Address(RVA = "0x1A57B98", Offset = "0x1A57B98", Length = "0x14")]
	[Token(Token = "0x6000FAE")]
	public void SetKeyword(in GlobalKeyword keyword, bool value) { }

	[Address(RVA = "0x1A57BAC", Offset = "0x1A57BAC", Length = "0x2C")]
	[Token(Token = "0x6000FAF")]
	public void SetKeyword(Material material, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x1A57BD8", Offset = "0x1A57BD8", Length = "0x2C")]
	[Token(Token = "0x6000FB0")]
	public void SetKeyword(ComputeShader computeShader, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x1A584C0", Offset = "0x1A584C0", Length = "0x104")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetLateLatchProjectionMatrices", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000FBB")]
	public void SetLateLatchProjectionMatrices(Matrix4x4[] projectionMat) { }

	[Address(RVA = "0x1A585C4", Offset = "0x1A585C4", Length = "0x44")]
	[Token(Token = "0x6001112")]
	private static void SetLateLatchProjectionMatrices_Injected(IntPtr _unity_self, ref ManagedSpanWrapper projectionMat) { }

	[Address(RVA = "0x1A57978", Offset = "0x1A57978", Length = "0xB4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetMaterialKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000FAC")]
	private void SetMaterialKeyword(Material material, LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x1A57A2C", Offset = "0x1A57A2C", Length = "0x5C")]
	[Token(Token = "0x6001106")]
	private static void SetMaterialKeyword_Injected(IntPtr _unity_self, IntPtr material, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x1A5F7A8", Offset = "0x1A5F7A8", Length = "0x38")]
	[Token(Token = "0x6001076")]
	public void SetRandomWriteTarget(int index, RenderTargetIdentifier rt) { }

	[Address(RVA = "0x1A5F7E0", Offset = "0x1A5F7E0", Length = "0x48")]
	[Token(Token = "0x6001077")]
	public void SetRandomWriteTarget(int index, GraphicsBuffer buffer, bool preserveCounterValue) { }

	[Address(RVA = "0x1A5F828", Offset = "0x1A5F828", Length = "0x3C")]
	[Token(Token = "0x6001078")]
	public void SetRandomWriteTarget(int index, GraphicsBuffer buffer) { }

	[Address(RVA = "0x1A558D4", Offset = "0x1A558D4", Length = "0x78")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetRandomWriteTarget_Buffer", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000F7F")]
	private void SetRandomWriteTarget_GraphicsBuffer(int index, GraphicsBuffer uav, bool preserveCounterValue) { }

	[Address(RVA = "0x1A5594C", Offset = "0x1A5594C", Length = "0x5C")]
	[Token(Token = "0x60010EC")]
	private static void SetRandomWriteTarget_GraphicsBuffer_Injected(IntPtr _unity_self, int index, IntPtr uav, bool preserveCounterValue) { }

	[Address(RVA = "0x1A5581C", Offset = "0x1A5581C", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetRandomWriteTarget_Texture", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000F7E")]
	private void SetRandomWriteTarget_Texture(int index, ref RenderTargetIdentifier rt) { }

	[Address(RVA = "0x1A55880", Offset = "0x1A55880", Length = "0x54")]
	[Token(Token = "0x60010EB")]
	private static void SetRandomWriteTarget_Texture_Injected(IntPtr _unity_self, int index, ref RenderTargetIdentifier rt) { }

	[Address(RVA = "0x1A5D694", Offset = "0x1A5D694", Length = "0x4C")]
	[Token(Token = "0x6001031")]
	public void SetRayTracingAccelerationStructure(ComputeShader computeShader, int kernelIndex, string name, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Address(RVA = "0x1A5D654", Offset = "0x1A5D654", Length = "0x3C")]
	[Token(Token = "0x600102F")]
	public void SetRayTracingAccelerationStructure(RayTracingShader rayTracingShader, string name, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Address(RVA = "0x1A5D690", Offset = "0x1A5D690", Length = "0x4")]
	[Token(Token = "0x6001030")]
	public void SetRayTracingAccelerationStructure(RayTracingShader rayTracingShader, int nameID, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Address(RVA = "0x1A5D6E0", Offset = "0x1A5D6E0", Length = "0x4")]
	[Token(Token = "0x6001032")]
	public void SetRayTracingAccelerationStructure(ComputeShader computeShader, int kernelIndex, int nameID, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Address(RVA = "0x1A5D760", Offset = "0x1A5D760", Length = "0x4")]
	[Token(Token = "0x6001036")]
	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer) { }

	[Address(RVA = "0x1A5D6E4", Offset = "0x1A5D6E4", Length = "0x3C")]
	[Token(Token = "0x6001033")]
	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, ComputeBuffer buffer) { }

	[Address(RVA = "0x1A5D720", Offset = "0x1A5D720", Length = "0x4")]
	[Token(Token = "0x6001034")]
	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer) { }

	[Address(RVA = "0x1A5D7A0", Offset = "0x1A5D7A0", Length = "0x8")]
	[Token(Token = "0x6001038")]
	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x1A5D764", Offset = "0x1A5D764", Length = "0x3C")]
	[Token(Token = "0x6001037")]
	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x1A5D724", Offset = "0x1A5D724", Length = "0x3C")]
	[Token(Token = "0x6001035")]
	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBuffer buffer) { }

	[Address(RVA = "0x1A5D800", Offset = "0x1A5D800", Length = "0x4")]
	[Token(Token = "0x600103B")]
	public void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A5D7AC", Offset = "0x1A5D7AC", Length = "0x54")]
	[Token(Token = "0x600103A")]
	public void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, string name, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A5D7A8", Offset = "0x1A5D7A8", Length = "0x4")]
	[Token(Token = "0x6001039")]
	public void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A5D804", Offset = "0x1A5D804", Length = "0x54")]
	[Token(Token = "0x600103C")]
	public void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x1A5D8DC", Offset = "0x1A5D8DC", Length = "0x4")]
	[Token(Token = "0x6001040")]
	public void SetRayTracingFloatParam(RayTracingShader rayTracingShader, int nameID, float val) { }

	[Address(RVA = "0x1A5D898", Offset = "0x1A5D898", Length = "0x44")]
	[Token(Token = "0x600103F")]
	public void SetRayTracingFloatParam(RayTracingShader rayTracingShader, string name, float val) { }

	[Address(RVA = "0x1A5D91C", Offset = "0x1A5D91C", Length = "0x4")]
	[Token(Token = "0x6001042")]
	public void SetRayTracingFloatParams(RayTracingShader rayTracingShader, int nameID, Single[] values) { }

	[Address(RVA = "0x1A5D8E0", Offset = "0x1A5D8E0", Length = "0x3C")]
	[Token(Token = "0x6001041")]
	public void SetRayTracingFloatParams(RayTracingShader rayTracingShader, string name, Single[] values) { }

	[Address(RVA = "0x1A5D920", Offset = "0x1A5D920", Length = "0x3C")]
	[Token(Token = "0x6001043")]
	public void SetRayTracingIntParam(RayTracingShader rayTracingShader, string name, int val) { }

	[Address(RVA = "0x1A5D95C", Offset = "0x1A5D95C", Length = "0x4")]
	[Token(Token = "0x6001044")]
	public void SetRayTracingIntParam(RayTracingShader rayTracingShader, int nameID, int val) { }

	[Address(RVA = "0x1A5D960", Offset = "0x1A5D960", Length = "0x3C")]
	[Token(Token = "0x6001045")]
	public void SetRayTracingIntParams(RayTracingShader rayTracingShader, string name, Int32[] values) { }

	[Address(RVA = "0x1A5D99C", Offset = "0x1A5D99C", Length = "0x4")]
	[Token(Token = "0x6001046")]
	public void SetRayTracingIntParams(RayTracingShader rayTracingShader, int nameID, Int32[] values) { }

	[Address(RVA = "0x1A5DACC", Offset = "0x1A5DACC", Length = "0x3C")]
	[Token(Token = "0x600104D")]
	public void SetRayTracingMatrixArrayParam(RayTracingShader rayTracingShader, string name, Matrix4x4[] values) { }

	[Address(RVA = "0x1A5DB08", Offset = "0x1A5DB08", Length = "0x4")]
	[Token(Token = "0x600104E")]
	public void SetRayTracingMatrixArrayParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4[] values) { }

	[Address(RVA = "0x1A5DAA0", Offset = "0x1A5DAA0", Length = "0x2C")]
	[Token(Token = "0x600104C")]
	public void SetRayTracingMatrixParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4 val) { }

	[Address(RVA = "0x1A5DA48", Offset = "0x1A5DA48", Length = "0x58")]
	[Token(Token = "0x600104B")]
	public void SetRayTracingMatrixParam(RayTracingShader rayTracingShader, string name, Matrix4x4 val) { }

	[Address(RVA = "0x1A5D858", Offset = "0x1A5D858", Length = "0x3C")]
	[Token(Token = "0x600103D")]
	public void SetRayTracingTextureParam(RayTracingShader rayTracingShader, string name, RenderTargetIdentifier rt) { }

	[Address(RVA = "0x1A5D894", Offset = "0x1A5D894", Length = "0x4")]
	[Token(Token = "0x600103E")]
	public void SetRayTracingTextureParam(RayTracingShader rayTracingShader, int nameID, RenderTargetIdentifier rt) { }

	[Address(RVA = "0x1A5DA44", Offset = "0x1A5DA44", Length = "0x4")]
	[Token(Token = "0x600104A")]
	public void SetRayTracingVectorArrayParam(RayTracingShader rayTracingShader, int nameID, Vector4[] values) { }

	[Address(RVA = "0x1A5DA08", Offset = "0x1A5DA08", Length = "0x3C")]
	[Token(Token = "0x6001049")]
	public void SetRayTracingVectorArrayParam(RayTracingShader rayTracingShader, string name, Vector4[] values) { }

	[Address(RVA = "0x1A5DA04", Offset = "0x1A5DA04", Length = "0x4")]
	[Token(Token = "0x6001048")]
	public void SetRayTracingVectorParam(RayTracingShader rayTracingShader, int nameID, Vector4 val) { }

	[Address(RVA = "0x1A5D9A0", Offset = "0x1A5D9A0", Length = "0x64")]
	[Token(Token = "0x6001047")]
	public void SetRayTracingVectorParam(RayTracingShader rayTracingShader, string name, Vector4 val) { }

	[Address(RVA = "0x1A5AFB4", Offset = "0x1A5AFB4", Length = "0x398")]
	[Token(Token = "0x6000FE2")]
	public void SetRenderTarget(RenderTargetBinding binding) { }

	[Address(RVA = "0x1A5AB44", Offset = "0x1A5AB44", Length = "0x3BC")]
	[Token(Token = "0x6000FE1")]
	public void SetRenderTarget(RenderTargetBinding binding, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Address(RVA = "0x1A5A784", Offset = "0x1A5A784", Length = "0x1B4")]
	[Token(Token = "0x6000FE0")]
	public void SetRenderTarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Address(RVA = "0x1A5A3F4", Offset = "0x1A5A3F4", Length = "0x198")]
	[Token(Token = "0x6000FDF")]
	public void SetRenderTarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth) { }

	[Address(RVA = "0x1A5A2FC", Offset = "0x1A5A2FC", Length = "0xF8")]
	[Token(Token = "0x6000FDE")]
	public void SetRenderTarget(RenderTargetIdentifier color, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depth, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	[Address(RVA = "0x1A5A1AC", Offset = "0x1A5A1AC", Length = "0x150")]
	[Token(Token = "0x6000FDD")]
	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Address(RVA = "0x1A5A098", Offset = "0x1A5A098", Length = "0x114")]
	[Token(Token = "0x6000FDC")]
	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace) { }

	[Address(RVA = "0x1A59F80", Offset = "0x1A59F80", Length = "0x118")]
	[Token(Token = "0x6000FDB")]
	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel) { }

	[Address(RVA = "0x1A59E64", Offset = "0x1A59E64", Length = "0x80")]
	[Token(Token = "0x6000FDA")]
	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth) { }

	[Address(RVA = "0x1A59D38", Offset = "0x1A59D38", Length = "0x12C")]
	[Token(Token = "0x6000FD9")]
	public void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Address(RVA = "0x1A59C40", Offset = "0x1A59C40", Length = "0xF8")]
	[Token(Token = "0x6000FD8")]
	public void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel, CubemapFace cubemapFace) { }

	[Address(RVA = "0x1A59B54", Offset = "0x1A59B54", Length = "0xEC")]
	[Token(Token = "0x6000FD7")]
	public void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel) { }

	[Address(RVA = "0x1A59A78", Offset = "0x1A59A78", Length = "0xDC")]
	[Token(Token = "0x6000FD6")]
	public void SetRenderTarget(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	[Address(RVA = "0x1A599B4", Offset = "0x1A599B4", Length = "0xC4")]
	[Token(Token = "0x6000FD5")]
	public void SetRenderTarget(RenderTargetIdentifier rt, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction) { }

	[Address(RVA = "0x1A598CC", Offset = "0x1A598CC", Length = "0x64")]
	[Token(Token = "0x6000FD4")]
	public void SetRenderTarget(RenderTargetIdentifier rt) { }

	[Address(RVA = "0x1A59EE4", Offset = "0x1A59EE4", Length = "0x9C")]
	[Token(Token = "0x6000FE6")]
	private void SetRenderTargetColorDepth_Internal(RenderTargetIdentifier color, RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags) { }

	[Address(RVA = "0x1A5B498", Offset = "0x1A5B498", Length = "0x8C")]
	[Token(Token = "0x600112B")]
	private static void SetRenderTargetColorDepth_Internal_Injected(IntPtr _unity_self, in RenderTargetIdentifier color, in RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags) { }

	[Address(RVA = "0x1A5AF00", Offset = "0x1A5AF00", Length = "0xB4")]
	[Token(Token = "0x6000FE8")]
	private void SetRenderTargetColorDepthSubtarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Address(RVA = "0x1A5B5B0", Offset = "0x1A5B5B0", Length = "0xA4")]
	[Token(Token = "0x600112D")]
	private static void SetRenderTargetColorDepthSubtarget_Injected(IntPtr _unity_self, in RenderTargetIdentifier color, in RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Address(RVA = "0x1A5A58C", Offset = "0x1A5A58C", Length = "0x1F8")]
	[Token(Token = "0x6000FE7")]
	private void SetRenderTargetMulti_Internal(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, RenderBufferLoadAction[] colorLoadActions, RenderBufferStoreAction[] colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags) { }

	[Address(RVA = "0x1A5B524", Offset = "0x1A5B524", Length = "0x8C")]
	[Token(Token = "0x600112C")]
	private static void SetRenderTargetMulti_Internal_Injected(IntPtr _unity_self, ref ManagedSpanWrapper colors, in RenderTargetIdentifier depth, ref ManagedSpanWrapper colorLoadActions, ref ManagedSpanWrapper colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags) { }

	[Address(RVA = "0x1A5A938", Offset = "0x1A5A938", Length = "0x20C")]
	[Token(Token = "0x6000FE9")]
	private void SetRenderTargetMultiSubtarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, RenderBufferLoadAction[] colorLoadActions, RenderBufferStoreAction[] colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Address(RVA = "0x1A5B654", Offset = "0x1A5B654", Length = "0xA4")]
	[Token(Token = "0x600112E")]
	private static void SetRenderTargetMultiSubtarget_Injected(IntPtr _unity_self, ref ManagedSpanWrapper colors, in RenderTargetIdentifier depth, ref ManagedSpanWrapper colorLoadActions, ref ManagedSpanWrapper colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Address(RVA = "0x1A59930", Offset = "0x1A59930", Length = "0x84")]
	[Token(Token = "0x6000FE5")]
	private void SetRenderTargetSingle_Internal(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	[Address(RVA = "0x1A5B424", Offset = "0x1A5B424", Length = "0x74")]
	[Token(Token = "0x600112A")]
	private static void SetRenderTargetSingle_Internal_Injected(IntPtr _unity_self, in RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	[Address(RVA = "0x1A6016C", Offset = "0x1A6016C", Length = "0x38")]
	[Token(Token = "0x600109D")]
	public void SetShadowSamplingMode(RenderTargetIdentifier shadowmap, ShadowSamplingMode mode) { }

	[Address(RVA = "0x1A589A8", Offset = "0x1A589A8", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetShadowSamplingMode_Impl", HasExplicitThis = True)]
	[Token(Token = "0x6000FC1")]
	private void SetShadowSamplingMode_Impl(ref RenderTargetIdentifier shadowmap, ShadowSamplingMode mode) { }

	[Address(RVA = "0x1A58A0C", Offset = "0x1A58A0C", Length = "0x54")]
	[Token(Token = "0x6001118")]
	private static void SetShadowSamplingMode_Impl_Injected(IntPtr _unity_self, ref RenderTargetIdentifier shadowmap, ShadowSamplingMode mode) { }

	[Address(RVA = "0x1A601A4", Offset = "0x1A601A4", Length = "0x4")]
	[Token(Token = "0x600109E")]
	public void SetSinglePassStereo(SinglePassStereoMode mode) { }

	[Address(RVA = "0x1A5CB5C", Offset = "0x1A5CB5C", Length = "0x30")]
	[Token(Token = "0x6001005")]
	public void SetupCameraProperties(Camera camera) { }

	[Address(RVA = "0x1A5CA64", Offset = "0x1A5CA64", Length = "0xB4")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetupCameraProperties", HasExplicitThis = True)]
	[Token(Token = "0x6001004")]
	private void SetupCameraProperties_Internal(Camera camera) { }

	[Address(RVA = "0x1A5CB18", Offset = "0x1A5CB18", Length = "0x44")]
	[Token(Token = "0x6001138")]
	private static void SetupCameraProperties_Internal_Injected(IntPtr _unity_self, IntPtr camera) { }

	[Address(RVA = "0x1A55A30", Offset = "0x1A55A30", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetViewport", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000F81")]
	public void SetViewport(Rect pixelRect) { }

	[Address(RVA = "0x1A55A94", Offset = "0x1A55A94", Length = "0x44")]
	[Token(Token = "0x60010EE")]
	private static void SetViewport_Injected(IntPtr _unity_self, in Rect pixelRect) { }

	[Address(RVA = "0x1A57C04", Offset = "0x1A57C04", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetViewProjectionMatrices", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000FB1")]
	public void SetViewProjectionMatrices(Matrix4x4 view, Matrix4x4 proj) { }

	[Address(RVA = "0x1A57C68", Offset = "0x1A57C68", Length = "0x54")]
	[Token(Token = "0x6001108")]
	private static void SetViewProjectionMatrices_Injected(IntPtr _unity_self, in Matrix4x4 view, in Matrix4x4 proj) { }

	[Address(RVA = "0x1A59708", Offset = "0x1A59708", Length = "0x54")]
	[FreeFunction("RenderingCommandBuffer_Bindings::SetWireframe", HasExplicitThis = True)]
	[Token(Token = "0x6000FD1")]
	public void SetWireframe(bool enable) { }

	[Address(RVA = "0x1A5975C", Offset = "0x1A5975C", Length = "0x44")]
	[Token(Token = "0x6001126")]
	private static void SetWireframe_Injected(IntPtr _unity_self, bool enable) { }

	[Address(RVA = "0x1A586C0", Offset = "0x1A586C0", Length = "0x54")]
	[FreeFunction("RenderingCommandBuffer_Bindings::UnmarkLateLatchMatrix", HasExplicitThis = True)]
	[Token(Token = "0x6000FBD")]
	public void UnmarkLateLatchMatrix(CameraLateLatchMatrixType matrixPropertyType) { }

	[Address(RVA = "0x1A58714", Offset = "0x1A58714", Length = "0x44")]
	[Token(Token = "0x6001114")]
	private static void UnmarkLateLatchMatrix_Injected(IntPtr _unity_self, CameraLateLatchMatrixType matrixPropertyType) { }

	[Address(RVA = "0x1A5670C", Offset = "0x1A5670C", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::ValidateAgainstExecutionFlags", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000FB4")]
	private bool ValidateAgainstExecutionFlags(CommandBufferExecutionFlags requiredFlags, CommandBufferExecutionFlags invalidFlags) { }

	[Address(RVA = "0x1A57E0C", Offset = "0x1A57E0C", Length = "0x54")]
	[Token(Token = "0x600110B")]
	private static bool ValidateAgainstExecutionFlags_Injected(IntPtr _unity_self, CommandBufferExecutionFlags requiredFlags, CommandBufferExecutionFlags invalidFlags) { }

	[Address(RVA = "0x1A5CDC8", Offset = "0x1A5CDC8", Length = "0xE4")]
	[Token(Token = "0x600100F")]
	public void WaitOnAsyncGraphicsFence(GraphicsFence fence, SynchronisationStageFlags stage) { }

	[Address(RVA = "0x1A507C4", Offset = "0x1A507C4", Length = "0x64")]
	[FreeFunction("RenderingCommandBuffer_Bindings::WaitOnGPUFence_Internal", HasExplicitThis = True)]
	[Token(Token = "0x6000F42")]
	private void WaitOnGPUFence_Internal(IntPtr fencePtr, SynchronisationStageFlags stage) { }

	[Address(RVA = "0x1A50828", Offset = "0x1A50828", Length = "0x54")]
	[Token(Token = "0x60010AF")]
	private static void WaitOnGPUFence_Internal_Injected(IntPtr _unity_self, IntPtr fencePtr, SynchronisationStageFlags stage) { }

}

