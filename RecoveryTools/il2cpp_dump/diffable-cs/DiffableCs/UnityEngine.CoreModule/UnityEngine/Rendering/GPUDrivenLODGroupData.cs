namespace UnityEngine.Rendering;

[Token(Token = "0x2000364")]
internal struct GPUDrivenLODGroupData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B35")]
	public NativeArray<Int32> lodGroupID; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B36")]
	public NativeArray<Int32> lodOffset; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B37")]
	public NativeArray<Int32> lodCount; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B38")]
	public NativeArray<LODFadeMode> fadeMode; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B39")]
	public NativeArray<Vector3> worldSpaceReferencePoint; //Field offset: 0x40
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B3A")]
	public NativeArray<Single> worldSpaceSize; //Field offset: 0x50
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B3B")]
	public NativeArray<Int16> renderersCount; //Field offset: 0x60
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000B3C")]
	public NativeArray<Boolean> lastLODIsBillboard; //Field offset: 0x70
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000B3D")]
	public NativeArray<Byte> forceLODMask; //Field offset: 0x80
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000B3E")]
	public NativeArray<Int32> invalidLODGroupID; //Field offset: 0x90
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000B3F")]
	public NativeArray<Int16> lodRenderersCount; //Field offset: 0xA0
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000B40")]
	public NativeArray<Single> lodScreenRelativeTransitionHeight; //Field offset: 0xB0
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000B41")]
	public NativeArray<Single> lodFadeTransitionWidth; //Field offset: 0xC0

}

