namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
[Token(Token = "0x2000351")]
[UsedByNativeCode]
public struct BatchCullingContext
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AB8")]
	public readonly NativeArray<Plane> cullingPlanes; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AB9")]
	public readonly NativeArray<CullingSplit> cullingSplits; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000ABA")]
	public readonly LODParameters lodParameters; //Field offset: 0x20
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000ABB")]
	public readonly Matrix4x4 localToWorldMatrix; //Field offset: 0x3C
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000ABC")]
	public readonly BatchCullingViewType viewType; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000ABD")]
	public readonly BatchCullingProjectionType projectionType; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000ABE")]
	public readonly BatchCullingFlags cullingFlags; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000ABF")]
	public readonly BatchPackedCullingViewID viewID; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000AC0")]
	public readonly uint cullingLayerMask; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000AC1")]
	public readonly ulong sceneCullingMask; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000AC2")]
	public readonly ushort splitExclusionMask; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA2")]
	[Obsolete("BatchCullingContext.isOrthographic is deprecated. Use BatchCullingContext.projectionType instead.")]
	[Token(Token = "0x4000AC3")]
	public readonly byte isOrthographic; //Field offset: 0xA2
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000AC4")]
	public readonly int receiverPlaneOffset; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000AC5")]
	public readonly int receiverPlaneCount; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000AC6")]
	internal readonly IntPtr occlusionBuffer; //Field offset: 0xB0

	[Address(RVA = "0x1A6AADC", Offset = "0x1A6AADC", Length = "0x8C")]
	[Token(Token = "0x600126F")]
	internal BatchCullingContext(NativeArray<Plane> inCullingPlanes, NativeArray<CullingSplit> inCullingSplits, LODParameters inLodParameters, Matrix4x4 inLocalToWorldMatrix, BatchCullingViewType inViewType, BatchCullingProjectionType inProjectionType, BatchCullingFlags inBatchCullingFlags, ulong inViewID, uint inCullingLayerMask, ulong inSceneCullingMask, byte inExclusionSplitMask, int inReceiverPlaneOffset, int inReceiverPlaneCount, IntPtr inOcclusionBuffer) { }

}

