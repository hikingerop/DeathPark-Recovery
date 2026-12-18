namespace UnityEngine.Rendering;

[Token(Token = "0x2000021")]
public interface IComputeCommandBuffer : IBaseCommandBuffer
{

	[Token(Token = "0x60001EB")]
	public void BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure, Vector3 relativeOrigin) { }

	[Token(Token = "0x60001EA")]
	public void BuildRayTracingAccelerationStructure(RayTracingAccelerationStructure accelerationStructure) { }

	[Token(Token = "0x6000210")]
	public void CopyCounterValue(GraphicsBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	[Token(Token = "0x600020E")]
	public void CopyCounterValue(GraphicsBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	[Token(Token = "0x600020D")]
	public void CopyCounterValue(ComputeBuffer src, ComputeBuffer dst, uint dstOffsetBytes) { }

	[Token(Token = "0x600020F")]
	public void CopyCounterValue(ComputeBuffer src, GraphicsBuffer dst, uint dstOffsetBytes) { }

	[Token(Token = "0x60001E7")]
	public void DispatchCompute(ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	[Token(Token = "0x60001E8")]
	public void DispatchCompute(ComputeShader computeShader, int kernelIndex, ComputeBuffer indirectBuffer, uint argsOffset) { }

	[Token(Token = "0x60001E9")]
	public void DispatchCompute(ComputeShader computeShader, int kernelIndex, GraphicsBuffer indirectBuffer, uint argsOffset) { }

	[Token(Token = "0x600020C")]
	public void DispatchRays(RayTracingShader rayTracingShader, string rayGenName, uint width, uint height, uint depth, Camera camera) { }

	[Token(Token = "0x60001CC")]
	public void SetBufferCounterValue(GraphicsBuffer buffer, uint counterValue) { }

	[Token(Token = "0x60001C5")]
	public void SetBufferCounterValue(ComputeBuffer buffer, uint counterValue) { }

	[Token(Token = "0x60001CB")]
	public void SetBufferData(GraphicsBuffer buffer, NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Token(Token = "0x60001CA")]
	public void SetBufferData(GraphicsBuffer buffer, List<T> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Token(Token = "0x60001C8")]
	public void SetBufferData(GraphicsBuffer buffer, NativeArray<T> data) { }

	[Token(Token = "0x60001C9")]
	public void SetBufferData(GraphicsBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Token(Token = "0x60001C6")]
	public void SetBufferData(GraphicsBuffer buffer, Array data) { }

	[Token(Token = "0x60001C4")]
	public void SetBufferData(ComputeBuffer buffer, NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Token(Token = "0x60001C3")]
	public void SetBufferData(ComputeBuffer buffer, List<T> data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Token(Token = "0x60001C2")]
	public void SetBufferData(ComputeBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Token(Token = "0x60001C1")]
	public void SetBufferData(ComputeBuffer buffer, NativeArray<T> data) { }

	[Token(Token = "0x60001C0")]
	public void SetBufferData(ComputeBuffer buffer, List<T> data) { }

	[Token(Token = "0x60001C7")]
	public void SetBufferData(GraphicsBuffer buffer, List<T> data) { }

	[Token(Token = "0x60001BF")]
	public void SetBufferData(ComputeBuffer buffer, Array data) { }

	[Token(Token = "0x60001DE")]
	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, ComputeBuffer buffer) { }

	[Token(Token = "0x60001DF")]
	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBufferHandle bufferHandle) { }

	[Token(Token = "0x60001E0")]
	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, GraphicsBufferHandle bufferHandle) { }

	[Token(Token = "0x60001E1")]
	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	[Token(Token = "0x60001DD")]
	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, ComputeBuffer buffer) { }

	[Token(Token = "0x60001E2")]
	public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, GraphicsBuffer buffer) { }

	[Token(Token = "0x60001E3")]
	public void SetComputeConstantBufferParam(ComputeShader computeShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	[Token(Token = "0x60001E6")]
	public void SetComputeConstantBufferParam(ComputeShader computeShader, string name, GraphicsBuffer buffer, int offset, int size) { }

	[Token(Token = "0x60001E5")]
	public void SetComputeConstantBufferParam(ComputeShader computeShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	[Token(Token = "0x60001E4")]
	public void SetComputeConstantBufferParam(ComputeShader computeShader, string name, ComputeBuffer buffer, int offset, int size) { }

	[Token(Token = "0x60001B9")]
	public void SetComputeFloatParam(ComputeShader computeShader, int nameID, float val) { }

	[Token(Token = "0x60001CD")]
	public void SetComputeFloatParam(ComputeShader computeShader, string name, float val) { }

	[Token(Token = "0x60001D4")]
	public void SetComputeFloatParams(ComputeShader computeShader, int nameID, Single[] values) { }

	[Token(Token = "0x60001D3")]
	public void SetComputeFloatParams(ComputeShader computeShader, string name, Single[] values) { }

	[Token(Token = "0x60001BA")]
	public void SetComputeIntParam(ComputeShader computeShader, int nameID, int val) { }

	[Token(Token = "0x60001CE")]
	public void SetComputeIntParam(ComputeShader computeShader, string name, int val) { }

	[Token(Token = "0x60001D6")]
	public void SetComputeIntParams(ComputeShader computeShader, int nameID, Int32[] values) { }

	[Token(Token = "0x60001D5")]
	public void SetComputeIntParams(ComputeShader computeShader, string name, Int32[] values) { }

	[Token(Token = "0x60001BE")]
	public void SetComputeMatrixArrayParam(ComputeShader computeShader, int nameID, Matrix4x4[] values) { }

	[Token(Token = "0x60001D2")]
	public void SetComputeMatrixArrayParam(ComputeShader computeShader, string name, Matrix4x4[] values) { }

	[Token(Token = "0x60001BD")]
	public void SetComputeMatrixParam(ComputeShader computeShader, int nameID, Matrix4x4 val) { }

	[Token(Token = "0x60001D1")]
	public void SetComputeMatrixParam(ComputeShader computeShader, string name, Matrix4x4 val) { }

	[Token(Token = "0x60001DA")]
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, TextureHandle rt, int mipLevel) { }

	[Token(Token = "0x60001DB")]
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, TextureHandle rt, int mipLevel, RenderTextureSubElement element) { }

	[Token(Token = "0x60001D7")]
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, TextureHandle rt) { }

	[Token(Token = "0x60001D8")]
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, TextureHandle rt) { }

	[Token(Token = "0x60001DC")]
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, TextureHandle rt, int mipLevel, RenderTextureSubElement element) { }

	[Token(Token = "0x60001D9")]
	public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, TextureHandle rt, int mipLevel) { }

	[Token(Token = "0x60001D0")]
	public void SetComputeVectorArrayParam(ComputeShader computeShader, string name, Vector4[] values) { }

	[Token(Token = "0x60001BC")]
	public void SetComputeVectorArrayParam(ComputeShader computeShader, int nameID, Vector4[] values) { }

	[Token(Token = "0x60001BB")]
	public void SetComputeVectorParam(ComputeShader computeShader, int nameID, Vector4 val) { }

	[Token(Token = "0x60001CF")]
	public void SetComputeVectorParam(ComputeShader computeShader, string name, Vector4 val) { }

	[Token(Token = "0x60001EC")]
	public void SetRayTracingAccelerationStructure(RayTracingShader rayTracingShader, string name, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Token(Token = "0x60001ED")]
	public void SetRayTracingAccelerationStructure(RayTracingShader rayTracingShader, int nameID, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Token(Token = "0x60001EE")]
	public void SetRayTracingAccelerationStructure(ComputeShader computeShader, int kernelIndex, string name, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Token(Token = "0x60001EF")]
	public void SetRayTracingAccelerationStructure(ComputeShader computeShader, int kernelIndex, int nameID, RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	[Token(Token = "0x60001F5")]
	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBufferHandle bufferHandle) { }

	[Token(Token = "0x60001F0")]
	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, ComputeBuffer buffer) { }

	[Token(Token = "0x60001F1")]
	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer) { }

	[Token(Token = "0x60001F3")]
	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer) { }

	[Token(Token = "0x60001F2")]
	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBuffer buffer) { }

	[Token(Token = "0x60001F4")]
	public void SetRayTracingBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBufferHandle bufferHandle) { }

	[Token(Token = "0x60001F6")]
	public void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer, int offset, int size) { }

	[Token(Token = "0x60001F7")]
	public void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, string name, ComputeBuffer buffer, int offset, int size) { }

	[Token(Token = "0x60001F8")]
	public void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	[Token(Token = "0x60001F9")]
	public void SetRayTracingConstantBufferParam(RayTracingShader rayTracingShader, string name, GraphicsBuffer buffer, int offset, int size) { }

	[Token(Token = "0x60001FC")]
	public void SetRayTracingFloatParam(RayTracingShader rayTracingShader, string name, float val) { }

	[Token(Token = "0x60001FD")]
	public void SetRayTracingFloatParam(RayTracingShader rayTracingShader, int nameID, float val) { }

	[Token(Token = "0x60001FE")]
	public void SetRayTracingFloatParams(RayTracingShader rayTracingShader, string name, Single[] values) { }

	[Token(Token = "0x60001FF")]
	public void SetRayTracingFloatParams(RayTracingShader rayTracingShader, int nameID, Single[] values) { }

	[Token(Token = "0x6000200")]
	public void SetRayTracingIntParam(RayTracingShader rayTracingShader, string name, int val) { }

	[Token(Token = "0x6000201")]
	public void SetRayTracingIntParam(RayTracingShader rayTracingShader, int nameID, int val) { }

	[Token(Token = "0x6000203")]
	public void SetRayTracingIntParams(RayTracingShader rayTracingShader, int nameID, Int32[] values) { }

	[Token(Token = "0x6000202")]
	public void SetRayTracingIntParams(RayTracingShader rayTracingShader, string name, Int32[] values) { }

	[Token(Token = "0x600020A")]
	public void SetRayTracingMatrixArrayParam(RayTracingShader rayTracingShader, string name, Matrix4x4[] values) { }

	[Token(Token = "0x600020B")]
	public void SetRayTracingMatrixArrayParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4[] values) { }

	[Token(Token = "0x6000209")]
	public void SetRayTracingMatrixParam(RayTracingShader rayTracingShader, int nameID, Matrix4x4 val) { }

	[Token(Token = "0x6000208")]
	public void SetRayTracingMatrixParam(RayTracingShader rayTracingShader, string name, Matrix4x4 val) { }

	[Token(Token = "0x60001FB")]
	public void SetRayTracingTextureParam(RayTracingShader rayTracingShader, int nameID, TextureHandle rt) { }

	[Token(Token = "0x60001FA")]
	public void SetRayTracingTextureParam(RayTracingShader rayTracingShader, string name, TextureHandle rt) { }

	[Token(Token = "0x6000206")]
	public void SetRayTracingVectorArrayParam(RayTracingShader rayTracingShader, string name, Vector4[] values) { }

	[Token(Token = "0x6000207")]
	public void SetRayTracingVectorArrayParam(RayTracingShader rayTracingShader, int nameID, Vector4[] values) { }

	[Token(Token = "0x6000204")]
	public void SetRayTracingVectorParam(RayTracingShader rayTracingShader, string name, Vector4 val) { }

	[Token(Token = "0x6000205")]
	public void SetRayTracingVectorParam(RayTracingShader rayTracingShader, int nameID, Vector4 val) { }

}

