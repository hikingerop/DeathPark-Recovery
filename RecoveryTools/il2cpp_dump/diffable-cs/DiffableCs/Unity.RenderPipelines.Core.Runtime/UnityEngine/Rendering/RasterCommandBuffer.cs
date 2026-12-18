namespace UnityEngine.Rendering;

[Token(Token = "0x2000024")]
public class RasterCommandBuffer : BaseCommandBuffer, IRasterCommandBuffer, IBaseCommandBuffer
{

	[Address(RVA = "0x18DD480", Offset = "0x18DD480", Length = "0x4")]
	[Token(Token = "0x6000250")]
	internal RasterCommandBuffer(CommandBuffer wrapped, RenderGraphPass executingPass, bool isAsync) { }

	[Address(RVA = "0x18DF1D4", Offset = "0x18DF1D4", Length = "0x4")]
	[Token(Token = "0x6000277")]
	public override void BeginSample(ProfilerMarker marker) { }

	[Address(RVA = "0x18DF1A4", Offset = "0x18DF1A4", Length = "0x18")]
	[Token(Token = "0x6000275")]
	public override void BeginSample(CustomSampler sampler) { }

	[Address(RVA = "0x18DF174", Offset = "0x18DF174", Length = "0x18")]
	[Token(Token = "0x6000273")]
	public override void BeginSample(string name) { }

