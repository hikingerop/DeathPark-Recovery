namespace UnityEngine.Rendering;

[Token(Token = "0x2000025")]
public class UnsafeCommandBuffer : BaseCommandBuffer, IUnsafeCommandBuffer, IBaseCommandBuffer, IRasterCommandBuffer, IComputeCommandBuffer
{

	[Address(RVA = "0x18DD488", Offset = "0x18DD488", Length = "0x4")]
	[Token(Token = "0x60002D0")]
	internal UnsafeCommandBuffer(CommandBuffer wrapped, RenderGraphPass executingPass, bool isAsync) { }

	[Address(RVA = "0x18E0530", Offset = "0x18E0530", Length = "0x18")]
	[Token(Token = "0x6000305")]
	public override void BeginSample(string name) { }

	[Address(RVA = "0x18E0590", Offset = "0x18E0590", Length = "0x4")]
	[Token(Token = "0x6000309")]
	public override void BeginSample(ProfilerMarker marker) { }

	[Address(RVA = "0x18E0560", Offset = "0x18E0560", Length = "0x18")]
	[Token(Token = "0x6000307")]
	public override void BeginSample(CustomSampler sampler) { }

	[Address(RVA = "0x18E12AC", Offset = "0x18E12AC", Length = "0x18")]
	[Token(Token = "0x600034D")]
	public override void BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure, Vector3 relativeOrigin) { }

	[Address(RVA = "0x18E1294", Offset = "0x18E1294", Length = "0x18")]
	[Token(Token = "0x600034C")]
	public override void BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure) { }

	[Address(RVA = "0x18E0180", Offset = "0x18E0180", Length = "0x18")]
	[Token(Token = "0x60002E3")]
	public override void Clear() { }

	[Address(RVA = "0x18E01E0", Offset = "0x18E01E0", Length = "0x20")]
	[Token(Token = "0x60002E7")]
	public override void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor) { }

	[Address(RVA = "0x18E0200", Offset = "0x18E0200", Length = "0x20")]
	[Token(Token = "0x60002E8")]
	public override void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth) { }

	[Address(RVA = "0x18E0220", Offset = "0x18E0220", Length = "0x20")]
	[Token(Token = "0x60002E9")]
	public override void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth, uint stencil) { }

	[Address(RVA = "0x18E0240", Offset = "0x18E0240", Length = "0x18")]
	[Token(Token = "0x60002EA")]
	public override void ClearRenderTarget(RTClearFlags clearFlags, Color backgroundColor, float depth, uint stencil) { }

	[Address(RVA = "0x18E0258", Offset = "0x18E0258", Length = "0x18")]
	[Token(Token = "0x60002EB")]
	public override void ClearRenderTarget(RTClearFlags clearFlags, Color[] backgroundColors, float depth, uint stencil) { }

	[Address(RVA = "0x18E0620", Offset = "0x18E0620", Length = "0x18")]
	[Token(Token = "0x600030F")]
	public override void ConfigureFoveatedRendering(IntPtr platformData) { }

	[Address(RVA = "0x18E1E6C", Offset = "0x18E1E6C", Length = "0x18")]
	[Token(Token = "0x6000395")]
	public override void CopyCounterValue(ComputeBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x18E1EB4", Offset = "0x18E1EB4", Length = "0x18")]
	[Token(Token = "0x6000398")]
	public override void CopyCounterValue(GraphicsBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x18E1E9C", Offset = "0x18E1E9C", Length = "0x18")]
	[Token(Token = "0x6000397")]
	public override void CopyCounterValue(ComputeBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x18E1E84", Offset = "0x18E1E84", Length = "0x18")]
	[Token(Token = "0x6000396")]
	public override void CopyCounterValue(GraphicsBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x18E03B4", Offset = "0x18E03B4", Length = "0x18")]
	[Token(Token = "0x60002F8")]
	public void DisableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x18E039C", Offset = "0x18E039C", Length = "0x18")]
	[Token(Token = "0x60002F7")]
	public void DisableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x18E03CC", Offset = "0x18E03CC", Length = "0x18")]
	[Token(Token = "0x60002F9")]
	public void DisableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x18E01C8", Offset = "0x18E01C8", Length = "0x18")]
	[Token(Token = "0x60002E6")]
	public override void DisableScissorRect() { }

	[Address(RVA = "0x18E0384", Offset = "0x18E0384", Length = "0x18")]
	[Token(Token = "0x60002F6")]
	public override void DisableShaderKeyword(string keyword) { }

	[Address(RVA = "0x18E1264", Offset = "0x18E1264", Length = "0x18")]
	[Token(Token = "0x600034A")]
	public override void DispatchCompute(ComputeShader computeShader, int kernelIndex, ComputeBuffer indirectBuffer, uint argsOffset) { }

	[Address(RVA = "0x18E127C", Offset = "0x18E127C", Length = "0x18")]
	[Token(Token = "0x600034B")]
	public override void DispatchCompute(ComputeShader computeShader, int kernelIndex, GraphicsBuffer indirectBuffer, uint argsOffset) { }

	[Address(RVA = "0x18E124C", Offset = "0x18E124C", Length = "0x18")]
	[Token(Token = "0x6000349")]
	public override void DispatchCompute(ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	[Address(RVA = "0x18E176C", Offset = "0x18E176C", Length = "0x18")]
	[Token(Token = "0x600036E")]
	public override void DispatchRays(RayTracingShader rayTracingShader, string rayGenName, uint width, uint height, uint depth, Camera camera) { }

	[Address(RVA = "0x18E17FC", Offset = "0x18E17FC", Length = "0x3C")]
	[Token(Token = "0x6000371")]
	public override void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex) { }

	[Address(RVA = "0x18E17C0", Offset = "0x18E17C0", Length = "0x3C")]
	[Token(Token = "0x6000370")]
	public override void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass) { }

	[Address(RVA = "0x18E1838", Offset = "0x18E1838", Length = "0x3C")]
	[Token(Token = "0x6000372")]
	public override void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material) { }

	[Address(RVA = "0x18E1784", Offset = "0x18E1784", Length = "0x3C")]
	[Token(Token = "0x600036F")]
	public override void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18E1D8C", Offset = "0x18E1D8C", Length = "0x18")]
	[Token(Token = "0x600038C")]
	public override void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices) { }

	[Address(RVA = "0x18E1D74", Offset = "0x18E1D74", Length = "0x18")]
	[Token(Token = "0x600038B")]
	public override void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices, int count) { }

	[Address(RVA = "0x18E1D58", Offset = "0x18E1D58", Length = "0x1C")]
	[Token(Token = "0x600038A")]
	public override void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18E1E3C", Offset = "0x18E1E3C", Length = "0x18")]
	[Token(Token = "0x6000393")]
	public override void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs) { }

	[Address(RVA = "0x18E1E24", Offset = "0x18E1E24", Length = "0x18")]
	[Token(Token = "0x6000392")]
	public override void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x18E1E08", Offset = "0x18E1E08", Length = "0x1C")]
	[Token(Token = "0x6000391")]
	public override void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18E1DF0", Offset = "0x18E1DF0", Length = "0x18")]
	[Token(Token = "0x6000390")]
	public override void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs) { }

	[Address(RVA = "0x18E1DD8", Offset = "0x18E1DD8", Length = "0x18")]
	[Token(Token = "0x600038F")]
	public override void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x18E1DBC", Offset = "0x18E1DBC", Length = "0x1C")]
	[Token(Token = "0x600038E")]
	public override void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18E1DA4", Offset = "0x18E1DA4", Length = "0x18")]
	[Token(Token = "0x600038D")]
	public override void DrawMeshInstancedProcedural(Mesh mesh, int submeshIndex, Material material, int shaderPass, int count, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18E1874", Offset = "0x18E1874", Length = "0x1C")]
	[Token(Token = "0x6000373")]
	public override void DrawMultipleMeshes(Matrix4x4[] matrices, Mesh[] meshes, Int32[] subsetIndices, int count, Material material, int shaderPass, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18E1E54", Offset = "0x18E1E54", Length = "0x18")]
	[Token(Token = "0x6000394")]
	public override void DrawOcclusionMesh(RectInt normalizedCamViewport) { }

	[Address(RVA = "0x18E1A08", Offset = "0x18E1A08", Length = "0x3C")]
	[Token(Token = "0x600037C")]
	public override void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount) { }

	[Address(RVA = "0x18E19C8", Offset = "0x18E19C8", Length = "0x40")]
	[Token(Token = "0x600037B")]
	public override void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18E198C", Offset = "0x18E198C", Length = "0x3C")]
	[Token(Token = "0x600037A")]
	public override void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount) { }

	[Address(RVA = "0x18E1950", Offset = "0x18E1950", Length = "0x3C")]
	[Token(Token = "0x6000379")]
	public override void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount) { }

	[Address(RVA = "0x18E1A44", Offset = "0x18E1A44", Length = "0x3C")]
	[Token(Token = "0x600037D")]
	public override void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount) { }

	[Address(RVA = "0x18E1914", Offset = "0x18E1914", Length = "0x3C")]
	[Token(Token = "0x6000378")]
	public override void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18E1C64", Offset = "0x18E1C64", Length = "0x3C")]
	[Token(Token = "0x6000386")]
	public override void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs) { }

	[Address(RVA = "0x18E1CE0", Offset = "0x18E1CE0", Length = "0x3C")]
	[Token(Token = "0x6000388")]
	public override void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x18E1D1C", Offset = "0x18E1D1C", Length = "0x3C")]
	[Token(Token = "0x6000389")]
	public override void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs) { }

	[Address(RVA = "0x18E1CA0", Offset = "0x18E1CA0", Length = "0x40")]
	[Token(Token = "0x6000387")]
	public override void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18E1C28", Offset = "0x18E1C28", Length = "0x3C")]
	[Token(Token = "0x6000385")]
	public override void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x18E1BEC", Offset = "0x18E1BEC", Length = "0x3C")]
	[Token(Token = "0x6000384")]
	public override void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18E1AF8", Offset = "0x18E1AF8", Length = "0x3C")]
	[Token(Token = "0x6000380")]
	public override void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs) { }

	[Address(RVA = "0x18E1B34", Offset = "0x18E1B34", Length = "0x40")]
	[Token(Token = "0x6000381")]
	public override void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18E1B74", Offset = "0x18E1B74", Length = "0x3C")]
	[Token(Token = "0x6000382")]
	public override void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x18E1BB0", Offset = "0x18E1BB0", Length = "0x3C")]
	[Token(Token = "0x6000383")]
	public override void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs) { }

	[Address(RVA = "0x18E1ABC", Offset = "0x18E1ABC", Length = "0x3C")]
	[Token(Token = "0x600037F")]
	public override void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x18E1A80", Offset = "0x18E1A80", Length = "0x3C")]
	[Token(Token = "0x600037E")]
	public override void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18E18A8", Offset = "0x18E18A8", Length = "0x18")]
	[Token(Token = "0x6000375")]
	public override void DrawRenderer(Renderer renderer, Material material, int submeshIndex) { }

	[Address(RVA = "0x18E18C0", Offset = "0x18E18C0", Length = "0x18")]
	[Token(Token = "0x6000376")]
	public override void DrawRenderer(Renderer renderer, Material material) { }

	[Address(RVA = "0x18E1890", Offset = "0x18E1890", Length = "0x18")]
	[Token(Token = "0x6000374")]
	public override void DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass) { }

	[Address(RVA = "0x18E18D8", Offset = "0x18E18D8", Length = "0x3C")]
	[Token(Token = "0x6000377")]
	public override void DrawRendererList(RendererList rendererList) { }

	[Address(RVA = "0x18E036C", Offset = "0x18E036C", Length = "0x18")]
	[Token(Token = "0x60002F5")]
	public void EnableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x18E0354", Offset = "0x18E0354", Length = "0x18")]
	[Token(Token = "0x60002F4")]
	public void EnableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x18E033C", Offset = "0x18E033C", Length = "0x18")]
	[Token(Token = "0x60002F3")]
	public void EnableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x18E01B0", Offset = "0x18E01B0", Length = "0x18")]
	[Token(Token = "0x60002E5")]
	public override void EnableScissorRect(Rect scissor) { }

	[Address(RVA = "0x18E0324", Offset = "0x18E0324", Length = "0x18")]
	[Token(Token = "0x60002F2")]
	public override void EnableShaderKeyword(string keyword) { }

	[Address(RVA = "0x18E0594", Offset = "0x18E0594", Length = "0x4")]
	[Token(Token = "0x600030A")]
	public override void EndSample(ProfilerMarker marker) { }

	[Address(RVA = "0x18E0578", Offset = "0x18E0578", Length = "0x18")]
	[Token(Token = "0x6000308")]
	public override void EndSample(CustomSampler sampler) { }

	[Address(RVA = "0x18E0548", Offset = "0x18E0548", Length = "0x18")]
	[Token(Token = "0x6000306")]
	public override void EndSample(string name) { }

	[Address(RVA = "0x18E0598", Offset = "0x18E0598", Length = "0x3C")]
	[Token(Token = "0x600030B")]
	public override void IncrementUpdateCount(RenderTargetIdentifier dest) { }

	[Address(RVA = "0x18E0AF0", Offset = "0x18E0AF0", Length = "0x18")]
	[Token(Token = "0x600032E")]
	public override void InvokeOnRenderObjectCallbacks() { }

	[Address(RVA = "0x18E249C", Offset = "0x18E249C", Length = "0x50")]
	[Token(Token = "0x60003B8")]
	public override void IssuePluginCustomBlit(IntPtr callback, uint command, RenderTargetIdentifier source, RenderTargetIdentifier dest, uint commandParam, uint commandFlags) { }

	[Address(RVA = "0x18E24EC", Offset = "0x18E24EC", Length = "0x18")]
	[Token(Token = "0x60003B9")]
	public override void IssuePluginCustomTextureUpdateV2(IntPtr callback, Texture targetTexture, uint userData) { }

	[Address(RVA = "0x18E246C", Offset = "0x18E246C", Length = "0x18")]
	[Token(Token = "0x60003B6")]
	public override void IssuePluginEvent(IntPtr callback, int eventID) { }

	[Address(RVA = "0x18E2484", Offset = "0x18E2484", Length = "0x18")]
	[Token(Token = "0x60003B7")]
	public override void IssuePluginEventAndData(IntPtr callback, int eventID, IntPtr data) { }

	[Address(RVA = "0x18E0500", Offset = "0x18E0500", Length = "0x18")]
	[Token(Token = "0x6000303")]
	public override void MarkLateLatchMatrixShaderPropertyID(CameraLateLatchMatrixType matrixPropertyType, int shaderPropertyID) { }

	[Address(RVA = "0xF5D5AC", Offset = "0xF5D5AC", Length = "0x78")]
	[Token(Token = "0x60002D8")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, int mipIndex, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF5D69C", Offset = "0xF5D69C", Length = "0xB4")]
	[Token(Token = "0x60002D9")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF5D44C", Offset = "0xF5D44C", Length = "0x70")]
	[Token(Token = "0x60002D6")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, int mipIndex, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF5D3EC", Offset = "0xF5D3EC", Length = "0x60")]
	[Token(Token = "0x60002D5")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF5D804", Offset = "0xF5D804", Length = "0xB4")]
	[Token(Token = "0x60002DA")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF5D32C", Offset = "0xF5D32C", Length = "0x60")]
	[Token(Token = "0x60002D1")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, ComputeBuffer src, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF5D4BC", Offset = "0xF5D4BC", Length = "0x78")]
	[Token(Token = "0x60002D2")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, ComputeBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF5D38C", Offset = "0xF5D38C", Length = "0x60")]
	[Token(Token = "0x60002D3")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, GraphicsBuffer src, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF5D534", Offset = "0xF5D534", Length = "0x78")]
	[Token(Token = "0x60002D4")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, GraphicsBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF5D750", Offset = "0xF5D750", Length = "0xB4")]
	[Token(Token = "0x60002DB")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0xF5D624", Offset = "0xF5D624", Length = "0x78")]
	[Token(Token = "0x60002D7")]
	public void RequestAsyncReadbackIntoNativeArray(ref NativeArray<T>& output, Texture src, int mipIndex, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0x18E0AC0", Offset = "0x18E0AC0", Length = "0x18")]
	[Token(Token = "0x600032C")]
	public override void SetBufferCounterValue(GraphicsBuffer buffer, uint counterValue) { }

	[Address(RVA = "0x18E0A78", Offset = "0x18E0A78", Length = "0x18")]
	[Token(Token = "0x6000325")]
	public override void SetBufferCounterValue(ComputeBuffer buffer, uint counterValue) { }

	[Address(RVA = "0xF5DB28", Offset = "0xF5DB28", Length = "0x78")]
	[Token(Token = "0x600032A")]
	public override void SetBufferData(GraphicsBuffer buffer, List<T> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0x18E0A48", Offset = "0x18E0A48", Length = "0x18")]
	[Token(Token = "0x600031F")]
	public override void SetBufferData(ComputeBuffer buffer, Array data) { }

	[Address(RVA = "0xF5DBA0", Offset = "0xF5DBA0", Length = "0x88")]
	[Token(Token = "0x600032B")]
	public override void SetBufferData(GraphicsBuffer buffer, NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0xF5D910", Offset = "0xF5D910", Length = "0x60")]
	[Token(Token = "0x6000321")]
	public override void SetBufferData(ComputeBuffer buffer, NativeArray<T> data) { }

	[Address(RVA = "0x18E0A60", Offset = "0x18E0A60", Length = "0x18")]
	[Token(Token = "0x6000322")]
	public override void SetBufferData(ComputeBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0xF5DA28", Offset = "0xF5DA28", Length = "0x78")]
	[Token(Token = "0x6000323")]
	public override void SetBufferData(ComputeBuffer buffer, List<T> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0xF5DAA0", Offset = "0xF5DAA0", Length = "0x88")]
	[Token(Token = "0x6000324")]
	public override void SetBufferData(ComputeBuffer buffer, NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0xF5D8B8", Offset = "0xF5D8B8", Length = "0x58")]
	[Token(Token = "0x6000320")]
	public override void SetBufferData(ComputeBuffer buffer, List<T> data) { }

	[Address(RVA = "0xF5D970", Offset = "0xF5D970", Length = "0x58")]
	[Token(Token = "0x6000327")]
	public override void SetBufferData(GraphicsBuffer buffer, List<T> data) { }

	[Address(RVA = "0xF5D9C8", Offset = "0xF5D9C8", Length = "0x60")]
	[Token(Token = "0x6000328")]
	public override void SetBufferData(GraphicsBuffer buffer, NativeArray<T> data) { }

	[Address(RVA = "0x18E0AA8", Offset = "0x18E0AA8", Length = "0x18")]
	[Token(Token = "0x6000329")]
	public override void SetBufferData(GraphicsBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0x18E0A90", Offset = "0x18E0A90", Length = "0x18")]
	[Token(Token = "0x6000326")]
	public override void SetBufferData(GraphicsBuffer buffer, Array data) { }

	[Address(RVA = "0x18E11D4", Offset = "0x18E11D4", Length = "0x18")]
	[Token(Token = "0x6000344")]
	public override void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, GraphicsBuffer buffer) { }

	[Address(RVA = "0x18E11BC", Offset = "0x18E11BC", Length = "0x18")]
	[Token(Token = "0x6000343")]
	public override void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	[Address(RVA = "0x18E11A0", Offset = "0x18E11A0", Length = "0x1C")]
	[Token(Token = "0x6000342")]
	public override void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x18E1184", Offset = "0x18E1184", Length = "0x1C")]
	[Token(Token = "0x6000341")]
	public override void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x18E116C", Offset = "0x18E116C", Length = "0x18")]
	[Token(Token = "0x6000340")]
	public override void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, ComputeBuffer buffer) { }

	[Address(RVA = "0x18E1154", Offset = "0x18E1154", Length = "0x18")]
	[Token(Token = "0x600033F")]
	public override void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, ComputeBuffer buffer) { }

	[Address(RVA = "0x18E11EC", Offset = "0x18E11EC", Length = "0x18")]
	[Token(Token = "0x6000345")]
	public override void SetComputeConstantBufferParam(ComputeShader computeShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18E121C", Offset = "0x18E121C", Length = "0x18")]
	[Token(Token = "0x6000347")]
	public override void SetComputeConstantBufferParam(ComputeShader computeShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18E1204", Offset = "0x18E1204", Length = "0x18")]
	[Token(Token = "0x6000346")]
	public override void SetComputeConstantBufferParam(ComputeShader computeShader, string name, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18E1234", Offset = "0x18E1234", Length = "0x18")]
	[Token(Token = "0x6000348")]
	public override void SetComputeConstantBufferParam(ComputeShader computeShader, string name, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18E0B08", Offset = "0x18E0B08", Length = "0x18")]
	[Token(Token = "0x600032F")]
	public override void SetComputeFloatParam(ComputeShader computeShader, string name, float val) { }

	[Address(RVA = "0x18E00CC", Offset = "0x18E00CC", Length = "0x18")]
	[Token(Token = "0x60002DD")]
	public override void SetComputeFloatParam(ComputeShader computeShader, int nameID, float val) { }

	[Address(RVA = "0x18E0BD4", Offset = "0x18E0BD4", Length = "0x18")]
	[Token(Token = "0x6000336")]
	public override void SetComputeFloatParams(ComputeShader computeShader, int nameID, Single[] values) { }

	[Address(RVA = "0x18E0BBC", Offset = "0x18E0BBC", Length = "0x18")]
	[Token(Token = "0x6000335")]
	public override void SetComputeFloatParams(ComputeShader computeShader, string name, Single[] values) { }

	[Address(RVA = "0x18E00E4", Offset = "0x18E00E4", Length = "0x18")]
	[Token(Token = "0x60002DE")]
	public override void SetComputeIntParam(ComputeShader computeShader, int nameID, int val) { }

	[Address(RVA = "0x18E0B20", Offset = "0x18E0B20", Length = "0x18")]
	[Token(Token = "0x6000330")]
	public override void SetComputeIntParam(ComputeShader computeShader, string name, int val) { }

	[Address(RVA = "0x18E0C04", Offset = "0x18E0C04", Length = "0x18")]
	[Token(Token = "0x6000338")]
	public override void SetComputeIntParams(ComputeShader computeShader, int nameID, Int32[] values) { }

	[Address(RVA = "0x18E0BEC", Offset = "0x18E0BEC", Length = "0x18")]
	[Token(Token = "0x6000337")]
	public override void SetComputeIntParams(ComputeShader computeShader, string name, Int32[] values) { }

	[Address(RVA = "0x18E0BA4", Offset = "0x18E0BA4", Length = "0x18")]
	[Token(Token = "0x6000334")]
	public override void SetComputeMatrixArrayParam(ComputeShader computeShader, string name, Matrix4x4[] values) { }

	[Address(RVA = "0x18E0168", Offset = "0x18E0168", Length = "0x18")]
	[Token(Token = "0x60002E2")]
	public override void SetComputeMatrixArrayParam(ComputeShader computeShader, int nameID, Matrix4x4[] values) { }

	[Address(RVA = "0x18E0B68", Offset = "0x18E0B68", Length = "0x3C")]
	[Token(Token = "0x6000333")]
	public override void SetComputeMatrixParam(ComputeShader computeShader, string name, Matrix4x4 val) { }

	[Address(RVA = "0x18E012C", Offset = "0x18E012C", Length = "0x3C")]
	[Token(Token = "0x60002E1")]
	public override void SetComputeMatrixParam(ComputeShader computeShader, int nameID, Matrix4x4 val) { }

	[Address(RVA = "0x18E1068", Offset = "0x18E1068", Length = "0xEC")]
	[Token(Token = "0x600033E")]
	public override void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, TextureHandle rt, int mipLevel, RenderTextureSubElement element) { }

	[Address(RVA = "0x18E0F7C", Offset = "0x18E0F7C", Length = "0xEC")]
	[Token(Token = "0x600033D")]
	public override void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, TextureHandle rt, int mipLevel, RenderTextureSubElement element) { }

	[Address(RVA = "0x18E0EA0", Offset = "0x18E0EA0", Length = "0xDC")]
	[Token(Token = "0x600033C")]
	public override void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, TextureHandle rt, int mipLevel) { }

	[Address(RVA = "0x18E0CF0", Offset = "0x18E0CF0", Length = "0xD4")]
	[Token(Token = "0x600033A")]
	public override void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, TextureHandle rt) { }

	[Address(RVA = "0x18E0C1C", Offset = "0x18E0C1C", Length = "0xD4")]
	[Token(Token = "0x6000339")]
	public override void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, TextureHandle rt) { }

	[Address(RVA = "0x18E0DC4", Offset = "0x18E0DC4", Length = "0xDC")]
	[Token(Token = "0x600033B")]
	public override void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, TextureHandle rt, int mipLevel) { }

	[Address(RVA = "0x18E0114", Offset = "0x18E0114", Length = "0x18")]
	[Token(Token = "0x60002E0")]
	public override void SetComputeVectorArrayParam(ComputeShader computeShader, int nameID, Vector4[] values) { }

	[Address(RVA = "0x18E0B50", Offset = "0x18E0B50", Length = "0x18")]
	[Token(Token = "0x6000332")]
	public override void SetComputeVectorArrayParam(ComputeShader computeShader, string name, Vector4[] values) { }

	[Address(RVA = "0x18E0B38", Offset = "0x18E0B38", Length = "0x18")]
	[Token(Token = "0x6000331")]
	public override void SetComputeVectorParam(ComputeShader computeShader, string name, Vector4 val) { }

	[Address(RVA = "0x18E00FC", Offset = "0x18E00FC", Length = "0x18")]
	[Token(Token = "0x60002DF")]
	public override void SetComputeVectorParam(ComputeShader computeShader, int nameID, Vector4 val) { }

	[Address(RVA = "0x18E05EC", Offset = "0x18E05EC", Length = "0x18")]
	[Token(Token = "0x600030D")]
	public override void SetFoveatedRenderingMode(FoveatedRenderingMode foveatedRenderingMode) { }

	[Address(RVA = "0x18E2388", Offset = "0x18E2388", Length = "0x18")]
	[Token(Token = "0x60003AE")]
	public override void SetGlobalBuffer(string name, GraphicsBuffer value) { }

	[Address(RVA = "0x18E2370", Offset = "0x18E2370", Length = "0x18")]
	[Token(Token = "0x60003AD")]
	public override void SetGlobalBuffer(int nameID, ComputeBuffer value) { }

	[Address(RVA = "0x18E2358", Offset = "0x18E2358", Length = "0x18")]
	[Token(Token = "0x60003AC")]
	public override void SetGlobalBuffer(string name, ComputeBuffer value) { }

	[Address(RVA = "0x18E23A0", Offset = "0x18E23A0", Length = "0x18")]
	[Token(Token = "0x60003AF")]
	public override void SetGlobalBuffer(int nameID, GraphicsBuffer value) { }

	[Address(RVA = "0x18E02D0", Offset = "0x18E02D0", Length = "0x18")]
	[Token(Token = "0x60002F0")]
	public override void SetGlobalColor(int nameID, Color value) { }

	[Address(RVA = "0x18E1F2C", Offset = "0x18E1F2C", Length = "0x18")]
	[Token(Token = "0x600039D")]
	public override void SetGlobalColor(string name, Color value) { }

	[Address(RVA = "0x18E23B8", Offset = "0x18E23B8", Length = "0x18")]
	[Token(Token = "0x60003B0")]
	public override void SetGlobalConstantBuffer(ComputeBuffer buffer, int nameID, int offset, int size) { }

	[Address(RVA = "0x18E2400", Offset = "0x18E2400", Length = "0x18")]
	[Token(Token = "0x60003B3")]
	public override void SetGlobalConstantBuffer(GraphicsBuffer buffer, string name, int offset, int size) { }

	[Address(RVA = "0x18E23D0", Offset = "0x18E23D0", Length = "0x18")]
	[Token(Token = "0x60003B1")]
	public override void SetGlobalConstantBuffer(ComputeBuffer buffer, string name, int offset, int size) { }

	[Address(RVA = "0x18E23E8", Offset = "0x18E23E8", Length = "0x18")]
	[Token(Token = "0x60003B2")]
	public override void SetGlobalConstantBuffer(GraphicsBuffer buffer, int nameID, int offset, int size) { }

	[Address(RVA = "0x18E0488", Offset = "0x18E0488", Length = "0x18")]
	[Token(Token = "0x60002FE")]
	public override void SetGlobalDepthBias(float bias, float slopeBias) { }

	[Address(RVA = "0x18E0270", Offset = "0x18E0270", Length = "0x18")]
	[Token(Token = "0x60002EC")]
	public override void SetGlobalFloat(int nameID, float value) { }

	[Address(RVA = "0x18E1ECC", Offset = "0x18E1ECC", Length = "0x18")]
	[Token(Token = "0x6000399")]
	public override void SetGlobalFloat(string name, float value) { }

	[Address(RVA = "0x18E1F80", Offset = "0x18E1F80", Length = "0x18")]
	[Token(Token = "0x600039F")]
	public override void SetGlobalFloatArray(string propertyName, List<Single> values) { }

	[Address(RVA = "0x18E1F98", Offset = "0x18E1F98", Length = "0x18")]
	[Token(Token = "0x60003A0")]
	public override void SetGlobalFloatArray(int nameID, List<Single> values) { }

	[Address(RVA = "0x18E1FB0", Offset = "0x18E1FB0", Length = "0x18")]
	[Token(Token = "0x60003A1")]
	public override void SetGlobalFloatArray(string propertyName, Single[] values) { }

	[Address(RVA = "0x18E04A0", Offset = "0x18E04A0", Length = "0x18")]
	[Token(Token = "0x60002FF")]
	public override void SetGlobalFloatArray(int nameID, Single[] values) { }

	[Address(RVA = "0x18E1EE4", Offset = "0x18E1EE4", Length = "0x18")]
	[Token(Token = "0x600039A")]
	public override void SetGlobalInt(string name, int value) { }

	[Address(RVA = "0x18E0288", Offset = "0x18E0288", Length = "0x18")]
	[Token(Token = "0x60002ED")]
	public override void SetGlobalInt(int nameID, int value) { }

	[Address(RVA = "0x18E1EFC", Offset = "0x18E1EFC", Length = "0x18")]
	[Token(Token = "0x600039B")]
	public override void SetGlobalInteger(string name, int value) { }

	[Address(RVA = "0x18E02A0", Offset = "0x18E02A0", Length = "0x18")]
	[Token(Token = "0x60002EE")]
	public override void SetGlobalInteger(int nameID, int value) { }

	[Address(RVA = "0x18E02E8", Offset = "0x18E02E8", Length = "0x3C")]
	[Token(Token = "0x60002F1")]
	public override void SetGlobalMatrix(int nameID, Matrix4x4 value) { }

	[Address(RVA = "0x18E1F44", Offset = "0x18E1F44", Length = "0x3C")]
	[Token(Token = "0x600039E")]
	public override void SetGlobalMatrix(string name, Matrix4x4 value) { }

	[Address(RVA = "0x18E2028", Offset = "0x18E2028", Length = "0x18")]
	[Token(Token = "0x60003A6")]
	public override void SetGlobalMatrixArray(int nameID, List<Matrix4x4> values) { }

	[Address(RVA = "0x18E2010", Offset = "0x18E2010", Length = "0x18")]
	[Token(Token = "0x60003A5")]
	public override void SetGlobalMatrixArray(string propertyName, List<Matrix4x4> values) { }

	[Address(RVA = "0x18E2040", Offset = "0x18E2040", Length = "0x18")]
	[Token(Token = "0x60003A7")]
	public override void SetGlobalMatrixArray(string propertyName, Matrix4x4[] values) { }

	[Address(RVA = "0x18E04D0", Offset = "0x18E04D0", Length = "0x18")]
	[Token(Token = "0x6000301")]
	public override void SetGlobalMatrixArray(int nameID, Matrix4x4[] values) { }

	[Address(RVA = "0x18E2294", Offset = "0x18E2294", Length = "0xC4")]
	[Token(Token = "0x60003AB")]
	public override void SetGlobalTexture(int nameID, TextureHandle value, RenderTextureSubElement element) { }

	[Address(RVA = "0x18E21D0", Offset = "0x18E21D0", Length = "0xC4")]
	[Token(Token = "0x60003AA")]
	public override void SetGlobalTexture(string name, TextureHandle value, RenderTextureSubElement element) { }

	[Address(RVA = "0x18E2114", Offset = "0x18E2114", Length = "0xBC")]
	[Token(Token = "0x60003A9")]
	public override void SetGlobalTexture(int nameID, TextureHandle value) { }

	[Address(RVA = "0x18E2058", Offset = "0x18E2058", Length = "0xBC")]
	[Token(Token = "0x60003A8")]
	public override void SetGlobalTexture(string name, TextureHandle value) { }

	[Address(RVA = "0x18E02B8", Offset = "0x18E02B8", Length = "0x18")]
	[Token(Token = "0x60002EF")]
	public override void SetGlobalVector(int nameID, Vector4 value) { }

	[Address(RVA = "0x18E1F14", Offset = "0x18E1F14", Length = "0x18")]
	[Token(Token = "0x600039C")]
	public override void SetGlobalVector(string name, Vector4 value) { }

	[Address(RVA = "0x18E1FF8", Offset = "0x18E1FF8", Length = "0x18")]
	[Token(Token = "0x60003A4")]
	public override void SetGlobalVectorArray(string propertyName, Vector4[] values) { }

	[Address(RVA = "0x18E04B8", Offset = "0x18E04B8", Length = "0x18")]
	[Token(Token = "0x6000300")]
	public override void SetGlobalVectorArray(int nameID, Vector4[] values) { }

	[Address(RVA = "0x18E1FE0", Offset = "0x18E1FE0", Length = "0x18")]
	[Token(Token = "0x60003A3")]
	public override void SetGlobalVectorArray(int nameID, List<Vector4> values) { }

	[Address(RVA = "0x18E1FC8", Offset = "0x18E1FC8", Length = "0x18")]
	[Token(Token = "0x60003A2")]
	public override void SetGlobalVectorArray(string propertyName, List<Vector4> values) { }

	[Address(RVA = "0x18E05D4", Offset = "0x18E05D4", Length = "0x18")]
	[Token(Token = "0x600030C")]
	public override void SetInstanceMultiplier(uint multiplier) { }

	[Address(RVA = "0x18E00B0", Offset = "0x18E00B0", Length = "0x1C")]
	[Token(Token = "0x60002DC")]
	public override void SetInvertCulling(bool invertCulling) { }

	[Address(RVA = "0x18E03E4", Offset = "0x18E03E4", Length = "0x1C")]
	[Token(Token = "0x60002FA")]
	public void SetKeyword(in GlobalKeyword keyword, bool value) { }

	[Address(RVA = "0x18E0400", Offset = "0x18E0400", Length = "0x1C")]
	[Token(Token = "0x60002FB")]
	public void SetKeyword(Material material, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x18E041C", Offset = "0x18E041C", Length = "0x1C")]
	[Token(Token = "0x60002FC")]
	public void SetKeyword(ComputeShader computeShader, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x18E04E8", Offset = "0x18E04E8", Length = "0x18")]
	[Token(Token = "0x6000302")]
	public override void SetLateLatchProjectionMatrices(Matrix4x4[] projectionMat) { }

	[Address(RVA = "0x18E130C", Offset = "0x18E130C", Length = "0x18")]
	[Token(Token = "0x6000351")]
	public override void SetRayTracingAccelerationStructure(ComputeShader computeShader, int kernelIndex, int nameID, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Address(RVA = "0x18E12F4", Offset = "0x18E12F4", Length = "0x18")]
	[Token(Token = "0x6000350")]
	public override void SetRayTracingAccelerationStructure(ComputeShader computeShader, int kernelIndex, string name, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Address(RVA = "0x18E12C4", Offset = "0x18E12C4", Length = "0x18")]
	[Token(Token = "0x600034E")]
	public override void SetRayTracingAccelerationStructure(RayTracingShader rayTracingShader, string name, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Address(RVA = "0x18E12DC", Offset = "0x18E12DC", Length = "0x18")]
	[Token(Token = "0x600034F")]
	public override void SetRayTracingAccelerationStructure(RayTracingShader rayTracingShader, int nameID, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Address(RVA = "0x18E136C", Offset = "0x18E136C", Length = "0x18")]
	[Token(Token = "0x6000355")]
	public override void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer) { }

	[Address(RVA = "0x18E1384", Offset = "0x18E1384", Length = "0x1C")]
	[Token(Token = "0x6000356")]
	public override void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x18E1324", Offset = "0x18E1324", Length = "0x18")]
	[Token(Token = "0x6000352")]
	public override void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, ComputeBuffer buffer) { }

	[Address(RVA = "0x18E133C", Offset = "0x18E133C", Length = "0x18")]
	[Token(Token = "0x6000353")]
	public override void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer) { }

	[Address(RVA = "0x18E1354", Offset = "0x18E1354", Length = "0x18")]
	[Token(Token = "0x6000354")]
	public override void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBuffer buffer) { }

	[Address(RVA = "0x18E13A0", Offset = "0x18E13A0", Length = "0x1C")]
	[Token(Token = "0x6000357")]
	public override void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x18E13D4", Offset = "0x18E13D4", Length = "0x18")]
	[Token(Token = "0x6000359")]
	public override void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, string name, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18E13EC", Offset = "0x18E13EC", Length = "0x18")]
	[Token(Token = "0x600035A")]
	public override void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18E1404", Offset = "0x18E1404", Length = "0x18")]
	[Token(Token = "0x600035B")]
	public override void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18E13BC", Offset = "0x18E13BC", Length = "0x18")]
	[Token(Token = "0x6000358")]
	public override void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18E15BC", Offset = "0x18E15BC", Length = "0x18")]
	[Token(Token = "0x600035F")]
	public override void SetRayTracingFloatParam(RayTracingShader rayTracingShader, int nameID, float val) { }

	[Address(RVA = "0x18E15A4", Offset = "0x18E15A4", Length = "0x18")]
	[Token(Token = "0x600035E")]
	public override void SetRayTracingFloatParam(RayTracingShader rayTracingShader, string name, float val) { }

	[Address(RVA = "0x18E15EC", Offset = "0x18E15EC", Length = "0x18")]
	[Token(Token = "0x6000361")]
	public override void SetRayTracingFloatParams(RayTracingShader rayTracingShader, int nameID, Single[] values) { }

	[Address(RVA = "0x18E15D4", Offset = "0x18E15D4", Length = "0x18")]
	[Token(Token = "0x6000360")]
	public override void SetRayTracingFloatParams(RayTracingShader rayTracingShader, string name, Single[] values) { }

	[Address(RVA = "0x18E161C", Offset = "0x18E161C", Length = "0x18")]
	[Token(Token = "0x6000363")]
	public override void SetRayTracingIntParam(RayTracingShader rayTracingShader, int nameID, int val) { }

	[Address(RVA = "0x18E1604", Offset = "0x18E1604", Length = "0x18")]
	[Token(Token = "0x6000362")]
	public override void SetRayTracingIntParam(RayTracingShader rayTracingShader, string name, int val) { }

	[Address(RVA = "0x18E164C", Offset = "0x18E164C", Length = "0x18")]
	[Token(Token = "0x6000365")]
	public override void SetRayTracingIntParams(RayTracingShader rayTracingShader, int nameID, Int32[] values) { }

	[Address(RVA = "0x18E1634", Offset = "0x18E1634", Length = "0x18")]
	[Token(Token = "0x6000364")]
	public override void SetRayTracingIntParams(RayTracingShader rayTracingShader, string name, Int32[] values) { }

	[Address(RVA = "0x18E1754", Offset = "0x18E1754", Length = "0x18")]
	[Token(Token = "0x600036D")]
	public override void SetRayTracingMatrixArrayParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4[] values) { }

	[Address(RVA = "0x18E173C", Offset = "0x18E173C", Length = "0x18")]
	[Token(Token = "0x600036C")]
	public override void SetRayTracingMatrixArrayParam(RayTracingShader rayTracingShader, string name, Matrix4x4[] values) { }

	[Address(RVA = "0x18E16C4", Offset = "0x18E16C4", Length = "0x3C")]
	[Token(Token = "0x600036A")]
	public override void SetRayTracingMatrixParam(RayTracingShader rayTracingShader, string name, Matrix4x4 val) { }

	[Address(RVA = "0x18E1700", Offset = "0x18E1700", Length = "0x3C")]
	[Token(Token = "0x600036B")]
	public override void SetRayTracingMatrixParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4 val) { }

	[Address(RVA = "0x18E14E0", Offset = "0x18E14E0", Length = "0xC4")]
	[Token(Token = "0x600035D")]
	public override void SetRayTracingTextureParam(RayTracingShader rayTracingShader, int nameID, TextureHandle rt) { }

	[Address(RVA = "0x18E141C", Offset = "0x18E141C", Length = "0xC4")]
	[Token(Token = "0x600035C")]
	public override void SetRayTracingTextureParam(RayTracingShader rayTracingShader, string name, TextureHandle rt) { }

	[Address(RVA = "0x18E1694", Offset = "0x18E1694", Length = "0x18")]
	[Token(Token = "0x6000368")]
	public override void SetRayTracingVectorArrayParam(RayTracingShader rayTracingShader, string name, Vector4[] values) { }

	[Address(RVA = "0x18E16AC", Offset = "0x18E16AC", Length = "0x18")]
	[Token(Token = "0x6000369")]
	public override void SetRayTracingVectorArrayParam(RayTracingShader rayTracingShader, int nameID, Vector4[] values) { }

	[Address(RVA = "0x18E1664", Offset = "0x18E1664", Length = "0x18")]
	[Token(Token = "0x6000366")]
	public override void SetRayTracingVectorParam(RayTracingShader rayTracingShader, string name, Vector4 val) { }

	[Address(RVA = "0x18E167C", Offset = "0x18E167C", Length = "0x18")]
	[Token(Token = "0x6000367")]
	public override void SetRayTracingVectorParam(RayTracingShader rayTracingShader, int nameID, Vector4 val) { }

	[Address(RVA = "0x18E0638", Offset = "0x18E0638", Length = "0x3C")]
	[Token(Token = "0x6000310")]
	public override void SetRenderTarget(RenderTargetIdentifier rt) { }

	[Address(RVA = "0x18E0674", Offset = "0x18E0674", Length = "0x3C")]
	[Token(Token = "0x6000311")]
	public override void SetRenderTarget(RenderTargetIdentifier rt, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction) { }

	[Address(RVA = "0x18E06B0", Offset = "0x18E06B0", Length = "0x3C")]
	[Token(Token = "0x6000312")]
	public override void SetRenderTarget(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	[Address(RVA = "0x18E06EC", Offset = "0x18E06EC", Length = "0x3C")]
	[Token(Token = "0x6000313")]
	public override void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel) { }

	[Address(RVA = "0x18E0728", Offset = "0x18E0728", Length = "0x3C")]
	[Token(Token = "0x6000314")]
	public override void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel, CubemapFace cubemapFace) { }

	[Address(RVA = "0x18E0764", Offset = "0x18E0764", Length = "0x3C")]
	[Token(Token = "0x6000315")]
	public override void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Address(RVA = "0x18E07A0", Offset = "0x18E07A0", Length = "0x50")]
	[Token(Token = "0x6000316")]
	public override void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth) { }

	[Address(RVA = "0x18E07F0", Offset = "0x18E07F0", Length = "0x50")]
	[Token(Token = "0x6000317")]
	public override void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel) { }

	[Address(RVA = "0x18E0930", Offset = "0x18E0930", Length = "0x3C")]
	[Token(Token = "0x600031B")]
	public override void SetRenderTarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth) { }

	[Address(RVA = "0x18E0890", Offset = "0x18E0890", Length = "0x50")]
	[Token(Token = "0x6000319")]
	public override void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Address(RVA = "0x18E08E0", Offset = "0x18E08E0", Length = "0x50")]
	[Token(Token = "0x600031A")]
	public override void SetRenderTarget(RenderTargetIdentifier color, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depth, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	[Address(RVA = "0x18E096C", Offset = "0x18E096C", Length = "0x3C")]
	[Token(Token = "0x600031C")]
	public override void SetRenderTarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Address(RVA = "0x18E09A8", Offset = "0x18E09A8", Length = "0x64")]
	[Token(Token = "0x600031D")]
	public override void SetRenderTarget(RenderTargetBinding binding, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Address(RVA = "0x18E0A0C", Offset = "0x18E0A0C", Length = "0x3C")]
	[Token(Token = "0x600031E")]
	public override void SetRenderTarget(RenderTargetBinding binding) { }

	[Address(RVA = "0x18E0840", Offset = "0x18E0840", Length = "0x50")]
	[Token(Token = "0x6000318")]
	public override void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace) { }

	[Address(RVA = "0x18E2418", Offset = "0x18E2418", Length = "0x3C")]
	[Token(Token = "0x60003B4")]
	public override void SetShadowSamplingMode(RenderTargetIdentifier shadowmap, ShadowSamplingMode mode) { }

	[Address(RVA = "0x18E2454", Offset = "0x18E2454", Length = "0x18")]
	[Token(Token = "0x60003B5")]
	public override void SetSinglePassStereo(SinglePassStereoMode mode) { }

	[Address(RVA = "0x18E0AD8", Offset = "0x18E0AD8", Length = "0x18")]
	[Token(Token = "0x600032D")]
	public override void SetupCameraProperties(Camera camera) { }

	[Address(RVA = "0x18E0198", Offset = "0x18E0198", Length = "0x18")]
	[Token(Token = "0x60002E4")]
	public override void SetViewport(Rect pixelRect) { }

	[Address(RVA = "0x18E0438", Offset = "0x18E0438", Length = "0x50")]
	[Token(Token = "0x60002FD")]
	public override void SetViewProjectionMatrices(Matrix4x4 view, Matrix4x4 proj) { }

	[Address(RVA = "0x18E0604", Offset = "0x18E0604", Length = "0x1C")]
	[Token(Token = "0x600030E")]
	public override void SetWireframe(bool enable) { }

	[Address(RVA = "0x18E254C", Offset = "0x18E254C", Length = "0x18")]
	[Token(Token = "0x60003BD")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.DisableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x18E2564", Offset = "0x18E2564", Length = "0x18")]
	[Token(Token = "0x60003BE")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.DisableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x18E257C", Offset = "0x18E257C", Length = "0x18")]
	[Token(Token = "0x60003BF")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.DisableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x18E2504", Offset = "0x18E2504", Length = "0x18")]
	[Token(Token = "0x60003BA")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.EnableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x18E251C", Offset = "0x18E251C", Length = "0x18")]
	[Token(Token = "0x60003BB")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.EnableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x18E2534", Offset = "0x18E2534", Length = "0x18")]
	[Token(Token = "0x60003BC")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.EnableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x18E2594", Offset = "0x18E2594", Length = "0x1C")]
	[Token(Token = "0x60003C0")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.SetKeyword(in GlobalKeyword keyword, bool value) { }

	[Address(RVA = "0x18E25B0", Offset = "0x18E25B0", Length = "0x1C")]
	[Token(Token = "0x60003C1")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.SetKeyword(Material material, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x18E25CC", Offset = "0x18E25CC", Length = "0x1C")]
	[Token(Token = "0x60003C2")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.SetKeyword(ComputeShader computeShader, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x18E0518", Offset = "0x18E0518", Length = "0x18")]
	[Token(Token = "0x6000304")]
	public override void UnmarkLateLatchMatrix(CameraLateLatchMatrixType matrixPropertyType) { }

}

