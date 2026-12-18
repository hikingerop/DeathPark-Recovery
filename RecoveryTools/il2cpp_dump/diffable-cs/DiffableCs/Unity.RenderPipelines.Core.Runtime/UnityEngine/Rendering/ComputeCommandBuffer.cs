namespace UnityEngine.Rendering;

[Token(Token = "0x200001F")]
public class ComputeCommandBuffer : BaseCommandBuffer, IComputeCommandBuffer, IBaseCommandBuffer
{

	[Address(RVA = "0x18DD484", Offset = "0x18DD484", Length = "0x4")]
	[Token(Token = "0x60000C9")]
	internal ComputeCommandBuffer(CommandBuffer wrapped, RenderGraphPass executingPass, bool isAsync) { }

	[Address(RVA = "0x18DD864", Offset = "0x18DD864", Length = "0x18")]
	[Token(Token = "0x60000ED")]
	public override void BeginSample(string name) { }

	[Address(RVA = "0x18DD894", Offset = "0x18DD894", Length = "0x18")]
	[Token(Token = "0x60000EF")]
	public override void BeginSample(CustomSampler sampler) { }

	[Address(RVA = "0x18DD8C4", Offset = "0x18DD8C4", Length = "0x4")]
	[Token(Token = "0x60000F1")]
	public override void BeginSample(ProfilerMarker marker) { }