	[Address(RVA = "0x18DEE24", Offset = "0x18DEE24", Length = "0x20")]
	[Token(Token = "0x6000255")]
	public override void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor) { }

	[Address(RVA = "0x18DEE44", Offset = "0x18DEE44", Length = "0x20")]
	[Token(Token = "0x6000256")]
	public override void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth) { }

	[Address(RVA = "0x18DEE64", Offset = "0x18DEE64", Length = "0x20")]
	[Token(Token = "0x6000257")]
	public override void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth, uint stencil) { }

	[Address(RVA = "0x18DEE84", Offset = "0x18DEE84", Length = "0x18")]
	[Token(Token = "0x6000258")]
	public override void ClearRenderTarget(RTClearFlags clearFlags, Color backgroundColor, float depth, uint stencil) { }

	[Address(RVA = "0x18DEE9C", Offset = "0x18DEE9C", Length = "0x18")]
	[Token(Token = "0x6000259")]
	public override void ClearRenderTarget(RTClearFlags clearFlags, Color[] backgroundColors, float depth, uint stencil) { }

	[Address(RVA = "0x18DF264", Offset = "0x18DF264", Length = "0x18")]
	[Token(Token = "0x600027D")]
	public override void ConfigureFoveatedRendering(IntPtr platformData) { }

	[Address(RVA = "0x18DEFF8", Offset = "0x18DEFF8", Length = "0x18")]
	[Token(Token = "0x6000266")]
	public void DisableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DEFE0", Offset = "0x18DEFE0", Length = "0x18")]
	[Token(Token = "0x6000265")]
	public void DisableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x18DF010", Offset = "0x18DF010", Length = "0x18")]
	[Token(Token = "0x6000267")]
	public void DisableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DEE0C", Offset = "0x18DEE0C", Length = "0x18")]
	[Token(Token = "0x6000254")]
	public override void DisableScissorRect() { }

	[Address(RVA = "0x18DEFC8", Offset = "0x18DEFC8", Length = "0x18")]
	[Token(Token = "0x6000264")]
	public override void DisableShaderKeyword(string keyword) { }

	[Address(RVA = "0x18DF2AC", Offset = "0x18DF2AC", Length = "0x3C")]
	[Token(Token = "0x6000280")]
	public override void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18DF324", Offset = "0x18DF324", Length = "0x3C")]
	[Token(Token = "0x6000282")]
	public override void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex) { }

	[Address(RVA = "0x18DF360", Offset = "0x18DF360", Length = "0x3C")]
	[Token(Token = "0x6000283")]
	public override void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material) { }

	[Address(RVA = "0x18DF2E8", Offset = "0x18DF2E8", Length = "0x3C")]
	[Token(Token = "0x6000281")]
	public override void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass) { }

	[Address(RVA = "0x18DF8B4", Offset = "0x18DF8B4", Length = "0x18")]
	[Token(Token = "0x600029D")]
	public override void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices) { }

	[Address(RVA = "0x18DF89C", Offset = "0x18DF89C", Length = "0x18")]
	[Token(Token = "0x600029C")]
	public override void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices, int count) { }

	[Address(RVA = "0x18DF880", Offset = "0x18DF880", Length = "0x1C")]
	[Token(Token = "0x600029B")]
	public override void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18DF964", Offset = "0x18DF964", Length = "0x18")]
	[Token(Token = "0x60002A4")]
	public override void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs) { }

	[Address(RVA = "0x18DF94C", Offset = "0x18DF94C", Length = "0x18")]
	[Token(Token = "0x60002A3")]
	public override void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x18DF900", Offset = "0x18DF900", Length = "0x18")]
	[Token(Token = "0x60002A0")]
	public override void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x18DF8E4", Offset = "0x18DF8E4", Length = "0x1C")]
	[Token(Token = "0x600029F")]
	public override void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18DF930", Offset = "0x18DF930", Length = "0x1C")]
	[Token(Token = "0x60002A2")]
	public override void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18DF918", Offset = "0x18DF918", Length = "0x18")]
	[Token(Token = "0x60002A1")]
	public override void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs) { }

	[Address(RVA = "0x18DF8CC", Offset = "0x18DF8CC", Length = "0x18")]
	[Token(Token = "0x600029E")]
	public override void DrawMeshInstancedProcedural(Mesh mesh, int submeshIndex, Material material, int shaderPass, int count, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18DF39C", Offset = "0x18DF39C", Length = "0x1C")]
	[Token(Token = "0x6000284")]
	public override void DrawMultipleMeshes(Matrix4x4[] matrices, Mesh[] meshes, Int32[] subsetIndices, int count, Material material, int shaderPass, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18DF97C", Offset = "0x18DF97C", Length = "0x18")]
	[Token(Token = "0x60002A5")]
	public override void DrawOcclusionMesh(RectInt normalizedCamViewport) { }

	[Address(RVA = "0x18DF4F0", Offset = "0x18DF4F0", Length = "0x40")]
	[Token(Token = "0x600028C")]
	public override void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18DF43C", Offset = "0x18DF43C", Length = "0x3C")]
	[Token(Token = "0x6000289")]
	public override void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18DF478", Offset = "0x18DF478", Length = "0x3C")]
	[Token(Token = "0x600028A")]
	public override void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount) { }

	[Address(RVA = "0x18DF56C", Offset = "0x18DF56C", Length = "0x3C")]
	[Token(Token = "0x600028E")]
	public override void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount) { }

	[Address(RVA = "0x18DF530", Offset = "0x18DF530", Length = "0x3C")]
	[Token(Token = "0x600028D")]
	public override void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount) { }

	[Address(RVA = "0x18DF4B4", Offset = "0x18DF4B4", Length = "0x3C")]
	[Token(Token = "0x600028B")]
	public override void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount) { }

	[Address(RVA = "0x18DF844", Offset = "0x18DF844", Length = "0x3C")]
	[Token(Token = "0x600029A")]
	public override void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs) { }

	[Address(RVA = "0x18DF808", Offset = "0x18DF808", Length = "0x3C")]
	[Token(Token = "0x6000299")]
	public override void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x18DF750", Offset = "0x18DF750", Length = "0x3C")]
	[Token(Token = "0x6000296")]
	public override void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x18DF5E4", Offset = "0x18DF5E4", Length = "0x3C")]
	[Token(Token = "0x6000290")]
	public override void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x18DF620", Offset = "0x18DF620", Length = "0x3C")]
	[Token(Token = "0x6000291")]
	public override void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs) { }

	[Address(RVA = "0x18DF7C8", Offset = "0x18DF7C8", Length = "0x40")]
	[Token(Token = "0x6000298")]
	public override void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18DF69C", Offset = "0x18DF69C", Length = "0x3C")]
	[Token(Token = "0x6000293")]
	public override void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset) { }

	[Address(RVA = "0x18DF6D8", Offset = "0x18DF6D8", Length = "0x3C")]
	[Token(Token = "0x6000294")]
	public override void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs) { }

	[Address(RVA = "0x18DF714", Offset = "0x18DF714", Length = "0x3C")]
	[Token(Token = "0x6000295")]
	public override void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18DF78C", Offset = "0x18DF78C", Length = "0x3C")]
	[Token(Token = "0x6000297")]
	public override void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs) { }

	[Address(RVA = "0x18DF65C", Offset = "0x18DF65C", Length = "0x40")]
	[Token(Token = "0x6000292")]
	public override void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18DF5A8", Offset = "0x18DF5A8", Length = "0x3C")]
	[Token(Token = "0x600028F")]
	public override void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x18DF3B8", Offset = "0x18DF3B8", Length = "0x18")]
	[Token(Token = "0x6000285")]
	public override void DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass) { }

	[Address(RVA = "0x18DF3D0", Offset = "0x18DF3D0", Length = "0x18")]
	[Token(Token = "0x6000286")]
	public override void DrawRenderer(Renderer renderer, Material material, int submeshIndex) { }

	[Address(RVA = "0x18DF3E8", Offset = "0x18DF3E8", Length = "0x18")]
	[Token(Token = "0x6000287")]
	public override void DrawRenderer(Renderer renderer, Material material) { }

	[Address(RVA = "0x18DF400", Offset = "0x18DF400", Length = "0x3C")]
	[Token(Token = "0x6000288")]
	public override void DrawRendererList(RendererList rendererList) { }

	[Address(RVA = "0x18DEFB0", Offset = "0x18DEFB0", Length = "0x18")]
	[Token(Token = "0x6000263")]
	public void EnableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DEF80", Offset = "0x18DEF80", Length = "0x18")]
	[Token(Token = "0x6000261")]
	public void EnableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x18DEF98", Offset = "0x18DEF98", Length = "0x18")]
	[Token(Token = "0x6000262")]
	public void EnableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DEDF4", Offset = "0x18DEDF4", Length = "0x18")]
	[Token(Token = "0x6000253")]
	public override void EnableScissorRect(Rect scissor) { }

	[Address(RVA = "0x18DEF68", Offset = "0x18DEF68", Length = "0x18")]
	[Token(Token = "0x6000260")]
	public override void EnableShaderKeyword(string keyword) { }

	[Address(RVA = "0x18DF1D8", Offset = "0x18DF1D8", Length = "0x4")]
	[Token(Token = "0x6000278")]
	public override void EndSample(ProfilerMarker marker) { }

	[Address(RVA = "0x18DF1BC", Offset = "0x18DF1BC", Length = "0x18")]
	[Token(Token = "0x6000276")]
	public override void EndSample(CustomSampler sampler) { }

	[Address(RVA = "0x18DF18C", Offset = "0x18DF18C", Length = "0x18")]
	[Token(Token = "0x6000274")]
	public override void EndSample(string name) { }

	[Address(RVA = "0x18DF1DC", Offset = "0x18DF1DC", Length = "0x3C")]
	[Token(Token = "0x6000279")]
	public override void IncrementUpdateCount(RenderTargetIdentifier dest) { }

	[Address(RVA = "0x18DF294", Offset = "0x18DF294", Length = "0x18")]
	[Token(Token = "0x600027F")]
	public override void InvokeOnRenderObjectCallbacks() { }

	[Address(RVA = "0x18DFF64", Offset = "0x18DFF64", Length = "0x50")]
	[Token(Token = "0x60002C5")]
	public override void IssuePluginCustomBlit(IntPtr callback, uint command, RenderTargetIdentifier source, RenderTargetIdentifier dest, uint commandParam, uint commandFlags) { }

	[Address(RVA = "0x18DFFB4", Offset = "0x18DFFB4", Length = "0x18")]
	[Token(Token = "0x60002C6")]
	public override void IssuePluginCustomTextureUpdateV2(IntPtr callback, Texture targetTexture, uint userData) { }

	[Address(RVA = "0x18DFF34", Offset = "0x18DFF34", Length = "0x18")]
	[Token(Token = "0x60002C3")]
	public override void IssuePluginEvent(IntPtr callback, int eventID) { }

	[Address(RVA = "0x18DFF4C", Offset = "0x18DFF4C", Length = "0x18")]
	[Token(Token = "0x60002C4")]
	public override void IssuePluginEventAndData(IntPtr callback, int eventID, IntPtr data) { }

	[Address(RVA = "0x18DF144", Offset = "0x18DF144", Length = "0x18")]
	[Token(Token = "0x6000271")]
	public override void MarkLateLatchMatrixShaderPropertyID(CameraLateLatchMatrixType matrixPropertyType, int shaderPropertyID) { }

	[Address(RVA = "0x18DF230", Offset = "0x18DF230", Length = "0x18")]
	[Token(Token = "0x600027B")]
	public override void SetFoveatedRenderingMode(FoveatedRenderingMode foveatedRenderingMode) { }

	[Address(RVA = "0x18DFE50", Offset = "0x18DFE50", Length = "0x18")]
	[Token(Token = "0x60002BB")]
	public override void SetGlobalBuffer(string name, GraphicsBuffer value) { }

	[Address(RVA = "0x18DFE38", Offset = "0x18DFE38", Length = "0x18")]
	[Token(Token = "0x60002BA")]
	public override void SetGlobalBuffer(int nameID, ComputeBuffer value) { }

	[Address(RVA = "0x18DFE20", Offset = "0x18DFE20", Length = "0x18")]
	[Token(Token = "0x60002B9")]
	public override void SetGlobalBuffer(string name, ComputeBuffer value) { }

	[Address(RVA = "0x18DFE68", Offset = "0x18DFE68", Length = "0x18")]
	[Token(Token = "0x60002BC")]
	public override void SetGlobalBuffer(int nameID, GraphicsBuffer value) { }

	[Address(RVA = "0x18DF9F4", Offset = "0x18DF9F4", Length = "0x18")]
	[Token(Token = "0x60002AA")]
	public override void SetGlobalColor(string name, Color value) { }

	[Address(RVA = "0x18DEF14", Offset = "0x18DEF14", Length = "0x18")]
	[Token(Token = "0x600025E")]
	public override void SetGlobalColor(int nameID, Color value) { }

	[Address(RVA = "0x18DFE80", Offset = "0x18DFE80", Length = "0x18")]
	[Token(Token = "0x60002BD")]
	public override void SetGlobalConstantBuffer(ComputeBuffer buffer, int nameID, int offset, int size) { }

	[Address(RVA = "0x18DFE98", Offset = "0x18DFE98", Length = "0x18")]
	[Token(Token = "0x60002BE")]
	public override void SetGlobalConstantBuffer(ComputeBuffer buffer, string name, int offset, int size) { }

	[Address(RVA = "0x18DFEC8", Offset = "0x18DFEC8", Length = "0x18")]
	[Token(Token = "0x60002C0")]
	public override void SetGlobalConstantBuffer(GraphicsBuffer buffer, string name, int offset, int size) { }

	[Address(RVA = "0x18DFEB0", Offset = "0x18DFEB0", Length = "0x18")]
	[Token(Token = "0x60002BF")]
	public override void SetGlobalConstantBuffer(GraphicsBuffer buffer, int nameID, int offset, int size) { }

	[Address(RVA = "0x18DF0CC", Offset = "0x18DF0CC", Length = "0x18")]
	[Token(Token = "0x600026C")]
	public override void SetGlobalDepthBias(float bias, float slopeBias) { }

	[Address(RVA = "0x18DEEB4", Offset = "0x18DEEB4", Length = "0x18")]
	[Token(Token = "0x600025A")]
	public override void SetGlobalFloat(int nameID, float value) { }

	[Address(RVA = "0x18DF994", Offset = "0x18DF994", Length = "0x18")]
	[Token(Token = "0x60002A6")]
	public override void SetGlobalFloat(string name, float value) { }

	[Address(RVA = "0x18DFA48", Offset = "0x18DFA48", Length = "0x18")]
	[Token(Token = "0x60002AC")]
	public override void SetGlobalFloatArray(string propertyName, List<Single> values) { }

	[Address(RVA = "0x18DFA78", Offset = "0x18DFA78", Length = "0x18")]
	[Token(Token = "0x60002AE")]
	public override void SetGlobalFloatArray(string propertyName, Single[] values) { }

	[Address(RVA = "0x18DFA60", Offset = "0x18DFA60", Length = "0x18")]
	[Token(Token = "0x60002AD")]
	public override void SetGlobalFloatArray(int nameID, List<Single> values) { }

	[Address(RVA = "0x18DF0E4", Offset = "0x18DF0E4", Length = "0x18")]
	[Token(Token = "0x600026D")]
	public override void SetGlobalFloatArray(int nameID, Single[] values) { }

	[Address(RVA = "0x18DEECC", Offset = "0x18DEECC", Length = "0x18")]
	[Token(Token = "0x600025B")]
	public override void SetGlobalInt(int nameID, int value) { }

	[Address(RVA = "0x18DF9AC", Offset = "0x18DF9AC", Length = "0x18")]
	[Token(Token = "0x60002A7")]
	public override void SetGlobalInt(string name, int value) { }

	[Address(RVA = "0x18DF9C4", Offset = "0x18DF9C4", Length = "0x18")]
	[Token(Token = "0x60002A8")]
	public override void SetGlobalInteger(string name, int value) { }

	[Address(RVA = "0x18DEEE4", Offset = "0x18DEEE4", Length = "0x18")]
	[Token(Token = "0x600025C")]
	public override void SetGlobalInteger(int nameID, int value) { }

	[Address(RVA = "0x18DFA0C", Offset = "0x18DFA0C", Length = "0x3C")]
	[Token(Token = "0x60002AB")]
	public override void SetGlobalMatrix(string name, Matrix4x4 value) { }

	[Address(RVA = "0x18DEF2C", Offset = "0x18DEF2C", Length = "0x3C")]
	[Token(Token = "0x600025F")]
	public override void SetGlobalMatrix(int nameID, Matrix4x4 value) { }

	[Address(RVA = "0x18DF114", Offset = "0x18DF114", Length = "0x18")]
	[Token(Token = "0x600026F")]
	public override void SetGlobalMatrixArray(int nameID, Matrix4x4[] values) { }

	[Address(RVA = "0x18DFB08", Offset = "0x18DFB08", Length = "0x18")]
	[Token(Token = "0x60002B4")]
	public override void SetGlobalMatrixArray(string propertyName, Matrix4x4[] values) { }

	[Address(RVA = "0x18DFAD8", Offset = "0x18DFAD8", Length = "0x18")]
	[Token(Token = "0x60002B2")]
	public override void SetGlobalMatrixArray(string propertyName, List<Matrix4x4> values) { }

	[Address(RVA = "0x18DFAF0", Offset = "0x18DFAF0", Length = "0x18")]
	[Token(Token = "0x60002B3")]
	public override void SetGlobalMatrixArray(int nameID, List<Matrix4x4> values) { }

	[Address(RVA = "0x18DFB20", Offset = "0x18DFB20", Length = "0xBC")]
	[Token(Token = "0x60002B5")]
	public override void SetGlobalTexture(string name, TextureHandle value) { }

	[Address(RVA = "0x18DFD5C", Offset = "0x18DFD5C", Length = "0xC4")]
	[Token(Token = "0x60002B8")]
	public override void SetGlobalTexture(int nameID, TextureHandle value, RenderTextureSubElement element) { }

	[Address(RVA = "0x18DFC98", Offset = "0x18DFC98", Length = "0xC4")]
	[Token(Token = "0x60002B7")]
	public override void SetGlobalTexture(string name, TextureHandle value, RenderTextureSubElement element) { }

	[Address(RVA = "0x18DFBDC", Offset = "0x18DFBDC", Length = "0xBC")]
	[Token(Token = "0x60002B6")]
	public override void SetGlobalTexture(int nameID, TextureHandle value) { }

	[Address(RVA = "0x18DF9DC", Offset = "0x18DF9DC", Length = "0x18")]
	[Token(Token = "0x60002A9")]
	public override void SetGlobalVector(string name, Vector4 value) { }

	[Address(RVA = "0x18DEEFC", Offset = "0x18DEEFC", Length = "0x18")]
	[Token(Token = "0x600025D")]
	public override void SetGlobalVector(int nameID, Vector4 value) { }

	[Address(RVA = "0x18DFAA8", Offset = "0x18DFAA8", Length = "0x18")]
	[Token(Token = "0x60002B0")]
	public override void SetGlobalVectorArray(int nameID, List<Vector4> values) { }

	[Address(RVA = "0x18DFA90", Offset = "0x18DFA90", Length = "0x18")]
	[Token(Token = "0x60002AF")]
	public override void SetGlobalVectorArray(string propertyName, List<Vector4> values) { }

	[Address(RVA = "0x18DF0FC", Offset = "0x18DF0FC", Length = "0x18")]
	[Token(Token = "0x600026E")]
	public override void SetGlobalVectorArray(int nameID, Vector4[] values) { }

	[Address(RVA = "0x18DFAC0", Offset = "0x18DFAC0", Length = "0x18")]
	[Token(Token = "0x60002B1")]
	public override void SetGlobalVectorArray(string propertyName, Vector4[] values) { }

	[Address(RVA = "0x18DF218", Offset = "0x18DF218", Length = "0x18")]
	[Token(Token = "0x600027A")]
	public override void SetInstanceMultiplier(uint multiplier) { }

	[Address(RVA = "0x18DEDC0", Offset = "0x18DEDC0", Length = "0x1C")]
	[Token(Token = "0x6000251")]
	public override void SetInvertCulling(bool invertCulling) { }

	[Address(RVA = "0x18DF028", Offset = "0x18DF028", Length = "0x1C")]
	[Token(Token = "0x6000268")]
	public void SetKeyword(in GlobalKeyword keyword, bool value) { }

	[Address(RVA = "0x18DF044", Offset = "0x18DF044", Length = "0x1C")]
	[Token(Token = "0x6000269")]
	public void SetKeyword(Material material, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x18DF060", Offset = "0x18DF060", Length = "0x1C")]
	[Token(Token = "0x600026A")]
	public void SetKeyword(ComputeShader computeShader, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x18DF12C", Offset = "0x18DF12C", Length = "0x18")]
	[Token(Token = "0x6000270")]
	public override void SetLateLatchProjectionMatrices(Matrix4x4[] projectionMat) { }

	[Address(RVA = "0x18DFEE0", Offset = "0x18DFEE0", Length = "0x3C")]
	[Token(Token = "0x60002C1")]
	public override void SetShadowSamplingMode(RenderTargetIdentifier shadowmap, ShadowSamplingMode mode) { }

	[Address(RVA = "0x18DFF1C", Offset = "0x18DFF1C", Length = "0x18")]
	[Token(Token = "0x60002C2")]
	public override void SetSinglePassStereo(SinglePassStereoMode mode) { }

	[Address(RVA = "0x18DF27C", Offset = "0x18DF27C", Length = "0x18")]
	[Token(Token = "0x600027E")]
	public override void SetupCameraProperties(Camera camera) { }

	[Address(RVA = "0x18DEDDC", Offset = "0x18DEDDC", Length = "0x18")]
	[Token(Token = "0x6000252")]
	public override void SetViewport(Rect pixelRect) { }

	[Address(RVA = "0x18DF07C", Offset = "0x18DF07C", Length = "0x50")]
	[Token(Token = "0x600026B")]
	public override void SetViewProjectionMatrices(Matrix4x4 view, Matrix4x4 proj) { }

	[Address(RVA = "0x18DF248", Offset = "0x18DF248", Length = "0x1C")]
	[Token(Token = "0x600027C")]
	public override void SetWireframe(bool enable) { }

	[Address(RVA = "0x18E0014", Offset = "0x18E0014", Length = "0x18")]
	[Token(Token = "0x60002CA")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.DisableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x18E002C", Offset = "0x18E002C", Length = "0x18")]
	[Token(Token = "0x60002CB")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.DisableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x18E0044", Offset = "0x18E0044", Length = "0x18")]
	[Token(Token = "0x60002CC")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.DisableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DFFCC", Offset = "0x18DFFCC", Length = "0x18")]
	[Token(Token = "0x60002C7")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.EnableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x18DFFE4", Offset = "0x18DFFE4", Length = "0x18")]
	[Token(Token = "0x60002C8")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.EnableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DFFFC", Offset = "0x18DFFFC", Length = "0x18")]
	[Token(Token = "0x60002C9")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.EnableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x18E0078", Offset = "0x18E0078", Length = "0x1C")]
	[Token(Token = "0x60002CE")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.SetKeyword(Material material, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x18E005C", Offset = "0x18E005C", Length = "0x1C")]
	[Token(Token = "0x60002CD")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.SetKeyword(in GlobalKeyword keyword, bool value) { }

	[Address(RVA = "0x18E0094", Offset = "0x18E0094", Length = "0x1C")]
	[Token(Token = "0x60002CF")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.SetKeyword(ComputeShader computeShader, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x18DF15C", Offset = "0x18DF15C", Length = "0x18")]
	[Token(Token = "0x6000272")]
	public override void UnmarkLateLatchMatrix(CameraLateLatchMatrixType matrixPropertyType) { }

}