	[Address(RVA = "0x18DE154", Offset = "0x18DE154", Length = "0x18")]
	[Token(Token = "0x6000121")]
	public override void BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure) { }

	[Address(RVA = "0x18DE16C", Offset = "0x18DE16C", Length = "0x18")]
	[Token(Token = "0x6000122")]
	public override void BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure, Vector3 relativeOrigin) { }

	[Address(RVA = "0x18DE68C", Offset = "0x18DE68C", Length = "0x18")]
	[Token(Token = "0x6000147")]
	public override void CopyCounterValue(GraphicsBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x18DE674", Offset = "0x18DE674", Length = "0x18")]
	[Token(Token = "0x6000146")]
	public override void CopyCounterValue(ComputeBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x18DE65C", Offset = "0x18DE65C", Length = "0x18")]
	[Token(Token = "0x6000145")]
	public override void CopyCounterValue(GraphicsBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x18DE644", Offset = "0x18DE644", Length = "0x18")]
	[Token(Token = "0x6000144")]
	public override void CopyCounterValue(ComputeBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	[Address(RVA = "0x18DD6E8", Offset = "0x18DD6E8", Length = "0x18")]
	[Token(Token = "0x60000E0")]
	public void DisableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DD6D0", Offset = "0x18DD6D0", Length = "0x18")]
	[Token(Token = "0x60000DF")]
	public void DisableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x18DD700", Offset = "0x18DD700", Length = "0x18")]
	[Token(Token = "0x60000E1")]
	public void DisableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DD58C", Offset = "0x18DD58C", Length = "0x18")]
	[Token(Token = "0x60000D3")]
	public override void DisableScissorRect() { }

	[Address(RVA = "0x18DD6B8", Offset = "0x18DD6B8", Length = "0x18")]
	[Token(Token = "0x60000DE")]
	public override void DisableShaderKeyword(string keyword) { }

	[Address(RVA = "0x18DE13C", Offset = "0x18DE13C", Length = "0x18")]
	[Token(Token = "0x6000120")]
	public override void DispatchCompute(ComputeShader computeShader, int kernelIndex, GraphicsBuffer indirectBuffer, uint argsOffset) { }

	[Address(RVA = "0x18DE124", Offset = "0x18DE124", Length = "0x18")]
	[Token(Token = "0x600011F")]
	public override void DispatchCompute(ComputeShader computeShader, int kernelIndex, ComputeBuffer indirectBuffer, uint argsOffset) { }

	[Address(RVA = "0x18DE10C", Offset = "0x18DE10C", Length = "0x18")]
	[Token(Token = "0x600011E")]
	public override void DispatchCompute(ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	[Address(RVA = "0x18DE62C", Offset = "0x18DE62C", Length = "0x18")]
	[Token(Token = "0x6000143")]
	public override void DispatchRays(RayTracingShader rayTracingShader, string rayGenName, uint width, uint height, uint depth, Camera camera) { }

	[Address(RVA = "0x18DD670", Offset = "0x18DD670", Length = "0x18")]
	[Token(Token = "0x60000DB")]
	public void EnableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x18DD688", Offset = "0x18DD688", Length = "0x18")]
	[Token(Token = "0x60000DC")]
	public void EnableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DD6A0", Offset = "0x18DD6A0", Length = "0x18")]
	[Token(Token = "0x60000DD")]
	public void EnableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DD574", Offset = "0x18DD574", Length = "0x18")]
	[Token(Token = "0x60000D2")]
	public override void EnableScissorRect(Rect scissor) { }

	[Address(RVA = "0x18DD658", Offset = "0x18DD658", Length = "0x18")]
	[Token(Token = "0x60000DA")]
	public override void EnableShaderKeyword(string keyword) { }

	[Address(RVA = "0x18DD8C8", Offset = "0x18DD8C8", Length = "0x4")]
	[Token(Token = "0x60000F2")]
	public override void EndSample(ProfilerMarker marker) { }

	[Address(RVA = "0x18DD8AC", Offset = "0x18DD8AC", Length = "0x18")]
	[Token(Token = "0x60000F0")]
	public override void EndSample(CustomSampler sampler) { }

	[Address(RVA = "0x18DD87C", Offset = "0x18DD87C", Length = "0x18")]
	[Token(Token = "0x60000EE")]
	public override void EndSample(string name) { }

	[Address(RVA = "0x18DD8CC", Offset = "0x18DD8CC", Length = "0x3C")]
	[Token(Token = "0x60000F3")]
	public override void IncrementUpdateCount(RenderTargetIdentifier dest) { }

	[Address(RVA = "0x18DD9B0", Offset = "0x18DD9B0", Length = "0x18")]
	[Token(Token = "0x6000103")]
	public override void InvokeOnRenderObjectCallbacks() { }

	[Address(RVA = "0x18DEC74", Offset = "0x18DEC74", Length = "0x50")]
	[Token(Token = "0x6000167")]
	public override void IssuePluginCustomBlit(IntPtr callback, uint command, RenderTargetIdentifier source, RenderTargetIdentifier dest, uint commandParam, uint commandFlags) { }

	[Address(RVA = "0x18DECC4", Offset = "0x18DECC4", Length = "0x18")]
	[Token(Token = "0x6000168")]
	public override void IssuePluginCustomTextureUpdateV2(IntPtr callback, Texture targetTexture, uint userData) { }

	[Address(RVA = "0x18DEC44", Offset = "0x18DEC44", Length = "0x18")]
	[Token(Token = "0x6000165")]
	public override void IssuePluginEvent(IntPtr callback, int eventID) { }

	[Address(RVA = "0x18DEC5C", Offset = "0x18DEC5C", Length = "0x18")]
	[Token(Token = "0x6000166")]
	public override void IssuePluginEventAndData(IntPtr callback, int eventID, IntPtr data) { }

	[Address(RVA = "0x18DD834", Offset = "0x18DD834", Length = "0x18")]
	[Token(Token = "0x60000EB")]
	public override void MarkLateLatchMatrixShaderPropertyID(CameraLateLatchMatrixType matrixPropertyType, int shaderPropertyID) { }

	[Address(RVA = "0x18DD938", Offset = "0x18DD938", Length = "0x18")]
	[Token(Token = "0x60000FA")]
	public override void SetBufferCounterValue(ComputeBuffer buffer, uint counterValue) { }

	[Address(RVA = "0x18DD980", Offset = "0x18DD980", Length = "0x18")]
	[Token(Token = "0x6000101")]
	public override void SetBufferCounterValue(GraphicsBuffer buffer, uint counterValue) { }

	[Address(RVA = "0x18DD920", Offset = "0x18DD920", Length = "0x18")]
	[Token(Token = "0x60000F7")]
	public override void SetBufferData(ComputeBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0xF08938", Offset = "0xF08938", Length = "0x78")]
	[Token(Token = "0x60000FF")]
	public override void SetBufferData(GraphicsBuffer buffer, List<T> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0x18DD968", Offset = "0x18DD968", Length = "0x18")]
	[Token(Token = "0x60000FE")]
	public override void SetBufferData(GraphicsBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0xF087D8", Offset = "0xF087D8", Length = "0x60")]
	[Token(Token = "0x60000FD")]
	public override void SetBufferData(GraphicsBuffer buffer, NativeArray<T> data) { }

	[Address(RVA = "0xF089B0", Offset = "0xF089B0", Length = "0x88")]
	[Token(Token = "0x6000100")]
	public override void SetBufferData(GraphicsBuffer buffer, NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0xF08780", Offset = "0xF08780", Length = "0x58")]
	[Token(Token = "0x60000FC")]
	public override void SetBufferData(GraphicsBuffer buffer, List<T> data) { }

	[Address(RVA = "0x18DD950", Offset = "0x18DD950", Length = "0x18")]
	[Token(Token = "0x60000FB")]
	public override void SetBufferData(GraphicsBuffer buffer, Array data) { }

	[Address(RVA = "0x18DD908", Offset = "0x18DD908", Length = "0x18")]
	[Token(Token = "0x60000F4")]
	public override void SetBufferData(ComputeBuffer buffer, Array data) { }

	[Address(RVA = "0xF086C8", Offset = "0xF086C8", Length = "0x58")]
	[Token(Token = "0x60000F5")]
	public override void SetBufferData(ComputeBuffer buffer, List<T> data) { }

	[Address(RVA = "0xF08720", Offset = "0xF08720", Length = "0x60")]
	[Token(Token = "0x60000F6")]
	public override void SetBufferData(ComputeBuffer buffer, NativeArray<T> data) { }

	[Address(RVA = "0xF088B0", Offset = "0xF088B0", Length = "0x88")]
	[Token(Token = "0x60000F9")]
	public override void SetBufferData(ComputeBuffer buffer, NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0xF08838", Offset = "0xF08838", Length = "0x78")]
	[Token(Token = "0x60000F8")]
	public override void SetBufferData(ComputeBuffer buffer, List<T> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0x18DE02C", Offset = "0x18DE02C", Length = "0x18")]
	[Token(Token = "0x6000115")]
	public override void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, ComputeBuffer buffer) { }

	[Address(RVA = "0x18DE07C", Offset = "0x18DE07C", Length = "0x18")]
	[Token(Token = "0x6000118")]
	public override void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	[Address(RVA = "0x18DE060", Offset = "0x18DE060", Length = "0x1C")]
	[Token(Token = "0x6000117")]
	public override void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x18DE044", Offset = "0x18DE044", Length = "0x1C")]
	[Token(Token = "0x6000116")]
	public override void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x18DE014", Offset = "0x18DE014", Length = "0x18")]
	[Token(Token = "0x6000114")]
	public override void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, ComputeBuffer buffer) { }

	[Address(RVA = "0x18DE094", Offset = "0x18DE094", Length = "0x18")]
	[Token(Token = "0x6000119")]
	public override void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, GraphicsBuffer buffer) { }

	[Address(RVA = "0x18DE0DC", Offset = "0x18DE0DC", Length = "0x18")]
	[Token(Token = "0x600011C")]
	public override void SetComputeConstantBufferParam(ComputeShader computeShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18DE0C4", Offset = "0x18DE0C4", Length = "0x18")]
	[Token(Token = "0x600011B")]
	public override void SetComputeConstantBufferParam(ComputeShader computeShader, string name, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18DE0AC", Offset = "0x18DE0AC", Length = "0x18")]
	[Token(Token = "0x600011A")]
	public override void SetComputeConstantBufferParam(ComputeShader computeShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18DE0F4", Offset = "0x18DE0F4", Length = "0x18")]
	[Token(Token = "0x600011D")]
	public override void SetComputeConstantBufferParam(ComputeShader computeShader, string name, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18DD9C8", Offset = "0x18DD9C8", Length = "0x18")]
	[Token(Token = "0x6000104")]
	public override void SetComputeFloatParam(ComputeShader computeShader, string name, float val) { }

	[Address(RVA = "0x18DD4A8", Offset = "0x18DD4A8", Length = "0x18")]
	[Token(Token = "0x60000CB")]
	public override void SetComputeFloatParam(ComputeShader computeShader, int nameID, float val) { }

	[Address(RVA = "0x18DDA7C", Offset = "0x18DDA7C", Length = "0x18")]
	[Token(Token = "0x600010A")]
	public override void SetComputeFloatParams(ComputeShader computeShader, string name, Single[] values) { }

	[Address(RVA = "0x18DDA94", Offset = "0x18DDA94", Length = "0x18")]
	[Token(Token = "0x600010B")]
	public override void SetComputeFloatParams(ComputeShader computeShader, int nameID, Single[] values) { }

	[Address(RVA = "0x18DD9E0", Offset = "0x18DD9E0", Length = "0x18")]
	[Token(Token = "0x6000105")]
	public override void SetComputeIntParam(ComputeShader computeShader, string name, int val) { }

	[Address(RVA = "0x18DD4C0", Offset = "0x18DD4C0", Length = "0x18")]
	[Token(Token = "0x60000CC")]
	public override void SetComputeIntParam(ComputeShader computeShader, int nameID, int val) { }

	[Address(RVA = "0x18DDAAC", Offset = "0x18DDAAC", Length = "0x18")]
	[Token(Token = "0x600010C")]
	public override void SetComputeIntParams(ComputeShader computeShader, string name, Int32[] values) { }

	[Address(RVA = "0x18DDAC4", Offset = "0x18DDAC4", Length = "0x18")]
	[Token(Token = "0x600010D")]
	public override void SetComputeIntParams(ComputeShader computeShader, int nameID, Int32[] values) { }

	[Address(RVA = "0x18DD544", Offset = "0x18DD544", Length = "0x18")]
	[Token(Token = "0x60000D0")]
	public override void SetComputeMatrixArrayParam(ComputeShader computeShader, int nameID, Matrix4x4[] values) { }

	[Address(RVA = "0x18DDA64", Offset = "0x18DDA64", Length = "0x18")]
	[Token(Token = "0x6000109")]
	public override void SetComputeMatrixArrayParam(ComputeShader computeShader, string name, Matrix4x4[] values) { }

	[Address(RVA = "0x18DD508", Offset = "0x18DD508", Length = "0x3C")]
	[Token(Token = "0x60000CF")]
	public override void SetComputeMatrixParam(ComputeShader computeShader, int nameID, Matrix4x4 val) { }

	[Address(RVA = "0x18DDA28", Offset = "0x18DDA28", Length = "0x3C")]
	[Token(Token = "0x6000108")]
	public override void SetComputeMatrixParam(ComputeShader computeShader, string name, Matrix4x4 val) { }

	[Address(RVA = "0x18DDF28", Offset = "0x18DDF28", Length = "0xEC")]
	[Token(Token = "0x6000113")]
	public override void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, TextureHandle rt, int mipLevel, RenderTextureSubElement element) { }

	[Address(RVA = "0x18DDE3C", Offset = "0x18DDE3C", Length = "0xEC")]
	[Token(Token = "0x6000112")]
	public override void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, TextureHandle rt, int mipLevel, RenderTextureSubElement element) { }

	[Address(RVA = "0x18DDADC", Offset = "0x18DDADC", Length = "0xD4")]
	[Token(Token = "0x600010E")]
	public override void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, TextureHandle rt) { }

	[Address(RVA = "0x18DDC84", Offset = "0x18DDC84", Length = "0xDC")]
	[Token(Token = "0x6000110")]
	public override void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, TextureHandle rt, int mipLevel) { }

	[Address(RVA = "0x18DDBB0", Offset = "0x18DDBB0", Length = "0xD4")]
	[Token(Token = "0x600010F")]
	public override void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, TextureHandle rt) { }

	[Address(RVA = "0x18DDD60", Offset = "0x18DDD60", Length = "0xDC")]
	[Token(Token = "0x6000111")]
	public override void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, TextureHandle rt, int mipLevel) { }

	[Address(RVA = "0x18DDA10", Offset = "0x18DDA10", Length = "0x18")]
	[Token(Token = "0x6000107")]
	public override void SetComputeVectorArrayParam(ComputeShader computeShader, string name, Vector4[] values) { }

	[Address(RVA = "0x18DD4F0", Offset = "0x18DD4F0", Length = "0x18")]
	[Token(Token = "0x60000CE")]
	public override void SetComputeVectorArrayParam(ComputeShader computeShader, int nameID, Vector4[] values) { }

	[Address(RVA = "0x18DD4D8", Offset = "0x18DD4D8", Length = "0x18")]
	[Token(Token = "0x60000CD")]
	public override void SetComputeVectorParam(ComputeShader computeShader, int nameID, Vector4 val) { }

	[Address(RVA = "0x18DD9F8", Offset = "0x18DD9F8", Length = "0x18")]
	[Token(Token = "0x6000106")]
	public override void SetComputeVectorParam(ComputeShader computeShader, string name, Vector4 val) { }

	[Address(RVA = "0x18DEB78", Offset = "0x18DEB78", Length = "0x18")]
	[Token(Token = "0x600015E")]
	public override void SetGlobalBuffer(int nameID, GraphicsBuffer value) { }

	[Address(RVA = "0x18DEB60", Offset = "0x18DEB60", Length = "0x18")]
	[Token(Token = "0x600015D")]
	public override void SetGlobalBuffer(string name, GraphicsBuffer value) { }

	[Address(RVA = "0x18DEB48", Offset = "0x18DEB48", Length = "0x18")]
	[Token(Token = "0x600015C")]
	public override void SetGlobalBuffer(int nameID, ComputeBuffer value) { }

	[Address(RVA = "0x18DEB30", Offset = "0x18DEB30", Length = "0x18")]
	[Token(Token = "0x600015B")]
	public override void SetGlobalBuffer(string name, ComputeBuffer value) { }

	[Address(RVA = "0x18DE704", Offset = "0x18DE704", Length = "0x18")]
	[Token(Token = "0x600014C")]
	public override void SetGlobalColor(string name, Color value) { }

	[Address(RVA = "0x18DD604", Offset = "0x18DD604", Length = "0x18")]
	[Token(Token = "0x60000D8")]
	public override void SetGlobalColor(int nameID, Color value) { }

	[Address(RVA = "0x18DEBD8", Offset = "0x18DEBD8", Length = "0x18")]
	[Token(Token = "0x6000162")]
	public override void SetGlobalConstantBuffer(GraphicsBuffer buffer, string name, int offset, int size) { }

	[Address(RVA = "0x18DEB90", Offset = "0x18DEB90", Length = "0x18")]
	[Token(Token = "0x600015F")]
	public override void SetGlobalConstantBuffer(ComputeBuffer buffer, int nameID, int offset, int size) { }

	[Address(RVA = "0x18DEBA8", Offset = "0x18DEBA8", Length = "0x18")]
	[Token(Token = "0x6000160")]
	public override void SetGlobalConstantBuffer(ComputeBuffer buffer, string name, int offset, int size) { }

	[Address(RVA = "0x18DEBC0", Offset = "0x18DEBC0", Length = "0x18")]
	[Token(Token = "0x6000161")]
	public override void SetGlobalConstantBuffer(GraphicsBuffer buffer, int nameID, int offset, int size) { }

	[Address(RVA = "0x18DD7BC", Offset = "0x18DD7BC", Length = "0x18")]
	[Token(Token = "0x60000E6")]
	public override void SetGlobalDepthBias(float bias, float slopeBias) { }

	[Address(RVA = "0x18DE6A4", Offset = "0x18DE6A4", Length = "0x18")]
	[Token(Token = "0x6000148")]
	public override void SetGlobalFloat(string name, float value) { }

	[Address(RVA = "0x18DD5A4", Offset = "0x18DD5A4", Length = "0x18")]
	[Token(Token = "0x60000D4")]
	public override void SetGlobalFloat(int nameID, float value) { }

	[Address(RVA = "0x18DD7D4", Offset = "0x18DD7D4", Length = "0x18")]
	[Token(Token = "0x60000E7")]
	public override void SetGlobalFloatArray(int nameID, Single[] values) { }

	[Address(RVA = "0x18DE758", Offset = "0x18DE758", Length = "0x18")]
	[Token(Token = "0x600014E")]
	public override void SetGlobalFloatArray(string propertyName, List<Single> values) { }

	[Address(RVA = "0x18DE788", Offset = "0x18DE788", Length = "0x18")]
	[Token(Token = "0x6000150")]
	public override void SetGlobalFloatArray(string propertyName, Single[] values) { }

	[Address(RVA = "0x18DE770", Offset = "0x18DE770", Length = "0x18")]
	[Token(Token = "0x600014F")]
	public override void SetGlobalFloatArray(int nameID, List<Single> values) { }

	[Address(RVA = "0x18DD5BC", Offset = "0x18DD5BC", Length = "0x18")]
	[Token(Token = "0x60000D5")]
	public override void SetGlobalInt(int nameID, int value) { }

	[Address(RVA = "0x18DE6BC", Offset = "0x18DE6BC", Length = "0x18")]
	[Token(Token = "0x6000149")]
	public override void SetGlobalInt(string name, int value) { }

	[Address(RVA = "0x18DD5D4", Offset = "0x18DD5D4", Length = "0x18")]
	[Token(Token = "0x60000D6")]
	public override void SetGlobalInteger(int nameID, int value) { }

	[Address(RVA = "0x18DE6D4", Offset = "0x18DE6D4", Length = "0x18")]
	[Token(Token = "0x600014A")]
	public override void SetGlobalInteger(string name, int value) { }

	[Address(RVA = "0x18DD61C", Offset = "0x18DD61C", Length = "0x3C")]
	[Token(Token = "0x60000D9")]
	public override void SetGlobalMatrix(int nameID, Matrix4x4 value) { }

	[Address(RVA = "0x18DE71C", Offset = "0x18DE71C", Length = "0x3C")]
	[Token(Token = "0x600014D")]
	public override void SetGlobalMatrix(string name, Matrix4x4 value) { }

	[Address(RVA = "0x18DE818", Offset = "0x18DE818", Length = "0x18")]
	[Token(Token = "0x6000156")]
	public override void SetGlobalMatrixArray(string propertyName, Matrix4x4[] values) { }

	[Address(RVA = "0x18DE7E8", Offset = "0x18DE7E8", Length = "0x18")]
	[Token(Token = "0x6000154")]
	public override void SetGlobalMatrixArray(string propertyName, List<Matrix4x4> values) { }

	[Address(RVA = "0x18DE800", Offset = "0x18DE800", Length = "0x18")]
	[Token(Token = "0x6000155")]
	public override void SetGlobalMatrixArray(int nameID, List<Matrix4x4> values) { }

	[Address(RVA = "0x18DD804", Offset = "0x18DD804", Length = "0x18")]
	[Token(Token = "0x60000E9")]
	public override void SetGlobalMatrixArray(int nameID, Matrix4x4[] values) { }

	[Address(RVA = "0x18DE830", Offset = "0x18DE830", Length = "0xBC")]
	[Token(Token = "0x6000157")]
	public override void SetGlobalTexture(string name, TextureHandle value) { }

	[Address(RVA = "0x18DE8EC", Offset = "0x18DE8EC", Length = "0xBC")]
	[Token(Token = "0x6000158")]
	public override void SetGlobalTexture(int nameID, TextureHandle value) { }

	[Address(RVA = "0x18DE9A8", Offset = "0x18DE9A8", Length = "0xC4")]
	[Token(Token = "0x6000159")]
	public override void SetGlobalTexture(string name, TextureHandle value, RenderTextureSubElement element) { }

	[Address(RVA = "0x18DEA6C", Offset = "0x18DEA6C", Length = "0xC4")]
	[Token(Token = "0x600015A")]
	public override void SetGlobalTexture(int nameID, TextureHandle value, RenderTextureSubElement element) { }

	[Address(RVA = "0x18DE6EC", Offset = "0x18DE6EC", Length = "0x18")]
	[Token(Token = "0x600014B")]
	public override void SetGlobalVector(string name, Vector4 value) { }

	[Address(RVA = "0x18DD5EC", Offset = "0x18DD5EC", Length = "0x18")]
	[Token(Token = "0x60000D7")]
	public override void SetGlobalVector(int nameID, Vector4 value) { }

	[Address(RVA = "0x18DE7A0", Offset = "0x18DE7A0", Length = "0x18")]
	[Token(Token = "0x6000151")]
	public override void SetGlobalVectorArray(string propertyName, List<Vector4> values) { }

	[Address(RVA = "0x18DE7B8", Offset = "0x18DE7B8", Length = "0x18")]
	[Token(Token = "0x6000152")]
	public override void SetGlobalVectorArray(int nameID, List<Vector4> values) { }

	[Address(RVA = "0x18DE7D0", Offset = "0x18DE7D0", Length = "0x18")]
	[Token(Token = "0x6000153")]
	public override void SetGlobalVectorArray(string propertyName, Vector4[] values) { }

	[Address(RVA = "0x18DD7EC", Offset = "0x18DD7EC", Length = "0x18")]
	[Token(Token = "0x60000E8")]
	public override void SetGlobalVectorArray(int nameID, Vector4[] values) { }

	[Address(RVA = "0x18DD48C", Offset = "0x18DD48C", Length = "0x1C")]
	[Token(Token = "0x60000CA")]
	public override void SetInvertCulling(bool invertCulling) { }

	[Address(RVA = "0x18DD734", Offset = "0x18DD734", Length = "0x1C")]
	[Token(Token = "0x60000E3")]
	public void SetKeyword(Material material, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x18DD718", Offset = "0x18DD718", Length = "0x1C")]
	[Token(Token = "0x60000E2")]
	public void SetKeyword(in GlobalKeyword keyword, bool value) { }

	[Address(RVA = "0x18DD750", Offset = "0x18DD750", Length = "0x1C")]
	[Token(Token = "0x60000E4")]
	public void SetKeyword(ComputeShader computeShader, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x18DD81C", Offset = "0x18DD81C", Length = "0x18")]
	[Token(Token = "0x60000EA")]
	public override void SetLateLatchProjectionMatrices(Matrix4x4[] projectionMat) { }

	[Address(RVA = "0x18DE184", Offset = "0x18DE184", Length = "0x18")]
	[Token(Token = "0x6000123")]
	public override void SetRayTracingAccelerationStructure(RayTracingShader rayTracingShader, string name, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Address(RVA = "0x18DE1B4", Offset = "0x18DE1B4", Length = "0x18")]
	[Token(Token = "0x6000125")]
	public override void SetRayTracingAccelerationStructure(ComputeShader computeShader, int kernelIndex, string name, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Address(RVA = "0x18DE1CC", Offset = "0x18DE1CC", Length = "0x18")]
	[Token(Token = "0x6000126")]
	public override void SetRayTracingAccelerationStructure(ComputeShader computeShader, int kernelIndex, int nameID, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Address(RVA = "0x18DE19C", Offset = "0x18DE19C", Length = "0x18")]
	[Token(Token = "0x6000124")]
	public override void SetRayTracingAccelerationStructure(RayTracingShader rayTracingShader, int nameID, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Address(RVA = "0x18DE260", Offset = "0x18DE260", Length = "0x1C")]
	[Token(Token = "0x600012C")]
	public override void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x18DE244", Offset = "0x18DE244", Length = "0x1C")]
	[Token(Token = "0x600012B")]
	public override void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBufferHandle bufferHandle) { }

	[Address(RVA = "0x18DE22C", Offset = "0x18DE22C", Length = "0x18")]
	[Token(Token = "0x600012A")]
	public override void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer) { }

	[Address(RVA = "0x18DE214", Offset = "0x18DE214", Length = "0x18")]
	[Token(Token = "0x6000129")]
	public override void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBuffer buffer) { }

	[Address(RVA = "0x18DE1FC", Offset = "0x18DE1FC", Length = "0x18")]
	[Token(Token = "0x6000128")]
	public override void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer) { }

	[Address(RVA = "0x18DE1E4", Offset = "0x18DE1E4", Length = "0x18")]
	[Token(Token = "0x6000127")]
	public override void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, ComputeBuffer buffer) { }

	[Address(RVA = "0x18DE2C4", Offset = "0x18DE2C4", Length = "0x18")]
	[Token(Token = "0x6000130")]
	public override void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18DE2AC", Offset = "0x18DE2AC", Length = "0x18")]
	[Token(Token = "0x600012F")]
	public override void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18DE294", Offset = "0x18DE294", Length = "0x18")]
	[Token(Token = "0x600012E")]
	public override void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, string name, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18DE27C", Offset = "0x18DE27C", Length = "0x18")]
	[Token(Token = "0x600012D")]
	public override void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	[Address(RVA = "0x18DE47C", Offset = "0x18DE47C", Length = "0x18")]
	[Token(Token = "0x6000134")]
	public override void SetRayTracingFloatParam(RayTracingShader rayTracingShader, int nameID, float val) { }

	[Address(RVA = "0x18DE464", Offset = "0x18DE464", Length = "0x18")]
	[Token(Token = "0x6000133")]
	public override void SetRayTracingFloatParam(RayTracingShader rayTracingShader, string name, float val) { }

	[Address(RVA = "0x18DE4AC", Offset = "0x18DE4AC", Length = "0x18")]
	[Token(Token = "0x6000136")]
	public override void SetRayTracingFloatParams(RayTracingShader rayTracingShader, int nameID, Single[] values) { }

	[Address(RVA = "0x18DE494", Offset = "0x18DE494", Length = "0x18")]
	[Token(Token = "0x6000135")]
	public override void SetRayTracingFloatParams(RayTracingShader rayTracingShader, string name, Single[] values) { }

	[Address(RVA = "0x18DE4C4", Offset = "0x18DE4C4", Length = "0x18")]
	[Token(Token = "0x6000137")]
	public override void SetRayTracingIntParam(RayTracingShader rayTracingShader, string name, int val) { }

	[Address(RVA = "0x18DE4DC", Offset = "0x18DE4DC", Length = "0x18")]
	[Token(Token = "0x6000138")]
	public override void SetRayTracingIntParam(RayTracingShader rayTracingShader, int nameID, int val) { }

	[Address(RVA = "0x18DE50C", Offset = "0x18DE50C", Length = "0x18")]
	[Token(Token = "0x600013A")]
	public override void SetRayTracingIntParams(RayTracingShader rayTracingShader, int nameID, Int32[] values) { }

	[Address(RVA = "0x18DE4F4", Offset = "0x18DE4F4", Length = "0x18")]
	[Token(Token = "0x6000139")]
	public override void SetRayTracingIntParams(RayTracingShader rayTracingShader, string name, Int32[] values) { }

	[Address(RVA = "0x18DE614", Offset = "0x18DE614", Length = "0x18")]
	[Token(Token = "0x6000142")]
	public override void SetRayTracingMatrixArrayParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4[] values) { }

	[Address(RVA = "0x18DE5FC", Offset = "0x18DE5FC", Length = "0x18")]
	[Token(Token = "0x6000141")]
	public override void SetRayTracingMatrixArrayParam(RayTracingShader rayTracingShader, string name, Matrix4x4[] values) { }

	[Address(RVA = "0x18DE5C0", Offset = "0x18DE5C0", Length = "0x3C")]
	[Token(Token = "0x6000140")]
	public override void SetRayTracingMatrixParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4 val) { }

	[Address(RVA = "0x18DE584", Offset = "0x18DE584", Length = "0x3C")]
	[Token(Token = "0x600013F")]
	public override void SetRayTracingMatrixParam(RayTracingShader rayTracingShader, string name, Matrix4x4 val) { }

	[Address(RVA = "0x18DE2DC", Offset = "0x18DE2DC", Length = "0xC4")]
	[Token(Token = "0x6000131")]
	public override void SetRayTracingTextureParam(RayTracingShader rayTracingShader, string name, TextureHandle rt) { }

	[Address(RVA = "0x18DE3A0", Offset = "0x18DE3A0", Length = "0xC4")]
	[Token(Token = "0x6000132")]
	public override void SetRayTracingTextureParam(RayTracingShader rayTracingShader, int nameID, TextureHandle rt) { }

	[Address(RVA = "0x18DE56C", Offset = "0x18DE56C", Length = "0x18")]
	[Token(Token = "0x600013E")]
	public override void SetRayTracingVectorArrayParam(RayTracingShader rayTracingShader, int nameID, Vector4[] values) { }

	[Address(RVA = "0x18DE554", Offset = "0x18DE554", Length = "0x18")]
	[Token(Token = "0x600013D")]
	public override void SetRayTracingVectorArrayParam(RayTracingShader rayTracingShader, string name, Vector4[] values) { }

	[Address(RVA = "0x18DE53C", Offset = "0x18DE53C", Length = "0x18")]
	[Token(Token = "0x600013C")]
	public override void SetRayTracingVectorParam(RayTracingShader rayTracingShader, int nameID, Vector4 val) { }

	[Address(RVA = "0x18DE524", Offset = "0x18DE524", Length = "0x18")]
	[Token(Token = "0x600013B")]
	public override void SetRayTracingVectorParam(RayTracingShader rayTracingShader, string name, Vector4 val) { }

	[Address(RVA = "0x18DEBF0", Offset = "0x18DEBF0", Length = "0x3C")]
	[Token(Token = "0x6000163")]
	public override void SetShadowSamplingMode(RenderTargetIdentifier shadowmap, ShadowSamplingMode mode) { }

	[Address(RVA = "0x18DEC2C", Offset = "0x18DEC2C", Length = "0x18")]
	[Token(Token = "0x6000164")]
	public override void SetSinglePassStereo(SinglePassStereoMode mode) { }

	[Address(RVA = "0x18DD998", Offset = "0x18DD998", Length = "0x18")]
	[Token(Token = "0x6000102")]
	public override void SetupCameraProperties(Camera camera) { }

	[Address(RVA = "0x18DD55C", Offset = "0x18DD55C", Length = "0x18")]
	[Token(Token = "0x60000D1")]
	public override void SetViewport(Rect pixelRect) { }

	[Address(RVA = "0x18DD76C", Offset = "0x18DD76C", Length = "0x50")]
	[Token(Token = "0x60000E5")]
	public override void SetViewProjectionMatrices(Matrix4x4 view, Matrix4x4 proj) { }

	[Address(RVA = "0x18DED3C", Offset = "0x18DED3C", Length = "0x18")]
	[Token(Token = "0x600016D")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.DisableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DED24", Offset = "0x18DED24", Length = "0x18")]
	[Token(Token = "0x600016C")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.DisableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x18DED54", Offset = "0x18DED54", Length = "0x18")]
	[Token(Token = "0x600016E")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.DisableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DECDC", Offset = "0x18DECDC", Length = "0x18")]
	[Token(Token = "0x6000169")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.EnableKeyword(in GlobalKeyword keyword) { }

	[Address(RVA = "0x18DECF4", Offset = "0x18DECF4", Length = "0x18")]
	[Token(Token = "0x600016A")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.EnableKeyword(Material material, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DED0C", Offset = "0x18DED0C", Length = "0x18")]
	[Token(Token = "0x600016B")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.EnableKeyword(ComputeShader computeShader, in LocalKeyword keyword) { }

	[Address(RVA = "0x18DED6C", Offset = "0x18DED6C", Length = "0x1C")]
	[Token(Token = "0x600016F")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.SetKeyword(in GlobalKeyword keyword, bool value) { }

	[Address(RVA = "0x18DEDA4", Offset = "0x18DEDA4", Length = "0x1C")]
	[Token(Token = "0x6000171")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.SetKeyword(ComputeShader computeShader, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x18DED88", Offset = "0x18DED88", Length = "0x1C")]
	[Token(Token = "0x6000170")]
	private override void UnityEngine.Rendering.IBaseCommandBuffer.SetKeyword(Material material, in LocalKeyword keyword, bool value) { }

	[Address(RVA = "0x18DD84C", Offset = "0x18DD84C", Length = "0x18")]
	[Token(Token = "0x60000EC")]
	public override void UnmarkLateLatchMatrix(CameraLateLatchMatrixType matrixPropertyType) { }

}

